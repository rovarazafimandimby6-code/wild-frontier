using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.Survival
{
    /// <summary>Connects portable shelter, campfire and water treatment to the mobile HUD.</summary>
    public sealed class SurvivalFieldcraftHUD : MonoBehaviour
    {
        private SurvivalInventory inventory;
        private PortableTentController tent;
        private PortableCampfireController campfire;
        private Button tentButton;
        private Button fireButton;
        private Button boilButton;
        private Button cookButton;
        private Text status;
        private float refreshTimer;
        private GameObject uiRoot;

        public void Initialize(SurvivalInventory source, PortableTentController tentController,
            PortableCampfireController campfireController, Transform hudParent)
        {
            UnbindEvents();
            inventory = source;
            tent = tentController;
            campfire = campfireController;
            if (inventory != null) inventory.InventoryChanged += Refresh;

            if (uiRoot != null) Destroy(uiRoot);
            uiRoot = new GameObject("Survival Fieldcraft HUD Root", typeof(RectTransform));
            uiRoot.transform.SetParent(hudParent, false);
            RectTransform rootRect = uiRoot.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            tentButton = CreateButton(uiRoot.transform, "TENTE", new Vector2(0.70f, 0.74f));
            fireButton = CreateButton(uiRoot.transform, "FEU", new Vector2(0.70f, 0.67f));
            boilButton = CreateButton(uiRoot.transform, "PURIFIER", new Vector2(0.70f, 0.60f));
            cookButton = CreateButton(uiRoot.transform, "CUISINER", new Vector2(0.70f, 0.53f));
            status = CreateText(uiRoot.transform, new Vector2(0.70f, 0.46f));
            tentButton.onClick.AddListener(ToggleTent);
            fireButton.onClick.AddListener(UseFire);
            boilButton.onClick.AddListener(BoilWater);
            cookButton.onClick.AddListener(CookFood);
            Refresh();
        }

        private void OnEnable()
        {
            if (inventory != null) inventory.InventoryChanged += Refresh;
            Refresh();
        }

        private void Update()
        {
            refreshTimer += Time.unscaledDeltaTime;
            if (refreshTimer < 0.25f) return;
            refreshTimer = 0f;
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

        private void UnbindEvents()
        {
            if (inventory != null) inventory.InventoryChanged -= Refresh;
        }

        private void ToggleTent()
        {
            if (tent == null) return;
            string message;
            if (tent.HasDeployedTent)
                tent.TryPackTent(out message);
            else
                tent.TryDeployTent(out message);
            SetMessage(message);
            Refresh();
        }

        private void UseFire()
        {
            if (campfire == null) return;
            string message;
            if (!campfire.IsDeployed)
                campfire.TryDeploy(out message);
            else if (!campfire.IsBurning)
                campfire.TryAddFuel(out message);
            else
                campfire.TryExtinguishAndPack(out message);

            SetMessage(message);
            Refresh();
        }

        private void BoilWater()
        {
            if (campfire == null) return;
            campfire.TryBoilWater(out string message);
            SetMessage(message);
            Refresh();
        }

        private void CookFood()
        {
            if (campfire == null || inventory == null) return;
            SurvivalInventory.Item rawFood = inventory.Count(SurvivalInventory.Item.RawMeat) > 0
                ? SurvivalInventory.Item.RawMeat
                : SurvivalInventory.Item.RawFish;
            campfire.TryCook(rawFood, out string message);
            SetMessage(message);
            Refresh();
        }

        private void SetMessage(string message)
        {
            if (status != null) status.text = message;
            Debug.Log(message);
        }

        private void Refresh()
        {
            if (inventory == null || tentButton == null || fireButton == null ||
                boilButton == null || cookButton == null)
                return;

            bool tentDeployed = tent != null && tent.HasDeployedTent;
            tentButton.gameObject.SetActive(tentDeployed ||
                inventory.Count(SurvivalInventory.Item.Tent) > 0);
            SetButtonLabel(tentButton, tentDeployed ? "PLIER TENTE" : "POSER TENTE");

            bool fireDeployed = campfire != null && campfire.IsDeployed;
            bool firewoodAvailable = inventory.Count(SurvivalInventory.Item.Firewood) > 0;
            fireButton.gameObject.SetActive(fireDeployed || firewoodAvailable);
            SetButtonLabel(fireButton, !fireDeployed ? "POSER FEU" :
                campfire.IsBurning ? "RANGER FEU" : "ALLUMER FEU");

            boilButton.gameObject.SetActive(campfire != null && campfire.IsBurning &&
                inventory.Count(SurvivalInventory.Item.DirtyWater) > 0);
            cookButton.gameObject.SetActive(campfire != null && campfire.IsBurning &&
                (inventory.Count(SurvivalInventory.Item.RawMeat) > 0 ||
                 inventory.Count(SurvivalInventory.Item.RawFish) > 0));
        }

        private static void SetButtonLabel(Button button, string value)
        {
            Text label = button.GetComponentInChildren<Text>();
            if (label != null) label.text = value;
        }

        private static Text CreateText(Transform parent, Vector2 anchor)
        {
            GameObject go = new GameObject("Fieldcraft Feedback",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(280f, 58f);
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 14;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Button CreateButton(Transform parent, string label, Vector2 anchor)
        {
            GameObject go = new GameObject(label + " Fieldcraft Button",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(170f, 48f);
            Image image = go.GetComponent<Image>();
            image.color = new Color(0.12f, 0.22f, 0.18f, 0.88f);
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
            text.fontSize = 16;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            return button;
        }
    }
}
