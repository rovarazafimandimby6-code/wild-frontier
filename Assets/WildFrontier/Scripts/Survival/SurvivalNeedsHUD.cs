using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.Survival
{
    /// <summary>Compact hunger and thirst indicators with inventory-aware food actions.</summary>
    public sealed class SurvivalNeedsHUD : MonoBehaviour
    {
        private SurvivalNeedsController needs;
        private SurvivalInventory inventory;
        private Text status;
        private Button eatButton;
        private Button drinkButton;
        private GameObject uiRoot;

        public void Initialize(SurvivalNeedsController controller, Transform hudParent)
        {
            UnbindEvents();
            needs = controller;
            inventory = needs != null ? needs.GetComponent<SurvivalInventory>() : null;
            BindEvents();

            if (uiRoot != null) Destroy(uiRoot);
            uiRoot = new GameObject("Survival Needs HUD Root", typeof(RectTransform));
            uiRoot.transform.SetParent(hudParent, false);
            RectTransform rootRect = uiRoot.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            status = CreateText(uiRoot.transform, "Survival Needs Status",
                new Vector2(0.985f, 0.965f), new Vector2(0.985f, 0.965f),
                new Vector2(320f, 48f), 15, TextAnchor.MiddleRight);
            eatButton = CreateButton(uiRoot.transform, "MANGER", new Vector2(0.975f, 0.895f));
            drinkButton = CreateButton(uiRoot.transform, "BOIRE", new Vector2(0.975f, 0.835f));
            eatButton.onClick.AddListener(EatBestAvailableFood);
            drinkButton.onClick.AddListener(Drink);
            Refresh();
        }

        private void OnEnable()
        {
            BindEvents();
            Refresh();
        }

        private void OnDisable()
        {
            UnbindEvents();
        }

        private void OnDestroy()
        {
            UnbindEvents();
            if (uiRoot != null) Destroy(uiRoot);
            uiRoot = null;
        }

        private void BindEvents()
        {
            if (needs != null) needs.NeedsChanged -= Refresh;
            if (needs != null) needs.NeedsChanged += Refresh;
            if (inventory != null) inventory.InventoryChanged -= Refresh;
            if (inventory != null) inventory.InventoryChanged += Refresh;
        }

        private void UnbindEvents()
        {
            if (needs != null) needs.NeedsChanged -= Refresh;
            if (inventory != null) inventory.InventoryChanged -= Refresh;
        }

        private void EatBestAvailableFood()
        {
            if (needs == null || inventory == null) return;

            SurvivalInventory.Item selected;
            if (needs.Thirst < 80f && inventory.Count(SurvivalInventory.Item.Fruit) > 0)
                selected = SurvivalInventory.Item.Fruit;
            else if (inventory.Count(SurvivalInventory.Item.CookedMeal) > 0)
                selected = SurvivalInventory.Item.CookedMeal;
            else if (inventory.Count(SurvivalInventory.Item.CannedFood) > 0)
                selected = SurvivalInventory.Item.CannedFood;
            else if (inventory.Count(SurvivalInventory.Item.DriedMeat) > 0)
                selected = SurvivalInventory.Item.DriedMeat;
            else if (inventory.Count(SurvivalInventory.Item.Fruit) > 0)
                selected = SurvivalInventory.Item.Fruit;
            else
                selected = SurvivalInventory.Item.Ration;

            needs.EatFood(selected, out string message);
            Debug.Log(message);
            Refresh();
        }

        private void Drink()
        {
            if (needs != null)
            {
                needs.DrinkWater(out string message);
                Debug.Log(message);
            }
            Refresh();
        }

        private void Refresh()
        {
            if (needs == null || status == null) return;
            status.text = "FAIM  " + needs.Hunger.ToString("0") + "%   •   SOIF  "
                + needs.Thirst.ToString("0") + "%";
            status.color = needs.IsCritical ? new Color(1f, 0.36f, 0.25f) : Color.white;

            bool hasFood = inventory != null &&
                (inventory.Count(SurvivalInventory.Item.Ration) > 0 ||
                 inventory.Count(SurvivalInventory.Item.CannedFood) > 0 ||
                 inventory.Count(SurvivalInventory.Item.DriedMeat) > 0 ||
                 inventory.Count(SurvivalInventory.Item.Fruit) > 0 ||
                 inventory.Count(SurvivalInventory.Item.CookedMeal) > 0);
            bool canEatForHunger = needs.Hunger < 99f;
            bool canEatForHydration = needs.Thirst < 99f &&
                inventory != null && inventory.Count(SurvivalInventory.Item.Fruit) > 0;
            eatButton.gameObject.SetActive(hasFood && (canEatForHunger || canEatForHydration));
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
            rect.sizeDelta = new Vector2(132f, 38f);
            Image image = go.GetComponent<Image>();
            image.color = label == "BOIRE"
                ? new Color(0.10f, 0.30f, 0.42f, 0.94f)
                : new Color(0.24f, 0.34f, 0.18f, 0.94f);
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
            text.fontSize = 15;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            return button;
        }
    }
}
