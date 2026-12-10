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
        [SerializeField] private GameObject onlinePanel;
        [SerializeField] private InputField joinCodeInput;
        [SerializeField] private Text onlineStatusText;
        [SerializeField] private Button onlineButton;
        [SerializeField] private Button hostOnlineButton;
        [SerializeField] private Button joinOnlineButton;
        [SerializeField] private Button leaveOnlineButton;
        [SerializeField] private Button copyJoinCodeButton;
        [SerializeField] private Button onlineBackButton;
        private WildFrontier.Networking.NetworkSessionController networkSession;
        private bool hasStarted;

        public void Initialize(Canvas targetCanvas, CanvasGroup hudGroup, GameOptionsController gameOptions)
        {
            canvas = targetCanvas;
            gameplayHud = hudGroup;
            options = gameOptions;
            networkSession = FindObjectOfType<WildFrontier.Networking.NetworkSessionController>();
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
            if (onlineButton != null) onlineButton.onClick.AddListener(OpenOnlinePanel);
            if (hostOnlineButton != null) hostOnlineButton.onClick.AddListener(HostOnline);
            if (joinOnlineButton != null) joinOnlineButton.onClick.AddListener(JoinOnline);
            if (leaveOnlineButton != null) leaveOnlineButton.onClick.AddListener(LeaveOnline);
            if (copyJoinCodeButton != null) copyJoinCodeButton.onClick.AddListener(CopyJoinCode);
            if (onlineBackButton != null) onlineBackButton.onClick.AddListener(CloseOnlinePanel);
            if (networkSession == null)
                networkSession = FindObjectOfType<WildFrontier.Networking.NetworkSessionController>();
            if (networkSession != null) networkSession.StatusChanged += OnNetworkStatusChanged;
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
            if (networkSession != null) networkSession.StatusChanged -= OnNetworkStatusChanged;
            Time.timeScale = 1f;
        }

        private void BuildInterface()
        {
            if (canvas == null || gameplayHud == null) return;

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
            shade.color = new Color(0.018f, 0.028f, 0.026f, 0.64f);
            shade.raycastTarget = true;

            Color panelColor = new Color(0.035f, 0.055f, 0.048f, 0.94f);
            Color accent = new Color(0.72f, 0.72f, 0.42f, 1f);
            Color secondary = new Color(0.11f, 0.16f, 0.14f, 0.96f);
            Color muted = new Color(0.72f, 0.78f, 0.72f, 1f);

            // Landscape-first split layout: actions on the left, short field briefing on the right.
            mainPanel = CreatePanel("Main Menu Panel", overlay.transform,
                new Vector2(0.275f, 0.5f), new Vector2(900f, 800f), panelColor);
            CreateText(mainPanel.transform, "WILD FRONTIER", 52, TextAnchor.MiddleLeft,
                new Vector2(0.09f, 0.84f), new Vector2(0.82f, 0.12f), accent);
            CreateText(mainPanel.transform, "MADAGASCAR  /  SECTEUR 01", 18,
                TextAnchor.MiddleLeft, new Vector2(0.095f, 0.75f),
                new Vector2(0.80f, 0.055f), muted);
            CreateText(mainPanel.transform, "SURVIVRE. EXPLORER. RECONSTRUIRE.",
                24, TextAnchor.MiddleLeft, new Vector2(0.095f, 0.64f),
                new Vector2(0.82f, 0.08f), Color.white);
            CreateText(mainPanel.transform,
                "La sortie commence ici. Préparez votre équipement, quittez la forteresse et revenez vivant.",
                20, TextAnchor.MiddleLeft, new Vector2(0.095f, 0.53f),
                new Vector2(0.80f, 0.12f), muted);

            playButton = CreateButton(mainPanel.transform, "JOUER EN SOLO",
                new Vector2(0.5f, 0.365f), new Vector2(690f, 88f),
                new Color(0.34f, 0.43f, 0.25f, 1f), StartOrResume);
            playButtonLabel = playButton.GetComponentInChildren<Text>();
            settingsButton = CreateButton(mainPanel.transform, "OPTIONS",
                new Vector2(0.5f, 0.235f), new Vector2(690f, 68f),
                secondary, OpenSettings);
            onlineButton = CreateButton(mainPanel.transform, "PARTIE EN LIGNE",
                new Vector2(0.5f, 0.125f), new Vector2(690f, 68f),
                secondary, OpenOnlinePanel);
            CreateText(mainPanel.transform, "MODE SOLO DISPONIBLE HORS LIGNE",
                15, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.045f),
                new Vector2(0.84f, 0.04f), muted);

            briefingPanel = CreatePanel("Field Briefing", overlay.transform,
                new Vector2(0.765f, 0.5f), new Vector2(690f, 800f),
                new Color(0.045f, 0.065f, 0.055f, 0.91f));
            CreateText(briefingPanel.transform, "MISSION DE SURVIE", 31,
                TextAnchor.MiddleLeft, new Vector2(0.10f, 0.86f),
                new Vector2(0.80f, 0.08f), accent);
            CreateText(briefingPanel.transform, "VOTRE PRIORITÉ", 16,
                TextAnchor.MiddleLeft, new Vector2(0.11f, 0.72f),
                new Vector2(0.78f, 0.05f), muted);
            CreateText(briefingPanel.transform, "01   Défendre la forteresse",
                21, TextAnchor.MiddleLeft, new Vector2(0.12f, 0.63f),
                new Vector2(0.78f, 0.07f), Color.white);
            CreateText(briefingPanel.transform, "02   Explorer les zones sauvages",
                21, TextAnchor.MiddleLeft, new Vector2(0.12f, 0.52f),
                new Vector2(0.78f, 0.07f), Color.white);
            CreateText(briefingPanel.transform, "03   Récupérer vivres et matériaux",
                21, TextAnchor.MiddleLeft, new Vector2(0.12f, 0.41f),
                new Vector2(0.78f, 0.07f), Color.white);
            CreateText(briefingPanel.transform, "04   Éviter ou combattre les créatures",
                21, TextAnchor.MiddleLeft, new Vector2(0.12f, 0.30f),
                new Vector2(0.78f, 0.07f), Color.white);
            threatStatusText = CreateText(briefingPanel.transform, "MENACES ACTIVES : --",
                19, TextAnchor.MiddleLeft, new Vector2(0.12f, 0.14f),
                new Vector2(0.76f, 0.07f), new Color(0.96f, 0.64f, 0.38f, 1f));
            CreateText(briefingPanel.transform, "RESTEZ VIGILANT. LE MONDE NE VOUS ATTEND PAS.",
                13, TextAnchor.MiddleLeft, new Vector2(0.12f, 0.065f),
                new Vector2(0.78f, 0.04f), muted);

            settingsPanel = CreatePanel("Settings Panel", overlay.transform,
                new Vector2(0.5f, 0.5f), new Vector2(900f, 650f), panelColor);
            onlinePanel = CreatePanel("Online Session Panel", overlay.transform,
                new Vector2(0.5f, 0.5f), new Vector2(900f, 690f), panelColor);
            onlinePanel.SetActive(false);
            CreateText(onlinePanel.transform, "PARTIE EN LIGNE", 40, TextAnchor.MiddleLeft,
                new Vector2(0.09f, 0.87f), new Vector2(0.82f, 0.10f), accent);
            CreateText(onlinePanel.transform, "Créez une partie et partagez le code avec vos amis.",
                20, TextAnchor.MiddleLeft, new Vector2(0.1f, 0.77f),
                new Vector2(0.8f, 0.07f), Color.white);
            joinCodeInput = CreateInputField(onlinePanel.transform, "CODE D'INVITATION",
                new Vector2(0.5f, 0.64f), new Vector2(620f, 66f));
            hostOnlineButton = CreateButton(onlinePanel.transform, "CRÉER UNE PARTIE",
                new Vector2(0.5f, 0.49f), new Vector2(620f, 66f),
                new Color(0.32f, 0.43f, 0.28f, 1f), HostOnline);
            joinOnlineButton = CreateButton(onlinePanel.transform, "REJOINDRE",
                new Vector2(0.5f, 0.36f), new Vector2(620f, 66f),
                secondary, JoinOnline);
            onlineStatusText = CreateText(onlinePanel.transform, "En attente d'une action.",
                18, TextAnchor.MiddleCenter, new Vector2(0.1f, 0.22f),
                new Vector2(0.8f, 0.10f), muted);
            copyJoinCodeButton = CreateButton(onlinePanel.transform, "COPIER LE CODE",
                new Vector2(0.5f, 0.12f), new Vector2(620f, 46f),
                secondary, CopyJoinCode);
            leaveOnlineButton = CreateButton(onlinePanel.transform, "QUITTER LA PARTIE",
                new Vector2(0.32f, 0.045f), new Vector2(300f, 48f),
                new Color(0.38f, 0.20f, 0.17f, 1f), LeaveOnline);
            onlineBackButton = CreateButton(onlinePanel.transform, "RETOUR",
                new Vector2(0.70f, 0.045f), new Vector2(300f, 48f),
                secondary, CloseOnlinePanel);

            settingsPanel.SetActive(false);
            CreateText(settingsPanel.transform, "OPTIONS DE JEU", 40, TextAnchor.MiddleLeft,
                new Vector2(0.09f, 0.82f), new Vector2(0.82f, 0.12f), accent);
            settingsSummary = CreateText(settingsPanel.transform, "", 23,
                TextAnchor.MiddleCenter, new Vector2(0.1f, 0.65f),
                new Vector2(0.8f, 0.12f), Color.white);
            difficultyButton = CreateButton(settingsPanel.transform, "DIFFICULTÉ",
                new Vector2(0.5f, 0.48f), new Vector2(650f, 76f),
                secondary, CycleDifficulty);
            sensitivityButton = CreateButton(settingsPanel.transform, "SENSIBILITÉ CAMÉRA",
                new Vector2(0.5f, 0.34f), new Vector2(650f, 76f),
                secondary, CycleSensitivity);
            backButton = CreateButton(settingsPanel.transform, "RETOUR",
                new Vector2(0.5f, 0.15f), new Vector2(650f, 70f),
                new Color(0.34f, 0.39f, 0.25f, 1f), CloseSettings);

            pauseButton = CreateButton(gameplayHud.transform, "Ⅱ",
                new Vector2(0.95f, 0.94f), new Vector2(104f, 58f),
                new Color(0.035f, 0.055f, 0.048f, 0.78f), OpenMenu);
            pauseButton.gameObject.name = "Pause Menu Button";
            overlay.SetActive(true);
            RefreshSettings();
        }

        private void OpenOnlinePanel()
        {
            mainPanel.SetActive(false);
            briefingPanel.SetActive(false);
            settingsPanel.SetActive(false);
            onlinePanel.SetActive(true);
            if (networkSession == null)
                networkSession = FindObjectOfType<WildFrontier.Networking.NetworkSessionController>();
            if (onlineStatusText != null)
                onlineStatusText.text = networkSession != null
                    ? "Créez une partie ou saisissez le code reçu."
                    : "Module réseau indisponible dans cette scène.";
        }

        private void CloseOnlinePanel()
        {
            onlinePanel.SetActive(false);
            mainPanel.SetActive(true);
            briefingPanel.SetActive(true);
        }

        private void HostOnline()
        {
            if (networkSession == null)
                networkSession = FindObjectOfType<WildFrontier.Networking.NetworkSessionController>();
            if (networkSession == null)
            {
                OnNetworkStatusChanged("Module réseau absent.");
                return;
            }
            networkSession.StartHostSession();
            OnNetworkStatusChanged("Préparation de la partie…");
        }

        private void JoinOnline()
        {
            if (networkSession == null)
                networkSession = FindObjectOfType<WildFrontier.Networking.NetworkSessionController>();
            if (networkSession == null)
            {
                OnNetworkStatusChanged("Module réseau absent.");
                return;
            }
            networkSession.JoinSession(joinCodeInput != null ? joinCodeInput.text : string.Empty);
            OnNetworkStatusChanged("Connexion en cours…");
        }

        private void LeaveOnline()
        {
            if (networkSession != null) networkSession.LeaveSession();
        }

        private void CopyJoinCode()
        {
            if (networkSession == null || string.IsNullOrEmpty(networkSession.JoinCode))
            {
                OnNetworkStatusChanged("Aucun code de partie à copier.");
                return;
            }

            GUIUtility.systemCopyBuffer = networkSession.JoinCode;
            OnNetworkStatusChanged("Code d'invitation copié : " + networkSession.JoinCode);
        }

        private void OnNetworkStatusChanged(string value)
        {
            if (onlineStatusText != null) onlineStatusText.text = value;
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
            if (IsOnlineSessionActive())
                StopLocalMovementInput();
            else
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
            onlinePanel.SetActive(false);
            if (playButtonLabel != null) playButtonLabel.text = "REPRENDRE";
        }

        private static bool IsOnlineSessionActive()
        {
            Unity.Netcode.NetworkManager manager = Unity.Netcode.NetworkManager.Singleton;
            return manager != null && manager.IsListening;
        }

        private static void StopLocalMovementInput()
        {
            WildFrontier.Player.ThirdPersonPlayerMotor motor =
                FindObjectOfType<WildFrontier.Player.ThirdPersonPlayerMotor>();
            if (motor == null) return;
            motor.SetMoveInput(Vector2.zero);
            motor.SetSprint(false);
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

        private static InputField CreateInputField(Transform parent, string placeholder,
            Vector2 anchor, Vector2 size)
        {
            GameObject go = new GameObject("Join Code Input", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.sizeDelta = size;
            Image background = go.GetComponent<Image>();
            background.color = new Color(0.12f, 0.16f, 0.14f, 1f);

            Text valueText = CreateText(go.transform, "", 26, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), Vector2.zero, Color.white);
            RectTransform valueRect = valueText.GetComponent<RectTransform>();
            valueRect.anchorMin = Vector2.zero;
            valueRect.anchorMax = Vector2.one;
            valueRect.offsetMin = new Vector2(18f, 4f);
            valueRect.offsetMax = new Vector2(-18f, -4f);

            Text placeholderText = CreateText(go.transform, placeholder, 22,
                TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f),
                Vector2.zero, new Color(0.68f, 0.72f, 0.68f, 0.8f));
            RectTransform placeholderRect = placeholderText.GetComponent<RectTransform>();
            placeholderRect.anchorMin = Vector2.zero;
            placeholderRect.anchorMax = Vector2.one;
            placeholderRect.offsetMin = new Vector2(18f, 4f);
            placeholderRect.offsetMax = new Vector2(-18f, -4f);

            InputField input = go.GetComponent<InputField>();
            input.textComponent = valueText;
            input.placeholder = placeholderText;
            input.characterLimit = 16;
            input.contentType = InputField.ContentType.Alphanumeric;
            input.lineType = InputField.LineType.SingleLine;
            return input;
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