using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.UI
{
    /// <summary>Exploration map with saved discoveries, selectable destinations and live navigation guidance.</summary>
    public sealed class WorldMapController : MonoBehaviour
    {
        private const float WorldSize = 600f;
        private const float MapWidth = 1040f;
        private const float MapHeight = 700f;
        [SerializeField] private Transform player;
        [SerializeField] private Transform mapPanel;
        [SerializeField] private RectTransform mapSurface;
        [SerializeField] private RectTransform playerMarker;
        [SerializeField] private Text coordinatesText;
        [SerializeField] private Text navigationText;
        private Vector3 waypoint;
        private string waypointName;
        private bool hasWaypoint;
        private readonly Text[] regionLabels = new Text[5];
        private readonly GameObject[] destinationPins = new GameObject[9];
        private readonly Vector3[] regionCenters =
        {
            new Vector3(-215f, 0f, 205f), new Vector3(220f, 0f, 215f),
            Vector3.zero, new Vector3(215f, 0f, -220f), new Vector3(-220f, 0f, -215f)
        };
        private readonly string[] regionNames =
        {
            "FORÊT DU NORD-OUEST", "AÉROPORT ABANDONNÉ", "REFUGE CENTRAL",
            "CANYON DU SUD-EST", "VALLÉE INONDÉE"
        };

        public void Initialize(Transform hudParent, Transform playerTransform)
        {
            player = playerTransform;
            BuildMap(hudParent);
        }

        private void Update()
        {
            if (player == null) return;
            if (playerMarker != null)
                playerMarker.anchoredPosition = WorldToMap(player.position);
            if (coordinatesText != null)
                coordinatesText.text = "POSITION  " + Mathf.RoundToInt(player.position.x) +
                    " m  /  " + Mathf.RoundToInt(player.position.z) + " m";
            RefreshDiscoveries();
            if (navigationText != null)
            {
                if (hasWaypoint)
                {
                    Vector3 delta = waypoint - player.position;
                    delta.y = 0f;
                    navigationText.text = "DESTINATION : " + waypointName + "  •  " +
                        Mathf.RoundToInt(delta.magnitude) + " m  •  " +
                        Mathf.RoundToInt(Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg) + "°";
                }
                else navigationText.text = "EXPLORATION LIBRE";
            }
        }

        private void BuildMap(Transform parent)
        {
            Button openButton = MakeButton(parent, "CARTE", new Vector2(0.92f, 0.82f),
                new Vector2(150f, 58f), new Color(0.10f, 0.20f, 0.17f, 0.92f));
            openButton.onClick.AddListener(OpenMap);

            navigationText = MakeText(parent, "EXPLORATION LIBRE", 17,
                new Vector2(0.5f, 0.84f), new Vector2(700f, 36f),
                TextAnchor.MiddleCenter, new Color(0.91f, 0.84f, 0.58f)).GetComponent<Text>();

            GameObject panel = new GameObject("World Map Panel", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(parent, false);
            Stretch(panel.GetComponent<RectTransform>());
            Image shade = panel.GetComponent<Image>();
            shade.color = new Color(0.018f, 0.035f, 0.03f, 0.97f);
            shade.raycastTarget = true;
            mapPanel = panel.transform;

            MakeText(mapPanel, "CARTE D'EXPLORATION  •  MADAGASCAR", 30,
                new Vector2(0.5f, 0.94f), new Vector2(900f, 52f), TextAnchor.MiddleCenter,
                new Color(0.88f, 0.82f, 0.62f));
            Button close = MakeButton(mapPanel, "FERMER", new Vector2(0.91f, 0.94f),
                new Vector2(150f, 56f), new Color(0.38f, 0.16f, 0.12f, 1f));
            close.onClick.AddListener(CloseMap);

            GameObject surface = new GameObject("Map Drawing Surface", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            surface.transform.SetParent(mapPanel, false);
            mapSurface = surface.GetComponent<RectTransform>();
            mapSurface.anchorMin = new Vector2(0.5f, 0.49f);
            mapSurface.anchorMax = new Vector2(0.5f, 0.49f);
            mapSurface.sizeDelta = new Vector2(MapWidth, MapHeight);
            surface.GetComponent<Image>().color = new Color(0.12f, 0.19f, 0.14f, 1f);

            DrawRegion(0, -215f, 205f, 210f, 150f, new Color(0.10f, 0.28f, 0.17f));
            DrawRegion(1, 220f, 215f, 150f, 125f, new Color(0.29f, 0.29f, 0.25f));
            DrawRegion(2, 0f, 0f, 145f, 125f, new Color(0.30f, 0.30f, 0.20f));
            DrawRegion(3, 215f, -220f, 165f, 120f, new Color(0.37f, 0.27f, 0.16f));
            DrawRegion(4, -220f, -215f, 170f, 120f, new Color(0.08f, 0.25f, 0.32f));

            DrawRoute(Vector2.zero, new Vector2(220f, 215f));
            DrawRoute(Vector2.zero, new Vector2(-215f, 205f));
            DrawRoute(Vector2.zero, new Vector2(215f, -220f));
            DrawRoute(Vector2.zero, new Vector2(-220f, -215f));
            DrawRoute(new Vector2(-15f, -5f), new Vector2(116f, 112f));
            DrawRoute(new Vector2(62f, -124f), new Vector2(205f, -218f));

            DrawDestination(0, "REFUGE", 0f, 0f, new Color(0.94f, 0.83f, 0.40f), true);
            DrawDestination(1, "STATION FORESTIÈRE", -224f, 214f, new Color(0.55f, 0.85f, 0.55f), false);
            DrawDestination(2, "AÉROPORT", 220f, 228f, new Color(0.78f, 0.78f, 0.72f), false);
            DrawDestination(3, "CANYON", 246f, -226f, new Color(0.92f, 0.58f, 0.32f), false);
            DrawDestination(4, "LAC", -220f, -225f, new Color(0.35f, 0.72f, 0.90f), false);
            DrawDestination(5, "FORTERESSE", 0f, 38f, new Color(0.90f, 0.35f, 0.25f), true);
            DrawDestination(6, "GROTTE", -159f, -144f, new Color(0.68f, 0.62f, 0.48f), false);
            DrawDestination(7, "VILLAGE ISOLÉ", 166f, 104f, new Color(0.72f, 0.62f, 0.38f), false);
            DrawDestination(8, "CASCADE", 70f, 58f, new Color(0.35f, 0.72f, 0.90f), true);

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
            MakeText(mapPanel, "N ↑   •   CLIQUEZ SUR UN LIEU CONNU POUR DÉFINIR UN ITINÉRAIRE",
                17, new Vector2(0.5f, 0.105f), new Vector2(1000f, 34f),
                TextAnchor.MiddleCenter, new Color(0.70f, 0.77f, 0.68f));
            panel.SetActive(false);
            RefreshDiscoveries();
        }

        private void DrawRegion(int index, float x, float z, float width, float height, Color color)
        {
            GameObject region = new GameObject("Region - " + regionNames[index],
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            region.transform.SetParent(mapSurface, false);
            RectTransform rect = region.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(width / WorldSize * MapWidth, height / WorldSize * MapHeight);
            rect.anchoredPosition = WorldToMap(new Vector3(x, 0f, z));
            region.GetComponent<Image>().color = color;
            region.GetComponent<Image>().raycastTarget = false;
            regionLabels[index] = MakeText(region.transform, "ZONE INCONNUE", 13,
                new Vector2(0.5f, 0.5f), new Vector2(220f, 30f),
                TextAnchor.MiddleCenter, Color.white).GetComponent<Text>();
        }

        private void RefreshDiscoveries()
        {
            if (player == null) return;
            for (int i = 0; i < regionCenters.Length; i++)
            {
                string key = "WF_MAP_DISCOVERED_" + i;
                if (!PlayerPrefs.HasKey(key) &&
                    Vector3.Distance(new Vector3(player.position.x, 0f, player.position.z),
                        regionCenters[i]) <= 145f)
                {
                    PlayerPrefs.SetInt(key, 1);
                    PlayerPrefs.Save();
                }
                if (regionLabels[i] != null)
                    regionLabels[i].text = PlayerPrefs.GetInt(key, i == 2 ? 1 : 0) == 1
                        ? regionNames[i] : "ZONE INCONNUE";
            }
            RefreshDestinationPins();
        }

        private void RefreshDestinationPins()
        {
            for (int i = 0; i < destinationPins.Length; i++)
            {
                if (destinationPins[i] == null) continue;
                int region = i == 1 ? 0 : i == 2 || i == 7 ? 1 : i == 3 ? 3 : i == 4 || i == 6 ? 4 : 2;
                bool discovered = i == 0 || i == 5 || i == 8 ||
                    PlayerPrefs.GetInt("WF_MAP_DISCOVERED_" + region, region == 2 ? 1 : 0) == 1;
                destinationPins[i].SetActive(discovered);
            }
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

        private void DrawDestination(int index, string label, float x, float z, Color color, bool knownInitially)
        {
            GameObject pin = new GameObject("Map Destination - " + label,
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            pin.transform.SetParent(mapSurface, false);
            RectTransform rect = pin.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(largePin(label) ? 34f : 27f, 27f);
            rect.anchoredPosition = WorldToMap(new Vector3(x, 0f, z));
            Image image = pin.GetComponent<Image>();
            image.color = color;
            Button button = pin.GetComponent<Button>();
            button.targetGraphic = image;
            Vector3 destination = new Vector3(x, 0f, z);
            button.onClick.AddListener(() => SetWaypoint(label, destination));
            MakeText(pin.transform, "◆", 17, new Vector2(0.5f, 0.5f),
                new Vector2(30f, 30f), TextAnchor.MiddleCenter, Color.white);
            pin.name = "Map Destination - " + label;
            destinationPins[index] = pin;
            pin.SetActive(knownInitially || label == "REFUGE");
        }

        private static bool largePin(string label) { return label == "REFUGE"; }

        private void SetWaypoint(string label, Vector3 destination)
        {
            waypointName = label;
            waypoint = destination;
            hasWaypoint = true;
            if (mapPanel != null) mapPanel.gameObject.SetActive(false);
            Time.timeScale = 1f;
        }

        private Vector2 WorldToMap(Vector3 worldPosition)
        {
            float x = Mathf.Clamp(worldPosition.x / WorldSize, -0.5f, 0.5f) * MapWidth;
            float y = Mathf.Clamp(worldPosition.z / WorldSize, -0.5f, 0.5f) * MapHeight;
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
            if (mapPanel == null) return;
            mapPanel.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }

        private void CloseMap()
        {
            if (mapPanel == null) return;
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