using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.World
{
    public enum NPCDialogueType { Guard, Merchant, Resident }
    public enum NPCQuestRole { None, SupplyGiver, SupplyReceiver }
    public enum MilitaryBranch { None, GuardBattalion, ExploitationBattalion, PoliceService, FieldEngineers }

    public sealed class FortressNPCInteraction : MonoBehaviour
    {
        public static readonly List<FortressNPCInteraction> ActiveNPCs = new List<FortressNPCInteraction>();
        [SerializeField] private string displayName = "Habitant";
        [SerializeField] private NPCDialogueType dialogueType = NPCDialogueType.Resident;
        [SerializeField] private NPCQuestRole questRole = NPCQuestRole.None;
        [SerializeField] private MilitaryBranch militaryBranch = MilitaryBranch.None;
        [SerializeField] private string rankTitle = "Soldat";

        public string DisplayName { get { return displayName; } }
        public NPCQuestRole QuestRole { get { return questRole; } }
        public MilitaryBranch Branch { get { return militaryBranch; } }
        public string RankTitle { get { return rankTitle; } }

        private void OnEnable() { if (!ActiveNPCs.Contains(this)) ActiveNPCs.Add(this); }
        private void OnDisable() { ActiveNPCs.Remove(this); }
        private void OnDestroy() { ActiveNPCs.Remove(this); }

        public void Configure(string npcName, NPCDialogueType type, NPCQuestRole role = NPCQuestRole.None,
            MilitaryBranch branch = MilitaryBranch.None, string rank = "Soldat")
        {
            displayName = string.IsNullOrWhiteSpace(npcName) ? "Habitant" : npcName.Trim();
            dialogueType = System.Enum.IsDefined(typeof(NPCDialogueType), type) ? type : NPCDialogueType.Resident;
            questRole = System.Enum.IsDefined(typeof(NPCQuestRole), role) ? role : NPCQuestRole.None;
            militaryBranch = System.Enum.IsDefined(typeof(MilitaryBranch), branch) ? branch : MilitaryBranch.None;
            rankTitle = string.IsNullOrWhiteSpace(rank) ? "Soldat" : rank.Trim();
        }

        private string GetMilitaryDialogue()
        {
            string rankPrefix = rankTitle == "Soldat" ? "Soldat" : rankTitle;
            switch (militaryBranch)
            {
                case MilitaryBranch.GuardBattalion:
                    return rankPrefix + " • Bataillon de Garde — Nous protégeons les forteresses, les remparts, les portes et les postes stratégiques.";
                case MilitaryBranch.ExploitationBattalion:
                    return rankPrefix + " • Bataillon d’Exploitation — Nous partons en expédition hors des fortifications, explorons les territoires et sécurisons les itinéraires.";
                case MilitaryBranch.PoliceService:
                    return rankPrefix + " • Police du territoire — Nous faisons respecter les règles, contrôlons les accès et intervenons lors des troubles.";
                case MilitaryBranch.FieldEngineers:
                    return rankPrefix + " • Corps du Génie — Nous réparons les ponts, fortifions les postes et entretenons les défenses."
                        + "\nStock disponible : " + FortressDefenseManager.GetStockSummary()
                        + "\nApprochez-vous d'une structure endommagée pour la réparer avec les matériaux requis.";
                default:
                    return rankPrefix + " du Fortress — Signalez toute menace à la garnison.";
            }
        }

        public string GetDialogue()
        {
            switch (dialogueType)
            {
                case NPCDialogueType.Guard:
                {
                    string briefing = FortressBattleLedger.LastWaveCleared > 0
                        ? "\nDernier rapport : vague " + FortressBattleLedger.LastWaveCleared
                            + " repoussée. " + FortressBattleLedger.GetSummary()
                        : "\nAucune vague repoussée pour le moment.";
                    return GetMilitaryDialogue() + "\nHalte, voyageur. Le fort est sous notre protection. "
                        + "Signalez toute menace à la garnison." + briefing;
                }
                case NPCDialogueType.Merchant:
                    return "Bienvenue au comptoir.\n"
                        + "Je m’occupe du ravitaillement du fort.\nStock actuel : "
                        + FortressDefenseManager.GetStockSummary()
                        + "\nLes matériaux récupérés servent à réparer et renforcer les défenses.";
                default:
                    return "Salama ! Le fort et les villages voisins vivent grâce aux voyageurs.\n"
                        + "Prenez le temps de découvrir les chemins, les maisons et les environs.";
            }
        }
    }
}
