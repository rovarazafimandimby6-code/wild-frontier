using UnityEngine;
using UnityEngine.UI;
using WildFrontier.Options;
using WildFrontier.Enemies;

namespace WildFrontier.UI
{
    /// <summary>Runtime home screen, settings panel and pause overlay for the mobile build.</summary>
    public sealed class HomeScreenController : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private CanvasGroup gameplayHud;
        [SerializeField] private GameOptionsController options;
        [SerializeField] private GameObject overlay;
        [SerializeField] private CanvasGroup overlayGroup;
        [SerializeField] private Text threatStatusText;
        private float nextStatusRefreshTime;
        private float fadeTarget = 1f;
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject briefingPanel;
        [SerializeField] private Text playButtonLabel;
        [SerializeField] private Text settingsSummary;
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button difficultyButton;
        [SerializeField] private Button sensitivityButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button pauseButton;
        private bool hasStarted;

        public void Initialize(Canvas targetCanvas, CanvasGroup hudGroup, GameOptionsController gameOptions)
        {
            canvas = targetCanvas;
            gameplayHud = hudGroup;
            options = gameOptions;
            BuildInterface();
        }

        private void Awake()
        {
            // The scene UI is generated and serialized by the editor builder.
            // Pause only when the actual game scene starts, never while editing.
            Time.timeScale = 0f;
        }

        private void Start()
        {
            // Generated scene buttons need runtime listeners; CreateButton only builds visuals.
            if (playButton != null) playButton.onClick.AddListener(StartOrResume);
            if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
            if (difficultyButton != null) difficultyButton.onClick.AddListener(CycleDifficulty);
            if (sensitivityButton != null) sensitivityButton.onClick.AddListener(CycleSensitivity);
            if (backButton != null) backButton.onClick.AddListener(CloseSettings);
            if (pauseButton != null) pauseButton.onClick.AddListener(OpenMenu);
            RefreshSettings();
        }

