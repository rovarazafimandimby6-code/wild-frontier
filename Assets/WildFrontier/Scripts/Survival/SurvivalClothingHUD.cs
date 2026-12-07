using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.Survival
{
    /// <summary>Compact mobile controls for crafting, equipping and removing survival clothing.</summary>
    public sealed class SurvivalClothingHUD : MonoBehaviour
    {
        private SurvivalInventory inventory;
        private SurvivalClothingController clothing;
        private Button jacketButton;
        private Button raincoatButton;
        private Button bootsButton;
        private Text feedback;

        public void Initialize(SurvivalInventory source, SurvivalClothingController controller,
            Transform hudParent)
        {
            UnbindEvents();
            inventory = source;
            clothing = controller;
            if (inventory != null) inventory.InventoryChanged += Refresh;

            jacketButton = CreateButton(hudParent, new Vector2(0.50f, 0.83f));
            raincoatButton = CreateButton(hudParent, new Vector2(0.50f, 0.76f));
            bootsButton = CreateButton(hudParent, new Vector2(0.50f, 0.69f));
            feedback = CreateFeedback(hudParent);
            jacketButton.onClick.AddListener(() => ToggleClothing(SurvivalInventory.Item.WarmJacket));
            raincoatButton.onClick.AddListener(() => ToggleClothing(SurvivalInventory.Item.RainCoat));
            bootsButton.onClick.AddListener(() => ToggleClothing(SurvivalInventory.Item.TrailBoots));
            Refresh();
        }

        private void OnEnable()
        {
            if (inventory != null) inventory.InventoryChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            UnbindEvents();
        }

        private void OnDestroy()
        {
            UnbindEvents();
        }

        private void UnbindEvents()
        {
            if (inventory != null) inventory.InventoryChanged -= Refresh;
        }

        private void ToggleClothing(SurvivalInventory.Item item)
        {
            if (inventory == null || clothing == null) return;
            string message;
            bool success;

            if (item == SurvivalInventory.Item.TrailBoots && clothing.HasTrailBoots)
                success = clothing.TryUnequipBoots(out message);
            else if (item != SurvivalInventory.Item.TrailBoots &&
                     clothing.HasOuterwear && clothing.EquippedOuterwear == item)
                success = clothing.TryUnequipOuterwear(out message);
            else if (inventory.Count(item) > 0)
                success = clothing.TryEquip(item, out message);
            else
                success = inventory.TryCraftClothing(item, out message);

            if (feedback != null) feedback.text = message;
            Debug.Log(message);
            Refresh();
        }

        private void Refresh()
        {
            if (inventory == null || clothing == null ||
                jacketButton == null || raincoatButton == null || bootsButton == null)
                return;

            SetLabel(jacketButton, GetLabel(SurvivalInventory.Item.WarmJacket, "VESTE"));
            SetLabel(raincoatButton, GetLabel(SurvivalInventory.Item.RainCoat, "IMPER"));
            SetLabel(bootsButton, GetLabel(SurvivalInventory.Item.TrailBoots, "BOTTES"));
        }

        private string GetLabel(SurvivalInventory.Item item, string shortName)
        {
            bool equipped = item == SurvivalInventory.Item.TrailBoots
                ? clothing.HasTrailBoots
                : clothing.HasOuterwear && clothing.EquippedOuterwear == item;
            if (equipped) return "RETIRER " + shortName;
            if (inventory.Count(item) > 0) return "METTRE " + shortName;
            return "FABRIQUER " + shortName;
        }

        private static void SetLabel(Button button, string value)
        {
            Text label = button.GetComponentInChildren<Text>();
            if (label != null) label.text = value;
        }

        private static Text CreateFeedback(Transform parent)
        {
            GameObject go = new GameObject("Clothing Feedback",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.50f, 0.63f);
            rect.anchorMax = new Vector2(0.50f, 0.63f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(300f, 48f);
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 14;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Button CreateButton(Transform parent, Vector2 anchor)
        {
            GameObject go = new GameObject("Survival Clothing Action",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(180f, 44f);
            Image image = go.GetComponent<Image>();
            image.color = new Color(0.16f, 0.23f, 0.20f, 0.88f);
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
            Text label = labelObject.GetComponent<Text>();
            label.text = "VÊTEMENT";
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = 15;
            label.fontStyle = FontStyle.Bold;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            return button;
        }
    }
}
