using UnityEngine;

namespace WildFrontier.Survival
{
    /// <summary>Deploys a portable tent from inventory; the tent provides modest fatigue recovery.</summary>
    public sealed class PortableTentController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float placementDistance = 2.2f;
        [SerializeField] private LayerMask groundMask = ~0;
        private GameObject deployedTent;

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

            Vector3 forward = transform.forward;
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

            deployedTent = BuildTent(hit.point, Quaternion.LookRotation(forward, Vector3.up));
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
            message = "Tente pliée et rangée dans le sac.";
            return true;
        }

        private GameObject BuildTent(Vector3 position, Quaternion rotation)
        {
            GameObject root = new GameObject("Portable Survival Tent");
            root.transform.SetPositionAndRotation(position, rotation);

            Material canvas = CreateMaterial(new Color(0.31f, 0.34f, 0.24f));
            Material poles = CreateMaterial(new Color(0.19f, 0.15f, 0.11f));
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
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}