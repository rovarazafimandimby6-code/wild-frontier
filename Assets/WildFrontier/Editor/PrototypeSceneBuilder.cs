using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WildFrontier.CameraSystem;
using WildFrontier.InputSystem;
using WildFrontier.Player;
using WildFrontier.Enemies;

namespace WildFrontier.EditorTools
{
    public static class PrototypeSceneBuilder
    {
        private const string SceneFolder = "Assets/WildFrontier/Scenes";
        private const string ScenePath = SceneFolder + "/Prototype_Area.unity";

        [MenuItem("Wild Frontier/Build First Playable Test Scene")]
        public static void Build()
        {
            EnsureFolder("Assets/WildFrontier", "Scenes");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateWorld();
            GameObject player = CreatePlayer();
            CreateCompanions(player.transform);
            CreateEnemy(player.transform, "Raider léger", new Vector3(0f, 0f, 10f),
                0.82f, 0.86f, new Color(0.72f, 0.48f, 0.16f),
                65f, 11f, 2.1f, 4.2f, 7f, 0.85f, 1.5f, 4.5f, 105f,
                BasicEnemyAI.CombatStyle.Agile, 0.08f);
            CreateEnemy(player.transform, "Raider", new Vector3(-9f, 0f, 16f),
                1f, 1f, new Color(0.55f, 0.12f, 0.1f),
                100f, 14f, 1.5f, 3f, 12f, 1.4f, 1.8f, 5f, 120f,
                BasicEnemyAI.CombatStyle.Balanced, 0.18f);
            CreateEnemy(player.transform, "Brute", new Vector3(10f, 0f, 17f),
                1.24f, 1.16f, new Color(0.28f, 0.16f, 0.22f),
                190f, 17f, 1f, 2.2f, 24f, 2f, 2.2f, 6f, 140f,
                BasicEnemyAI.CombatStyle.Heavy, 0.72f);
            Camera camera = CreateCamera(player.transform);
            CreateTouchUI(player, camera);

            Selection.activeGameObject = player;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Wild Frontier prototype scene created at " + ScenePath);
        }

        private static void CreateWorld()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Test Ground - 120m";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(12f, 1f, 12f);
            ground.isStatic = true;

            CreateBlock("North Boundary", new Vector3(0f, 2f, 61f), new Vector3(124f, 4f, 2f));
            CreateBlock("South Boundary", new Vector3(0f, 2f, -61f), new Vector3(124f, 4f, 2f));
            CreateBlock("East Boundary", new Vector3(61f, 2f, 0f), new Vector3(2f, 4f, 124f));
            CreateBlock("West Boundary", new Vector3(-61f, 2f, 0f), new Vector3(2f, 4f, 124f));

            CreateBlock("Obstacle A", new Vector3(5f, 1f, 8f), new Vector3(3f, 2f, 3f));
            CreateBlock("Obstacle B", new Vector3(-7f, 1.5f, 15f), new Vector3(5f, 3f, 2f));
            CreateBlock("Low Wall", new Vector3(9f, 0.6f, -5f), new Vector3(8f, 1.2f, 1f));

            GameObject lightObject = new GameObject("Sun Light");
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.55f);

