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
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }


        private const string SavePrefix = "WildFrontier.V1.Quest.";

        private void LoadProgress()
        {
            completedDeliveries = Mathf.Max(0, PlayerPrefs.GetInt(SavePrefix + "Deliveries", 0));
            experiencePoints = Mathf.Max(0, PlayerPrefs.GetInt(SavePrefix + "XP", 0));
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
                    completedDeliveries++;
                    experiencePoints += 50;
                    SaveProgress();
                    return "Livraison reussie ! Le fort a recu ses provisions.\n"
                        + "Recompense : 50 XP. Vous pouvez reprendre une mission au village.";
                }

                return "Je n'attends pas de livraison pour le moment. Voyez le villageois au village.";
            }

            return npc.GetDialogue();
        }
    }
}