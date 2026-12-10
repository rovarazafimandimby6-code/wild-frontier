using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.World
{
    /// <summary>Touch-friendly proximity interaction for nearby fortress NPCs.</summary>
    public sealed class WorldInteractionController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float interactionRange = 3.2f;
        [SerializeField, Min(0.05f)] private float scanInterval = 0.25f;

        private FortressNPCInteraction nearestNPC;
        private MysteryArtifact nearestArtifact;
        private FortressSupplyCache nearestSupply;
        private FortressDefenseStructure nearestStructure;
        private FortressMedicalStation nearestMedical;
        private FortressMedicalStation dialogueMedical;
        private FortressWellController nearestWell;
        private FortressWellController dialogueWell;
        private FortressWorkshopStation nearestWorkshop;
        private FortressWorkshopStation dialogueWorkshop;
        private FortressGateController nearestGate;
        private FortressNPCInteraction dialogueNPC;
        private MysteryArtifact dialogueArtifact;
        private bool dialogueSupply;
        private FortressDefenseStructure dialogueStructure;
        private float scanTimer;
        private Button interactionButton;
        private Text buttonText;
        private GameObject dialoguePanel;
        private Text dialogueText;
        private Text questStatusText;
        private RectTransform rewardToastRect;
        private Image rewardToastBackground;
        private Text rewardToastText;
        private Coroutine rewardToastRoutine;

        private void OnValidate()
        {
            interactionRange = Mathf.Clamp(interactionRange, 1f, 12f);
            scanInterval = Mathf.Clamp(scanInterval, 0.05f, 1f);
        }

        private void Start()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogWarning("WorldInteractionController: no Canvas found.");
                enabled = false;
                return;
            }

            CreateInterface(canvas.transform);
            CreateQuestStatus(canvas.transform);
            CreateRewardToast(canvas.transform);
        }

        private void Awake()
        {
            interactionRange = Mathf.Clamp(interactionRange, 1f, 12f);
            scanInterval = Mathf.Clamp(scanInterval, 0.05f, 1f);
        }

        private void Update()
        {
            if (dialogueNPC != null)
            {
                if (Vector3.Distance(transform.position, dialogueNPC.transform.position) > interactionRange + 2f)
                    CloseDialogue();
                return;
            }
            if (dialogueArtifact != null)
            {
                if (Vector3.Distance(transform.position, dialogueArtifact.transform.position) > interactionRange + 2f)
                    CloseDialogue();
                return;
            }

            if (dialogueMedical != null)
            {
                if (Vector3.Distance(transform.position, dialogueMedical.transform.position) > interactionRange + 2f)
                    CloseDialogue();
                return;
            }
            if (dialogueWell != null)
            {
                if (Vector3.Distance(transform.position, dialogueWell.transform.position) > interactionRange + 2f)
                    CloseDialogue();
                return;
            }
            if (dialogueWorkshop != null)
            {
                if (Vector3.Distance(transform.position, dialogueWorkshop.transform.position) > interactionRange + 2f)
                    CloseDialogue();
                return;
            }
            if (dialogueSupply) return;
            if (dialogueStructure != null)
            {
                if (Vector3.Distance(transform.position, dialogueStructure.transform.position) > interactionRange + 2f)
                    CloseDialogue();
                return;
            }

            scanTimer -= Time.deltaTime;
            if (scanTimer > 0f) return;
            scanTimer = scanInterval;
            FindNearestNPC();
        }

        private void FindNearestNPC()
        {
            nearestNPC = null;
            nearestArtifact = null;
            nearestSupply = null;
            nearestStructure = null;
            nearestMedical = null;
            nearestWell = null;
            nearestWorkshop = null;
            nearestGate = null;
            float bestDistanceSquared = interactionRange * interactionRange;
            Vector3 origin = transform.position;

            for (int i = FortressNPCInteraction.ActiveNPCs.Count - 1; i >= 0; i--)
            {
                FortressNPCInteraction npc = FortressNPCInteraction.ActiveNPCs[i];
                if (npc == null || !npc.isActiveAndEnabled)
                {
                    FortressNPCInteraction.ActiveNPCs.RemoveAt(i);
                    continue;
                }
                float distanceSquared = (origin - npc.transform.position).sqrMagnitude;
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    nearestNPC = npc;
                    nearestArtifact = null;
                    nearestSupply = null;
                    nearestStructure = null;
                }
            }

            for (int i = MysteryArtifact.ActiveArtifacts.Count - 1; i >= 0; i--)
            {
                MysteryArtifact artifact = MysteryArtifact.ActiveArtifacts[i];
                if (artifact == null || !artifact.isActiveAndEnabled)
                {
                    MysteryArtifact.ActiveArtifacts.RemoveAt(i);
                    continue;
                }
                float distanceSquared = (origin - artifact.transform.position).sqrMagnitude;
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    nearestNPC = null;
                    nearestArtifact = artifact;
                    nearestSupply = null;
                    nearestStructure = null;
                }
            }

            for (int i = FortressSupplyCache.ActiveCaches.Count - 1; i >= 0; i--)
            {
                FortressSupplyCache cache = FortressSupplyCache.ActiveCaches[i];
                if (cache == null || !cache.isActiveAndEnabled)
                {
                    FortressSupplyCache.ActiveCaches.RemoveAt(i);
                    continue;
                }
                float distanceSquared = (origin - cache.transform.position).sqrMagnitude;
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    nearestNPC = null;
                    nearestArtifact = null;
                    nearestSupply = cache;
                    nearestStructure = null;
                }
            }

            for (int i = FortressMedicalStation.ActiveStations.Count - 1; i >= 0; i--)
            {
                FortressMedicalStation station = FortressMedicalStation.ActiveStations[i];
                if (station == null || !station.isActiveAndEnabled)
                {
                    FortressMedicalStation.ActiveStations.RemoveAt(i);
                    continue;
                }
                float distanceSquared = (origin - station.transform.position).sqrMagnitude;
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    nearestNPC = null;
                    nearestArtifact = null;
                    nearestSupply = null;
                    nearestStructure = null;
                    nearestMedical = station;
                }
            }

            for (int i = FortressWellController.ActiveWells.Count - 1; i >= 0; i--)
            {
                FortressWellController well = FortressWellController.ActiveWells[i];
                if (well == null || !well.isActiveAndEnabled)
                {
                    FortressWellController.ActiveWells.RemoveAt(i);
                    continue;
                }
                float distanceSquared = (origin - well.transform.position).sqrMagnitude;
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    nearestNPC = null;
                    nearestArtifact = null;
                    nearestSupply = null;
                    nearestStructure = null;
                    nearestMedical = null;
                    nearestWell = well;
                }
            }

            for (int i = FortressWorkshopStation.ActiveStations.Count - 1; i >= 0; i--)
            {
                FortressWorkshopStation station = FortressWorkshopStation.ActiveStations[i];
                if (station == null || !station.isActiveAndEnabled)
                {
                    FortressWorkshopStation.ActiveStations.RemoveAt(i);
                    continue;
                }
                float distanceSquared = (origin - station.transform.position).sqrMagnitude;
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    nearestNPC = null;
                    nearestArtifact = null;
                    nearestSupply = null;
                    nearestStructure = null;
                    nearestMedical = null;
                    nearestWell = null;
                    nearestWorkshop = station;
                }
            }

            for (int i = FortressDefenseStructure.ActiveStructures.Count - 1; i >= 0; i--)
            {
                FortressDefenseStructure structure = FortressDefenseStructure.ActiveStructures[i];
                if (structure == null || !structure.isActiveAndEnabled)
                {
                    FortressDefenseStructure.ActiveStructures.RemoveAt(i);
                    continue;
                }
                float distanceSquared = (origin - structure.transform.position).sqrMagnitude;
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    nearestNPC = null;
                    nearestArtifact = null;
                    nearestSupply = null;
                    nearestStructure = structure;
                    nearestMedical = null;
                    nearestWell = null;
                    nearestWorkshop = null;
                }
            }

            if (nearestNPC == null && nearestArtifact == null && nearestSupply == null && nearestStructure == null && nearestMedical == null && nearestWell == null && nearestWorkshop == null)
            {
                FortressGateController gate = GetComponent<FortressGateController>();
                if (gate != null && gate.IsInRange(origin))
                    nearestGate = gate;
            }

            if (interactionButton != null)
            {
                bool hasTarget = nearestNPC != null || nearestArtifact != null || nearestSupply != null
                    || nearestGate != null || nearestStructure != null || nearestMedical != null || nearestWell != null || nearestWorkshop != null;
                interactionButton.gameObject.SetActive(hasTarget);
                if (nearestNPC != null)
                    buttonText.text = "PARLER : " + nearestNPC.DisplayName;
                else if (nearestArtifact != null)
                    buttonText.text = "EXAMINER : " + nearestArtifact.DisplayName;
                else if (nearestSupply != null)
                    buttonText.text = "RÉCUPÉRER : " + nearestSupply.DisplayName;
                else if (nearestGate != null)
                    buttonText.text = nearestGate.ActionLabel;
                else if (nearestMedical != null)
                    buttonText.text = "INFIRMERIE : " + nearestMedical.DisplayName;
                else if (nearestWell != null)
                    buttonText.text = "PUISER DE L'EAU : " + nearestWell.DisplayName;
                else if (nearestWorkshop != null)
                    buttonText.text = "FABRIQUER : " + nearestWorkshop.DisplayName;
                else if (nearestStructure != null)
                {
                    FortressWatchtowerTurret turret =
                        nearestStructure.GetComponent<FortressWatchtowerTurret>();
                    buttonText.text = nearestStructure.NeedsRepair
                        ? "RÉPARER : " + nearestStructure.DisplayName
                        : turret != null && turret.NeedsAmmo
                            ? "RÉAPPROVISIONNER : " + nearestStructure.DisplayName
                            : "RENFORCER : " + nearestStructure.DisplayName;
                }
            }
        }

        private void HandleInteraction()
        {
            if (dialogueNPC != null || dialogueArtifact != null || dialogueSupply || dialogueStructure != null || dialogueMedical != null || dialogueWell != null || dialogueWorkshop != null)
            {
                CloseDialogue();
                return;
            }

            if (nearestNPC == null && nearestArtifact == null && nearestSupply == null && nearestMedical != null)
            {
                dialogueMedical = nearestMedical;
                bool treated = dialogueMedical.Treat(gameObject, out string result);
                dialogueText.text = dialogueMedical.DisplayName + "\n\n" + result
                    + "\n\n" + (treated ? "Traitement effectué." : "Aucun traitement effectué.");
                dialoguePanel.SetActive(true);
                buttonText.text = "FERMER";
                return;
            }

            if (nearestNPC == null && nearestArtifact == null && nearestSupply == null && nearestMedical == null && nearestWell == null && nearestWorkshop != null)
            {
                dialogueWorkshop = nearestWorkshop;
                bool crafted = dialogueWorkshop.TryCraft(gameObject, out string result);
                dialogueText.text = dialogueWorkshop.DisplayName + "\n\n" + result
                    + "\n\n" + (crafted ? "Fabrication terminée." : "Fabrication impossible.");
                if (crafted) ShowRewardToast(1, "ÉQUIPEMENT FABRIQUÉ");
                dialoguePanel.SetActive(true);
                buttonText.text = "FERMER";
                return;
            }

            if (nearestNPC == null && nearestArtifact == null && nearestSupply == null && nearestMedical == null && nearestWell != null)
            {
                dialogueWell = nearestWell;
                bool collected = dialogueWell.TryDrawWater(gameObject, out string result);
                dialogueText.text = dialogueWell.DisplayName + "\n\n" + result
                    + "\n\n" + (collected ? "Eau ajoutée à l'inventaire." : "Aucun prélèvement effectué.");
                if (collected) ShowRewardToast(1, "EAU BRUTE");
                dialoguePanel.SetActive(true);
                buttonText.text = "FERMER";
                return;
            }

            if (nearestNPC == null && nearestArtifact == null && nearestSupply != null)
            {
                int amount = nearestSupply.Collect();
                if (amount > 0)
                {
                    dialogueText.text = nearestSupply.DisplayName + "\n\n"
                        + "Matériaux récupérés : " + amount + " unités.\n"
                        + "Stock du fort : " + FortressDefenseManager.GetStockSummary();
                    ShowRewardToast(amount, "MATÉRIAUX");
                    nearestSupply.gameObject.SetActive(false);
                    dialogueSupply = true;
                    RefreshQuestStatus();
                    dialoguePanel.SetActive(true);
                    buttonText.text = "FERMER";
                }
                return;
            }

            if (nearestNPC == null && nearestArtifact == null && nearestSupply == null && nearestGate != null)
            {
                nearestGate.Interact();
                FindNearestNPC();
                return;
            }

            if (nearestNPC == null && nearestArtifact == null && nearestSupply == null && nearestStructure != null)
            {
                dialogueStructure = nearestStructure;
                string result;
                if (dialogueStructure.NeedsRepair)
                    dialogueStructure.TryRepair(out result);
                else
                {
                    FortressWatchtowerTurret turret =
                        dialogueStructure.GetComponent<FortressWatchtowerTurret>();
                    if (turret != null && turret.NeedsAmmo)
                        turret.TryReload(out result);
                    else
                        dialogueStructure.TryUpgrade(out result);
                }
                dialogueText.text = dialogueStructure.DisplayName + "\n\n" + result
                    + "\n\nStock : " + FortressDefenseManager.GetStockSummary();
                dialoguePanel.SetActive(true);
                buttonText.text = "FERMER";
                return;
            }

            if (nearestNPC == null && nearestArtifact != null)
            {
                dialogueArtifact = nearestArtifact;
                bool firstDiscovery = dialogueArtifact.TryDiscover(out int reward);
                if (firstDiscovery) ShowRewardToast(reward, "ARTEFACT DECOUVERT");
                dialogueText.text = dialogueArtifact.DisplayName + "\n\n" + dialogueArtifact.Description
                    + (firstDiscovery ? "\n\nDécouverte enregistrée." : "\n\nDéjà découvert.");
                RefreshQuestStatus();
                dialoguePanel.SetActive(true);
                buttonText.text = "FERMER";
                return;
            }

            if (nearestNPC == null) return;
            dialogueNPC = nearestNPC;
            int previousXP = FortressQuestManager.Instance != null
                ? FortressQuestManager.Instance.ExperiencePoints : 0;
            string message = FortressQuestManager.Instance != null
                ? FortressQuestManager.Instance.InteractWith(dialogueNPC)
                : dialogueNPC.GetDialogue();
            int currentXP = FortressQuestManager.Instance != null
                ? FortressQuestManager.Instance.ExperiencePoints : previousXP;
            if (currentXP > previousXP)
                ShowRewardToast(currentXP - previousXP);
            dialogueText.text = dialogueNPC.DisplayName + "\n\n" + message;
            RefreshQuestStatus();
            dialoguePanel.SetActive(true);
            buttonText.text = "FERMER";
        }

        private void CloseDialogue()
        {
            dialogueNPC = null;
            dialogueArtifact = null;
            dialogueSupply = false;
            dialogueStructure = null;
            dialogueMedical = null;
            dialogueWell = null;
            dialogueWorkshop = null;
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            FindNearestNPC();
        }



        private void CreateRewardToast(Transform parent)
        {
            GameObject toast = new GameObject("Quest Reward Toast",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            toast.transform.SetParent(parent, false);
            rewardToastRect = toast.GetComponent<RectTransform>();
            rewardToastRect.anchorMin = new Vector2(0.5f, 0.82f);
            rewardToastRect.anchorMax = new Vector2(0.5f, 0.82f);
            rewardToastRect.anchoredPosition = Vector2.zero;
            rewardToastRect.sizeDelta = new Vector2(360f, 76f);
            rewardToastBackground = toast.GetComponent<Image>();
            rewardToastBackground.color = new Color(0.12f, 0.34f, 0.19f, 0.94f);
            rewardToastText = CreateText("Reward Toast Text", toast.transform, 28, TextAnchor.MiddleCenter);
            rewardToastText.text = "+50 XP";
            toast.SetActive(false);
        }

        private void ShowRewardToast(int amount, string reason = "LIVRAISON")
        {
            if (rewardToastRect == null || rewardToastText == null) return;
            if (rewardToastRoutine != null) StopCoroutine(rewardToastRoutine);
            rewardToastText.text = "+" + amount + " XP  •  " + reason;
            rewardToastRoutine = StartCoroutine(RewardToastAnimation());
        }

        private IEnumerator RewardToastAnimation()
        {
            GameObject toast = rewardToastRect.gameObject;
            toast.SetActive(true);
            rewardToastText.color = Color.white;
            Color backgroundColor = rewardToastBackground.color;
            backgroundColor.a = 0.94f;
            rewardToastBackground.color = backgroundColor;
            float duration = 2.1f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                float pop = progress < 0.18f
                    ? Mathf.Lerp(0.82f, 1.08f, progress / 0.18f)
                    : Mathf.Lerp(1.08f, 1f, Mathf.Clamp01((progress - 0.18f) / 0.22f));
                rewardToastRect.localScale = Vector3.one * pop;
                Color color = rewardToastText.color;
                color.a = progress > 0.72f
                    ? 1f - Mathf.Clamp01((progress - 0.72f) / 0.28f)
                    : 1f;
                rewardToastText.color = color;
                backgroundColor.a = progress > 0.72f
                    ? 0.94f * (1f - Mathf.Clamp01((progress - 0.72f) / 0.28f))
                    : 0.94f;
                rewardToastBackground.color = backgroundColor;
                yield return null;
            }
            rewardToastText.color = Color.white;
            backgroundColor.a = 0.94f;
            rewardToastBackground.color = backgroundColor;
            rewardToastRect.localScale = Vector3.one;
            toast.SetActive(false);
            rewardToastRoutine = null;
        }

        private void CreateQuestStatus(Transform parent)
        {
            GameObject statusObject = new GameObject("Quest Status",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            statusObject.transform.SetParent(parent, false);
            RectTransform rect = statusObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.94f);
            rect.anchorMax = new Vector2(0.5f, 0.94f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(620f, 72f);
            Image background = statusObject.GetComponent<Image>();
            background.color = new Color(0.035f, 0.045f, 0.055f, 0.78f);
            questStatusText = CreateText("Quest Status Text", statusObject.transform, 18, TextAnchor.MiddleCenter);
            RefreshQuestStatus();
        }

        private void RefreshQuestStatus()
        {
            if (questStatusText == null) return;
            questStatusText.text = FortressQuestManager.Instance != null
                ? FortressQuestManager.Instance.GetQuestStatus()
                : "MISSIONS";
        }

        private void CreateInterface(Transform parent)
        {
            GameObject buttonObject = new GameObject("NPC Interaction Button",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.17f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.17f);
            buttonRect.anchoredPosition = Vector2.zero;
            buttonRect.sizeDelta = new Vector2(330f, 76f);
            Image buttonImage = buttonObject.GetComponent<Image>();
            buttonImage.color = new Color(0.12f, 0.30f, 0.22f, 0.94f);
            interactionButton = buttonObject.GetComponent<Button>();
            interactionButton.targetGraphic = buttonImage;
            interactionButton.onClick.AddListener(HandleInteraction);
            buttonText = CreateText("Button Label", buttonObject.transform, 24, TextAnchor.MiddleCenter);
            buttonObject.SetActive(false);

            dialoguePanel = new GameObject("NPC Dialogue Panel",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            dialoguePanel.transform.SetParent(parent, false);
            RectTransform panelRect = dialoguePanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.37f);
            panelRect.anchorMax = new Vector2(0.5f, 0.37f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(760f, 230f);
            dialoguePanel.GetComponent<Image>().color = new Color(0.035f, 0.045f, 0.055f, 0.94f);
            dialogueText = CreateText("Dialogue Text", dialoguePanel.transform, 25, TextAnchor.MiddleCenter);
            RectTransform textRect = dialogueText.GetComponent<RectTransform>();
            textRect.offsetMin = new Vector2(28f, 18f);
            textRect.offsetMax = new Vector2(-28f, -18f);
            dialoguePanel.SetActive(false);
        }

        private Text CreateText(string objectName, Transform parent, int fontSize, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(objectName,
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }
    }
}