            GameObject spawnMarker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spawnMarker.name = "Spawn Marker";
            spawnMarker.transform.position = new Vector3(0f, 0.05f, 0f);
            spawnMarker.transform.localScale = new Vector3(1.2f, 0.05f, 1.2f);
            Object.DestroyImmediate(spawnMarker.GetComponent<Collider>());
        }

        private static GameObject CreatePlayer()
        {
            GameObject player = new GameObject("Player");
            player.transform.position = Vector3.zero;
            player.tag = "Player";

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Player Visual";
            visual.transform.SetParent(player.transform, false);
            visual.transform.localPosition = Vector3.up;
            Object.DestroyImmediate(visual.GetComponent<CapsuleCollider>());
            AttachProceduralMotion(player, visual.transform);

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.38f;
            controller.center = new Vector3(0f, 1f, 0f);
            controller.slopeLimit = 45f;
            controller.stepOffset = 0.3f;

            player.AddComponent<ThirdPersonPlayerMotor>();
            player.AddComponent<WildFrontier.Combat.HealthComponent>();
            player.AddComponent<WildFrontier.Combat.PlayerCombatController>();
            player.AddComponent<WildFrontier.Combat.PlayerRespawnController>();
            return player;
        }

        private static void CreateCompanions(Transform player)
        {
            CreateCompanion(player, "Compagnon 1", new Vector3(-2f, 0f, -2f),
                new Color(0.12f, 0.48f, 0.58f), 0);
            CreateCompanion(player, "Compagnon 2", new Vector3(2f, 0f, -2f),
                new Color(0.18f, 0.38f, 0.68f), 1);
            CreateCompanion(player, "Compagnon 3", new Vector3(0f, 0f, -4f),
                new Color(0.22f, 0.55f, 0.42f), 2);
        }

        private static void CreateCompanion(Transform player, string companionName,
            Vector3 position, Color color, int slot)
        {
            GameObject companion = new GameObject(companionName);
            companion.transform.position = position;

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Companion Visual";
            visual.transform.SetParent(companion.transform, false);
            visual.transform.localPosition = Vector3.up;
            visual.GetComponent<Renderer>().sharedMaterial = CreateEnemyMaterial(color);
            Object.DestroyImmediate(visual.GetComponent<CapsuleCollider>());
            AttachProceduralMotion(companion, visual.transform);

            CharacterController controller = companion.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.36f;
            controller.center = Vector3.up;
            controller.slopeLimit = 45f;
            controller.stepOffset = 0.3f;

            WildFrontier.Companions.CompanionFollowerAI ai =
                companion.AddComponent<WildFrontier.Companions.CompanionFollowerAI>();
            ai.Configure(player, slot);
        }

        private static void CreateEnemy(Transform player, string enemyName, Vector3 position,
            float heightScale, float widthScale, Color enemyColor, float maxHealth,
            float detectionRange, float patrolSpeed, float chaseSpeed, float attackDamage,
            float attackCooldown, float attackRange, float patrolRadius, float fieldOfView,
            BasicEnemyAI.CombatStyle combatStyle, float attackWindup)
        {
            GameObject enemy = new GameObject("Enemy - " + enemyName);
            enemy.transform.position = position + Vector3.up * heightScale;

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Enemy Visual";
            visual.transform.SetParent(enemy.transform, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = new Vector3(widthScale, heightScale, widthScale);
            visual.GetComponent<Renderer>().sharedMaterial = CreateEnemyMaterial(enemyColor);
            Object.DestroyImmediate(visual.GetComponent<CapsuleCollider>());
            AttachProceduralMotion(enemy, visual.transform);

            CharacterController controller = enemy.AddComponent<CharacterController>();
            controller.height = 2f * heightScale;
            controller.radius = 0.42f * widthScale;
            controller.center = Vector3.zero;
            controller.slopeLimit = 45f;
            controller.stepOffset = Mathf.Min(0.3f, controller.height * 0.2f);

            WildFrontier.Combat.HealthComponent health =
                enemy.AddComponent<WildFrontier.Combat.HealthComponent>();
            health.SetMaxHealth(maxHealth);

            BasicEnemyAI ai = enemy.AddComponent<BasicEnemyAI>();
            SetObjectReference(ai, "target", player);
            ai.Configure(detectionRange, patrolSpeed, chaseSpeed, attackDamage,
                attackCooldown, attackRange, patrolRadius, fieldOfView, combatStyle, attackWindup);
        }

        private static void AttachProceduralMotion(GameObject actor, Transform visual)
        {
            WildFrontier.Animation.ProceduralLocomotionMotion motion =
                actor.AddComponent<WildFrontier.Animation.ProceduralLocomotionMotion>();
            motion.Initialize(visual);
        }

        private static Material CreateEnemyMaterial(Color color)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;
            return material;
        }

        private static Camera CreateCamera(Transform player)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 65f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 350f;
            cameraObject.AddComponent<AudioListener>();

            ThirdPersonCameraRig rig = cameraObject.AddComponent<ThirdPersonCameraRig>();
            SetObjectReference(rig, "target", player);
            SetFloat(rig, "distance", 4.2f);
            SetFloat(rig, "height", 1.6f);
            SetFloat(rig, "sensitivity", 0.12f);
            SetLayerMask(rig, "collisionMask", ~(1 << player.gameObject.layer));

            ThirdPersonPlayerMotor motor = player.GetComponent<ThirdPersonPlayerMotor>();
            SetObjectReference(motor, "cameraTransform", cameraObject.transform);
            return camera;
        }

        private static void CreateTouchUI(GameObject player, Camera camera)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            GameObject canvasObject = new GameObject("Mobile HUD", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject healthBackground = CreateImage("Player Health Background", canvasObject.transform,
                new Vector2(0.17f, 0.91f), new Vector2(0.17f, 0.91f), Vector2.zero,
                new Vector2(300f, 24f), new Color(0.035f, 0.045f, 0.05f, 0.82f));
            GameObject healthFillObject = CreateImage("Player Health Fill", healthBackground.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
                new Color(0.2f, 0.72f, 0.32f, 1f));
            RectTransform healthFillRect = healthFillObject.GetComponent<RectTransform>();
            healthFillRect.offsetMin = new Vector2(3f, 3f);
            healthFillRect.offsetMax = new Vector2(-3f, -3f);
            Image healthFill = healthFillObject.GetComponent<Image>();
            healthFill.type = Image.Type.Filled;
            healthFill.fillMethod = Image.FillMethod.Horizontal;
            healthFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            WildFrontier.UI.PlayerHealthBar healthBar =
                canvasObject.AddComponent<WildFrontier.UI.PlayerHealthBar>();
            healthBar.Initialize(player.GetComponent<WildFrontier.Combat.HealthComponent>(), healthFill);

            GameObject joystick = CreateImage("Movement Joystick", canvasObject.transform,
                new Vector2(0.14f, 0.17f), new Vector2(0.14f, 0.17f), Vector2.zero,
                new Vector2(190f, 190f), new Color(0.08f, 0.1f, 0.12f, 0.45f));
            FloatingJoystick floatingJoystick = joystick.AddComponent<FloatingJoystick>();

            GameObject handle = CreateImage("Joystick Handle", joystick.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(78f, 78f), new Color(0.85f, 0.88f, 0.9f, 0.85f));
            SetObjectReference(floatingJoystick, "background", joystick.GetComponent<RectTransform>());
            SetObjectReference(floatingJoystick, "handle", handle.GetComponent<RectTransform>());

            GameObject lookArea = CreateImage("Camera Look Area", canvasObject.transform,
                new Vector2(0.48f, 0.08f), new Vector2(1f, 1f), Vector2.zero,
                Vector2.zero, new Color(1f, 1f, 1f, 0.015f));
            lookArea.GetComponent<Image>().raycastTarget = true;
            lookArea.AddComponent<MobileLookArea>();

            PlayerMobileInputAdapter adapter = canvasObject.AddComponent<PlayerMobileInputAdapter>();
            SetObjectReference(adapter, "movementJoystick", floatingJoystick);
            SetObjectReference(adapter, "lookArea", lookArea.GetComponent<MobileLookArea>());
            SetObjectReference(adapter, "playerMotor", player.GetComponent<ThirdPersonPlayerMotor>());
            SetObjectReference(adapter, "cameraRig", camera.GetComponent<ThirdPersonCameraRig>());

            GameObject attack = CreateImage("Attack Button", canvasObject.transform,
                new Vector2(0.72f, 0.18f), new Vector2(0.72f, 0.18f), Vector2.zero,
                new Vector2(150f, 110f), new Color(0.62f, 0.16f, 0.12f, 0.88f));
            WildFrontier.InputSystem.PlayerAttackButton attackButton =
                attack.AddComponent<WildFrontier.InputSystem.PlayerAttackButton>();
            attackButton.SetController(player.GetComponent<WildFrontier.Combat.PlayerCombatController>());
            AddButtonLabel(attack.transform, "ATTACK");

            GameObject sprint = CreateImage("Sprint Button", canvasObject.transform,
                new Vector2(0.87f, 0.18f), new Vector2(0.87f, 0.18f), Vector2.zero,
                new Vector2(150f, 110f), new Color(0.12f, 0.42f, 0.24f, 0.78f));
            sprint.AddComponent<SprintHoldButton>();
            SetObjectReference(sprint.GetComponent<SprintHoldButton>(), "inputAdapter", adapter);
            AddButtonLabel(sprint.transform, "SPRINT");
        }

        private static GameObject CreateImage(string name, Transform parent, Vector2 anchorMin,
            Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            Image image = go.GetComponent<Image>();
            image.color = color;
            return go;
        }

        private static void AddButtonLabel(Transform parent, string label)
        {
            GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Text text = textObject.GetComponent<Text>();
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 26;
            text.color = Color.white;
            text.raycastTarget = false;
        }

        private static void CreateBlock(string name, Vector3 position, Vector3 scale)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.position = position;
            block.transform.localScale = scale;
            block.isStatic = true;
        }

        private static void EnsureFolder(string parent, string child)
        {
            string path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(parent, child);
        }

        private static void SetObjectReference(Object target, string propertyName, Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            serialized.FindProperty(propertyName).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Object target, string propertyName, float value)
        {
            SerializedObject serialized = new SerializedObject(target);
            serialized.FindProperty(propertyName).floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetLayerMask(Object target, string propertyName, LayerMask value)
        {
            SerializedObject serialized = new SerializedObject(target);
            serialized.FindProperty(propertyName).intValue = value.value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}