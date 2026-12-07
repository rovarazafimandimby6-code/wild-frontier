using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.Exploration
{
    /// <summary>Compact touch UI for nearby expedition caches and local recovery objectives.</summary>
    public sealed class ExpeditionMissionHUD : MonoBehaviour
    {
        private ExpeditionMissionTracker tracker;
        private Button missionButton;
        private Button searchButton;
        private GameObject detailsPanel;
        private Text detailsText;
        private Text searchLabel;
        private Button depositButton;
        private string statusMessage;
        private float refreshTimer;

        public void Initialize(ExpeditionMissionTracker source, Transform hudParent)
        {
            tracker = source;
            missionButton = CreateButton(hudParent, "EXPÉDITIONS", new Vector2(0.84f, 0.82f),
                new Vector2(190f, 46f));
            searchButton = CreateButton(hudParent, "FOUILLER", new Vector2(0.50f, 0.57f),
                new Vector2(210f, 58f));
            searchLabel = searchButton.GetComponentInChildren<Text>();
            depositButton = CreateButton(hudParent, "DÉPOSER LE BUTIN", new Vector2(0.84f, 0.75f),
                new Vector2(210f, 46f));
            detailsPanel = CreatePanel(hudParent, new Vector2(0.84f, 0.60f),
                new Vector2(300f, 220f));
            detailsText = CreateText(detailsPanel.transform, 13, TextAnchor.UpperLeft);
            detailsText.rectTransform.offsetMin = new Vector2(12f, 10f);
            detailsText.rectTransform.offsetMax = new Vector2(-12f, -10f);
            detailsPanel.SetActive(false);

            missionButton.onClick.AddListener(ToggleDetails);
            searchButton.onClick.AddListener(SearchNearbyCache);
            depositButton.onClick.AddListener(DepositExpeditionLoot);
            if (tracker != null) tracker.MissionsChanged += RefreshObjectives;
            ExpeditionSupplyCache.NearbyCacheChanged += OnNearbyCacheChanged;
            ExpeditionFortressStockpile.NearbyStockpileChanged += OnNearbyStockpileChanged;
            Refresh();
        }

        private void OnEnable()
        {
            if (tracker != null) tracker.MissionsChanged += RefreshObjectives;
            ExpeditionSupplyCache.NearbyCacheChanged += OnNearbyCacheChanged;
            Refresh();
        }

        private void OnDisable()
        {
            if (tracker != null) tracker.MissionsChanged -= RefreshObjectives;
            ExpeditionSupplyCache.NearbyCacheChanged -= OnNearbyCacheChanged;
            ExpeditionFortressStockpile.NearbyStockpileChanged -= OnNearbyStockpileChanged;
        }

        private void OnDestroy()
        {
            if (tracker != null) tracker.MissionsChanged -= RefreshObjectives;
            ExpeditionSupplyCache.NearbyCacheChanged -= OnNearbyCacheChanged;
        }

        private void Update()
        {
            refreshTimer += Time.unscaledDeltaTime;
            if (refreshTimer < 0.25f) return;
            refreshTimer = 0f;
            RefreshSearchButton();
        }

        private void ToggleDetails()
        {
            if (detailsPanel == null) return;
            detailsPanel.SetActive(!detailsPanel.activeSelf);
            RefreshObjectives();
        }

        private void SearchNearbyCache()
        {
            ExpeditionSupplyCache cache = ExpeditionSupplyCache.NearbyCache;
            if (cache == null) return;
            cache.SearchNearby();
            Refresh();
        }

        private void OnNearbyCacheChanged(ExpeditionSupplyCache cache)
        {
            RefreshSearchButton();
        }

        private void OnNearbyStockpileChanged(ExpeditionFortressStockpile stockpile)
        {
            RefreshStockpileButton();
            RefreshObjectives();
        }

        private void DepositExpeditionLoot()
        {
            ExpeditionFortressStockpile stockpile = ExpeditionFortressStockpile.NearbyStockpile;
            if (stockpile == null) return;
            string message;
            stockpile.DepositNearby(out message);
            statusMessage = message;
            if (detailsPanel != null) detailsPanel.SetActive(true);
            Refresh();
        }

        private void RefreshObjectives()
        {
            if (detailsText == null || tracker == null) return;
            detailsText.text = tracker.GetMissionSummary();
            ExpeditionFortressStockpile stockpile = ExpeditionFortressStockpile.NearbyStockpile;
            if (stockpile != null)
                detailsText.text += "\n\n" + stockpile.StockpileSummary;
            if (!string.IsNullOrEmpty(statusMessage))
                detailsText.text += "\n\n" + statusMessage;
        }

        private void RefreshSearchButton()
        {
            if (searchButton == null) return;
            ExpeditionSupplyCache cache = ExpeditionSupplyCache.NearbyCache;
            bool available = cache != null && cache.IsPlayerNearby;
            searchButton.gameObject.SetActive(available);
            if (available && searchLabel != null)
                searchLabel.text = "FOUILLER : " + cache.DisplayName.ToUpperInvariant();
        }

        private void RefreshStockpileButton()
        {
            if (depositButton != null)
                depositButton.gameObject.SetActive(ExpeditionFortressStockpile.NearbyStockpile != null);
        }

        private void Refresh()
        {
            RefreshObjectives();
            RefreshSearchButton();
            RefreshStockpileButton();
        }

        private static Button CreateButton(Transform parent, string label, Vector2 anchor, Vector2 size)
        {
            GameObject go = new GameObject(label + " Button",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            Image image = go.GetComponent<Image>();
            image.color = new Color(0.10f, 0.24f, 0.19f, 0.90f);
            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            Text text = CreateText(go.transform, 15, TextAnchor.MiddleCenter);
            text.text = label;
            text.fontStyle = FontStyle.Bold;
            text.rectTransform.offsetMin = Vector2.zero;
            text.rectTransform.offsetMax = Vector2.zero;
            return button;
        }

        private static GameObject CreatePanel(Transform parent, Vector2 anchor, Vector2 size)
        {
            GameObject panel = new GameObject("Expedition Objectives Panel",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = new Vector2(0f, -142f);
            rect.sizeDelta = size;
            panel.GetComponent<Image>().color = new Color(0.025f, 0.045f, 0.04f, 0.88f);
            return panel;
        }

        private static Text CreateText(Transform parent, int fontSize, TextAnchor alignment)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }
    }
}