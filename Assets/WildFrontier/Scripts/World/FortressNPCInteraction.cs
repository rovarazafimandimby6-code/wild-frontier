using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.World
{
    public enum NPCDialogueType { Guard, Merchant, Resident }
    public enum NPCQuestRole { None, SupplyGiver, SupplyReceiver }

    public sealed class FortressNPCInteraction : MonoBehaviour
    {
        public static readonly List<FortressNPCInteraction> ActiveNPCs = new List<FortressNPCInteraction>();
        [SerializeField] private string displayName = "Habitant";
        [SerializeField] private NPCDialogueType dialogueType = NPCDialogueType.Resident;
        [SerializeField] private NPCQuestRole questRole = NPCQuestRole.None;

        public string DisplayName { get { return displayName; } }
        public NPCQuestRole QuestRole { get { return questRole; } }

        private void OnEnable() { if (!ActiveNPCs.Contains(this)) ActiveNPCs.Add(this); }
        private void OnDisable() { ActiveNPCs.Remove(this); }

        public void Configure(string npcName, NPCDialogueType type, NPCQuestRole role = NPCQuestRole.None)
        {
            displayName = npcName;
            dialogueType = type;
            questRole = role;
        }

        public string GetDialogue()
        {
            switch (dialogueType)
            {
                case NPCDialogueType.Guard:
                    return "Halte, voyageur. Le fort est sous notre protection.\n"
                        + "Restez sur les chemins autorises et signalez toute menace a la garde.";
                case NPCDialogueType.Merchant:
                    return "Bienvenue au comptoir.\n"
                        + "Je m’occupe du ravitaillement du fort. Je peux vous renseigner "
                        + "sur les provisions et les routes a suivre.";
                default:
                    return "Salama ! Le fort et les villages voisins vivent grace aux voyageurs.\n"
                        + "Prenez le temps de decouvrir les chemins, les maisons et les environs.";
            }
        }
    }
}
