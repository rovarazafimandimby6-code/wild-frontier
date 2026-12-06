using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.Options
{
    /// <summary>Two compact touch controls for difficulty and camera sensitivity.</summary>
    public sealed class GameOptionsHUD : MonoBehaviour
    {
        private GameOptionsController options;
        private Text summary;

        public void Initialize(GameOptionsController controller)
        {
            options = controller;
            CreateOptionButton("Difficulty Option", "DIFFICULTÉ", new Vector2(0.79f, 0.82f), CycleDifficulty);
            CreateOptionButton("Sensitivity Option", "CAMÉRA", new Vector2(0.79f, 0.75f), CycleSensitivity);
            GameObject label = new GameObject("Game Options Summary",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            label.transform.SetParent(transform, false);
            RectTransform rect = label.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.99f, 0.91f);
            rect.anchorMax = new Vector2(0.99f, 0.91f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(300f, 36f);
            summary = label.GetComponent<Text>();
            summary.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            summary.fontSize = 15;
            summary.color = Color.white;
            summary.alignment = TextAnchor.MiddleRight;
            Refresh();
        }

        private void CycleDifficulty()
        {
            if (options != null) options.CycleDifficulty();
            Refresh();
        }

        private void CycleSensitivity()
        {
            if (options != null) options.CycleSensitivity();
            Refresh();
        }

        private void Refresh()
        {
            if (summary != null && options != null) summary.text = options.GetSummary();
        }

        private void CreateOptionButton(string name, string label, Vector2 anchor, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(transform, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(170f, 54f);
            Image image = go.GetComponent<Image>();
            image.color = new Color(0.10f, 0.18f, 0.24f, 0.88f);
            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(go.transform, false);
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            Text text = textObject.GetComponent<Text>();
            text.text = label;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 18;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
        }
    }
}