using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.UI
{
    /// <summary>Exploration map for the 600m wilderness. Draws landmarks and tracks in top-down coordinates.</summary>
    public sealed class WorldMapController : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Transform mapPanel;
        [SerializeField] private RectTransform mapSurface;
        [SerializeField] private RectTransform playerMarker;
        [SerializeField] private Text coordinatesText;
        private bool isOpen;
        private const float WorldSize = 600f;
        private const float HalfWorld = WorldSize * 0.5f;

        public void Initialize(Transform hudParent, Transform playerTransform)
        {
            player = playerTransform;
            BuildMap(hudParent);
        }

        private void Update()
        {
            if (playerMarker == null || player == null || mapSurface == null) return;
            Vector2 position = WorldToMap(player.position);
            playerMarker.anchoredPosition = position;
            if (coordinatesText != null)
                coordinatesText.text = "POSITION  " + Mathf.RoundToInt(player.position.x) +
                    " m  /  " + Mathf.RoundToInt(player.position.z) + " m";
        }

        private void BuildMap(Transform parent)
        {
            Button openButton = MakeButton(parent, "CARTE", new Vector2(0.92f, 0.82f),
                new Vector2(150f, 58f), new Color(0.10f, 0.20f, 0.17f, 0.92f));
            openButton.onClick.AddListener(OpenMap);

            GameObject panel = new GameObject("World Map Panel", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(parent, false);
            Stretch(panel.GetComponent<RectTransform>());
            Image shade = panel.GetComponent<Image>();
            shade.color = new Color(0.018f, 0.035f, 0.03f, 0.96f);
            shade.raycastTarget = true;
            mapPanel = panel.transform;

            GameObject title = MakeText(mapPanel, "CARTE D'EXPLORATION  •  MADAGASCAR", 30,
                new Vector2(0.5f, 0.94f), new Vector2(0.8f, 52f), TextAnchor.MiddleCenter,
                new Color(0.88f, 0.82f, 0.62f));
            GameObject close = MakeButton(mapPanel, "FERMER", new Vector2(0.91f, 0.94f),
                new Vector2(150f, 56f), new Color(0.38f, 0.16f, 0.12f, 1f)).gameObject;
            close.GetComponent<Button>().onClick.AddListener(CloseMap);

            GameObject surface = new GameObject("Map Drawing Surface", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            surface.transform.SetParent(mapPanel, false);
            mapSurface = surface.GetComponent<RectTransform>();
            mapSurface.anchorMin = new Vector2(0.5f, 0.49f);
            mapSurface.anchorMax = new Vector2(0.5f, 0.49f);
            mapSurface.sizeDelta = new Vector2(1040f, 700f);
            surface.GetComponent<Image>().color = new Color(0.12f, 0.19f, 0.14f, 1f);

            DrawRegion("FORÊT DU NORD-OUEST", -215f, 205f, 210f, 150f,
                new Color(0.10f, 0.28f, 0.17f));
            DrawRegion("AÉROPORT ABANDONNÉ", 220f, 215f, 150f, 125f,
                new Color(0.29f, 0.29f, 0.25f));
            DrawRegion("REFUGE CENTRAL", 0f, 0f, 145f, 125f,
                new Color(0.30f, 0.30f, 0.20f));
            DrawRegion("CANYON DU SUD-EST", 215f, -220f, 165f, 120f,
                new Color(0.37f, 0.27f, 0.16f));
            DrawRegion("VALLÉE INONDÉE", -220f, -215f, 170f, 120f,
                new Color(0.08f, 0.25f, 0.32f));

            DrawRoute(new Vector2(0f, 0f), new Vector2(220f, 215f));
            DrawRoute(new Vector2(0f, 0f), new Vector2(-215f, 205f));
            DrawRoute(new Vector2(0f, 0f), new Vector2(215f, -220f));
            DrawRoute(new Vector2(0f, 0f), new Vector2(-220f, -215f));
            DrawRoute(new Vector2(-15f, -5f), new Vector2(116f, 112f));
            DrawRoute(new Vector2(62f, -124f), new Vector2(205f, -218f));

            DrawPoint("REFUGE", 0f, 0f, new Color(0.94f, 0.83f, 0.40f), true);
            DrawPoint("STATION", -224f, 214f, new Color(0.55f, 0.85f, 0.55f), false);
            DrawPoint("AÉROPORT", 220f, 228f, new Color(0.78f, 0.78f, 0.72f), false);
            DrawPoint("CANYON", 246f, -226f, new Color(0.92f, 0.58f, 0.32f), false);
            DrawPoint("LAC", -220f, -225f, new Color(0.35f, 0.72f, 0.90f), false);
            DrawPoint("FORTERESSE", 0f, 38f, new Color(0.90f, 0.35f, 0.25f), false);

            GameObject marker = new GameObject("Live Player Position", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            marker.transform.SetParent(mapSurface, false);
            playerMarker = marker.GetComponent<RectTransform>();
            playerMarker.sizeDelta = new Vector2(22f, 22f);
            marker.GetComponent<Image>().color = Color.cyan;
            marker.GetComponent<Image>().raycastTarget = false;

            coordinatesText = MakeText(mapPanel, "POSITION  0 m / 0 m", 20,
                new Vector2(0.5f, 0.055f), new Vector2(600f, 42f), TextAnchor.MiddleCenter,
                new Color(0.78f, 0.86f, 0.82f)).GetComponent<Text>();
            MakeText(mapPanel, "N ↑     ROUTES     •     POINTS D'INTÉRÊT     •     ZONES À RISQUE",
                17, new Vector2(0.5f, 0.105f), new Vector2(900f, 34f), TextAnchor.MiddleCenter,
                new Color(0.70f, 0.77f, 0.68f));
            panel.SetActive(false);
            isOpen = false;
        }

        private void DrawRegion(string label, float x, float z, float width, float height, Color color)
        {
            GameObject region = new GameObject("Region - " + label, typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            region.transform.SetParent(mapSurface, false);
            RectTransform rect = region.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(width / WorldSize * 1040f, height / WorldSize * 700f);
            rect.anchoredPosition = WorldToMap(new Vector3(x, 0f, z));
            region.GetComponent<Image>().color = color;
            region.GetComponent<Image>().raycastTarget = false;
            MakeText(region.transform, label, 13, new Vector2(0.5f, 0.5f),
                new Vector2(220f, 30f), TextAnchor.MiddleCenter, Color.white);
        }

        private void DrawRoute(Vector2 from, Vector2 to)
        {
            Vector2 start = WorldToMap(new Vector3(from.x, 0f, from.y));
            Vector2 end = WorldToMap(new Vector3(to.x, 0f, to.y));
            Vector2 delta = end - start;
            GameObject route = new GameObject("Exploration Route", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            route.transform.SetParent(mapSurface, false);
            RectTransform rect = route.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(delta.magnitude, 5f);
            rect.anchoredPosition = (start + end) * 0.5f;
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            Image image = route.GetComponent<Image>();
            image.color = new Color(0.80f, 0.70f, 0.42f, 0.78f);
            image.raycastTarget = false;
        }

        private void DrawPoint(string label, float x, float z, Color color, bool large)
        {
            GameObject point = new GameObject("Map Point - " + label, typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            point.transform.SetParent(mapSurface, false);
            RectTransform rect = point.GetComponent<RectTransform>();
            rect.sizeDelta = large ? new Vector2(18f, 18f) : new Vector2(13f, 13f);
            rect.anchoredPosition = WorldToMap(new Vector3(x, 0f, z));
            point.GetComponent<Image>().color = color;
            point.GetComponent<Image>().raycastTarget = false;
        }

        private Vector2 WorldToMap(Vector3 worldPosition)
        {
            float x = Mathf.Clamp(worldPosition.x / WorldSize, -0.5f, 0.5f) * 1040f;
            float y = Mathf.Clamp(worldPosition.z / WorldSize, -0.5f, 0.5f) * 700f;
            return new Vector2(x, y);
        }

        private static Button MakeButton(Transform parent, string label, Vector2 anchor,
            Vector2 size, Color color)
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
            GameObject text = MakeText(go.transform, label, 19, new Vector2(0.5f, 0.5f),
                size, TextAnchor.MiddleCenter, Color.white);
            Stretch(text.GetComponent<RectTransform>());
            return button;
        }

        private static GameObject MakeText(Transform parent, string value, int size, Vector2 anchor,
            Vector2 dimensions, TextAnchor alignment, Color color)
        {
            GameObject go = new GameObject("Map Label - " + value, typeof(RectTransform),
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
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return go;
        }

        private void OpenMap()
        {
            isOpen = true;
            mapPanel.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }

        private void CloseMap()
        {
            isOpen = false;
            mapPanel.gameObject.SetActive(false);
            Time.timeScale = 1f;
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