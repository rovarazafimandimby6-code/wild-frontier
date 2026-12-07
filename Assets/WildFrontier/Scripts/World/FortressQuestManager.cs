using UnityEngine;

namespace WildFrontier.World
{
    public enum DeliveryQuestState { NotStarted, CarryingSupplies, Completed }

    /// <summary>Small offline delivery quest shared by village and fortress NPCs.</summary>
    public sealed class FortressQuestManager : MonoBehaviour
    {
        public static FortressQuestManager Instance { get; private set; }

        [SerializeField] private int completedDeliveries;
        [SerializeField] private int experiencePoints;
        private GameObject carriedParcel;
        private Material[] parcelMaterials;
        public DeliveryQuestState State { get; private set; }
        public int CompletedDeliveries { get { return completedDeliveries; } }
        public int ExperiencePoints { get { return experiencePoints; } }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            LoadProgress();
            CreateCarriedParcel();
            RefreshCarriedParcel();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (parcelMaterials != null)
            {
                for (int i = 0; i < parcelMaterials.Length; i++)
                    if (parcelMaterials[i] != null) Destroy(parcelMaterials[i]);
            }
        }


        private const string SavePrefix = "WildFrontier.V1.Quest.";

        private void LoadProgress()
        {
            completedDeliveries = Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix + "Deliveries", 0), 0, 1000000);
            experiencePoints = Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix + "XP", 0), 0, 1000000000);
            int savedState = PlayerPrefs.GetInt(SavePrefix + "State", 0);
            if (savedState < 0 || savedState > (int)DeliveryQuestState.Completed)
                savedState = 0;
            State = (DeliveryQuestState)savedState;
        }

        private void SaveProgress()
        {
            PlayerPrefs.SetInt(SavePrefix + "Deliveries", completedDeliveries);
            PlayerPrefs.SetInt(SavePrefix + "XP", experiencePoints);
            PlayerPrefs.SetInt(SavePrefix + "State", (int)State);
            PlayerPrefs.Save();
        }


        private void CreateCarriedParcel()
        {
            carriedParcel = new GameObject("Carried Supplies Parcel");
            carriedParcel.transform.SetParent(transform, false);
            carriedParcel.transform.localPosition = new Vector3(0.39f, 1.08f, 0.12f);
            carriedParcel.transform.localRotation = Quaternion.Euler(8f, 12f, -12f);

            Material sack = CreateParcelMaterial(new Color(0.48f, 0.31f, 0.16f));
            Material rope = CreateParcelMaterial(new Color(0.19f, 0.13f, 0.08f));
            Material label = CreateParcelMaterial(new Color(0.78f, 0.66f, 0.43f));
            parcelMaterials = new[] { sack, rope, label };

            CreateParcelPart("Supply Bundle", PrimitiveType.Cube, carriedParcel.transform,
                Vector3.zero, new Vector3(0.34f, 0.34f, 0.30f), sack);
            CreateParcelPart("Parcel Top", PrimitiveType.Cube, carriedParcel.transform,
                new Vector3(0f, 0.18f, 0f), new Vector3(0.28f, 0.05f, 0.25f), sack);
            CreateParcelPart("Parcel Strap Front", PrimitiveType.Cube, carriedParcel.transform,
                new Vector3(0f, 0f, 0.154f), new Vector3(0.055f, 0.36f, 0.018f), rope);
            CreateParcelPart("Parcel Strap Side", PrimitiveType.Cube, carriedParcel.transform,
                new Vector3(0.174f, 0f, 0f), new Vector3(0.018f, 0.36f, 0.26f), rope);
            CreateParcelPart("Parcel Seal", PrimitiveType.Cube, carriedParcel.transform,
                new Vector3(0f, 0.02f, 0.17f), new Vector3(0.12f, 0.09f, 0.018f), label);
        }

        private void RefreshCarriedParcel()
        {
            if (carriedParcel != null)
                carriedParcel.SetActive(State == DeliveryQuestState.CarryingSupplies);
        }

        private static Material CreateParcelMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                Debug.LogError("FortressQuestManager: aucun shader compatible pour le colis.");
                return null;
            }
            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private static void CreateParcelPart(string partName, PrimitiveType type, Transform parent,
            Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = partName;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider partCollider = part.GetComponent<Collider>();
            if (partCollider != null) Destroy(partCollider);
        }

        public string GetQuestStatus()
        {
            switch (State)
            {
                case DeliveryQuestState.CarryingSupplies:
                    return "MISSION : Provisions en route\nApportez le colis au marchand du fort.";
                case DeliveryQuestState.Completed:
                    return "MISSION TERMINEE\nLivraisons : " + completedDeliveries
                        + "  |  Experience : " + experiencePoints + " XP";
                default:
                    return "Aucune mission active. Cherchez le villageois qui a besoin d'aide.";
            }
        }

        public string InteractWith(FortressNPCInteraction npc)
        {
            if (npc == null) return string.Empty;

            if (npc.QuestRole == NPCQuestRole.SupplyGiver)
            {
                if (State == DeliveryQuestState.NotStarted || State == DeliveryQuestState.Completed)
                {
                    State = DeliveryQuestState.CarryingSupplies;
                    RefreshCarriedParcel();
                    SaveProgress();
                    return "Le villageois vous confie un colis de provisions.\n"
                        + "Livrez-le au marchand installe dans le fort.";
                }

                return "Vous transportez deja les provisions. Le marchand du fort vous attend.";
            }

            if (npc.QuestRole == NPCQuestRole.SupplyReceiver)
            {
                if (State == DeliveryQuestState.CarryingSupplies)
                {
                    State = DeliveryQuestState.Completed;
                    RefreshCarriedParcel();
                    completedDeliveries = Mathf.Min(1000000, completedDeliveries + 1);
                    experiencePoints = Mathf.Min(1000000000, experiencePoints + 50);
                    SaveProgress();
                    if (FrontierCharacterProgression.Instance != null)
                        FrontierCharacterProgression.Instance.AddExperience(50);
                    return "Livraison réussie ! Le fort a reçu ses provisions.\n"
                        + "Récompense : 50 XP. Vous pouvez reprendre une mission au village.\n"
                        + "Stock du fort : " + FortressDefenseManager.GetStockSummary();
                }

                return "Je n'attends pas de livraison pour le moment. Voyez le villageois au village.\n"
                    + "Stock du fort : " + FortressDefenseManager.GetStockSummary();
            }

            return npc.GetDialogue();
        }
    }
}