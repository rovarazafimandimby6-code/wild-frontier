using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.World
{
    public enum NPCDialogueType { Guard, Merchant, Resident, Witness, RadioOperator }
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
                case NPCDialogueType.Witness:
                {
                    FrontierFactionReputation reputation = FrontierFactionReputation.Instance;
                    if (reputation != null && reputation.Survivors >= 10)
                        return "Tu as choisi de révéler l'enregistrement. Les survivants commencent à te faire confiance. "
                            + "Nous avons retrouvé d'autres notes près des maisons. Cette fois, elles parlent d'une porte sous le refuge.";
                    if (displayName.Contains("Resident A"))
                        return "Je n'ai pas quitté le village cette nuit-là. J'ai vu une lumière bouger dans les maisons fermées. "
                            + "Le lendemain, les portes étaient verrouillées de l'intérieur. Ne suivez pas les lumières dans la forêt.";
                    return "On entend parfois une cloche près de la cascade. Pourtant, notre cloche a disparu depuis des années. "
                        + "Le vieux registre est caché près de la maison effondrée. Si vous le trouvez, ne le lisez pas à voix haute.";
                }
                case NPCDialogueType.RadioOperator:
                {
                    FrontierFactionReputation reputation = FrontierFactionReputation.Instance;
                    if (reputation != null && reputation.LastDecision == "secret")
                        return "Tu as gardé l'enregistrement pour le refuge. Le commandement approuve ton silence, mais je ne suis pas certain "
                            + "que ce soit la bonne décision. Une deuxième fréquence vient d'apparaître sous le vieux bunker.";
                    if (reputation != null && reputation.LastDecision == "truth")
                        return "La vérité circule déjà parmi les survivants. La garnison a fermé les archives, mais j'ai conservé une copie "
                            + "du signal. Elle indique une transmission depuis le sous-sol du refuge.";
                    return "J'étais chargé des communications du secteur. La fréquence 17.04 n'appartient à aucune unité connue. "
                        + "J'ai entendu une réponse venant du refuge avant même d'envoyer le premier message. "
                        + "Je peux vous montrer le dernier relevé, mais pas ici. Revenez quand le brouillard sera tombé.";
                }
                default:
                    return "Salama ! Le fort et les villages voisins vivent grâce aux voyageurs.\n"
                        + "Prenez le temps de découvrir les chemins, les maisons et les environs.";
            }
        }
    }
}
