using UnityEngine;
using UnityEngine.UI;
using WildFrontier.Combat;

namespace WildFrontier.Survival
{
    /// <summary>Compact touch HUD for carried supplies, crafting and healing.</summary>
    public sealed class SurvivalInventoryHUD : MonoBehaviour
    {
        [SerializeField] private SurvivalInventory inventory;
        [SerializeField] private HealthComponent health;
        [SerializeField] private PlayerInjuryController injuries;
        [SerializeField] private Text statusText;
        [SerializeField] private Button craftButton;
        [SerializeField] private Button healButton;
        [SerializeField] private Button treatInjuryButton;

        public void Initialize(SurvivalInventory source, HealthComponent playerHealth)
        {
            UnbindEvents();
            inventory = source;
            health = playerHealth;
            injuries = health != null ? health.GetComponent<PlayerInjuryController>() : null;
            BindEvents();
            statusText = CreateText("Survival Inventory Status", new Vector2(0.985f, 0.755f),
                new Vector2(0.985f, 0.755f), new Vector2(300f, 46f), 14);
            craftButton = CreateButton("Craft Bandage", "FABRIQUER", new Vector2(0.975f, 0.685f));
            healButton = CreateButton("Use Bandage", "SOIGNER", new Vector2(0.975f, 0.625f));
            treatInjuryButton = CreateButton("Treat Contusion", "BLESSURE", new Vector2(0.975f, 0.565f));
            Refresh();
        }

        private void OnEnable()
        {
            BindEvents();
        }

        private void Start()
        {
            if (craftButton != null) craftButton.onClick.AddListener(CraftBandage);
            if (healButton != null) healButton.onClick.AddListener(UseBandage);
            if (treatInjuryButton != null) treatInjuryButton.onClick.AddListener(TreatContusion);
            Refresh();
        }

        private void OnDisable()
        {
            UnbindEvents();
        }

        private void BindEvents()
        {
            if (inventory != null) inventory.InventoryChanged -= Refresh;
            if (inventory != null) inventory.InventoryChanged += Refresh;
            if (health != null) health.HealthChanged -= OnHealthChanged;
            if (health != null) health.HealthChanged += OnHealthChanged;
            if (injuries != null) injuries.InjuryChanged -= OnInjuryChanged;
            if (injuries != null) injuries.InjuryChanged += OnInjuryChanged;
        }

        private void UnbindEvents()
        {
            if (inventory != null) inventory.InventoryChanged -= Refresh;
            if (health != null) health.HealthChanged -= OnHealthChanged;
            if (injuries != null) injuries.InjuryChanged -= OnInjuryChanged;
        }

        private void OnInjuryChanged()
        {
            Refresh();
        }

        private void OnHealthChanged(float current, float maximum)
        {
            Refresh();
        }

        private void CraftBandage()
        {
            if (inventory != null && inventory.TryCraftBandage(out string message))
                Debug.Log(message);
            Refresh();
        }

        private void UseBandage()
        {
            if (inventory != null)
            {
                inventory.TryUseBandage(health, out string message);
                Debug.Log(message);
            }
            Refresh();
        }

        private void TreatContusion()
        {
            if (inventory != null)
            {
                inventory.TryTreatContusion(injuries, out string message);
                Debug.Log(message);
            }
            Refresh();
        }

        private void Refresh()
        {
            if (inventory == null) return;
            if (statusText != null) statusText.text = inventory.GetSummary();
            if (craftButton != null) craftButton.gameObject.SetActive(inventory.CanCraftBandage);
            if (healButton != null) healButton.gameObject.SetActive(inventory.CanUseBandage);
            if (treatInjuryButton != null)
                treatInjuryButton.gameObject.SetActive(injuries != null && injuries.HasContusion &&
                    (inventory.Count(SurvivalInventory.Item.Medicine) > 0 ||
                     inventory.Count(SurvivalInventory.Item.Bandage) > 0));
        }

        private Text CreateText(string objectName, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 size, int fontSize)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(transform, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleRight;
            text.fontStyle = FontStyle.Bold;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private Button CreateButton(string objectName, string label, Vector2 anchor)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(transform, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(142f, 44f);
            Image image = go.GetComponent<Image>();
            image.color = objectName == "Use Bandage"
                ? new Color(0.12f, 0.34f, 0.24f, 0.92f)
                : objectName == "Treat Contusion"
                    ? new Color(0.48f, 0.22f, 0.12f, 0.94f)
                    : new Color(0.16f, 0.27f, 0.36f, 0.92f);
            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.82f, 0.88f, 0.78f, 1f);
            colors.pressedColor = new Color(0.72f, 0.78f, 0.68f, 1f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            labelObject.transform.SetParent(go.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            Text text = labelObject.GetComponent<Text>();
            text.text = label;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 16;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            return button;
        }
    }
}