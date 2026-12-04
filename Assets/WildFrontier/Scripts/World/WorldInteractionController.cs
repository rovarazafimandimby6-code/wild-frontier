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
        private FortressNPCInteraction dialogueNPC;
        private float scanTimer;
        private Button interactionButton;
        private Text buttonText;
        private GameObject dialoguePanel;
        private Text dialogueText;
        private Text questStatusText;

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
        }

        private void Update()
        {
            if (dialogueNPC != null)
            {
                if (Vector3.Distance(transform.position, dialogueNPC.transform.position) > interactionRange + 2f)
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
            FortressNPCInteraction candidate = null;
            float bestDistance = interactionRange;

            for (int i = FortressNPCInteraction.ActiveNPCs.Count - 1; i >= 0; i--)
            {
                FortressNPCInteraction npc = FortressNPCInteraction.ActiveNPCs[i];
                if (npc == null)
                {
                    FortressNPCInteraction.ActiveNPCs.RemoveAt(i);
                    continue;
                }

                float distance = Vector3.Distance(transform.position, npc.transform.position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    candidate = npc;
                }
            }

            nearestNPC = candidate;
            if (interactionButton != null)
            {
                interactionButton.gameObject.SetActive(nearestNPC != null);
                if (nearestNPC != null)
                    buttonText.text = "PARLER : " + nearestNPC.DisplayName;
            }
        }

        private void HandleInteraction()
        {
            if (dialogueNPC != null)
            {
                CloseDialogue();
                return;
            }

            if (nearestNPC == null) return;
            dialogueNPC = nearestNPC;
            string message = FortressQuestManager.Instance != null
                ? FortressQuestManager.Instance.InteractWith(dialogueNPC)
                : dialogueNPC.GetDialogue();
            dialogueText.text = dialogueNPC.DisplayName + "\n\n" + message;
            RefreshQuestStatus();
            dialoguePanel.SetActive(true);
            buttonText.text = "FERMER";
        }

        private void CloseDialogue()
        {
            dialogueNPC = null;
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            FindNearestNPC();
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
