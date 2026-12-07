using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.Survival
{
    /// <summary>Compact hunger and thirst indicators with direct consume actions.</summary>
    public sealed class SurvivalNeedsHUD : MonoBehaviour
    {
        private SurvivalNeedsController needs;
        private Text status;
        private Button eatButton;
        private Button drinkButton;

        public void Initialize(SurvivalNeedsController controller, Transform hudParent)
        {
            needs = controller;
            if (needs != null) needs.NeedsChanged += Refresh;

            status = CreateText(hudParent, "Survival Needs Status",
                new Vector2(0.99f, 0.93f), new Vector2(0.99f, 0.93f),
                new Vector2(390f, 70f), 17, TextAnchor.MiddleRight);
            eatButton = CreateButton(hudParent, "MANGER", new Vector2(0.91f, 0.85f));
            drinkButton = CreateButton(hudParent, "BOIRE", new Vector2(0.91f, 0.78f));
            eatButton.onClick.AddListener(Eat);
            drinkButton.onClick.AddListener(Drink);
            Refresh();
        }

        private void OnDestroy()
        {
            if (needs != null) needs.NeedsChanged -= Refresh;
        }

        private void Eat()
        {
            if (needs != null) needs.EatRation(out string message);
            Refresh();
        }

        private void Drink()
        {
            if (needs != null) needs.DrinkWater(out string message);
            Refresh();
        }

        private void Refresh()
        {
            if (needs == null || status == null) return;
            status.text = "FAIM  " + needs.Hunger.ToString("0") + "%   •   SOIF  "
                + needs.Thirst.ToString("0") + "%";
            status.color = needs.IsCritical ? new Color(1f, 0.36f, 0.25f) : Color.white;
            SurvivalInventory inventory = needs.GetComponent<SurvivalInventory>();
            eatButton.gameObject.SetActive(inventory != null &&
                inventory.Count(SurvivalInventory.Item.Ration) > 0 && needs.Hunger < 99f);
            drinkButton.gameObject.SetActive(inventory != null &&
                inventory.Count(SurvivalInventory.Item.Water) > 0 && needs.Thirst < 99f);
        }

        private static Text CreateText(Transform parent, string objectName, Vector2 min,
            Vector2 max, Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Button CreateButton(Transform parent, string label, Vector2 anchor)
        {
            GameObject go = new GameObject(label + " Needs Button",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(150f, 48f);
            Image image = go.GetComponent<Image>();
            image.color = new Color(0.10f, 0.20f, 0.17f, 0.86f);
            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;

            GameObject labelObject = new GameObject("Label",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            labelObject.transform.SetParent(go.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            Text text = labelObject.GetComponent<Text>();
            text.text = label;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 17;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            return button;
        }
    }
}
