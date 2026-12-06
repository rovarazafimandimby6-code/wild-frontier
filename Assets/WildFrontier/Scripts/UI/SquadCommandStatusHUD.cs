using UnityEngine;
using UnityEngine.UI;
using WildFrontier.Companions;

namespace WildFrontier.UI
{
    /// <summary>Compact, live status for the currently selected squad order.</summary>
    public sealed class SquadCommandStatusHUD : MonoBehaviour
    {
        private Text statusText;
        private static readonly Color NormalColor = new Color(0.88f, 0.91f, 0.82f, 0.94f);
        private static readonly Color AlertColor = new Color(1f, 0.72f, 0.38f, 1f);

        public void Initialize(Transform parent)
        {
            if (parent == null || statusText != null) return;
            GameObject label = new GameObject("Squad Command Status",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            label.transform.SetParent(parent, false);
            RectTransform rect = label.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.42f, 0.84f);
            rect.anchorMax = new Vector2(0.72f, 0.89f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            statusText = label.GetComponent<Text>();
            statusText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            statusText.fontSize = 22;
            statusText.alignment = TextAnchor.MiddleCenter;
            statusText.color = NormalColor;
            statusText.raycastTarget = false;
            Refresh(SquadCommandController.CurrentCommand);
        }

        private void Awake()
        {
            ResolveStatusText();
        }

        private void OnEnable()
        {
            ResolveStatusText();
            SquadCommandController.CommandChanged += Refresh;
            Refresh(SquadCommandController.CurrentCommand);
        }

        private void ResolveStatusText()
        {
            if (statusText != null) return;
            Transform label = transform.Find("Squad Command Status");
            if (label != null)
                statusText = label.GetComponent<Text>();
        }

        private void OnDisable()
        {
            SquadCommandController.CommandChanged -= Refresh;
        }

        private void Refresh(SquadCommandController.SquadCommand command)
        {
            if (statusText == null) return;
            switch (command)
            {
                case SquadCommandController.SquadCommand.Hold:
                    statusText.text = "ESCOUADE : POSITION TENUE";
                    statusText.color = NormalColor;
                    break;
                case SquadCommandController.SquadCommand.Defend:
                    statusText.text = "ESCOUADE : DÉFENSE DU SECTEUR";
                    statusText.color = AlertColor;
                    break;
                case SquadCommandController.SquadCommand.Attack:
                    statusText.text = "ESCOUADE : ASSAUT";
                    statusText.color = AlertColor;
                    break;
                default:
                    statusText.text = "ESCOUADE : SUIVRE";
                    statusText.color = NormalColor;
                    break;
            }
        }
    }
}