        private void Update()
        {
            if (overlayGroup != null)
            {
                overlayGroup.alpha = Mathf.MoveTowards(overlayGroup.alpha, fadeTarget,
                    Time.unscaledDeltaTime * 3.2f);
                if (fadeTarget <= 0f && overlayGroup.alpha <= 0.001f && overlay.activeSelf)
                    overlay.SetActive(false);
            }

            if (Time.unscaledTime >= nextStatusRefreshTime)
            {
                nextStatusRefreshTime = Time.unscaledTime + 1f;
                if (threatStatusText != null)
                    threatStatusText.text = "MENACES ACTIVES : " + BasicEnemyAI.GetActiveAliveCount();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (settingsPanel != null && settingsPanel.activeSelf)
                    CloseSettings();
                else if (hasStarted && overlay != null && overlay.activeSelf)
                    StartOrResume();
                else if (hasStarted)
                    OpenMenu();
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && hasStarted && overlay != null && !overlay.activeSelf)
                OpenMenu();
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        private void BuildInterface()
        {
            if (canvas == null) return;

            gameplayHud.alpha = 0f;
            gameplayHud.interactable = false;
            gameplayHud.blocksRaycasts = false;

            overlay = new GameObject("WILD FRONTIER Home Overlay",
                typeof(RectTransform), typeof(CanvasGroup));
            overlay.transform.SetParent(canvas.transform, false);
            overlayGroup = overlay.GetComponent<CanvasGroup>();
            overlayGroup.alpha = 1f;
            RectTransform overlayRect = overlay.GetComponent<RectTransform>();
            Stretch(overlayRect);
            Image shade = overlay.AddComponent<Image>();
            shade.color = new Color(0.035f, 0.055f, 0.045f, 0.88f);
            shade.raycastTarget = true;

            mainPanel = CreatePanel("Main Menu Panel", overlay.transform,
                new Vector2(0.25f, 0.5f), new Vector2(760f, 690f),
                new Color(0.055f, 0.075f, 0.065f, 0.96f));
            CreateText(mainPanel.transform, "WILD FRONTIER", 58, TextAnchor.MiddleLeft,
                new Vector2(0.08f, 0.82f), new Vector2(0.84f, 0.13f),
                new Color(0.91f, 0.84f, 0.62f, 1f));
            CreateText(mainPanel.transform, "SURVIVRE. EXPLORER. RECONSTRUIRE.",
                20, TextAnchor.MiddleLeft, new Vector2(0.09f, 0.74f),
                new Vector2(0.82f, 0.07f), new Color(0.78f, 0.82f, 0.74f, 1f));
            CreateText(mainPanel.transform, "MADAGASCAR  •  ZONE DE SURVIE 01",
                17, TextAnchor.MiddleLeft, new Vector2(0.09f, 0.63f),
                new Vector2(0.82f, 0.06f), new Color(0.72f, 0.76f, 0.66f, 1f));
            CreateText(mainPanel.transform,
                "La forêt a changé. Explorez les ruines, récupérez des ressources et protégez votre refuge. Chaque sortie peut attirer les pillards.",
                22, TextAnchor.MiddleLeft, new Vector2(0.09f, 0.48f),
                new Vector2(0.82f, 0.19f), Color.white);

            playButton = CreateButton(mainPanel.transform, "COMMENCER",
                new Vector2(0.5f, 0.29f), new Vector2(560f, 82f),
                new Color(0.40f, 0.48f, 0.27f, 1f), StartOrResume);
            playButtonLabel = playButton.GetComponentInChildren<Text>();
            settingsButton = CreateButton(mainPanel.transform, "OPTIONS",
                new Vector2(0.5f, 0.16f), new Vector2(560f, 68f),
                new Color(0.17f, 0.23f, 0.20f, 1f), OpenSettings);
            CreateText(mainPanel.transform, "MODE SOLO  •  HORS LIGNE",
                16, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.055f),
                new Vector2(0.84f, 0.05f), new Color(0.65f, 0.72f, 0.64f, 1f));

            briefingPanel = CreatePanel("Field Briefing", overlay.transform,
                new Vector2(0.75f, 0.5f), new Vector2(650f, 500f),
                new Color(0.08f, 0.11f, 0.09f, 0.88f));
            CreateText(briefingPanel.transform, "RAPPORT DE TERRAIN", 28, TextAnchor.MiddleLeft,
                new Vector2(0.08f, 0.82f), new Vector2(0.84f, 0.12f),
                new Color(0.91f, 0.84f, 0.62f, 1f));
            CreateText(briefingPanel.transform,
                "• Refuge fortifié à défendre\n\n• Forêt, lac et désert à explorer\n\n• Dépôts militaires abandonnés\n\n• Artefacts et caches dissimulés\n\n• Escouade de trois compagnons",
                22, TextAnchor.UpperLeft, new Vector2(0.1f, 0.40f),
                new Vector2(0.8f, 0.38f), Color.white);
            threatStatusText = CreateText(briefingPanel.transform, "MENACES ACTIVES : --",
                19, TextAnchor.MiddleLeft, new Vector2(0.1f, 0.12f),
                new Vector2(0.8f, 0.08f), new Color(0.95f, 0.62f, 0.36f, 1f));

            settingsPanel = CreatePanel("Settings Panel", overlay.transform,
                new Vector2(0.5f, 0.5f), new Vector2(900f, 650f),
                new Color(0.055f, 0.075f, 0.065f, 0.98f));
            settingsPanel.SetActive(false);
            CreateText(settingsPanel.transform, "OPTIONS DE JEU", 42, TextAnchor.MiddleLeft,
                new Vector2(0.09f, 0.82f), new Vector2(0.82f, 0.12f),
                new Color(0.91f, 0.84f, 0.62f, 1f));
            settingsSummary = CreateText(settingsPanel.transform, "", 25, TextAnchor.MiddleCenter,
                new Vector2(0.1f, 0.65f), new Vector2(0.8f, 0.12f), Color.white);
            difficultyButton = CreateButton(settingsPanel.transform, "CHANGER LA DIFFICULTÉ",
                new Vector2(0.5f, 0.48f), new Vector2(650f, 76f),
                new Color(0.17f, 0.27f, 0.22f, 1f), CycleDifficulty);
            sensitivityButton = CreateButton(settingsPanel.transform, "SENSIBILITÉ CAMÉRA",
                new Vector2(0.5f, 0.34f), new Vector2(650f, 76f),
                new Color(0.17f, 0.27f, 0.22f, 1f), CycleSensitivity);
            backButton = CreateButton(settingsPanel.transform, "RETOUR",
                new Vector2(0.5f, 0.15f), new Vector2(650f, 70f),
                new Color(0.34f, 0.39f, 0.25f, 1f), CloseSettings);

            pauseButton = CreateButton(gameplayHud.transform, "MENU",
                new Vector2(0.93f, 0.92f), new Vector2(150f, 58f),
                new Color(0.08f, 0.12f, 0.10f, 0.82f), OpenMenu);
            pauseButton.gameObject.name = "Pause Menu Button";
            overlay.SetActive(true);
            RefreshSettings();
        }

