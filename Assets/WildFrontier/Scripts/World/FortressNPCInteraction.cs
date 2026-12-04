using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.World
{
    public enum NPCDialogueType { Guard, Merchant, Resident }

    public sealed class FortressNPCInteraction : MonoBehaviour
    {
        public static readonly List<FortressNPCInteraction> ActiveNPCs = new List<FortressNPCInteraction>();
        [SerializeField] private string displayName = "Habitant";
        [SerializeField] private NPCDialogueType dialogueType = NPCDialogueType.Resident;

        public string DisplayName { get { return displayName; } }

        private void OnEnable() { if (!ActiveNPCs.Contains(this)) ActiveNPCs.Add(this); }
        private void OnDisable() { ActiveNPCs.Remove(this); }

        public void Configure(string npcName, NPCDialogueType type)
        {
            displayName = npcName;
            dialogueType = type;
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
                        + "Je garde des provisions et du materiel pour les voyageurs. "
                        + "Le commerce et les achats seront disponibles dans une prochaine etape.";
                default:
                    return "Salama ! Le fort et les villages voisins vivent grace aux voyageurs.\n"
                        + "Prenez le temps de decouvrir les chemins, les maisons et les environs.";
            }
        }
    }
}
