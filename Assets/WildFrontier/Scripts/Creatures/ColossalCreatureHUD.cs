using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.Creatures
{
    /// <summary>Contextual boss HUD: appears only while a colossal creature is nearby.</summary>
    [DisallowMultipleComponent]
    public sealed class ColossalCreatureHUD : MonoBehaviour
    {
        [SerializeField, Min(10f)] private float visibleRange = 95f;
        private ColossalCreatureCombat creature;
        private Transform player;
        private GameObject panel;
        private Image healthFill;
        private Text titleText;
        private Text stateText;
        private bool subscribed;

        public void Initialize(ColossalCreatureCombat target)
        {
            creature = target;
        }

        private void Start()
        {
            if (creature == null) creature = GetComponent<ColossalCreatureCombat>();
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) player = playerObject.transform;
            BuildInterface();
            Subscribe();
            RefreshHealth(creature != null ? creature.Health : 0f,
                creature != null ? creature.Health : 0f);
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Update()
        {
            if (creature == null || panel == null) return;
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null) player = playerObject.transform;
            }

            bool visible = player != null &&
                (player.position - creature.transform.position).sqrMagnitude <= visibleRange * visibleRange;
            panel.SetActive(visible && !creature.IsDead);
            if (!visible || creature.IsDead) return;

            if (stateText != null)
            {
                if (creature.IsStaggered)
                    stateText.text = "CRÉATURE DÉSÉQUILIBRÉE  •  FRAPPEZ MAINTENANT";
                else if (creature.IsCoreExposed)
                    stateText.text = "NOYAU EXPOSÉ  •  VISEZ LE POINT FAIBLE";
                else
                    stateText.text = "PHASE " + creature.Phase + "  •  REPÉREZ SES POINTS FAIBLES";
            }
        }

        private void BuildInterface()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null) return;

            panel = new GameObject("Colossal Creature HUD", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 1f);
            panelRect.anchorMax = new Vector2(0.5f, 1f);
            panelRect.pivot = new Vector2(0.5f, 1f);
            panelRect.anchoredPosition = new Vector2(0f, -18f);
            panelRect.sizeDelta = new Vector2(520f, 92f);
            Image panelImage = panel.GetComponent<Image>();
            panelImage.color = new Color(0.025f, 0.035f, 0.032f, 0.82f);
            panelImage.raycastTarget = false;

            titleText = CreateText(panel.transform, "MENACE COLOSSALE", 19,
                new Vector2(0.5f, 0.78f), new Vector2(480f, 28f),
                TextAnchor.MiddleCenter, new Color(0.96f, 0.88f, 0.70f));

            GameObject bar = new GameObject("Boss Health Track", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            bar.transform.SetParent(panel.transform, false);
            RectTransform barRect = bar.GetComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0.5f, 0.5f);
            barRect.anchorMax = new Vector2(0.5f, 0.5f);
            barRect.sizeDelta = new Vector2(450f, 13f);
            barRect.anchoredPosition = new Vector2(0f, 3f);
            bar.GetComponent<Image>().color = new Color(0.20f, 0.18f, 0.16f, 1f);

            GameObject fill = new GameObject("Boss Health Fill", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            fill.transform.SetParent(bar.transform, false);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            healthFill = fill.GetComponent<Image>();
            healthFill.color = new Color(0.72f, 0.20f, 0.15f, 1f);
            healthFill.type = Image.Type.Filled;
            healthFill.fillMethod = Image.FillMethod.Horizontal;
            healthFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            healthFill.fillAmount = 1f;

            stateText = CreateText(panel.transform, "PHASE 1", 14,
                new Vector2(0.5f, 0.19f), new Vector2(480f, 24f),
                TextAnchor.MiddleCenter, new Color(0.85f, 0.88f, 0.82f));
            panel.SetActive(false);
        }

        private static Text CreateText(Transform parent, string value, int size,
            Vector2 anchor, Vector2 dimensions, TextAnchor alignment, Color color)
        {
            GameObject go = new GameObject(value, typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.sizeDelta = dimensions;
            rect.anchoredPosition = Vector2.zero;
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }

        private void Subscribe()
        {
            if (subscribed || creature == null) return;
            creature.HealthChanged += RefreshHealth;
            creature.PhaseChanged += RefreshPhase;
            creature.StaggerStarted += RefreshState;
            creature.StaggerEnded += RefreshState;
            creature.CreatureDefeated += Hide;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed || creature == null) return;
            creature.HealthChanged -= RefreshHealth;
            creature.PhaseChanged -= RefreshPhase;
            creature.StaggerStarted -= RefreshState;
            creature.StaggerEnded -= RefreshState;
            creature.CreatureDefeated -= Hide;
            subscribed = false;
        }

        private void RefreshHealth(float previous, float current)
        {
            if (healthFill == null || creature == null) return;
            healthFill.fillAmount = Mathf.Clamp01(current / Mathf.Max(1f, creature.MaximumHealth));
        }

        private void RefreshPhase(int phase)
        {
            if (titleText != null) titleText.text = "MENACE COLOSSALE  •  PHASE " + phase;
        }

        private void RefreshState()
        {
            if (stateText == null || creature == null) return;
            stateText.text = creature.IsStaggered
                ? "CRÉATURE DÉSÉQUILIBRÉE  •  FRAPPEZ MAINTENANT"
                : creature.IsCoreExposed
                    ? "NOYAU EXPOSÉ  •  VISEZ LE POINT FAIBLE"
                    : "REPÉREZ SES POINTS FAIBLES";
        }

        private void Hide()
        {
            if (panel != null) panel.SetActive(false);
        }
    }
}
