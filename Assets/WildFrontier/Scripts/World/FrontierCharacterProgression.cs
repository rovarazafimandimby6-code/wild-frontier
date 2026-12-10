using UnityEngine;
using UnityEngine.UI;
using WildFrontier.Combat;

namespace WildFrontier.World
{
    public enum FrontierAttribute { Endurance, Combat, Survival, Exploration }

    /// <summary>Offline RPG level, experience and spendable character attributes.</summary>
    public sealed class FrontierCharacterProgression : MonoBehaviour
    {
        public static FrontierCharacterProgression Instance { get; private set; }

        [SerializeField] private int level = 1;
        [SerializeField] private int experience;
        [SerializeField] private int skillPoints;
        [SerializeField] private int endurance;
        [SerializeField] private int combat;
        [SerializeField] private int survival;
        [SerializeField] private int exploration;

        private Text levelText;
        private Text attributeText;
        private Text pointsText;
        private Button enduranceButton;
        private Button combatButton;
        private Button survivalButton;
        private Button explorationButton;
        private GameObject attributePanel;
        private Transform hudParent;
        private bool panelOpen;

        public int Level { get { return level; } }
        public int Experience { get { return experience; } }
        public int SkillPoints { get { return skillPoints; } }
        public float MaxHealthBonus { get { return endurance * 4f; } }
        public float StaminaCapacityMultiplier { get { return 1f + endurance * 0.04f; } }
        public float StaminaDrainMultiplier { get { return Mathf.Clamp(1f - endurance * 0.025f, 0.75f, 1f); } }
        public float StaminaRecoveryMultiplier { get { return 1f + endurance * 0.02f; } }
        public float MeleeDamageMultiplier { get { return 1f + combat * 0.04f; } }
        public float DamageTakenMultiplier { get { return Mathf.Clamp(1f - survival * 0.025f, 0.75f, 1f); } }
        public float ExplorationRadiusBonus { get { return exploration * 0.75f; } }

        private const string Prefix = "WildFrontier.V1.RPG.";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            LoadProgress();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void Initialize(Transform parent)
        {
            hudParent = parent;
            BuildInterface();
            RefreshInterface();
        }