        private void StartOrResume()
        {
            hasStarted = true;
            fadeTarget = 0f;
            overlayGroup.interactable = false;
            overlayGroup.blocksRaycasts = false;
            gameplayHud.alpha = 1f;
            gameplayHud.interactable = true;
            gameplayHud.blocksRaycasts = true;
            Time.timeScale = 1f;
        }

        private void OpenMenu()
        {
            if (!hasStarted) return;
            Time.timeScale = 0f;
            gameplayHud.interactable = false;
            gameplayHud.blocksRaycasts = false;
            overlay.SetActive(true);
            overlayGroup.alpha = 0f;
            overlayGroup.interactable = true;
            overlayGroup.blocksRaycasts = true;
            fadeTarget = 1f;
            mainPanel.SetActive(true);
            briefingPanel.SetActive(true);
            settingsPanel.SetActive(false);
            if (playButtonLabel != null) playButtonLabel.text = "REPRENDRE";
        }

        private void OpenSettings()
        {
            mainPanel.SetActive(false);
            briefingPanel.SetActive(false);
            settingsPanel.SetActive(true);
            RefreshSettings();
        }

        private void CloseSettings()
        {
            settingsPanel.SetActive(false);
            mainPanel.SetActive(true);
            briefingPanel.SetActive(true);
            RefreshSettings();
        }

        private void CycleDifficulty()
        {
            if (options != null) options.CycleDifficulty();
            RefreshSettings();
        }

        private void CycleSensitivity()
        {
            if (options != null) options.CycleSensitivity();
            RefreshSettings();
        }

        private void RefreshSettings()
        {
            if (settingsSummary != null)
                settingsSummary.text = options != null
                    ? options.GetSummary()
                    : "Options indisponibles";
        }

        private static GameObject CreatePanel(string name, Transform parent, Vector2 anchor,
            Vector2 size, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private static Text CreateText(Transform parent, string value, int size, TextAnchor alignment,
            Vector2 anchor, Vector2 dimensions, Color color)
        {
            GameObject go = new GameObject("Text - " + value, typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.sizeDelta = dimensions;
            Text text = go.GetComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static Button CreateButton(Transform parent, string label, Vector2 anchor,
            Vector2 size, Color color, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject(label + " Button", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.sizeDelta = size;
            Image image = go.GetComponent<Image>();
            image.color = color;
            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.72f, 0.78f, 0.68f, 1f);
            colors.fadeDuration = 0.12f;
            button.colors = colors;
            CreateText(go.transform, label, 25, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), Vector2.zero, Color.white);
            RectTransform labelRect = go.transform.GetChild(0).GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            return button;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}