using UnityEngine;

namespace WildFrontier.Survival
{
    /// <summary>Deploys a portable tent from inventory; the tent provides modest fatigue recovery.</summary>
    public sealed class PortableTentController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float placementDistance = 2.2f;
        [SerializeField] private LayerMask groundMask = ~0;
        private GameObject deployedTent;
        private Material tentCanvasMaterial;
        private Material tentPoleMaterial;
        private const string TentPlacedKey = "WildFrontier.V1.TentPlaced";
        private const string TentXKey = "WildFrontier.V1.TentX";
        private const string TentYKey = "WildFrontier.V1.TentY";
        private const string TentZKey = "WildFrontier.V1.TentZ";
        private const string TentYawKey = "WildFrontier.V1.TentYaw";

        private void Awake()
        {
            SanitizeSettings();
            RestoreDeployedTent();
        }
        private void OnValidate() { SanitizeSettings(); }
        private void SanitizeSettings()
        {
            placementDistance = float.IsNaN(placementDistance) || float.IsInfinity(placementDistance)
                ? 2.2f : Mathf.Clamp(placementDistance, 1f, 6f);
        }

        public bool HasDeployedTent => deployedTent != null;

        public bool TryDeployTent(out string message)
        {
            if (deployedTent != null)
            {
                message = "Une tente est déjà installée. Pliez-la avant d'en poser une autre.";
                return false;
            }

            SurvivalInventory inventory = GetComponent<SurvivalInventory>();
            if (inventory == null || inventory.Count(SurvivalInventory.Item.Tent) < 1)
            {
                message = "Vous n'avez pas de tente dans votre sac.";
                return false;
            }

            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            Vector3 origin = transform.position + forward * placementDistance + Vector3.up * 2f;
            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 5f, groundMask,
                QueryTriggerInteraction.Ignore))
            {
                message = "Terrain inadapté : impossible de poser la tente ici.";
                return false;
            }

            if (Vector3.Angle(hit.normal, Vector3.up) > 22f)
            {
                message = "Le terrain est trop incliné pour installer la tente.";
                return false;
            }

            if (!inventory.TryConsume(SurvivalInventory.Item.Tent, 1, out message))
                return false;

            Quaternion rotation = Quaternion.LookRotation(forward, Vector3.up);
            deployedTent = BuildTent(hit.point, rotation);
            SaveDeployedTent(hit.point, rotation.eulerAngles.y);
            message = "Tente installée. Elle offre un repos limité, pas une protection absolue.";
            return true;
        }

        public bool TryPackTent(out string message)
        {
            if (deployedTent == null)
            {
                message = "Aucune tente à plier.";
                return false;
            }

            SurvivalInventory inventory = GetComponent<SurvivalInventory>();
            if (inventory == null || !inventory.TryAdd(SurvivalInventory.Item.Tent, 1, out message))
                return false;

            Destroy(deployedTent);
            deployedTent = null;
            ReleaseTentMaterials();
            PlayerPrefs.DeleteKey(TentPlacedKey);
            PlayerPrefs.DeleteKey(TentXKey);
            PlayerPrefs.DeleteKey(TentYKey);
            PlayerPrefs.DeleteKey(TentZKey);
            PlayerPrefs.DeleteKey(TentYawKey);
            PlayerPrefs.Save();
            message = "Tente pliée et rangée dans le sac.";
            return true;
        }

        private void OnDestroy() { ReleaseTentMaterials(); }

        private void ReleaseTentMaterials()
        {
            if (tentCanvasMaterial != null) Destroy(tentCanvasMaterial);
            if (tentPoleMaterial != null) Destroy(tentPoleMaterial);
            tentCanvasMaterial = null;
            tentPoleMaterial = null;
        }

        private void RestoreDeployedTent()
        {
            if (PlayerPrefs.GetInt(TentPlacedKey, 0) != 1) return;
            Vector3 position = new Vector3(PlayerPrefs.GetFloat(TentXKey, float.NaN),
                PlayerPrefs.GetFloat(TentYKey, float.NaN), PlayerPrefs.GetFloat(TentZKey, float.NaN));
            float yaw = PlayerPrefs.GetFloat(TentYawKey, float.NaN);
            if (!IsFinite(position.x) || !IsFinite(position.y) || !IsFinite(position.z) ||
                !IsFinite(yaw) || Mathf.Abs(position.x) > 298f || Mathf.Abs(position.z) > 298f ||
                position.y < -5f || position.y > 100f)
            {
                ClearTentSave();
                return;
            }
            deployedTent = BuildTent(position, Quaternion.Euler(0f, yaw, 0f));
        }

        private static void SaveDeployedTent(Vector3 position, float yaw)
        {
            if (!IsFinite(yaw)) return;
            PlayerPrefs.SetFloat(TentXKey, position.x);
            PlayerPrefs.SetFloat(TentYKey, position.y);
            PlayerPrefs.SetFloat(TentZKey, position.z);
            PlayerPrefs.SetFloat(TentYawKey, yaw);
            PlayerPrefs.SetInt(TentPlacedKey, 1);
            PlayerPrefs.Save();
        }

        private static void ClearTentSave()
        {
            PlayerPrefs.DeleteKey(TentPlacedKey);
            PlayerPrefs.DeleteKey(TentXKey);
            PlayerPrefs.DeleteKey(TentYKey);
            PlayerPrefs.DeleteKey(TentZKey);
            PlayerPrefs.DeleteKey(TentYawKey);
            PlayerPrefs.Save();
        }

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

        private GameObject BuildTent(Vector3 position, Quaternion rotation)
        {
            GameObject root = new GameObject("Portable Survival Tent");
            root.transform.SetPositionAndRotation(position, rotation);

            ReleaseTentMaterials();
            tentCanvasMaterial = CreateMaterial(new Color(0.31f, 0.34f, 0.24f));
            tentPoleMaterial = CreateMaterial(new Color(0.19f, 0.15f, 0.11f));
            Material canvas = tentCanvasMaterial;
            Material poles = tentPoleMaterial;
            CreatePart(root.transform, "Tent Canopy", PrimitiveType.Cube,
                new Vector3(0f, 0.9f, 0f), new Vector3(2.4f, 0.12f, 2.8f), canvas);
            CreatePart(root.transform, "Tent Ridge", PrimitiveType.Cylinder,
                new Vector3(0f, 1.45f, 0f), new Vector3(0.045f, 1.35f, 0.045f), poles,
                Quaternion.Euler(90f, 0f, 0f));
            CreatePart(root.transform, "Tent Side A", PrimitiveType.Cube,
                new Vector3(-0.62f, 0.55f, 0f), new Vector3(0.08f, 1.05f, 2.5f), canvas);
            CreatePart(root.transform, "Tent Side B", PrimitiveType.Cube,
                new Vector3(0.62f, 0.55f, 0f), new Vector3(0.08f, 1.05f, 2.5f), canvas);

            GameObject rest = new GameObject("Tent Rest Zone");
            rest.transform.SetParent(root.transform, false);
            rest.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            BoxCollider trigger = rest.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(2.2f, 1.4f, 2.5f);
            rest.AddComponent<SurvivalShelterZone>();
            return root;
        }

        private static void CreatePart(Transform parent, string name, PrimitiveType type,
            Vector3 localPosition, Vector3 scale, Material material, Quaternion? rotation = null)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = scale;
            if (rotation.HasValue) part.transform.localRotation = rotation.Value;
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Object.Destroy(collider);
        }

        private static Material CreateMaterial(Color color)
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