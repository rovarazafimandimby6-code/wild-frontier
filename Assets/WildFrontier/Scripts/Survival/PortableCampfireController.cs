using UnityEngine;

namespace WildFrontier.Survival
{
    /// <summary>Portable campfire with fuel, extinguishing and food cooking actions.</summary>
    public sealed class PortableCampfireController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float placementDistance = 2f;
        [SerializeField, Min(10f)] private float secondsPerFirewood = 90f;
        [SerializeField] private LayerMask groundMask = ~0;
        private GameObject campfire;
        private Light fireLight;
        private ParticleSystem flames;
        private float fuelSeconds;
        private const float MaximumFuelSeconds = 3600f;
        private const float CookingFuelCost = 12f;

        private void Awake() { SanitizeSettings(); }
        private void OnValidate() { SanitizeSettings(); }
        private void SanitizeSettings()
        {
            placementDistance = IsFinite(placementDistance) ? Mathf.Clamp(placementDistance, 1f, 6f) : 2f;
            secondsPerFirewood = IsFinite(secondsPerFirewood) ? Mathf.Clamp(secondsPerFirewood, 10f, 600f) : 90f;
        }
        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

        public bool IsDeployed => campfire != null;
        public bool IsBurning => IsDeployed && fuelSeconds > 0f;
        public float RemainingFuelSeconds => Mathf.Max(0f, fuelSeconds);

        private void Update()
        {
            if (!IsBurning) return;
            fuelSeconds = Mathf.Max(0f, fuelSeconds - Time.deltaTime);
            if (fireLight != null) fireLight.intensity = fuelSeconds > 0f ? 1.15f : 0f;
            if (flames != null)
            {
                if (fuelSeconds > 0f && !flames.isPlaying) flames.Play();
                if (fuelSeconds <= 0f && flames.isPlaying) flames.Stop();
            }
        }