        private void LoadProgress()
        {
            level = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Level", 1), 1, 99);
            experience = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "XP", 0));
            skillPoints = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Points", 0), 0, 999);
            endurance = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Endurance", 0), 0, 10);
            combat = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Combat", 0), 0, 10);
            survival = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Survival", 0), 0, 10);
            exploration = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Exploration", 0), 0, 10);
            int required = ExperienceRequired(level);
            experience = Mathf.Min(experience, required - 1);
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0 || level >= 99)
                return;

            experience = amount > 1000000000 - experience ? 1000000000 : experience + amount;
            while (level < 99 && experience >= ExperienceRequired(level))
            {
                experience -= ExperienceRequired(level);
                level++;
                skillPoints = Mathf.Min(999, skillPoints + 1);
            }
            SaveProgress();
            RefreshInterface();
        }

        public bool SpendPoint(FrontierAttribute attribute)
        {
            if (skillPoints <= 0)
                return false;

            switch (attribute)
            {
                case FrontierAttribute.Endurance:
                    if (endurance >= 10) return false;
                    endurance++;
                    break;
                case FrontierAttribute.Combat:
                    if (combat >= 10) return false;
                    combat++;
                    break;
                case FrontierAttribute.Survival:
                    if (survival >= 10) return false;
                    survival++;
                    break;
                case FrontierAttribute.Exploration:
                    if (exploration >= 10) return false;
                    exploration++;
                    break;
                default:
                    return false;
            }

            skillPoints--;
            HealthComponent health = GetComponent<HealthComponent>();
            if (health != null)
                health.SetProgressionHealthBonus(MaxHealthBonus);
            SaveProgress();
            RefreshInterface();
            return true;
        }

        private int ExperienceRequired(int currentLevel)
        {
            return Mathf.Clamp(120 + currentLevel * 80, 200, 8000);
        }

        private void SaveProgress()
        {
            PlayerPrefs.SetInt(Prefix + "Level", level);
            PlayerPrefs.SetInt(Prefix + "XP", experience);
            PlayerPrefs.SetInt(Prefix + "Points", skillPoints);
            PlayerPrefs.SetInt(Prefix + "Endurance", endurance);
            PlayerPrefs.SetInt(Prefix + "Combat", combat);
            PlayerPrefs.SetInt(Prefix + "Survival", survival);
            PlayerPrefs.SetInt(Prefix + "Exploration", exploration);
            PlayerPrefs.Save();
        }

        private void BuildInterface()
        {
            levelText = CreateText(hudParent, "RPG Level Display", 18,
                new Vector2(0.17f, 0.955f), new Vector2(300f, 34f),
                TextAnchor.MiddleLeft, new Color(0.94f, 0.84f, 0.58f));

            Button open = CreateButton(hudParent, "TALENTS", new Vector2(0.91f, 0.68f),
                new Vector2(164f, 54f), new Color(0.18f, 0.15f, 0.10f, 0.94f));
            open.onClick.AddListener(TogglePanel);

            attributePanel = new GameObject("RPG Attribute Panel",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            attributePanel.transform.SetParent(hudParent, false);
            RectTransform panelRect = attributePanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(650f, 500f);
            attributePanel.GetComponent<Image>().color = new Color(0.025f, 0.035f, 0.04f, 0.98f);

            CreateText(attributePanel.transform, "RPG Attribute Header", 28,
                new Vector2(0.5f, 0.9f), new Vector2(580f, 52f),
                TextAnchor.MiddleCenter, new Color(0.88f, 0.78f, 0.56f)).text = "PROGRESSION DU PERSONNAGE";
            pointsText = CreateText(attributePanel.transform, "RPG Skill Points", 21,
                new Vector2(0.5f, 0.78f), new Vector2(560f, 42f),
                TextAnchor.MiddleCenter, Color.white);

            enduranceButton = CreateAttributeButton(FrontierAttribute.Endurance, 0.63f);
            combatButton = CreateAttributeButton(FrontierAttribute.Combat, 0.49f);
            survivalButton = CreateAttributeButton(FrontierAttribute.Survival, 0.35f);
            explorationButton = CreateAttributeButton(FrontierAttribute.Exploration, 0.21f);

            Button close = CreateButton(attributePanel.transform, "FERMER",
                new Vector2(0.5f, 0.08f), new Vector2(170f, 48f),
                new Color(0.32f, 0.13f, 0.11f, 1f));
            close.onClick.AddListener(TogglePanel);
            attributePanel.SetActive(false);
        }

        private Button CreateAttributeButton(FrontierAttribute attribute, float y)
        {
            Button button = CreateButton(attributePanel.transform, string.Empty,
                new Vector2(0.5f, y), new Vector2(430f, 48f),
                new Color(0.12f, 0.20f, 0.17f, 0.96f));
            button.onClick.AddListener(() => SpendPoint(attribute));
            return button;
        }

        private void TogglePanel()
        {
            panelOpen = !panelOpen;
            if (attributePanel != null)
                attributePanel.SetActive(panelOpen);
            Time.timeScale = panelOpen ? 0f : 1f;
            RefreshInterface();
        }

        private void RefreshInterface()
        {
            if (levelText != null)
                levelText.text = "NIVEAU " + level + "  •  XP " + experience + " / " + ExperienceRequired(level);
            if (pointsText != null)
                pointsText.text = "POINTS À DISTRIBUER : " + skillPoints;
            RefreshAttributeButton(enduranceButton, "ENDURANCE", endurance);
            RefreshAttributeButton(combatButton, "COMBAT", combat);
            RefreshAttributeButton(survivalButton, "SURVIE", survival);
            RefreshAttributeButton(explorationButton, "EXPLORATION", exploration);
        }

        private void RefreshAttributeButton(Button button, string label, int rank)
        {
            if (button == null)
                return;
            Text labelText = button.GetComponentInChildren<Text>();
            if (labelText != null)
                labelText.text = label + "   " + rank + " / 10" + (rank >= 10 ? "   MAX" : "   +");
            button.interactable = skillPoints > 0 && rank < 10;
        }

        private Text CreateText(Transform parent, string objectName, int fontSize,
            Vector2 anchor, Vector2 size, TextAnchor alignment, Color color)
        {
            GameObject textObject = new GameObject(objectName,
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private Button CreateButton(Transform parent, string label, Vector2 anchor,
            Vector2 size, Color color)
        {
            GameObject buttonObject = new GameObject(label + " Button",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            Image image = buttonObject.GetComponent<Image>();
            image.color = color;
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            Text text = CreateText(buttonObject.transform, label + " Label", 19,
                new Vector2(0.5f, 0.5f), size - new Vector2(12f, 8f),
                TextAnchor.MiddleCenter, Color.white);
            text.text = label;
            return button;
        }

        private void OnDisable()
        {
            if (panelOpen)
                Time.timeScale = 1f;
        }
    }
}