        public bool TryDeploy(out string message)
        {
            if (IsDeployed)
            {
                message = "Un feu de camp est déjà installé.";
                return false;
            }

            SurvivalInventory inventory = GetComponent<SurvivalInventory>();
            if (inventory == null || inventory.Count(SurvivalInventory.Item.Firewood) < 1)
            {
                message = "Il faut du bois pour préparer un feu de camp.";
                return false;
            }

            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            Vector3 origin = transform.position + forward * placementDistance + Vector3.up * 2f;
            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 5f, groundMask,
                QueryTriggerInteraction.Ignore))
            {
                message = "Impossible de trouver un sol stable pour le foyer.";
                return false;
            }
            if (Vector3.Angle(hit.normal, Vector3.up) > 18f)
            {
                message = "Le terrain est trop incliné pour installer le foyer.";
                return false;
            }
            if (!inventory.TryConsume(SurvivalInventory.Item.Firewood, 1, out message))
                return false;

            campfire = BuildCampfire(hit.point);
            message = "Foyer préparé. Ajoutez du bois pour l'allumer.";
            return true;
        }

        public bool TryAddFuel(out string message)
        {
            if (!IsDeployed)
            {
                message = "Préparez d'abord un foyer.";
                return false;
            }
            SurvivalInventory inventory = GetComponent<SurvivalInventory>();
            if (fuelSeconds >= MaximumFuelSeconds)
            {
                message = "Le foyer contient déjà sa réserve maximale de combustible.";
                return false;
            }
            if (inventory == null || !inventory.TryConsume(SurvivalInventory.Item.Firewood, 1, out message))
                return false;
            fuelSeconds = Mathf.Min(MaximumFuelSeconds, fuelSeconds + secondsPerFirewood);
            if (fireLight != null) fireLight.intensity = 1.15f;
            if (flames != null && !flames.isPlaying) flames.Play();
            message = "Bois ajouté : " + Mathf.CeilToInt(fuelSeconds) + " secondes de feu disponibles.";
            return true;
        }


        public bool TryBoilWater(out string message)
        {
            if (!IsBurning)
            {
                message = "Il faut un feu allumé pour faire bouillir l'eau.";
                return false;
            }
            if (!IsFinite(fuelSeconds) || fuelSeconds < 25f)
            {
                message = "Le feu manque de combustible pour faire bouillir l'eau.";
                return false;
            }

            SurvivalInventory inventory = GetComponent<SurvivalInventory>();
            if (inventory == null || inventory.Count(SurvivalInventory.Item.DirtyWater) < 1)
            {
                message = "Vous n'avez pas d'eau non potable à traiter.";
                return false;
            }

            if (!inventory.TryConsume(SurvivalInventory.Item.DirtyWater, 1, out message))
                return false;
            if (!inventory.TryAdd(SurvivalInventory.Item.Water, 1, out message))
            {
                inventory.TryAdd(SurvivalInventory.Item.DirtyWater, 1, out string ignored);
                message = "Impossible de stocker l'eau potable : " + message;
                return false;
            }

            fuelSeconds = Mathf.Max(0f, fuelSeconds - 25f);
            message = "Eau bouillie : une gourde d'eau potable est prête.";
            return true;
        }

        public bool TryCook(SurvivalInventory.Item rawFood, out string message)
        {
            if (!IsBurning)
            {
                message = "Il faut un feu allumé pour cuisiner.";
                return false;
            }
            if (rawFood != SurvivalInventory.Item.RawMeat && rawFood != SurvivalInventory.Item.RawFish)
            {
                message = "Seule la viande ou le poisson cru peut être cuisiné ici.";
                return false;
            }

            SurvivalInventory inventory = GetComponent<SurvivalInventory>();
            if (inventory == null)
            {
                message = "Inventaire indisponible.";
                return false;
            }
            if (inventory.Count(rawFood) < 1)
            {
                message = "Vous ne possédez pas cet aliment cru.";
                return false;
            }
            if (fuelSeconds < CookingFuelCost)
            {
                message = "Le feu doit contenir au moins 12 secondes de combustible pour cuire.";
                return false;
            }
            if (inventory.CurrentWeight + inventory.WeightOf(SurvivalInventory.Item.CookedMeal) -
                inventory.WeightOf(rawFood) > inventory.MaximumWeight)
            {
                message = "Pas assez de place pour ranger le repas cuit.";
                return false;
            }
            if (!inventory.TryConsume(rawFood, 1, out message)) return false;
            if (!inventory.TryAdd(SurvivalInventory.Item.CookedMeal, 1, out message))
            {
                inventory.TryAdd(rawFood, 1, out string ignored);
                message = "Impossible de ranger le repas cuit : " + message;
                return false;
            }
            fuelSeconds = Mathf.Max(0f, fuelSeconds - CookingFuelCost);
            message = "Repas préparé. Il restaure davantage de faim qu'un aliment cru.";
            return true;
        }

        public bool TryExtinguishAndPack(out string message)
        {
            if (!IsDeployed)
            {
                message = "Aucun foyer à récupérer.";
                return false;
            }
            SurvivalInventory inventory = GetComponent<SurvivalInventory>();
            if (inventory == null)
            {
                message = "Inventaire indisponible : le foyer reste installé.";
                return false;
            }
            if (!inventory.TryAdd(SurvivalInventory.Item.Firewood, 1, out message))
            {
                message = "Libérez une place dans votre sac avant de récupérer le foyer. " + message;
                return false;
            }

            fuelSeconds = 0f;
            if (flames != null) flames.Stop();
            Destroy(campfire);
            campfire = null;
            fireLight = null;
            flames = null;
            message = "Foyer démonté. Le bois récupérable a été rangé dans le sac.";
            return true;
        }

        private GameObject BuildCampfire(Vector3 position)
        {
            GameObject root = new GameObject("Portable Survival Campfire");
            root.transform.position = position;
            Material stone = MakeMaterial(new Color(0.25f, 0.25f, 0.23f));
            Material wood = MakeMaterial(new Color(0.27f, 0.16f, 0.08f));
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 2f / 8f;
                Vector3 offset = new Vector3(Mathf.Cos(angle), 0.12f, Mathf.Sin(angle)) * 0.48f;
                CreatePiece(root.transform, "Fire ring stone", PrimitiveType.Sphere,
                    offset, new Vector3(0.22f, 0.18f, 0.22f), stone);
            }
            CreatePiece(root.transform, "Fuel log one", PrimitiveType.Cylinder,
                new Vector3(0f, 0.12f, 0f), new Vector3(0.12f, 0.55f, 0.12f), wood,
                Quaternion.Euler(90f, 0f, 35f));
            CreatePiece(root.transform, "Fuel log two", PrimitiveType.Cylinder,
                new Vector3(0f, 0.15f, 0f), new Vector3(0.12f, 0.55f, 0.12f), wood,
                Quaternion.Euler(90f, 0f, -35f));

            GameObject lightObject = new GameObject("Campfire Warm Light");
            lightObject.transform.SetParent(root.transform, false);
            lightObject.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            fireLight = lightObject.AddComponent<Light>();
            fireLight.type = LightType.Point;
            fireLight.color = new Color(1f, 0.48f, 0.16f);
            fireLight.range = 9f;
            fireLight.intensity = 0f;

            GameObject flameObject = new GameObject("Campfire Flames");
            flameObject.transform.SetParent(root.transform, false);
            flameObject.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            flames = flameObject.AddComponent<ParticleSystem>();
            var main = flames.main;
            main.startLifetime = 0.55f;
            main.startSpeed = 0.65f;
            main.startSize = 0.32f;
            main.startColor = new Color(1f, 0.42f, 0.08f, 0.85f);
            main.maxParticles = 35;
            var emission = flames.emission;
            emission.rateOverTime = 18f;
            flames.Stop();
            return root;
        }

        private static void CreatePiece(Transform parent, string name, PrimitiveType type,
            Vector3 localPosition, Vector3 scale, Material material, Quaternion? rotation = null)
        {
            GameObject piece = GameObject.CreatePrimitive(type);
            piece.name = name;
            piece.transform.SetParent(parent, false);
            piece.transform.localPosition = localPosition;
            piece.transform.localScale = scale;
            if (rotation.HasValue) piece.transform.localRotation = rotation.Value;
            Renderer renderer = piece.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = piece.GetComponent<Collider>();
            if (collider != null) Object.Destroy(collider);
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) return null;
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}