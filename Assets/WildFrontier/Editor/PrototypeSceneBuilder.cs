using System.Collections.Generic;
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
        private static readonly Dictionary<Color, Material> SharedMaterials = new Dictionary<Color, Material>();

        [MenuItem("Wild Frontier/Build First Playable Test Scene")]
        public static void Build()
        {
            ClearSharedMaterials();
            CreateNetworkPlayerPrefab();
            EnsureFolder("Assets/WildFrontier", "Scenes");
            EnsureFolder(SceneFolder, "Generated");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateWorld();
            CreatePostApocalypticAtmosphere();
            CreateWildernessCover();
            CreateDistantMountainSilhouettes();
            CreateAbandonedWreckageAndRoadDebris();
            CreateMalagasyLandmarks();
            CreateMalagasyMarketAndLivestock();
            CreateMalagasyRoadsAndTerraces();
            CreateMadagascarHighlandLandscapeExpansion();
            CreateTransportVehicles();
            CreateOuterWilds();
            CreateFarFrontierRegions();
            CreateRegionalClimateZones();
            CreateFrontierWildlife();
            CreateMysteryArtifacts();
            CreateDefenseSupplyCaches();
            CreateExpeditionLootCaches();
            CreateExpeditionStockpile();
            CreateSurvivalPickups();
            CreateFortressLife();
            CreateEmergencyShelterMarkers();
            CreateSurvivalRestShelter();
            CreateFortressApproachBarricades();
            CreateFortressWatchtowers();
            CreateGrandFortressOuterWorks();
            CreateInnerCitadelAndFortressDistricts();
            CreateFortressFoothillRiceTerraces();
            CreateFortressGarrisonAndWaterworks();
            CreateFortressPerimeterPatrolAndMedicalQuarter();
            Light fortressAlarmLight = CreateFortressAlarm();
            GameObject player = CreatePlayer();
            WildFrontier.Combat.PlayerRespawnController respawnController =
                player.GetComponent<WildFrontier.Combat.PlayerRespawnController>();
            if (respawnController != null)
                respawnController.ConfigureSafeRespawnPoint(
                    new Vector3(-70f, 0f, 15f), Quaternion.Euler(0f, 0f, 0f));
            WildFrontier.World.FrontierAtmosphereController atmosphere =
                player.AddComponent<WildFrontier.World.FrontierAtmosphereController>();
            GameObject worldSunObject = GameObject.Find("Sun Light");
            GameObject worldWindObject = GameObject.Find("Wilderness Wind - Ambient");
            atmosphere.Configure(
                worldSunObject != null ? worldSunObject.GetComponent<Light>() : null,
                worldWindObject != null ? worldWindObject.GetComponent<WindZone>() : null,
                player.transform);
            WildFrontier.World.FrontierSkyAndBirdsController skyAndBirds =
                player.AddComponent<WildFrontier.World.FrontierSkyAndBirdsController>();
            skyAndBirds.Configure(player.transform);
            WildFrontier.World.FortressGateController gateController =
                player.AddComponent<WildFrontier.World.FortressGateController>();
            GameObject leftGatePivot = GameObject.Find("Fortress Gate Left Leaf Pivot");
            GameObject rightGatePivot = GameObject.Find("Fortress Gate Right Leaf Pivot");
            gateController.Configure(leftGatePivot.transform, rightGatePivot.transform,
                leftGatePivot.GetComponentInChildren<WildFrontier.World.FortressDefenseStructure>(),
                rightGatePivot.GetComponentInChildren<WildFrontier.World.FortressDefenseStructure>());
            WildFrontier.World.FortressSiegeManager siegeManager =
                player.AddComponent<WildFrontier.World.FortressSiegeManager>();
            siegeManager.Configure(fortressAlarmLight, new Vector3(0f, 0f, 38f), 32f,
                new Vector3(-1f, 0f, 37f), new Vector3(10f, 0f, 43f));
            WildFrontier.World.FortressSiegeWaveDirector waveDirector =
                player.AddComponent<WildFrontier.World.FortressSiegeWaveDirector>();
            waveDirector.Configure(new Vector3(0f, 0f, 38f), 26f, 16, 22f, 28f);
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
            CreateEnemy(player.transform, "Éclaireur de flanc", new Vector3(-22f, 0f, 30f),
                0.9f, 0.82f, new Color(0.28f, 0.38f, 0.24f),
                58f, 38f, 2.2f, 4.4f, 8f, 0.9f, 1.45f, 5f, 115f,
                BasicEnemyAI.CombatStyle.Agile, 0.06f);
            CreateEnemy(player.transform, "Pillard de flanc", new Vector3(22f, 0f, 30f),
                1.04f, 1.02f, new Color(0.48f, 0.17f, 0.13f),
                112f, 34f, 1.6f, 3.2f, 15f, 1.35f, 1.85f, 5f, 125f,
                BasicEnemyAI.CombatStyle.Balanced, 0.2f);

            // Remote points of interest carry their own small patrol risks near valuable caches.
            CreateEnemy(player.transform, "Sentinelle de la forêt", new Vector3(-98f, 0f, 61f),
                0.92f, 0.9f, new Color(0.25f, 0.34f, 0.20f),
                72f, 28f, 1.7f, 3.0f, 9f, 1.2f, 1.7f, 5f, 110f,
                BasicEnemyAI.CombatStyle.Agile, 0.12f);
            CreateEnemy(player.transform, "Garde du dépôt militaire", new Vector3(123f, 0f, 63f),
                1.02f, 1f, new Color(0.30f, 0.31f, 0.25f),
                105f, 30f, 1.4f, 2.8f, 13f, 1.5f, 1.8f, 4f, 120f,
                BasicEnemyAI.CombatStyle.Balanced, 0.2f);
            CreateEnemy(player.transform, "Pillard de l'aéroport", new Vector3(116f, 0f, -81f),
                1.08f, 1.02f, new Color(0.42f, 0.19f, 0.13f),
                118f, 32f, 1.5f, 3.0f, 15f, 1.6f, 1.9f, 5f, 125f,
                BasicEnemyAI.CombatStyle.Balanced, 0.22f);
            CreateEnemy(player.transform, "Guetteur du désert", new Vector3(91f, 0f, 98f),
                0.88f, 0.84f, new Color(0.48f, 0.36f, 0.20f),
                64f, 34f, 2.0f, 3.6f, 8f, 1.0f, 1.5f, 6f, 105f,
                BasicEnemyAI.CombatStyle.Agile, 0.1f);

            // Remote exploration sectors have small, localized patrols guarding relics and supplies.
            CreateEnemy(player.transform, "Gardien de la grotte", new Vector3(-171f, 0f, -132f),
                1.08f, 1.02f, new Color(0.28f, 0.25f, 0.21f),
                112f, 24f, 1.35f, 2.8f, 14f, 1.45f, 1.8f, 5f, 115f,
                BasicEnemyAI.CombatStyle.Balanced, 0.24f);
            CreateEnemy(player.transform, "Pillard du village oublié", new Vector3(180f, 0f, 113f),
                1.02f, 1f, new Color(0.42f, 0.18f, 0.13f),
                96f, 30f, 1.55f, 3.1f, 12f, 1.35f, 1.8f, 6f, 120f,
                BasicEnemyAI.CombatStyle.Balanced, 0.18f);
            CreateEnemy(player.transform, "Éclaireur de la cascade", new Vector3(91f, 0f, 72f),
                0.9f, 0.86f, new Color(0.25f, 0.34f, 0.24f),
                68f, 28f, 2.1f, 3.8f, 9f, 1.0f, 1.55f, 5f, 110f,
                BasicEnemyAI.CombatStyle.Agile, 0.08f);

            // Folklore-inspired wildlife: Malagasy legends and foreign folklore coexist in the same ecosystem.
            CreateMythicEnemy(player.transform, "Bibiolona", WildFrontier.Creatures.MythicCreatureKind.Bibiolona,
                WildFrontier.Creatures.CreatureOrigin.MalagasyLegend, new Vector3(-142f, 0f, 112f),
                1.12f, 1.12f, new Color(0.30f, 0.20f, 0.16f), 155f, 36f, 1.8f, 4.6f, 19f, 1.5f, 2.0f, 7f, 145f,
                BasicEnemyAI.CombatStyle.Agile, 0.22f, 3,
                "Créature légendaire mi-humaine, mi-cheval, aperçue dans les hautes herbes.",
                "Évitez sa charge frontale et attaquez pendant sa récupération.");
            CreateMythicEnemy(player.transform, "Kelibetratra", WildFrontier.Creatures.MythicCreatureKind.Kelibetratra,
                WildFrontier.Creatures.CreatureOrigin.MalagasyLegend, new Vector3(64f, 0f, 154f),
                0.78f, 1.02f, new Color(0.26f, 0.20f, 0.16f), 88f, 24f, 2.0f, 4.0f, 14f, 1.1f, 1.5f, 5f, 125f,
                BasicEnemyAI.CombatStyle.Agile, 0.12f, 2,
                "Petit ogre mythique, nerveux et agressif, qui se dissimule près des ruines.",
                "Surveillez les côtés : il cherche à contourner sa cible.");
            CreateMythicEnemy(player.transform, "Rapeto", WildFrontier.Creatures.MythicCreatureKind.Rapeto,
                WildFrontier.Creatures.CreatureOrigin.MalagasyLegend, new Vector3(-184f, 0f, 176f),
                1.48f, 1.28f, new Color(0.34f, 0.27f, 0.20f), 310f, 42f, 1.0f, 2.8f, 31f, 2.0f, 2.6f, 8f, 155f,
                BasicEnemyAI.CombatStyle.Heavy, 0.82f, 4,
                "Géant des récits malgaches, capable de dominer les sentiers isolés.",
                "Ses coups sont puissants mais lents : esquivez au signal d'attaque.");
            CreateMythicEnemy(player.transform, "Kalanoro", WildFrontier.Creatures.MythicCreatureKind.Kalanoro,
                WildFrontier.Creatures.CreatureOrigin.MalagasyLegend, new Vector3(-132f, 0f, -188f),
                0.68f, 0.78f, new Color(0.22f, 0.28f, 0.18f), 72f, 30f, 2.4f, 4.8f, 10f, 0.9f, 1.25f, 4f, 100f,
                BasicEnemyAI.CombatStyle.Agile, 0.05f, 2,
                "Petit être sauvage des traditions orales, difficile à repérer dans les sous-bois.",
                "Éclairez les abords et ne le laissez pas vous encercler.");
            CreateMythicEnemy(player.transform, "Loup-garou", WildFrontier.Creatures.MythicCreatureKind.Werewolf,
                WildFrontier.Creatures.CreatureOrigin.ForeignFolklore, new Vector3(202f, 0f, -148f),
                1.16f, 0.96f, new Color(0.22f, 0.24f, 0.25f), 175f, 40f, 2.0f, 5.2f, 22f, 1.35f, 1.9f, 7f, 150f,
                BasicEnemyAI.CombatStyle.Agile, 0.16f, 3,
                "Prédateur humanoïde inspiré des légendes européennes de métamorphose.",
                "Il accélère sur les longues distances : cassez sa poursuite avec le terrain.");
            CreateMythicEnemy(player.transform, "Spectre des bois", WildFrontier.Creatures.MythicCreatureKind.ForestWraith,
                WildFrontier.Creatures.CreatureOrigin.ForeignFolklore, new Vector3(-224f, 0f, 18f),
                1.08f, 0.84f, new Color(0.18f, 0.29f, 0.27f), 118f, 32f, 1.7f, 3.7f, 16f, 1.8f, 1.7f, 6f, 165f,
                BasicEnemyAI.CombatStyle.Balanced, 0.32f, 3,
                "Présence errante inspirée des récits européens de revenants et d'esprits forestiers.",
                "Gardez vos distances et interrompez son approche avant le contact.");
            CreateMythicEnemy(player.transform, "Gargouille éveillée", WildFrontier.Creatures.MythicCreatureKind.Gargoyle,
                WildFrontier.Creatures.CreatureOrigin.ForeignFolklore, new Vector3(158f, 0f, 192f),
                1.28f, 1.18f, new Color(0.31f, 0.32f, 0.30f), 235f, 34f, 1.2f, 3.0f, 25f, 1.8f, 2.2f, 7f, 135f,
                BasicEnemyAI.CombatStyle.Heavy, 0.62f, 4,
                "Sentinelle de pierre animée, inspirée des gargouilles des légendes européennes.",
                "Ses ailes annoncent une attaque lourde : esquivez avant son impact.");

            Camera camera = CreateCamera(player.transform);
            CreateTouchUI(player, camera);

            Selection.activeGameObject = player;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            RegisterSceneForBuild();
            AssetDatabase.SaveAssets();
            Debug.Log("Wild Frontier prototype scene created at " + ScenePath);
        }

        private static void RegisterSceneForBuild()
        {
            EditorBuildSettingsScene[] existing = EditorBuildSettings.scenes;
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i].path == ScenePath)
                {
                    // Recreate the entry so Unity refreshes its GUID after scene generation.
                    existing[i] = new EditorBuildSettingsScene(ScenePath, true);
                    EditorBuildSettings.scenes = existing;
                    return;
                }
            }

            EditorBuildSettingsScene[] updated = new EditorBuildSettingsScene[existing.Length + 1];
            for (int i = 0; i < existing.Length; i++)
                updated[i] = existing[i];
            updated[existing.Length] = new EditorBuildSettingsScene(ScenePath, true);
            EditorBuildSettings.scenes = updated;
        }


        private static void CreateSurvivalRestShelter()
        {
            // A modest starter shelter: useful for recovery, but deliberately open and exposed.
            GameObject shelter = new GameObject("Survival Shelter - Riverside Rest");
            shelter.transform.position = new Vector3(7f, 0f, -8f);

            Material wood = CreateEnemyMaterial(new Color(0.24f, 0.16f, 0.10f));
            Material thatch = CreateEnemyMaterial(new Color(0.42f, 0.34f, 0.20f));
            Material stone = CreateEnemyMaterial(new Color(0.25f, 0.25f, 0.22f));

            CreateBodyPart("Shelter Post A", PrimitiveType.Cylinder, shelter.transform,
                new Vector3(-1.5f, 1.25f, -1.2f), new Vector3(0.12f, 1.25f, 0.12f), wood);
            CreateBodyPart("Shelter Post B", PrimitiveType.Cylinder, shelter.transform,
                new Vector3(1.5f, 1.25f, -1.2f), new Vector3(0.12f, 1.25f, 0.12f), wood);
            CreateBodyPart("Shelter Post C", PrimitiveType.Cylinder, shelter.transform,
                new Vector3(-1.5f, 1.25f, 1.2f), new Vector3(0.12f, 1.25f, 0.12f), wood);
            CreateBodyPart("Shelter Post D", PrimitiveType.Cylinder, shelter.transform,
                new Vector3(1.5f, 1.25f, 1.2f), new Vector3(0.12f, 1.25f, 0.12f), wood);
            CreateBodyPart("Shelter Roof", PrimitiveType.Cube, shelter.transform,
                new Vector3(0f, 2.55f, 0f), new Vector3(3.6f, 0.18f, 3.1f), thatch);
            CreateBodyPart("Cold Firepit", PrimitiveType.Cylinder, shelter.transform,
                new Vector3(0f, 0.12f, 0f), new Vector3(0.65f, 0.12f, 0.65f), stone);

            GameObject recoveryZone = new GameObject("Rest Recovery Zone");
            recoveryZone.transform.SetParent(shelter.transform, false);
            recoveryZone.transform.localPosition = new Vector3(0f, 1f, 0f);
            BoxCollider trigger = recoveryZone.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(3.2f, 2.4f, 2.8f);
            recoveryZone.AddComponent<WildFrontier.Survival.SurvivalShelterZone>();
        }

        private static void CreateTransportVehicles()
        {
            CreateTransport("Horse - Chestnut", WildFrontier.World.TransportType.Horse,
                new Vector3(-13f, 0.15f, -11f), 28f);
            CreateTransport("Horse Cart - Village Supply", WildFrontier.World.TransportType.HorseCart,
                new Vector3(20f, 0.15f, -16f), -18f);
            CreateTransport("Horse Plough - Rice Terrace", WildFrontier.World.TransportType.Plough,
                new Vector3(-31f, 0.15f, 24f), 135f);
            CreateTransport("Abandoned Utility Car", WildFrontier.World.TransportType.Car,
                new Vector3(31f, 0.15f, 19f), -35f);
            CreateTransport("Trail Motorcycle", WildFrontier.World.TransportType.Motorcycle,
                new Vector3(-23f, 0.15f, 18f), 72f);
        }

        private static void CreateTransport(string objectName, WildFrontier.World.TransportType type,
            Vector3 position, float yaw)
        {
            GameObject transport = new GameObject(objectName);
            transport.transform.position = position;
            transport.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            WildFrontier.World.RideableTransportController controller =
                transport.AddComponent<WildFrontier.World.RideableTransportController>();
            controller.Configure(type);
            transport.AddComponent<Rigidbody>();
            transport.AddComponent<BoxCollider>();
        }

        private static void CreateWorld()
        {
            Mesh terrainMesh = BuildWildernessTerrainMesh();
            const string terrainMeshPath = SceneFolder + "/WildernessTerrain.asset";
            if (AssetDatabase.LoadAssetAtPath<Mesh>(terrainMeshPath) != null)
                AssetDatabase.DeleteAsset(terrainMeshPath);
            AssetDatabase.CreateAsset(terrainMesh, terrainMeshPath);

            GameObject ground = new GameObject("Open World Terrain - 600m x 600m");
            ground.transform.position = Vector3.zero;
            ground.AddComponent<MeshFilter>().sharedMesh = terrainMesh;
            ground.AddComponent<MeshRenderer>().sharedMaterial = CreateTerrainSurfaceMaterial();
            ground.AddComponent<MeshCollider>().sharedMesh = terrainMesh;
            ground.isStatic = true;

            CreateBlock("North Boundary", new Vector3(0f, 2f, 301f), new Vector3(604f, 4f, 2f));
            CreateBlock("South Boundary", new Vector3(0f, 2f, -301f), new Vector3(604f, 4f, 2f));
            CreateBlock("East Boundary", new Vector3(301f, 2f, 0f), new Vector3(2f, 4f, 604f));
            CreateBlock("West Boundary", new Vector3(-301f, 2f, 0f), new Vector3(2f, 4f, 604f));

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

        private static Material CreateTerrainSurfaceMaterial()
        {
            const int resolution = 512;
            const string texturePath = SceneFolder + "/WildernessGroundTexture.asset";
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (texture == null)
            {
                texture = new Texture2D(resolution, resolution, TextureFormat.RGB24, true, false);
                texture.name = "Wilderness Ground - Natural Earth";
                texture.wrapMode = TextureWrapMode.Repeat;
                texture.filterMode = FilterMode.Trilinear;
                texture.anisoLevel = 8;
                Color[] pixels = new Color[resolution * resolution];
                for (int y = 0; y < resolution; y++)
                {
                    for (int x = 0; x < resolution; x++)
                    {
                        float u = (float)x / resolution;
                        float v = (float)y / resolution;
                        float broad = Mathf.PerlinNoise(u * 7.5f + 13.2f, v * 7.5f + 4.8f);
                        float medium = Mathf.PerlinNoise(u * 19f + 31f, v * 19f + 17f);
                        float value = Mathf.Clamp01(0.68f + (broad - 0.5f) * 0.22f +
                            (medium - 0.5f) * 0.07f);
                        Color earth = Color.Lerp(new Color(0.20f, 0.245f, 0.15f),
                            new Color(0.39f, 0.37f, 0.25f), value);
                        pixels[y * resolution + x] = earth;
                    }
                }
                texture.SetPixels(pixels);
                texture.Apply(true, false);
                AssetDatabase.CreateAsset(texture, texturePath);
            }

            Material material = CreateEnemyMaterial(new Color(0.88f, 0.88f, 0.88f));
            if (material.HasProperty("_MainTex"))
                material.SetTexture("_MainTex", texture);
            if (material.HasProperty("_Glossiness"))
                material.SetFloat("_Glossiness", 0.08f);
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", 0.08f);
            material.mainTextureScale = new Vector2(18f, 18f);
            return material;
        }

        private static void CreatePostApocalypticAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.42f, 0.46f, 0.39f);
            // Reduce haze so distant world details remain readable.
            RenderSettings.fogDensity = 0.00072f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.39f, 0.42f, 0.36f);

            GameObject windObject = new GameObject("Wilderness Wind - Ambient");
            WindZone wind = windObject.AddComponent<WindZone>();
            wind.mode = WindZoneMode.Directional;
            wind.windMain = 0.22f;
            wind.windTurbulence = 0.18f;
            wind.windPulseMagnitude = 0.12f;
            wind.windPulseFrequency = 0.08f;
            windObject.transform.rotation = Quaternion.Euler(0f, 28f, 0f);

            Light[] lights = Object.FindObjectsOfType<Light>();
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Directional)
                {
                    lights[i].shadows = LightShadows.Soft;
                    lights[i].shadowStrength = 0.72f;
                    lights[i].shadowResolution = LightShadowResolution.Medium;
                }
            }
        }

        private static void CreateWildernessCover()
        {
            Material bark = CreateEnemyMaterial(new Color(0.20f, 0.15f, 0.10f));
            Material foliageDark = CreateEnemyMaterial(new Color(0.12f, 0.22f, 0.13f));
            Material foliageMid = CreateEnemyMaterial(new Color(0.17f, 0.28f, 0.16f));
            Material foliageDry = CreateEnemyMaterial(new Color(0.29f, 0.31f, 0.17f));
            Material rock = CreateEnemyMaterial(new Color(0.28f, 0.29f, 0.26f));
            System.Random random = new System.Random(271206);

            // Multi-volume crowns and angled branches break the old single-sphere tree silhouette.
            // Decorative foliage has no colliders; only trunks and rocks remain solid.
            for (int i = 0; i < 46; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float radius = 66f + (float)random.NextDouble() * 72f;
                Vector3 position = new Vector3(Mathf.Cos(angle) * radius, 0f,
                    Mathf.Sin(angle) * radius);
                float height = 3.0f + (float)random.NextDouble() * 2.2f;
                float canopyWidth = 1.5f + (float)random.NextDouble() * 1.1f;

                GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Wilderness Tree Trunk";
                trunk.transform.position = position + Vector3.up * (height * 0.34f);
                trunk.transform.localScale = new Vector3(0.28f, height * 0.34f, 0.28f);
                trunk.GetComponent<Renderer>().sharedMaterial = bark;
                trunk.isStatic = true;

                Vector3 crownCenter = position + Vector3.up * (height * 0.78f);
                Material crownMaterial = i % 5 == 0 ? foliageDry :
                    (i % 2 == 0 ? foliageDark : foliageMid);

                GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Wilderness Tree Crown";
                crown.transform.position = crownCenter;
                crown.transform.localScale = new Vector3(canopyWidth, height * 0.48f, canopyWidth);
                crown.GetComponent<Renderer>().sharedMaterial = crownMaterial;
                Object.DestroyImmediate(crown.GetComponent<Collider>());
                crown.isStatic = true;

                for (int cluster = 0; cluster < 2; cluster++)
                {
                    float side = cluster == 0 ? -1f : 1f;
                    GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    foliage.name = "Wilderness Tree Crown Cluster";
                    foliage.transform.position = crownCenter +
                        new Vector3(side * canopyWidth * 0.43f, -height * 0.035f,
                            (float)random.NextDouble() * 0.42f - 0.21f);
                    foliage.transform.localScale = new Vector3(canopyWidth * 0.66f,
                        height * 0.34f, canopyWidth * 0.7f);
                    foliage.transform.rotation = Quaternion.Euler(
                        (float)random.NextDouble() * 18f,
                        (float)random.NextDouble() * 360f,
                        side * (8f + (float)random.NextDouble() * 12f));
                    foliage.GetComponent<Renderer>().sharedMaterial =
                        cluster == 0 ? crownMaterial : (i % 3 == 0 ? foliageMid : foliageDark);
                    Object.DestroyImmediate(foliage.GetComponent<Collider>());
                    foliage.isStatic = true;
                }

                for (int branch = 0; branch < 2; branch++)
                {
                    float side = branch == 0 ? -1f : 1f;
                    Vector3 direction = new Vector3(side * 0.72f, 0.48f, 
                        (float)random.NextDouble() * 0.3f - 0.15f).normalized;
                    float branchLength = 0.85f + (float)random.NextDouble() * 0.35f;
                    Vector3 startPoint = position + Vector3.up * (height * 0.53f);
                    GameObject limb = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    limb.name = "Wilderness Tree Branch";
                    limb.transform.position = startPoint + direction * (branchLength * 0.5f);
                    limb.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
                    limb.transform.localScale = new Vector3(0.105f, branchLength * 0.5f, 0.105f);
                    limb.GetComponent<Renderer>().sharedMaterial = bark;
                    Object.DestroyImmediate(limb.GetComponent<Collider>());
                    limb.isStatic = true;
                }

                if (i % 3 == 0)
                {
                    CreateWeatheredRock("Weathered Wilderness Boulder",
                        position + new Vector3(1.8f, 0.1f, 1.2f),
                        new Vector3(1.6f, 1.25f, 1.45f), 920 + i, rock);
                }
            }

            for (int i = 0; i < 24; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float radius = 58f + (float)random.NextDouble() * 82f;
                GameObject scrub = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                scrub.name = "Dry Scrub Cover";
                scrub.transform.position = new Vector3(Mathf.Cos(angle) * radius, 0.38f,
                    Mathf.Sin(angle) * radius);
                scrub.transform.localScale = new Vector3(1.2f, 0.7f, 1.0f);
                scrub.transform.rotation = Quaternion.Euler(0f,
                    (float)random.NextDouble() * 360f, (float)random.NextDouble() * 9f);
                scrub.GetComponent<Renderer>().sharedMaterial = i % 3 == 0 ? foliageMid : foliageDry;
                Object.DestroyImmediate(scrub.GetComponent<Collider>());
                scrub.isStatic = true;
            }
        }

        private static void CreateDistantMountainSilhouettes()
        {
            Material mountainNear = CreateEnemyMaterial(new Color(0.20f, 0.25f, 0.22f));
            Material mountainFar = CreateEnemyMaterial(new Color(0.27f, 0.30f, 0.27f));

            for (int i = 0; i < 16; i++)
            {
                float angle = (float)i / 16f * Mathf.PI * 2f;
                float radius = 344f + (i % 3) * 7f;
                float height = 20f + (i % 5) * 4.5f;
                float width = 22f + (i % 4) * 7f;
                float depth = 17f + (i % 3) * 5f;

                GameObject ridge = new GameObject("Distant Jagged Mountain Ridge");
                ridge.transform.position = new Vector3(Mathf.Cos(angle) * radius,
                    0f, Mathf.Sin(angle) * radius);
                ridge.transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
                Mesh mesh = GetOrCreateGeneratedMesh("MountainRidge_" + i,
                    BuildJaggedRidgeMesh(width, height, depth, 710 + i));
                ridge.AddComponent<MeshFilter>().sharedMesh = mesh;
                ridge.AddComponent<MeshRenderer>().sharedMaterial =
                    i % 4 == 0 ? mountainFar : mountainNear;
                ridge.isStatic = true;
            }
        }

        private static Mesh GetOrCreateGeneratedMesh(string assetName, Mesh generated)
        {
            string assetPath = SceneFolder + "/Generated/" + assetName + ".asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
            if (existing != null)
            {
                Object.DestroyImmediate(generated);
                return existing;
            }

            AssetDatabase.CreateAsset(generated, assetPath);
            return generated;
        }

        private static Mesh BuildJaggedRidgeMesh(float width, float height, float depth, int seed)
        {
            const int peaks = 7;
            System.Random random = new System.Random(seed);
            Vector3[] perimeter = new Vector3[peaks + 2];
            perimeter[0] = new Vector3(-width * 0.5f, 0f, -depth * 0.5f);
            for (int i = 0; i < peaks; i++)
            {
                float x = Mathf.Lerp(-width * 0.43f, width * 0.43f, (float)i / (peaks - 1));
                float variation = 0.58f + (float)random.NextDouble() * 0.42f;
                perimeter[i + 1] = new Vector3(x, height * variation, -depth * 0.5f);
            }
            perimeter[perimeter.Length - 1] = new Vector3(width * 0.5f, 0f, -depth * 0.5f);

            Vector3[] vertices = new Vector3[perimeter.Length * 2 + 2];
            int frontCenter = 0;
            int backCenter = perimeter.Length + 1;
            vertices[frontCenter] = new Vector3(0f, height * 0.28f, -depth * 0.5f);
            vertices[backCenter] = new Vector3(0f, height * 0.28f, depth * 0.5f);
            for (int i = 0; i < perimeter.Length; i++)
            {
                vertices[i + 1] = perimeter[i];
                vertices[perimeter.Length + 2 + i] =
                    new Vector3(perimeter[i].x, perimeter[i].y, depth * 0.5f);
            }

            List<int> triangles = new List<int>();
            for (int i = 0; i < perimeter.Length; i++)
            {
                int next = (i + 1) % perimeter.Length;
                triangles.Add(frontCenter);
                triangles.Add(i + 1);
                triangles.Add(next + 1);
                triangles.Add(backCenter);
                triangles.Add(perimeter.Length + 2 + next);
                triangles.Add(perimeter.Length + 2 + i);

                triangles.Add(i + 1);
                triangles.Add(perimeter.Length + 2 + i);
                triangles.Add(perimeter.Length + 2 + next);
                triangles.Add(i + 1);
                triangles.Add(perimeter.Length + 2 + next);
                triangles.Add(next + 1);
            }

            Mesh mesh = new Mesh();
            mesh.name = "Procedural Jagged Mountain";
            mesh.vertices = vertices;
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildWeatheredRockMesh(int seed)
        {
            const int segments = 10;
            System.Random random = new System.Random(seed);
            Vector3[] vertices = new Vector3[segments * 3 + 2];
            vertices[0] = new Vector3(0f, 0.02f, 0f);
            vertices[vertices.Length - 1] = new Vector3(0f, 0.96f, 0f);

            for (int ring = 0; ring < 3; ring++)
            {
                float y = ring == 0 ? 0.16f : (ring == 1 ? 0.58f : 0.82f);
                float ringScale = ring == 0 ? 0.72f : (ring == 1 ? 1f : 0.66f);
                for (int i = 0; i < segments; i++)
                {
                    float angle = (float)i / segments * Mathf.PI * 2f;
                    float irregularity = 0.82f + (float)random.NextDouble() * 0.36f;
                    float verticalOffset = ((float)random.NextDouble() - 0.5f) * 0.12f;
                    vertices[1 + ring * segments + i] = new Vector3(
                        Mathf.Cos(angle) * ringScale * irregularity,
                        y + verticalOffset,
                        Mathf.Sin(angle) * ringScale * irregularity);
                }
            }

            List<int> triangles = new List<int>();
            int top = vertices.Length - 1;
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                int lowerA = 1 + i;
                int lowerB = 1 + next;
                int middleA = 1 + segments + i;
                int middleB = 1 + segments + next;
                int upperA = 1 + segments * 2 + i;
                int upperB = 1 + segments * 2 + next;

                triangles.Add(0); triangles.Add(lowerB); triangles.Add(lowerA);
                triangles.Add(lowerA); triangles.Add(lowerB); triangles.Add(middleB);
                triangles.Add(lowerA); triangles.Add(middleB); triangles.Add(middleA);
                triangles.Add(middleA); triangles.Add(middleB); triangles.Add(upperB);
                triangles.Add(middleA); triangles.Add(upperB); triangles.Add(upperA);
                triangles.Add(upperA); triangles.Add(upperB); triangles.Add(top);
            }

            Mesh mesh = new Mesh();
            mesh.name = "Procedural Weathered Rock";
            mesh.vertices = vertices;
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static GameObject CreateWeatheredRock(string name, Vector3 position,
            Vector3 scale, int seed, Material material)
        {
            GameObject rock = new GameObject(name);
            rock.transform.position = position;
            rock.transform.localScale = scale;
            rock.transform.rotation = Quaternion.Euler(seed % 13, seed * 17 % 360, seed % 9);
            Mesh rockMesh = GetOrCreateGeneratedMesh("WeatheredRock_" + seed,
                BuildWeatheredRockMesh(seed));
            rock.AddComponent<MeshFilter>().sharedMesh = rockMesh;
            rock.AddComponent<MeshRenderer>().sharedMaterial = material;
            rock.AddComponent<MeshCollider>().sharedMesh = rockMesh;
            rock.isStatic = true;
            return rock;
        }

        private static void CreateAbandonedWreckageAndRoadDebris()
        {
            Material rust = CreateEnemyMaterial(new Color(0.29f, 0.16f, 0.10f));
            Material fadedPaint = CreateEnemyMaterial(new Color(0.27f, 0.30f, 0.25f));
            Material rubber = CreateEnemyMaterial(new Color(0.055f, 0.06f, 0.055f));
            Material concrete = CreateEnemyMaterial(new Color(0.31f, 0.31f, 0.28f));

            Vector3[] wreckPositions =
            {
                new Vector3(-82f, 0f, 74f),
                new Vector3(112f, 0f, 52f),
                new Vector3(91f, 0f, -103f),
                new Vector3(-119f, 0f, -42f)
            };

            for (int i = 0; i < wreckPositions.Length; i++)
            {
                Transform wreck = new GameObject("Abandoned Military Transport Wreck " + (i + 1)).transform;
                wreck.position = wreckPositions[i];
                wreck.rotation = Quaternion.Euler(0f, 17f + i * 61f, 0f);

                GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chassis.name = "Collapsed Vehicle Chassis";
                chassis.transform.SetParent(wreck, false);
                chassis.transform.localPosition = new Vector3(0f, 0.85f, 0f);
                chassis.transform.localScale = new Vector3(2.4f, 0.72f, 4.1f);
                chassis.transform.localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? 5f : -7f);
                chassis.GetComponent<Renderer>().sharedMaterial = i % 2 == 0 ? rust : fadedPaint;
                chassis.isStatic = true;

                GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cabin.name = "Broken Vehicle Cabin";
                cabin.transform.SetParent(wreck, false);
                cabin.transform.localPosition = new Vector3(0f, 1.55f, -0.45f);
                cabin.transform.localScale = new Vector3(1.85f, 1.15f, 1.65f);
                cabin.transform.localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? -9f : 6f);
                cabin.GetComponent<Renderer>().sharedMaterial = fadedPaint;
                cabin.isStatic = true;

                for (int wheel = 0; wheel < 4; wheel++)
                {
                    GameObject tire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    tire.name = "Flat Wreck Tire";
                    tire.transform.SetParent(wreck, false);
                    tire.transform.localPosition = new Vector3(wheel < 2 ? -1.18f : 1.18f,
                        0.48f, wheel % 2 == 0 ? -1.25f : 1.35f);
                    tire.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    tire.transform.localScale = new Vector3(0.72f, 0.22f, 0.72f);
                    tire.GetComponent<Renderer>().sharedMaterial = rubber;
                    tire.isStatic = true;
                }

                GameObject brokenPanel = GameObject.CreatePrimitive(PrimitiveType.Cube);
                brokenPanel.name = "Detached Wreck Panel";
                brokenPanel.transform.SetParent(wreck, false);
                brokenPanel.transform.localPosition = new Vector3(1.45f, 0.38f, 1.9f);
                brokenPanel.transform.localScale = new Vector3(1.1f, 0.12f, 0.8f);
                brokenPanel.transform.localRotation = Quaternion.Euler(12f, 22f, 31f);
                brokenPanel.GetComponent<Renderer>().sharedMaterial = rust;
                brokenPanel.isStatic = true;
            }

            // Small concrete fragments and damaged road barriers make routes feel abandoned.
            Vector3[] debrisPositions =
            {
                new Vector3(-54f, 0f, 43f), new Vector3(67f, 0f, 81f),
                new Vector3(104f, 0f, -57f), new Vector3(-103f, 0f, -82f),
                new Vector3(34f, 0f, 119f), new Vector3(-132f, 0f, 18f)
            };

            for (int i = 0; i < debrisPositions.Length; i++)
            {
                GameObject slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
                slab.name = "Broken Roadside Concrete Slab";
                slab.transform.position = debrisPositions[i] + Vector3.up * 0.28f;
                slab.transform.localScale = new Vector3(1.8f + (i % 3) * 0.7f,
                    0.45f, 0.9f + (i % 2) * 0.5f);
                slab.transform.rotation = Quaternion.Euler(4f, i * 37f, i % 2 == 0 ? 9f : -13f);
                slab.GetComponent<Renderer>().sharedMaterial = concrete;
                slab.isStatic = true;
            }
        }

        private static Mesh BuildWildernessTerrainMesh()
        {
            const int segments = 180;
            const float worldSize = 600f;
            const float halfSize = worldSize * 0.5f;
            int side = segments + 1;

            Vector3[] vertices = new Vector3[side * side];
            Vector2[] uv = new Vector2[side * side];
            int[] triangles = new int[segments * segments * 6];

            for (int z = 0; z <= segments; z++)
            {
                for (int x = 0; x <= segments; x++)
                {
                    float worldX = -halfSize + (float)x / segments * worldSize;
                    float worldZ = -halfSize + (float)z / segments * worldSize;
                    float distanceFromCenter = new Vector2(worldX, worldZ).magnitude;

                    // Keep the fortress, spawn area and nearby Malagasy landmarks level.
                    float outerBlend = Mathf.SmoothStep(0f, 1f,
                        Mathf.InverseLerp(58f, 92f, distanceFromCenter));
                    float broadNoise = Mathf.PerlinNoise(
                        (worldX + 417f) * 0.018f, (worldZ + 263f) * 0.018f);
                    float detailNoise = Mathf.PerlinNoise(
                        (worldX + 91f) * 0.047f, (worldZ + 719f) * 0.047f);
                    float elevation = ((broadNoise - 0.5f) * 0.72f +
                        (detailNoise - 0.5f) * 0.22f) * outerBlend;

                    int index = z * side + x;
                    vertices[index] = new Vector3(worldX, elevation, worldZ);
                    uv[index] = new Vector2((float)x / segments, (float)z / segments);
                }
            }

            int triangleIndex = 0;
            for (int z = 0; z < segments; z++)
            {
                for (int x = 0; x < segments; x++)
                {
                    int lowerLeft = z * side + x;
                    int upperLeft = lowerLeft + side;
                    int upperRight = upperLeft + 1;
                    int lowerRight = lowerLeft + 1;

                    triangles[triangleIndex++] = lowerLeft;
                    triangles[triangleIndex++] = upperLeft;
                    triangles[triangleIndex++] = upperRight;
                    triangles[triangleIndex++] = lowerLeft;
                    triangles[triangleIndex++] = upperRight;
                    triangles[triangleIndex++] = lowerRight;
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "WILD FRONTIER - Procedural 600m Open World Terrain";
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static GameObject CreatePlayer()
        {
            GameObject player = new GameObject("Player");
            player.transform.position = Vector3.zero;
            player.tag = "Player";
            player.layer = 8; // Dedicated Player layer so camera collision keeps the Default world layer.

            Transform visual = CreateHumanoidVisual(player.transform, 1.8f, 1f,
                new Color(0.12f, 0.34f, 0.62f), new Color(0.78f, 0.58f, 0.42f),
                new Color(0.82f, 0.68f, 0.22f), "Player");
            AttachProceduralMotion(player, visual);

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.38f;
            controller.center = new Vector3(0f, 1f, 0f);
            controller.slopeLimit = 45f;
            controller.stepOffset = 0.3f;

            player.AddComponent<ThirdPersonPlayerMotor>();
            player.AddComponent<WildFrontier.Player.SurvivorDodgeController>();
            player.AddComponent<WildFrontier.Combat.HealthComponent>();
            player.AddComponent<WildFrontier.Survival.PlayerInjuryController>();
            player.AddComponent<WildFrontier.Survival.SurvivalConditionController>();
            player.AddComponent<WildFrontier.Survival.PortableTentController>();
            player.AddComponent<WildFrontier.Survival.PortableCampfireController>();
            player.AddComponent<WildFrontier.Survival.SurvivalExposureController>();
            player.AddComponent<WildFrontier.Survival.SurvivalClothingController>();
            player.AddComponent<WildFrontier.Survival.SurvivalInventory>();
            player.AddComponent<WildFrontier.Survival.SurvivalNeedsController>();
            player.AddComponent<WildFrontier.Options.GameOptionsController>();
            player.AddComponent<WildFrontier.Performance.AndroidPerformanceGuard>();
            player.AddComponent<WildFrontier.Combat.PlayerCombatController>();
            player.AddComponent<WildFrontier.Combat.PlayerRespawnController>();
            player.AddComponent<WildFrontier.Companions.SquadCommandController>();
            player.AddComponent<WildFrontier.World.WorldInteractionController>();
            player.AddComponent<WildFrontier.Exploration.ExpeditionMissionTracker>();
            player.AddComponent<WildFrontier.World.FortressQuestManager>();
            player.AddComponent<WildFrontier.World.FortressDefenseManager>();
            player.AddComponent<WildFrontier.World.LocalGameSaveManager>();
            player.AddComponent<WildFrontier.Networking.NetworkSessionController>();
            player.AddComponent<WildFrontier.Networking.NetworkLocalPlayerBridge>();
            return player;
        }

        private static void CreateNetworkPlayerPrefab()
        {
            const string resourcesFolder = "Assets/Resources";
            const string prefabPath = resourcesFolder + "/WildFrontierNetworkPlayer.prefab";
            if (!AssetDatabase.IsValidFolder(resourcesFolder))
                AssetDatabase.CreateFolder("Assets", "Resources");

            GameObject avatar = new GameObject("Wild Frontier Network Player");
            Transform visual = CreateHumanoidVisual(avatar.transform, 1.8f, 1f,
                new Color(0.16f, 0.39f, 0.34f), new Color(0.67f, 0.48f, 0.35f),
                new Color(0.35f, 0.34f, 0.25f), "Remote Survivor");
            AttachProceduralMotion(avatar, visual);

            Collider[] colliders = avatar.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
                Object.DestroyImmediate(colliders[i]);

            // Prefab materials must be persistent assets; transient editor materials
            // would otherwise be lost when the scene builder clears its material cache.
            Renderer[] renderers = avatar.GetComponentsInChildren<Renderer>(true);
            System.Collections.Generic.Dictionary<Material, Material> savedMaterials =
                new System.Collections.Generic.Dictionary<Material, Material>();
            int materialIndex = 0;
            for (int i = 0; i < renderers.Length; i++)
            {
                Material material = renderers[i].sharedMaterial;
                if (material == null) continue;
                if (savedMaterials.TryGetValue(material, out Material persistentMaterial))
                {
                    renderers[i].sharedMaterial = persistentMaterial;
                    continue;
                }

                string materialPath = resourcesFolder + "/WF_NetworkAvatar_Material_" +
                    materialIndex.ToString("00") + ".mat";
                Material existing = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                if (existing == null)
                {
                    AssetDatabase.CreateAsset(material, materialPath);
                    persistentMaterial = material;
                }
                else
                {
                    persistentMaterial = existing;
                    Object.DestroyImmediate(material);
                }
                savedMaterials.Add(material, persistentMaterial);
                renderers[i].sharedMaterial = persistentMaterial;
                materialIndex++;
            }
            SharedMaterials.Clear();

            avatar.AddComponent<Unity.Netcode.NetworkObject>();
            avatar.AddComponent<WildFrontier.Networking.ClientNetworkTransform>();
            avatar.AddComponent<WildFrontier.Networking.NetworkPlayerAvatar>();
            avatar.AddComponent<WildFrontier.Networking.NetworkPlayerVitals>();
            avatar.AddComponent<WildFrontier.Networking.NetworkPlayerNeeds>();
            PrefabUtility.SaveAsPrefabAsset(avatar, prefabPath);
            Object.DestroyImmediate(avatar);
        }

        private static void CreateCompanions(Transform player)
        {
            CreateCompanion(player, "Compagnon - Gardien", new Vector3(-2f, 0f, -2f),
                new Color(0.12f, 0.48f, 0.58f), 0,
                WildFrontier.Companions.CompanionFollowerAI.CompanionRole.Guardian);
            CreateCompanion(player, "Compagnon - Assaut", new Vector3(2f, 0f, -2f),
                new Color(0.18f, 0.38f, 0.68f), 1,
                WildFrontier.Companions.CompanionFollowerAI.CompanionRole.Assault);
            CreateCompanion(player, "Compagnon - Éclaireur", new Vector3(0f, 0f, -4f),
                new Color(0.22f, 0.55f, 0.42f), 2,
                WildFrontier.Companions.CompanionFollowerAI.CompanionRole.Scout);
        }

        private static void CreateCompanion(Transform player, string companionName,
            Vector3 position, Color color, int slot,
            WildFrontier.Companions.CompanionFollowerAI.CompanionRole role)
        {
            GameObject companion = new GameObject(companionName);
            companion.transform.position = position;

            Transform visual = CreateHumanoidVisual(companion.transform, 1.72f, 0.94f,
                color, new Color(0.72f, 0.52f, 0.38f), new Color(0.32f, 0.34f, 0.38f),
                companionName);
            AttachProceduralMotion(companion, visual);

            CharacterController controller = companion.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.36f;
            controller.center = Vector3.up;
            controller.slopeLimit = 45f;
            controller.stepOffset = 0.3f;

            WildFrontier.Companions.CompanionFollowerAI ai =
                companion.AddComponent<WildFrontier.Companions.CompanionFollowerAI>();
            ai.Configure(player, slot, role);
        }

        private static GameObject CreateEnemy(Transform player, string enemyName, Vector3 position,
            float heightScale, float widthScale, Color enemyColor, float maxHealth,
            float detectionRange, float patrolSpeed, float chaseSpeed, float attackDamage,
            float attackCooldown, float attackRange, float patrolRadius, float fieldOfView,
            BasicEnemyAI.CombatStyle combatStyle, float attackWindup)
        {
            GameObject enemy = new GameObject("Enemy - " + enemyName);
            enemy.transform.position = position;

            Transform visual = CreateHumanoidVisual(enemy.transform, heightScale * 2f, widthScale,
                enemyColor, new Color(0.66f, 0.48f, 0.34f),
                Color.Lerp(enemyColor, Color.black, 0.28f), enemyName);
            AttachProceduralMotion(enemy, visual);

            CharacterController controller = enemy.AddComponent<CharacterController>();
            controller.height = 2f * heightScale;
            controller.radius = 0.42f * widthScale;
            controller.center = Vector3.up * heightScale;
            controller.slopeLimit = 45f;
            controller.stepOffset = Mathf.Min(0.3f, controller.height * 0.2f);

            WildFrontier.Combat.HealthComponent health =
                enemy.AddComponent<WildFrontier.Combat.HealthComponent>();
            health.SetMaxHealth(maxHealth);

            BasicEnemyAI ai = enemy.AddComponent<BasicEnemyAI>();
            SetObjectReference(ai, "target", player);
            ai.Configure(detectionRange, patrolSpeed, chaseSpeed, attackDamage,
                attackCooldown, attackRange, patrolRadius, fieldOfView, combatStyle, attackWindup);
            return enemy;
        }

        private static void CreateMythicEnemy(Transform player, string displayName,
            WildFrontier.Creatures.MythicCreatureKind kind, WildFrontier.Creatures.CreatureOrigin origin,
            Vector3 position, float heightScale, float widthScale, Color color, float maxHealth,
            float detectionRange, float patrolSpeed, float chaseSpeed, float attackDamage,
            float attackCooldown, float attackRange, float patrolRadius, float fieldOfView,
            BasicEnemyAI.CombatStyle combatStyle, float attackWindup, int threatRank,
            string fieldNote, string tacticalHint)
        {
            GameObject enemy = CreateEnemy(player, displayName, position, heightScale, widthScale,
                color, maxHealth, detectionRange, patrolSpeed, chaseSpeed, attackDamage,
                attackCooldown, attackRange, patrolRadius, fieldOfView, combatStyle, attackWindup);
            WildFrontier.Creatures.MythicCreatureIdentity identity =
                enemy.AddComponent<WildFrontier.Creatures.MythicCreatureIdentity>();
            identity.Configure(kind, origin, displayName, fieldNote, tacticalHint, threatRank);

            Transform visual = enemy.transform.childCount > 0 ? enemy.transform.GetChild(0) : enemy.transform;
            WildFrontier.Creatures.MythicCreatureMotion motion =
                enemy.AddComponent<WildFrontier.Creatures.MythicCreatureMotion>();
            motion.Initialize(kind, visual);
            Material hide = CreateEnemyMaterial(Color.Lerp(color, new Color(0.08f, 0.07f, 0.06f), 0.42f));
            Material accent = CreateEnemyMaterial(Color.Lerp(color, new Color(0.82f, 0.66f, 0.36f), 0.48f));

            if (kind == WildFrontier.Creatures.MythicCreatureKind.Bibiolona)
            {
                GameObject horseBody = CreateBodyPart("Bibiolona Equine Torso", PrimitiveType.Capsule,
                    visual, new Vector3(0f, 0.72f, 0.12f), new Vector3(0.78f, 0.34f, 1.05f), hide);
                horseBody.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                for (int i = 0; i < 4; i++)
                {
                    float x = i < 2 ? -0.42f : 0.42f;
                    float z = i % 2 == 0 ? -0.48f : 0.52f;
                    CreateBodyPart("Bibiolona Hoof " + i, PrimitiveType.Capsule, visual,
                        new Vector3(x, 0.32f, z), new Vector3(0.17f, 0.42f, 0.17f), hide);
                }
                CreateBodyPart("Bibiolona Mane", PrimitiveType.Cylinder, visual,
                    new Vector3(0f, 1.28f, 0.58f), new Vector3(0.22f, 0.62f, 0.22f), accent);
                CreateBodyPart("Bibiolona Tail", PrimitiveType.Cylinder, visual,
                    new Vector3(0f, 0.78f, -0.86f), new Vector3(0.08f, 0.48f, 0.08f), hide);
            }
            else if (kind == WildFrontier.Creatures.MythicCreatureKind.Kelibetratra ||
                     kind == WildFrontier.Creatures.MythicCreatureKind.Kalanoro)
            {
                enemy.transform.localScale = Vector3.one * (kind == WildFrontier.Creatures.MythicCreatureKind.Kalanoro ? 0.78f : 0.88f);
                CreateBodyPart("Creature Brow Ridge", PrimitiveType.Sphere, visual,
                    new Vector3(0f, 1.78f, 0.18f), new Vector3(0.48f, 0.16f, 0.28f), hide);
                CreateBodyPart("Creature Left Fang", PrimitiveType.Cylinder, visual,
                    new Vector3(-0.16f, 1.62f, 0.23f), new Vector3(0.08f, 0.22f, 0.08f), accent);
                CreateBodyPart("Creature Right Fang", PrimitiveType.Cylinder, visual,
                    new Vector3(0.16f, 1.62f, 0.23f), new Vector3(0.08f, 0.22f, 0.08f), accent);
            }
            else if (kind == WildFrontier.Creatures.MythicCreatureKind.Rapeto)
            {
                enemy.transform.localScale = new Vector3(1.12f, 1.28f, 1.12f);
                CreateBodyPart("Rapeto Shoulder Mantle", PrimitiveType.Sphere, visual,
                    new Vector3(0f, 1.25f, -0.04f), new Vector3(1.05f, 0.48f, 0.58f), hide);
                for (int i = 0; i < 3; i++)
                    CreateBodyPart("Rapeto Stone Ridge " + i, PrimitiveType.Cylinder, visual,
                        new Vector3((i - 1) * 0.34f, 1.48f, -0.22f),
                        new Vector3(0.16f, 0.46f, 0.16f), accent);
            }
            else if (kind == WildFrontier.Creatures.MythicCreatureKind.Werewolf)
            {
                CreateBodyPart("Werewolf Muzzle", PrimitiveType.Cube, visual,
                    new Vector3(0f, 1.82f, 0.27f), new Vector3(0.28f, 0.18f, 0.42f), hide);
                for (int i = 0; i < 2; i++)
                    CreateBodyPart("Werewolf Ear " + i, PrimitiveType.Cylinder, visual,
                        new Vector3(i == 0 ? -0.2f : 0.2f, 2.02f, -0.02f),
                        new Vector3(0.12f, 0.32f, 0.12f), hide);
            }
            else if (kind == WildFrontier.Creatures.MythicCreatureKind.ForestWraith)
            {
                CreateBodyPart("Wraith Hood", PrimitiveType.Sphere, visual,
                    new Vector3(0f, 1.92f, -0.04f), new Vector3(0.55f, 0.4f, 0.48f), hide);
                CreateBodyPart("Wraith Face", PrimitiveType.Sphere, visual,
                    new Vector3(0f, 1.82f, 0.2f), new Vector3(0.12f, 0.22f, 0.06f), accent);
                for (int i = 0; i < 3; i++)
                    CreateBodyPart("Wraith Tattered Mantle " + i, PrimitiveType.Cube, visual,
                        new Vector3((i - 1) * 0.28f, 0.55f, -0.22f),
                        new Vector3(0.2f, 0.82f, 0.12f), hide);
            }
            else if (kind == WildFrontier.Creatures.MythicCreatureKind.Gargoyle)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    GameObject wing = CreateBodyPart("Gargoyle Wing", PrimitiveType.Cube, visual,
                        new Vector3(side * 0.62f, 1.28f, -0.12f),
                        new Vector3(0.72f, 0.16f, 0.72f), hide);
                    wing.transform.localRotation = Quaternion.Euler(0f, 0f, side * -28f);
                    CreateBodyPart("Gargoyle Horn", PrimitiveType.Cylinder, visual,
                        new Vector3(side * 0.22f, 2.03f, -0.04f),
                        new Vector3(0.14f, 0.34f, 0.14f), accent);
                }
            }
        }

        private static void AttachProceduralMotion(GameObject actor, Transform visual)
        {
            WildFrontier.Animation.ProceduralLocomotionMotion motion =
                actor.AddComponent<WildFrontier.Animation.ProceduralLocomotionMotion>();
            motion.Initialize(visual);
        }





        private static void CreateMysteryArtifacts()
        {
            // Quiet, unexplained relics are scattered across the wilderness.
            // Some are exposed; others are deliberately obscured by terrain props.
            Material ancientStone = CreateEnemyMaterial(new Color(0.19f, 0.22f, 0.20f));
            Material wornStone = CreateEnemyMaterial(new Color(0.36f, 0.34f, 0.27f));
            Material oxidizedMetal = CreateEnemyMaterial(new Color(0.20f, 0.29f, 0.27f));
            Material fadedBrass = CreateEnemyMaterial(new Color(0.48f, 0.35f, 0.16f));
            Material coldGlass = CreateEnemyMaterial(new Color(0.16f, 0.34f, 0.36f));
            Transform root = transformForWorld();
            GameObject relic;

            // A broken standing stone beside an old road: visible from a distance.
            relic = new GameObject("MYSTERY - Roadside Broken Sentinel");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(-61f, 0f, 34f);
            CreateBodyPart("Sentinel Lower Slab", PrimitiveType.Cube, relic.transform,
                new Vector3(0f, 0.9f, 0f), new Vector3(1.1f, 1.8f, 0.48f), ancientStone);
            GameObject sentinelTop = CreateBodyPart("Sentinel Fallen Crown", PrimitiveType.Cube,
                relic.transform, new Vector3(0.48f, 1.7f, 0.18f),
                new Vector3(0.9f, 0.38f, 0.42f), wornStone);
            sentinelTop.transform.localRotation = Quaternion.Euler(0f, 0f, 31f);
            for (int i = 0; i < 3; i++)
            {
                GameObject cut = CreateBodyPart("Sentinel Carved Groove", PrimitiveType.Cube,
                    relic.transform, new Vector3(-0.12f + i * 0.12f, 1.05f + i * 0.2f, -0.247f),
                    new Vector3(0.045f, 0.12f, 0.018f), fadedBrass);
                cut.transform.localRotation = Quaternion.Euler(0f, 0f, -18f);
            }

            // A half-hidden ring of stones deep beneath the forest canopy.
            relic = new GameObject("MYSTERY - Forest Whisper Circle");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(-111f, 0f, 83f);
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 40f * Mathf.Deg2Rad;
                GameObject stone = CreateBodyPart("Whisper Circle Stone", PrimitiveType.Cube,
                    relic.transform, new Vector3(Mathf.Sin(angle) * 2.2f, 0.28f,
                        Mathf.Cos(angle) * 2.2f), new Vector3(0.48f, 0.55f, 0.38f), ancientStone);
                stone.transform.localRotation = Quaternion.Euler(0f, i * 17f, i % 2 == 0 ? 8f : -7f);
            }
            CreateBodyPart("Whisper Circle Center Token", PrimitiveType.Cylinder, relic.transform,
                new Vector3(0f, 0.12f, 0f), new Vector3(0.42f, 0.12f, 0.42f), coldGlass);

            // An old Malagasy-inspired shrine fragment near the Rova ruins.
            relic = new GameObject("MYSTERY - Highland Ancestral Fragment");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(-43f, 0f, -20f);
            CreateBodyPart("Ancestral Pedestal", PrimitiveType.Cube, relic.transform,
                new Vector3(0f, 0.32f, 0f), new Vector3(1.5f, 0.64f, 1.2f), wornStone);
            CreateBodyPart("Ancestral Upright", PrimitiveType.Cylinder, relic.transform,
                new Vector3(0f, 1.12f, 0f), new Vector3(0.24f, 0.82f, 0.24f), ancientStone);
            CreateBodyPart("Ancestral Crown", PrimitiveType.Sphere, relic.transform,
                new Vector3(0f, 2.02f, 0f), new Vector3(0.42f, 0.42f, 0.42f), fadedBrass);
            CreateBodyPart("Ancestral Offering Bowl", PrimitiveType.Cylinder, relic.transform,
                new Vector3(1.05f, 0.24f, 0.42f), new Vector3(0.42f, 0.16f, 0.42f), oxidizedMetal);

            // A sealed container tucked into the collapsed airport hangar.
            relic = new GameObject("MYSTERY - Airport Sealed Case");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(119f, 0f, -94f);
            GameObject caseBody = CreateBodyPart("Sealed Case Body", PrimitiveType.Cube,
                relic.transform, new Vector3(0f, 0.42f, 0f),
                new Vector3(1.25f, 0.84f, 0.82f), oxidizedMetal);
            caseBody.transform.localRotation = Quaternion.Euler(0f, 13f, 7f);
            CreateBodyPart("Sealed Case Lock", PrimitiveType.Cube, relic.transform,
                new Vector3(0f, 0.48f, -0.43f), new Vector3(0.2f, 0.28f, 0.06f), fadedBrass);
            CreateBodyPart("Case Glass Fragment", PrimitiveType.Sphere, relic.transform,
                new Vector3(0.48f, 0.18f, 0.52f), new Vector3(0.18f, 0.08f, 0.18f), coldGlass);

            // A tablet almost swallowed by the desert dune.
            relic = new GameObject("MYSTERY - Buried Desert Tablet");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(96f, 0f, 111f);
            GameObject tablet = CreateBodyPart("Desert Tablet", PrimitiveType.Cube, relic.transform,
                new Vector3(0f, 0.32f, 0f), new Vector3(0.82f, 1.05f, 0.22f), ancientStone);
            tablet.transform.localRotation = Quaternion.Euler(0f, 0f, -24f);
            for (int i = 0; i < 4; i++)
                CreateBodyPart("Tablet Mark", PrimitiveType.Cube, relic.transform,
                    new Vector3(-0.12f, 0.18f + i * 0.15f, -0.116f),
                    new Vector3(0.26f, 0.035f, 0.018f), fadedBrass);

            // A strange signal instrument hidden behind the military compound.
            relic = new GameObject("MYSTERY - Silent Signal Device");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(137f, 0f, 71f);
            CreateBodyPart("Signal Device Base", PrimitiveType.Cylinder, relic.transform,
                new Vector3(0f, 0.18f, 0f), new Vector3(0.72f, 0.18f, 0.72f), oxidizedMetal);
            CreateBodyPart("Signal Device Mast", PrimitiveType.Cylinder, relic.transform,
                new Vector3(0f, 1.18f, 0f), new Vector3(0.07f, 1.05f, 0.07f), fadedBrass);
            CreateBodyPart("Signal Device Core", PrimitiveType.Sphere, relic.transform,
                new Vector3(0f, 2.28f, 0f), new Vector3(0.42f, 0.42f, 0.42f), coldGlass);
            for (int i = 0; i < 4; i++)
            {
                GameObject arm = CreateBodyPart("Signal Device Antenna", PrimitiveType.Cube,
                    relic.transform, new Vector3(Mathf.Sin(i * 90f * Mathf.Deg2Rad) * 0.7f,
                        1.75f, Mathf.Cos(i * 90f * Mathf.Deg2Rad) * 0.7f),
                    new Vector3(0.9f, 0.045f, 0.07f), oxidizedMetal);
                arm.transform.localRotation = Quaternion.Euler(0f, i * 90f, 0f);
            }

            // A small idol is concealed at the roots of a fallen giant tree.
            relic = new GameObject("MYSTERY - Rootbound Idol");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(-91f, 0f, 116f);
            CreateBodyPart("Rootbound Idol Body", PrimitiveType.Capsule, relic.transform,
                new Vector3(0f, 0.58f, 0f), new Vector3(0.28f, 0.58f, 0.25f), wornStone);
            CreateBodyPart("Rootbound Idol Face", PrimitiveType.Sphere, relic.transform,
                new Vector3(0f, 1.28f, 0.02f), new Vector3(0.38f, 0.32f, 0.28f), ancientStone);
            CreateBodyPart("Idol Left Eye", PrimitiveType.Sphere, relic.transform,
                new Vector3(-0.12f, 1.31f, -0.23f), new Vector3(0.065f, 0.065f, 0.035f), coldGlass);
            CreateBodyPart("Idol Right Eye", PrimitiveType.Sphere, relic.transform,
                new Vector3(0.12f, 1.31f, -0.23f), new Vector3(0.065f, 0.065f, 0.035f), coldGlass);

            // A drowned marker on the lake edge, partly hidden by reeds and stones.
            relic = new GameObject("MYSTERY - Lake Submerged Marker");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(62f, 0f, -77f);
            CreateBodyPart("Lake Marker Stem", PrimitiveType.Cylinder, relic.transform,
                new Vector3(0f, 0.34f, 0f), new Vector3(0.18f, 0.48f, 0.18f), ancientStone);
            CreateBodyPart("Lake Marker Cap", PrimitiveType.Cube, relic.transform,
                new Vector3(0f, 0.82f, 0f), new Vector3(0.9f, 0.14f, 0.42f), wornStone);
            CreateBodyPart("Lake Marker Glass", PrimitiveType.Sphere, relic.transform,
                new Vector3(0f, 0.94f, 0f), new Vector3(0.16f, 0.16f, 0.16f), coldGlass);

            // A forgotten roadside cache, deliberately not signposted.
            relic = new GameObject("MYSTERY - Roadside Buried Cache");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(18f, 0f, 52f);
            GameObject cache = CreateBodyPart("Buried Cache Lid", PrimitiveType.Cube, relic.transform,
                new Vector3(0f, 0.16f, 0f), new Vector3(0.92f, 0.24f, 0.72f), oxidizedMetal);
            cache.transform.localRotation = Quaternion.Euler(0f, 19f, 12f);
            CreateBodyPart("Cache Seal", PrimitiveType.Cylinder, relic.transform,
                new Vector3(0f, 0.31f, -0.18f), new Vector3(0.12f, 0.04f, 0.12f), fadedBrass);

            // A wind chime of old metal fragments in the dry river valley.
            relic = new GameObject("MYSTERY - Ravine Bone Chimes");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(47f, 0f, 18f);
            CreateBodyPart("Chime Upright", PrimitiveType.Cylinder, relic.transform,
                new Vector3(0f, 1.5f, 0f), new Vector3(0.06f, 1.5f, 0.06f), wornStone);
            for (int i = 0; i < 5; i++)
            {
                GameObject fragment = CreateBodyPart("Hanging Chime Fragment", PrimitiveType.Cube,
                    relic.transform, new Vector3(-0.8f + i * 0.4f, 0.55f + (i % 2) * 0.2f, 0f),
                    new Vector3(0.12f, 0.58f, 0.08f), fadedBrass);
                fragment.transform.localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0) ? 12f : -12f);
            }

            // New exploration rewards: a cave relic, a hamlet memorial and a waterfall marker.
            relic = new GameObject("MYSTERY - Hidden Cave Echo Stone");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(-159.5f, 0f, -151.5f);
            CreateBodyPart("Echo Stone Pedestal", PrimitiveType.Cylinder, relic.transform,
                new Vector3(0f, 0.22f, 0f), new Vector3(0.8f, 0.22f, 0.8f), ancientStone);
            CreateBodyPart("Echo Stone Core", PrimitiveType.Sphere, relic.transform,
                new Vector3(0f, 1.1f, 0f), new Vector3(0.62f, 0.92f, 0.62f), coldGlass);
            CreateBodyPart("Echo Stone Crown", PrimitiveType.Cube, relic.transform,
                new Vector3(0f, 1.85f, 0f), new Vector3(0.9f, 0.16f, 0.9f), fadedBrass);

            relic = new GameObject("MYSTERY - Remote Hamlet Memorial");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(166f, 0f, 104f);
            CreateBodyPart("Hamlet Memorial Plinth", PrimitiveType.Cube, relic.transform,
                new Vector3(0f, 0.3f, 0f), new Vector3(1.8f, 0.6f, 1.5f), wornStone);
            CreateBodyPart("Hamlet Memorial Stone", PrimitiveType.Cylinder, relic.transform,
                new Vector3(0f, 1.35f, 0f), new Vector3(0.38f, 1.05f, 0.38f), ancientStone);
            CreateBodyPart("Hamlet Memorial Emblem", PrimitiveType.Sphere, relic.transform,
                new Vector3(0f, 2.2f, 0f), new Vector3(0.42f, 0.42f, 0.42f), fadedBrass);

            relic = new GameObject("MYSTERY - Waterfall Listening Marker");
            relic.transform.SetParent(root, false);
            relic.transform.position = new Vector3(70f, 0f, 67f);
            CreateBodyPart("Waterfall Marker Base", PrimitiveType.Cylinder, relic.transform,
                new Vector3(0f, 0.18f, 0f), new Vector3(0.65f, 0.18f, 0.65f), ancientStone);
            CreateBodyPart("Waterfall Marker Upright", PrimitiveType.Cube, relic.transform,
                new Vector3(0f, 1.15f, 0f), new Vector3(0.24f, 1.9f, 0.24f), wornStone);
            CreateBodyPart("Waterfall Marker Crystal", PrimitiveType.Sphere, relic.transform,
                new Vector3(0f, 2.25f, 0f), new Vector3(0.38f, 0.38f, 0.38f), coldGlass);

            ConfigureMysteryArtifact("MYSTERY - Hidden Cave Echo Stone", "Pierre des échos",
                "Une pierre translucide pulse faiblement au fond de la grotte. Les parois semblent lui répondre.", 70);
            ConfigureMysteryArtifact("MYSTERY - Remote Hamlet Memorial", "Mémorial du village oublié",
                "Ce mémorial porte les traces d'une communauté disparue. Une date est encore lisible.", 60);
            ConfigureMysteryArtifact("MYSTERY - Waterfall Listening Marker", "Balise de la cascade",
                "Un cristal est enchâssé dans la pierre près de la chute. Le grondement de l'eau change à son approche.", 65);

            ConfigureMysteryArtifact("MYSTERY - Roadside Broken Sentinel", "Sentinelle brisée",
                "Une borne ancienne domine l'ancienne route. Ses marques ne ressemblent à aucune écriture connue.", 20);
            ConfigureMysteryArtifact("MYSTERY - Forest Whisper Circle", "Cercle des murmures",
                "Neuf pierres encerclent un fragment froid. La mousse est absente autour du cercle, comme si quelque chose veillait ici.", 45);
            ConfigureMysteryArtifact("MYSTERY - Highland Ancestral Fragment", "Fragment ancestral",
                "Un vestige de rituel oublié près des hauts plateaux. Le bol semble avoir été récemment déplacé.", 30);
            ConfigureMysteryArtifact("MYSTERY - Airport Sealed Case", "Caisse scellée de l'aéroport",
                "Le boîtier est verrouillé et porte un symbole gravé. Il faudra trouver comment l'ouvrir.", 35);
            ConfigureMysteryArtifact("MYSTERY - Buried Desert Tablet", "Tablette du désert",
                "Des lignes gravées disparaissent sous le sable. Une partie du message manque.", 40);
            ConfigureMysteryArtifact("MYSTERY - Silent Signal Device", "Balise silencieuse",
                "L'appareil est hors service, mais son noyau reste intact. Il semble orienté vers la forêt.", 50);
            ConfigureMysteryArtifact("MYSTERY - Rootbound Idol", "Idole prisonnière des racines",
                "Une petite figure de pierre est presque avalée par les racines. Ses yeux reflètent une lueur étrange.", 55);
            ConfigureMysteryArtifact("MYSTERY - Lake Submerged Marker", "Repère englouti",
                "Un repère ancien affleure à peine sous l'eau. Des symboles se poursuivent sous la surface.", 30);
            ConfigureMysteryArtifact("MYSTERY - Roadside Buried Cache", "Cache oubliée",
                "Une cache métallique affleure sous la terre. Elle semble avoir été enterrée à la hâte.", 25);
            ConfigureMysteryArtifact("MYSTERY - Ravine Bone Chimes", "Carillons du ravin",
                "Des fragments métalliques pendent sans vent. Leur disposition évoque un signal plutôt qu'un instrument.", 35);

            // Broken fragments form a faint trail toward a second hidden object.
            for (int i = 0; i < 7; i++)
            {
                float t = i / 6f;
                GameObject fragment = CreateBodyPart("Unexplained Trail Fragment", PrimitiveType.Cube,
                    root, Vector3.Lerp(new Vector3(-58f, 0.08f, 42f),
                        new Vector3(-69f, 0.08f, 55f), t),
                    new Vector3(0.16f, 0.12f, 0.12f), wornStone);
                fragment.transform.localRotation = Quaternion.Euler(0f, i * 29f, i * 4f);
            }
        }

        private static void ConfigureMysteryArtifact(string objectName, string title,
            string description, int reward)
        {
            GameObject artifactObject = GameObject.Find(objectName);
            if (artifactObject == null)
            {
                Debug.LogWarning("Mystery artifact root not found: " + objectName);
                return;
            }

            WildFrontier.World.MysteryArtifact artifact =
                artifactObject.GetComponent<WildFrontier.World.MysteryArtifact>();
            if (artifact == null)
                artifact = artifactObject.AddComponent<WildFrontier.World.MysteryArtifact>();

            string id = objectName.Replace("MYSTERY - ", string.Empty)
                .ToLowerInvariant().Replace(" ", "_");
            artifact.Configure(id, title, description, reward);
        }

        private static void CreateMalagasyLandmarks()
        {
            Material redBrick = CreateEnemyMaterial(new Color(0.55f, 0.22f, 0.14f));
            Material paleStone = CreateEnemyMaterial(new Color(0.66f, 0.62f, 0.52f));
            Material darkTimber = CreateEnemyMaterial(new Color(0.22f, 0.13f, 0.075f));
            Material roofTile = CreateEnemyMaterial(new Color(0.42f, 0.12f, 0.09f));
            Material lakeWater = CreateEnemyMaterial(new Color(0.10f, 0.38f, 0.48f));
            Material islandGreen = CreateEnemyMaterial(new Color(0.20f, 0.36f, 0.18f));
            Material leafGreen = CreateEnemyMaterial(new Color(0.18f, 0.42f, 0.22f));

            // Stylized Rova of Antananarivo on a compact hill, inspired by the
            // historic royal complex and its tall wooden palace silhouette.
            CreateBodyPart("Rova Hill", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(-29f, 1.5f, -28f), new Vector3(23f, 5f, 19f), islandGreen);
            CreateBlock("Rova Stone Terrace", new Vector3(-29f, 4.1f, -28f),
                new Vector3(17f, 1.1f, 13f), paleStone);
            CreateBlock("Rova Palace Main Hall", new Vector3(-29f, 7.2f, -28f),
                new Vector3(8f, 6f, 6f), darkTimber);
            CreateBlock("Rova Palace Upper Gallery", new Vector3(-29f, 10.1f, -28f),
                new Vector3(9f, 1.2f, 6.8f), redBrick);
            CreatePitchedRoof("Rova Palace Roof", transformForWorld(),
                new Vector3(-29f, 11.5f, -28f), 10.4f, 8.4f, 25f, roofTile, darkTimber);
            CreateBlock("Rova Palace Front Veranda", new Vector3(-29f, 6.2f, -23.8f),
                new Vector3(10f, 0.35f, 2.2f), darkTimber);
            CreateBlock("Rova Palace Left Wing", new Vector3(-35.5f, 5.5f, -28f),
                new Vector3(3f, 3.5f, 4f), redBrick);
            CreateBlock("Rova Palace Right Wing", new Vector3(-22.5f, 5.5f, -28f),
                new Vector3(3f, 3.5f, 4f), redBrick);
            CreateBodyPart("Rova Flag Pole", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-29f, 14.2f, -28f), new Vector3(0.07f, 2.2f, 0.07f), darkTimber);
            CreateBodyPart("Rova Flag", PrimitiveType.Cube, transformForWorld(),
                new Vector3(-27.8f, 15.2f, -28f), new Vector3(2.1f, 0.9f, 0.05f),
                CreateEnemyMaterial(new Color(0.78f, 0.16f, 0.12f)));

            // Lake Anosy: a calm blue oval with a small central island and
            // memorial column, placed to the east of the Rova hill.
            CreateBodyPart("Lake Anosy Water", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(27f, 0.08f, -30f), new Vector3(23f, 0.12f, 16f), lakeWater);
            CreateBodyPart("Lake Anosy Island", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(27f, 0.28f, -30f), new Vector3(3.2f, 0.32f, 2.8f), islandGreen);
            CreateBodyPart("Lake Anosy Memorial Base", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(27f, 1.1f, -30f), new Vector3(0.85f, 0.8f, 0.85f), paleStone);
            CreateBodyPart("Lake Anosy Memorial", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(27f, 3.2f, -30f), new Vector3(0.38f, 2.2f, 0.38f), paleStone);
            CreateBodyPart("Lake Anosy Memorial Top", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(27f, 5.5f, -30f), new Vector3(0.65f, 0.65f, 0.65f), roofTile);

            // Brick highland houses with red tiled roofs, small courtyards,
            // and native-looking palms/jacaranda-style trees.
            CreateHighlandHouse("Tana House A", new Vector3(-7f, 0f, -38f), redBrick, roofTile, darkTimber);
            CreateHighlandHouse("Tana House B", new Vector3(2f, 0f, -43f), redBrick, roofTile, darkTimber);
            CreateHighlandHouse("Tana House C", new Vector3(13f, 0f, -40f), redBrick, roofTile, darkTimber);
            CreateRavinala("Ravinala A", new Vector3(-15f, 0f, -40f), leafGreen);
            CreateRavinala("Ravinala B", new Vector3(17f, 0f, -17f), leafGreen);
            CreateRavinala("Ravinala C", new Vector3(38f, 0f, -17f), leafGreen);
            CreateRavinala("Ravinala D", new Vector3(-42f, 0f, -12f), leafGreen);
        }

        private static Transform transformForWorld()
        {
            GameObject root = GameObject.Find("Malagasy Landmark Scenery");
            if (root == null) root = new GameObject("Malagasy Landmark Scenery");
            return root.transform;
        }

        private static void CreateHighlandHouse(string name, Vector3 position,
            Material wall, Material roof, Material timber)
        {
            GameObject house = new GameObject(name);
            house.transform.position = position;
            Material glass = CreateEnemyMaterial(new Color(0.12f, 0.24f, 0.27f));
            CreateBodyPart("House Walls", PrimitiveType.Cube, house.transform,
                new Vector3(0f, 1.5f, 0f), new Vector3(5f, 3f, 4f), wall);
            CreatePitchedRoof("House Roof", house.transform,
                new Vector3(0f, 3.55f, 0f), 5.9f, 4.9f, 28f, roof, timber);
            CreateBodyPart("House Door", PrimitiveType.Cube, house.transform,
                new Vector3(0f, 0.95f, -2.03f), new Vector3(0.85f, 1.9f, 0.08f), timber);
            CreateBodyPart("Door Header", PrimitiveType.Cube, house.transform,
                new Vector3(0f, 1.98f, -2.08f), new Vector3(1.12f, 0.14f, 0.16f), timber);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 1.55f;
                CreateBodyPart("Window Glass", PrimitiveType.Cube, house.transform,
                    new Vector3(x, 1.8f, -2.055f), new Vector3(0.54f, 0.54f, 0.035f), glass);
                CreateBodyPart("Window Frame Top", PrimitiveType.Cube, house.transform,
                    new Vector3(x, 2.16f, -2.10f), new Vector3(0.78f, 0.09f, 0.10f), timber);
                CreateBodyPart("Window Frame Bottom", PrimitiveType.Cube, house.transform,
                    new Vector3(x, 1.44f, -2.10f), new Vector3(0.78f, 0.09f, 0.10f), timber);
                CreateBodyPart("Window Frame Left", PrimitiveType.Cube, house.transform,
                    new Vector3(x - 0.345f, 1.8f, -2.10f), new Vector3(0.09f, 0.72f, 0.10f), timber);
                CreateBodyPart("Window Frame Right", PrimitiveType.Cube, house.transform,
                    new Vector3(x + 0.345f, 1.8f, -2.10f), new Vector3(0.09f, 0.72f, 0.10f), timber);
                CreateBodyPart("Window Crossbar", PrimitiveType.Cube, house.transform,
                    new Vector3(x, 1.8f, -2.12f), new Vector3(0.62f, 0.07f, 0.06f), timber);
                CreateBodyPart("Window Shutter", PrimitiveType.Cube, house.transform,
                    new Vector3(x + side * 0.48f, 1.8f, -2.04f), new Vector3(0.18f, 0.78f, 0.12f), roof);
            }
        }

        private static void CreatePitchedRoof(string name, Transform parent, Vector3 ridgePosition,
            float width, float depth, float angle, Material roofMaterial, Material trimMaterial)
        {
            GameObject roofRoot = new GameObject(name);
            roofRoot.transform.SetParent(parent, false);
            roofRoot.transform.localPosition = ridgePosition;
            float radians = angle * Mathf.Deg2Rad;
            float halfRun = width * 0.25f;
            float panelLength = Mathf.Sqrt(halfRun * halfRun + halfRun * halfRun *
                Mathf.Tan(radians) * Mathf.Tan(radians)) * 2f + 0.25f;
            float drop = halfRun * Mathf.Tan(radians);
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject panel = CreateBodyPart("Sloped Roof Panel", PrimitiveType.Cube,
                    roofRoot.transform, new Vector3(side * halfRun, -drop * 0.5f, 0f),
                    new Vector3(panelLength, 0.32f, depth), roofMaterial);
                panel.transform.localRotation = Quaternion.Euler(0f, 0f, -side * angle);
                CreateBodyPart("Roof Eave Fascia", PrimitiveType.Cube, roofRoot.transform,
                    new Vector3(side * (halfRun * 2f), -drop, 0f),
                    new Vector3(0.22f, 0.38f, depth + 0.12f), trimMaterial);
            }
            CreateBodyPart("Roof Ridge Beam", PrimitiveType.Cube, roofRoot.transform,
                new Vector3(0f, 0.08f, 0f), new Vector3(0.24f, 0.24f, depth + 0.18f), trimMaterial);
        }

        private static void CreateRavinala(string name, Vector3 position, Material leaves)
        {
            GameObject tree = new GameObject(name);
            tree.transform.position = position;
            CreateBodyPart("Ravinala Trunk", PrimitiveType.Cylinder, tree.transform,
                new Vector3(0f, 2f, 0f), new Vector3(0.22f, 2f, 0.22f),
                CreateEnemyMaterial(new Color(0.34f, 0.22f, 0.12f)));
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 60f;
                GameObject leaf = CreateBodyPart("Ravinala Leaf", PrimitiveType.Cube, tree.transform,
                    new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * 1.1f, 4.1f,
                        Mathf.Sin(angle * Mathf.Deg2Rad) * 1.1f),
                    new Vector3(0.35f, 0.12f, 2.4f), leaves);
                leaf.transform.localRotation = Quaternion.Euler(0f, angle, -18f);
            }
        }


        private static void CreateMalagasyMarketAndLivestock()
        {
            Material wood = CreateEnemyMaterial(new Color(0.38f, 0.23f, 0.12f));
            Material lightWood = CreateEnemyMaterial(new Color(0.58f, 0.39f, 0.21f));
            Material thatch = CreateEnemyMaterial(new Color(0.62f, 0.48f, 0.25f));
            Material redCloth = CreateEnemyMaterial(new Color(0.62f, 0.16f, 0.13f));
            Material greenCloth = CreateEnemyMaterial(new Color(0.20f, 0.40f, 0.22f));
            Material basket = CreateEnemyMaterial(new Color(0.58f, 0.42f, 0.22f));

            // Small highland market square between the residential quarter and the lake.
            CreateMarketStall("Analakely Style Market Stall A", new Vector3(-7f, 0f, -16f),
                wood, thatch, redCloth, basket);
            CreateMarketStall("Analakely Style Market Stall B", new Vector3(0f, 0f, -16f),
                wood, thatch, greenCloth, basket);
            CreateMarketStall("Analakely Style Market Stall C", new Vector3(7f, 0f, -16f),
                wood, thatch, redCloth, basket);

            // Sellers remain close to their stalls; the customer walks around the square.
            CreateCivilian("Market Seller A", new Vector3(-6f, 0f, -18f),
                new Color(0.50f, 0.24f, 0.16f), 0f, 0.45f, 0.18f);
            CreateCivilian("Market Seller B", new Vector3(1f, 0f, -18f),
                new Color(0.30f, 0.38f, 0.22f), 180f, 0.45f, 0.18f);
            CreateCivilian("Market Customer", new Vector3(8f, 0f, -19f),
                new Color(0.42f, 0.28f, 0.38f), 90f, 4.2f, 0.48f);

            // Two village residents move gently between the homes and the road.
            CreateCivilian("Village Resident A", new Vector3(-3f, 0f, -35f),
                new Color(0.36f, 0.28f, 0.18f), 35f, 2.4f, 0.34f);
            CreateCivilian("Village Resident B", new Vector3(10f, 0f, -44f),
                new Color(0.24f, 0.34f, 0.30f), 210f, 2.8f, 0.32f);

            // Two zebu with shoulder humps, curved horns and a simple wooden cart.
            CreateZebu("Zebu Brown", new Vector3(-18f, 0f, -8f),
                new Color(0.36f, 0.19f, 0.10f), 0.95f);
            CreateZebu("Zebu Light", new Vector3(-22f, 0f, -10f),
                new Color(0.62f, 0.48f, 0.32f), 0.9f);
            CreateZebuCart(new Vector3(-20f, 0f, -13f), wood, lightWood);

            // A few low-cost street details to make the settlement feel inhabited.
            CreateBodyPart("Market Water Jar A", PrimitiveType.Capsule, transformForWorld(),
                new Vector3(11f, 0.65f, -17f), new Vector3(0.35f, 0.65f, 0.35f), basket);
            CreateBodyPart("Market Water Jar B", PrimitiveType.Capsule, transformForWorld(),
                new Vector3(12f, 0.55f, -16f), new Vector3(0.28f, 0.55f, 0.28f), lightWood);
            CreateBlock("Market Bench", new Vector3(-11f, 0.45f, -18f),
                new Vector3(2.2f, 0.18f, 0.55f), wood);
        }



        private static void CreateMadagascarHighlandLandscapeExpansion()
        {
            Material laterite = CreateEnemyMaterial(new Color(0.48f, 0.25f, 0.14f));
            Material redEarth = CreateEnemyMaterial(new Color(0.58f, 0.30f, 0.17f));
            Material darkSoil = CreateEnemyMaterial(new Color(0.29f, 0.23f, 0.16f));
            Material paddyWater = CreateEnemyMaterial(new Color(0.15f, 0.34f, 0.32f));
            Material paddyGreen = CreateEnemyMaterial(new Color(0.28f, 0.39f, 0.20f));
            Material granite = CreateEnemyMaterial(new Color(0.38f, 0.39f, 0.37f));
            Material paleGranite = CreateEnemyMaterial(new Color(0.53f, 0.52f, 0.47f));
            Material roof = CreateEnemyMaterial(new Color(0.39f, 0.13f, 0.10f));
            Material brick = CreateEnemyMaterial(new Color(0.54f, 0.25f, 0.16f));
            Material timber = CreateEnemyMaterial(new Color(0.25f, 0.16f, 0.10f));

            // Terraced highland slopes, red laterite cuts and irrigated rice plots beyond the fortress.
            for (int terrace = 0; terrace < 6; terrace++)
            {
                float z = -150f + terrace * 7.2f;
                float x = -112f + terrace * 2.4f;
                float width = 34f - terrace * 2.2f;
                CreateBodyPart("Highland Laterite Terrace " + terrace, PrimitiveType.Cube, transformForWorld(), new Vector3(x, 0.25f + terrace * 0.24f, z), new Vector3(width, 0.5f, 5.8f), laterite);
                CreateBodyPart("Highland Rice Plot Water " + terrace, PrimitiveType.Cube, transformForWorld(), new Vector3(x, 0.53f + terrace * 0.24f, z), new Vector3(width - 2f, 0.035f, 3.7f), paddyWater);
                for (int row = 0; row < 7; row++)
                    CreateBodyPart("Rice Seedling " + terrace + " " + row, PrimitiveType.Capsule, transformForWorld(), new Vector3(x - width * 0.38f + row * (width * 0.12f), 0.78f + terrace * 0.24f, z + 0.15f), new Vector3(0.09f, 0.24f, 0.09f), paddyGreen);
            }

            // Granite shoulders and isolated boulder fields evoke the central Malagasy plateau.
            Vector3[] rockFields =
            {
                new Vector3(-164f, 0f, -88f), new Vector3(-178f, 0f, -62f),
                new Vector3(156f, 0f, 128f), new Vector3(178f, 0f, 105f),
                new Vector3(104f, 0f, -174f), new Vector3(-65f, 0f, 184f)
            };
            for (int field = 0; field < rockFields.Length; field++)
            {
                for (int rockIndex = 0; rockIndex < 7; rockIndex++)
                {
                    float angle = rockIndex * 51.4f + field * 17f;
                    float radius = 3.5f + (rockIndex % 3) * 2.1f;
                    Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * radius, 0f, Mathf.Sin(angle * Mathf.Deg2Rad) * radius);
                    GameObject boulder = CreateBodyPart("Highland Granite Boulder", PrimitiveType.Sphere, transformForWorld(),
                        rockFields[field] + offset + Vector3.up * (0.7f + (rockIndex % 2) * 0.35f),
                        new Vector3(2.4f + (rockIndex % 3), 1.5f + (rockIndex % 2), 2.1f + (rockIndex % 3) * 0.5f),
                        rockIndex % 2 == 0 ? granite : paleGranite);
                    boulder.transform.rotation = Quaternion.Euler(rockIndex * 7f, angle, rockIndex * 11f);
                }
            }

            // Remote highland homesteads use red-brick walls, tiled roofs and small stone yards.
            Vector3[] homesteads =
            {
                new Vector3(-142f, 0f, 72f), new Vector3(146f, 0f, -105f), new Vector3(188f, 0f, 28f)
            };
            for (int i = 0; i < homesteads.Length; i++)
            {
                Vector3 pos = homesteads[i];
                CreateHighlandHouse("Highland Homestead " + (i + 1), pos, brick, roof, timber);
                CreateBodyPart("Homestead Stone Yard", PrimitiveType.Cube, transformForWorld(), pos + new Vector3(0f, 0.06f, 5.5f), new Vector3(11f, 0.12f, 7f), darkSoil);
                for (int fence = 0; fence < 5; fence++)
                    CreateBodyPart("Homestead Timber Fence Post", PrimitiveType.Cylinder, transformForWorld(), pos + new Vector3(-5f + fence * 2.5f, 0.65f, 9f), new Vector3(0.10f, 0.65f, 0.10f), timber);
                CreateRavinala("Homestead Ravinala " + i, pos + new Vector3(6f, 0f, 4f), paddyGreen);
            }

            // Laterite tracks connect the villages and plateaus back to the fortress roads.
            CreateRoadSegment("Highland Laterite Track West", new Vector3(-52f, 0.04f, 36f), new Vector3(-139f, 0.04f, 74f), 4.2f, laterite);
            CreateRoadSegment("Highland Laterite Track East", new Vector3(52f, 0.04f, 32f), new Vector3(144f, 0.04f, -101f), 4.0f, laterite);
            CreateRoadSegment("Highland Laterite Track North", new Vector3(-5f, 0.04f, 98f), new Vector3(-65f, 0.04f, 181f), 3.6f, darkSoil);

            for (int i = 0; i < 12; i++)
            {
                float x = 72f + i * 4.8f;
                CreateBodyPart("Highland Erosion Gully", PrimitiveType.Cube, transformForWorld(),
                    new Vector3(x, 0.035f, 143f + Mathf.Sin(i * 0.55f) * 8f), new Vector3(3.2f, 0.07f, 17f), redEarth);
            }
        }

        private static void CreateMalagasyRoadsAndTerraces()
        {
            Material laterite = CreateEnemyMaterial(new Color(0.48f, 0.27f, 0.16f));
            Material compactEarth = CreateEnemyMaterial(new Color(0.36f, 0.27f, 0.19f));
            Material stone = CreateEnemyMaterial(new Color(0.55f, 0.52f, 0.44f));
            Material grass = CreateEnemyMaterial(new Color(0.22f, 0.38f, 0.19f));
            Material paddyWater = CreateEnemyMaterial(new Color(0.16f, 0.34f, 0.32f));

            // Compact laterite paths link the starting area, market, Rova and lake.
            CreateRoadSegment("Laterite Road - Spawn to Market", new Vector3(0f, 0.035f, -2f),
                new Vector3(0f, 0.035f, -12f), 4.2f, laterite);
            CreateRoadSegment("Laterite Road - Market to Village", new Vector3(10f, 0.035f, -21f),
                new Vector3(13f, 0.035f, -37f), 3.4f, laterite);
            CreateRoadSegment("Laterite Road - Rova Branch", new Vector3(-11f, 0.04f, -20f),
                new Vector3(-25f, 0.04f, -27f), 3.2f, compactEarth);
            CreateRoadSegment("Laterite Road - Lake Branch", new Vector3(11f, 0.04f, -20f),
                new Vector3(25f, 0.04f, -27f), 3.2f, compactEarth);
            CreateRoadSegment("Lake Shore Path", new Vector3(16f, 0.045f, -39f),
                new Vector3(39f, 0.045f, -38f), 2.4f, compactEarth);

            // Stone stairway climbs the Rova hill towards the palace terrace.
            for (int i = 0; i < 8; i++)
            {
                float step = i + 1;
                CreateBlock("Rova Approach Step " + (i + 1),
                    new Vector3(-29f, 0.12f + step * 0.48f, -17.5f - step * 0.82f),
                    new Vector3(4.2f, 0.24f + step * 0.08f, 1.05f), stone);
            }
            CreateRoadSegment("Rova Upper Walkway", new Vector3(-29f, 4.55f, -23.2f),
                new Vector3(-29f, 4.55f, -25.2f), 3.2f, stone);

            // A shallow stream and a simple timber crossing add a recognizable rural route.
            CreateBodyPart("Highland Stream", PrimitiveType.Cube, transformForWorld(),
                new Vector3(43f, 0.025f, 5f), new Vector3(28f, 0.045f, 2.2f), paddyWater);
            CreateBodyPart("Stream North Bank", PrimitiveType.Cube, transformForWorld(),
                new Vector3(43f, 0.08f, 6.25f), new Vector3(28f, 0.12f, 0.55f), grass);
            CreateBodyPart("Stream South Bank", PrimitiveType.Cube, transformForWorld(),
                new Vector3(43f, 0.08f, 3.75f), new Vector3(28f, 0.12f, 0.55f), grass);
            GameObject bridge = new GameObject("Small Highland Timber Bridge");
            bridge.transform.position = new Vector3(39f, 0f, 5f);
            CreateBlock("Bridge Deck", new Vector3(39f, 0.32f, 5f),
                new Vector3(5.5f, 0.35f, 3.6f), laterite);
            for (int side = -1; side <= 1; side += 2)
            {
                CreateBlock("Bridge Rail", new Vector3(39f, 0.82f, 5f + side * 1.55f),
                    new Vector3(5.5f, 0.16f, 0.16f), stone);
                for (int post = -2; post <= 2; post += 2)
                {
                    CreateBlock("Bridge Rail Post", new Vector3(39f + post * 1.05f, 0.62f, 5f + side * 1.55f),
                        new Vector3(0.18f, 0.75f, 0.18f), stone);
                }
            }

            // Small stepped rice plots on the edge of the playable area.
            for (int row = 0; row < 3; row++)
            {
                float z = -47f + row * 3.1f;
                float x = 34f + row * 1.1f;
                CreateBodyPart("Rice Terrace Earth", PrimitiveType.Cube, transformForWorld(),
                    new Vector3(x, 0.08f + row * 0.12f, z),
                    new Vector3(12f - row * 1.2f, 0.16f, 2.5f), laterite);
                CreateBodyPart("Rice Terrace Water", PrimitiveType.Cube, transformForWorld(),
                    new Vector3(x, 0.18f + row * 0.12f, z),
                    new Vector3(10.8f - row * 1.2f, 0.035f, 1.55f), paddyWater);
                CreateBodyPart("Rice Terrace Grass Edge", PrimitiveType.Cube, transformForWorld(),
                    new Vector3(x, 0.28f + row * 0.12f, z + 1.15f),
                    new Vector3(11.5f - row * 1.2f, 0.25f, 0.28f), grass);
            }

            CreateRavinala("Ravinala Roadside A", new Vector3(20f, 0f, -12f), grass);
            CreateRavinala("Ravinala Roadside B", new Vector3(45f, 0f, -27f), grass);
        }

        private static void CreateRoadSegment(string name, Vector3 start, Vector3 end,
            float width, Material material)
        {
            Vector3 flatStart = new Vector3(start.x, start.y, start.z);
            Vector3 flatEnd = new Vector3(end.x, end.y, end.z);
            Vector3 delta = flatEnd - flatStart;
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = name;
            road.transform.position = (flatStart + flatEnd) * 0.5f;
            road.transform.position += Vector3.up * 0.025f;
            road.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
            road.transform.localScale = new Vector3(width, 0.06f, delta.magnitude);
            Renderer renderer = road.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            road.isStatic = true;
        }

        private static void CreateMarketStall(string name, Vector3 position,
            Material wood, Material thatch, Material cloth, Material goods)
        {
            GameObject stall = new GameObject(name);
            stall.transform.position = position;
            CreateBodyPart("Stall Counter", PrimitiveType.Cube, stall.transform,
                new Vector3(0f, 0.72f, 0f), new Vector3(3.8f, 0.9f, 1.35f), wood);
            CreateBodyPart("Stall Canopy", PrimitiveType.Cube, stall.transform,
                new Vector3(0f, 2.35f, 0f), new Vector3(4.3f, 0.18f, 2f), cloth);
            for (int side = -1; side <= 1; side += 2)
            {
                CreateBodyPart("Stall Support", PrimitiveType.Cylinder, stall.transform,
                    new Vector3(side * 1.85f, 1.55f, 0.72f),
                    new Vector3(0.07f, 0.9f, 0.07f), wood);
            }
            CreateBodyPart("Thatch Canopy Trim", PrimitiveType.Cube, stall.transform,
                new Vector3(0f, 2.2f, 0.96f), new Vector3(4.15f, 0.35f, 0.12f), thatch);
            for (int i = 0; i < 4; i++)
            {
                CreateBodyPart("Market Goods Basket", PrimitiveType.Cylinder, stall.transform,
                    new Vector3(-1.25f + i * 0.82f, 1.28f, -0.18f),
                    new Vector3(0.26f, 0.22f, 0.26f), goods);
            }
        }

        private static void CreateZebu(string name, Vector3 position, Color coat, float scale)
        {
            GameObject zebu = new GameObject(name);
            zebu.transform.position = position;
            Material coatMaterial = CreateEnemyMaterial(coat);
            Material dark = CreateEnemyMaterial(new Color(0.16f, 0.12f, 0.09f));
            Material horn = CreateEnemyMaterial(new Color(0.82f, 0.75f, 0.58f));

            CreateBodyPart("Zebu Body", PrimitiveType.Capsule, zebu.transform,
                new Vector3(0f, 0.9f * scale, 0f),
                new Vector3(0.48f * scale, 0.52f * scale, 0.92f * scale), coatMaterial);
            CreateBodyPart("Zebu Shoulder Hump", PrimitiveType.Sphere, zebu.transform,
                new Vector3(0f, 1.42f * scale, 0.42f * scale),
                new Vector3(0.42f * scale, 0.45f * scale, 0.42f * scale), coatMaterial);
            CreateBodyPart("Zebu Head", PrimitiveType.Sphere, zebu.transform,
                new Vector3(0f, 1.25f * scale, 0.88f * scale),
                new Vector3(0.30f * scale, 0.32f * scale, 0.34f * scale), coatMaterial);
            CreateBodyPart("Zebu Muzzle", PrimitiveType.Sphere, zebu.transform,
                new Vector3(0f, 1.08f * scale, 1.14f * scale),
                new Vector3(0.22f * scale, 0.16f * scale, 0.18f * scale), dark);
            for (int side = -1; side <= 1; side += 2)
            {
                CreateBodyPart("Zebu Horn", PrimitiveType.Capsule, zebu.transform,
                    new Vector3(side * 0.25f * scale, 1.55f * scale, 0.82f * scale),
                    new Vector3(0.055f * scale, 0.24f * scale, 0.055f * scale), horn);
                CreateBodyPart("Zebu Ear", PrimitiveType.Cube, zebu.transform,
                    new Vector3(side * 0.34f * scale, 1.38f * scale, 0.72f * scale),
                    new Vector3(0.18f * scale, 0.07f * scale, 0.22f * scale), dark);
                for (int front = -1; front <= 1; front += 2)
                {
                    CreateBodyPart("Zebu Leg", PrimitiveType.Cylinder, zebu.transform,
                        new Vector3(side * 0.28f * scale, 0.36f * scale, front * 0.56f * scale),
                        new Vector3(0.075f * scale, 0.36f * scale, 0.075f * scale), dark);
                }
            }
            CreateBodyPart("Zebu Tail", PrimitiveType.Capsule, zebu.transform,
                new Vector3(0f, 0.9f * scale, -0.92f * scale),
                new Vector3(0.045f * scale, 0.3f * scale, 0.045f * scale), dark);

            WildFrontier.World.FortressNPCWander wander = zebu.AddComponent<WildFrontier.World.FortressNPCWander>();
            wander.Configure(1.8f, 0.32f, WildFrontier.World.FortressNPCWander.NPCActivity.Livestock);
        }

        private static void CreateZebuCart(Vector3 position, Material wood, Material lightWood)
        {
            GameObject cart = new GameObject("Zebu Wooden Cart");
            cart.transform.position = position;
            CreateBodyPart("Cart Bed", PrimitiveType.Cube, cart.transform,
                new Vector3(0f, 0.72f, 0f), new Vector3(2.8f, 0.22f, 1.7f), wood);
            CreateBodyPart("Cart Front Board", PrimitiveType.Cube, cart.transform,
                new Vector3(0f, 1.12f, 0.78f), new Vector3(2.8f, 0.65f, 0.12f), lightWood);
            CreateBodyPart("Cart Back Board", PrimitiveType.Cube, cart.transform,
                new Vector3(0f, 1.12f, -0.78f), new Vector3(2.8f, 0.65f, 0.12f), lightWood);
            for (int side = -1; side <= 1; side += 2)
            {
                CreateBodyPart("Cart Wheel", PrimitiveType.Cylinder, cart.transform,
                    new Vector3(side * 1.35f, 0.55f, 0f), new Vector3(0.62f, 0.12f, 0.62f), wood)
                    .transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
        }

        private static void CreateOuterWilds()
        {
            Material stone = CreateEnemyMaterial(new Color(0.32f, 0.34f, 0.32f));
            Material oldStone = CreateEnemyMaterial(new Color(0.40f, 0.37f, 0.31f));
            Material timber = CreateEnemyMaterial(new Color(0.25f, 0.16f, 0.09f));
            Material rust = CreateEnemyMaterial(new Color(0.34f, 0.19f, 0.12f));
            Material fadedPaint = CreateEnemyMaterial(new Color(0.38f, 0.42f, 0.36f));
            Material water = CreateEnemyMaterial(new Color(0.10f, 0.36f, 0.48f));
            Material foam = CreateEnemyMaterial(new Color(0.72f, 0.84f, 0.82f));
            Material forest = CreateEnemyMaterial(new Color(0.13f, 0.29f, 0.14f));
            Material forestLight = CreateEnemyMaterial(new Color(0.22f, 0.39f, 0.18f));
            Material earth = CreateEnemyMaterial(new Color(0.34f, 0.22f, 0.13f));

            // Two small defensive posts on the outer approaches to the main fortress.
            CreateSmallOutpost("West Road Outpost", new Vector3(-43f, 0f, 18f), stone, timber, oldStone);
            CreateSmallOutpost("East River Outpost", new Vector3(43f, 0f, 36f), stone, timber, oldStone);
            Material outpostRoad = CreateEnemyMaterial(new Color(0.40f, 0.27f, 0.17f));
            CreateRoadSegment("West Patrol Track", new Vector3(-7f, 0.04f, 21f),
                new Vector3(-43f, 0.04f, 18f), 2.6f, outpostRoad);
            CreateRoadSegment("East River Patrol Track", new Vector3(8f, 0.04f, 22f),
                new Vector3(43f, 0.04f, 36f), 2.6f, outpostRoad);
            CreateGuard("West Outpost Sentry", new Vector3(-43f, 0f, 14f),
                Color.white, 0f, true, 1f, WildFrontier.World.MilitaryBranch.GuardBattalion);
            CreateGuard("East Outpost Sentry", new Vector3(43f, 0f, 32f),
                Color.white, 180f, true, 1f, WildFrontier.World.MilitaryBranch.ExploitationBattalion);

            // Strategic road network: paved military artery, stone access and damaged rural tracks.
            CreateStrategicRoadNetwork();


            // Abandoned highland homestead, partly collapsed and reclaimed by vegetation.
            GameObject ruin = new GameObject("Abandoned Highland House");
            ruin.transform.position = new Vector3(-43f, 0f, -13f);
            CreateBodyPart("Abandoned House Foundation", PrimitiveType.Cube, ruin.transform,
                new Vector3(0f, 0.18f, 0f), new Vector3(8f, 0.36f, 6f), oldStone);
            CreateBlock("Abandoned House Rear Wall", new Vector3(-43f, 1.55f, -15.8f), new Vector3(7.2f, 3.1f, 0.35f), oldStone);
            CreateBlock("Abandoned House Left Wall", new Vector3(-46.8f, 1.35f, -13f), new Vector3(0.35f, 2.7f, 5.5f), oldStone);
            CreateBlock("Abandoned House Broken Wall", new Vector3(-40.2f, 0.8f, -13.4f), new Vector3(0.35f, 1.6f, 3.8f), oldStone);
            CreateBodyPart("Abandoned House Fallen Beam", PrimitiveType.Cube, ruin.transform,
                new Vector3(0.5f, 2.5f, -0.5f), new Vector3(5.2f, 0.22f, 0.24f), timber);
            CreateBodyPart("Abandoned House Roof Remnant", PrimitiveType.Cube, ruin.transform,
                new Vector3(-1.8f, 3.0f, -0.2f), new Vector3(3.5f, 0.22f, 3.1f), rust);
            CreateBodyPart("Abandoned House Door", PrimitiveType.Cube, ruin.transform,
                new Vector3(0.4f, 0.9f, 2.85f), new Vector3(1.0f, 1.8f, 0.12f), timber);
            CreateBarrel("Abandoned House Old Barrel", new Vector3(-39.5f, 0f, -11f), timber);
            CreateBlock("Abandoned Cart Debris", new Vector3(-47f, 0.35f, -9f), new Vector3(2.5f, 0.3f, 1.4f), timber);

            // A rusted, abandoned utility vehicle beside the old track.
            CreateAbandonedVehicle(new Vector3(31f, 0f, 13f), rust, fadedPaint, timber);

            // Dense but low-cost forest pockets around the trails and stream.
            for (int i = 0; i < 7; i++)
            {
                float z = -5f + i * 5.2f;
                CreateTree("West Forest Tree " + i, new Vector3(-53f + (i % 2) * 4f, 0f, z), forest);
                CreateTree("East Forest Tree " + i, new Vector3(53f - (i % 2) * 3f, 0f, z + 2f), forestLight);
            }
            for (int i = 0; i < 5; i++)
            {
                float x = -30f + i * 15f;
                CreateTree("Southern Forest Tree " + i, new Vector3(x, 0f, 56f), forest);
            }

            // The old world is being reclaimed: dense forest belts, brush and climbing growth.
            CreatePostApocalypticOvergrowth(forest, forestLight, earth, oldStone, timber);
            CreateCivilizationRemnants();
            CreateOuterWorldExpansion();

            // Extend the existing highland stream into a rocky river and waterfall.
            CreateBodyPart("Outer River Channel", PrimitiveType.Cube, transformForWorld(),
                new Vector3(43f, 0.02f, 14f), new Vector3(4.2f, 0.06f, 28f), water);
            CreateBodyPart("Waterfall Rock Ledge", PrimitiveType.Cube, transformForWorld(),
                new Vector3(43f, 1.4f, 25f), new Vector3(8f, 2.8f, 3.5f), stone);
            CreateBodyPart("Waterfall Falling Water", PrimitiveType.Cube, transformForWorld(),
                new Vector3(43f, 1.55f, 23.0f), new Vector3(3.2f, 2.8f, 0.12f), water);
            CreateBodyPart("Waterfall Lower Pool", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(43f, 0.09f, 19.5f), new Vector3(5.8f, 0.08f, 3.8f), water);
            CreateBodyPart("Waterfall Foam", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(43f, 0.18f, 21f), new Vector3(2.4f, 0.12f, 0.8f), foam);
            CreateBodyPart("Waterfall Left Rock", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(39.2f, 1.2f, 22.5f), new Vector3(2.1f, 1.5f, 2.2f), oldStone);
            CreateBodyPart("Waterfall Right Rock", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(46.8f, 1.1f, 22.8f), new Vector3(2.2f, 1.4f, 2.0f), oldStone);
            CreateBodyPart("River Bank North", PrimitiveType.Cube, transformForWorld(),
                new Vector3(39.8f, 0.22f, 14f), new Vector3(1.1f, 0.4f, 28f), forest);
            CreateBodyPart("River Bank South", PrimitiveType.Cube, transformForWorld(),
                new Vector3(46.2f, 0.22f, 14f), new Vector3(1.1f, 0.4f, 28f), forestLight);

            // Stones, reeds and fallen timber make the watercourse less geometric.
            for (int i = 0; i < 8; i++)
            {
                float z = 4f + i * 3.2f;
                CreateBodyPart("River Boulder " + i, PrimitiveType.Sphere, transformForWorld(),
                    new Vector3(38.1f + (i % 2) * 9.5f, 0.35f, z),
                    new Vector3(0.65f + (i % 3) * 0.2f, 0.42f, 0.7f), oldStone);
            }
            CreateBodyPart("Fallen Tree Near Water", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(48f, 0.55f, 10f), new Vector3(0.22f, 2.8f, 0.22f), timber);
        }

        private static void CreateStrategicRoadNetwork()
        {
            Material asphalt = CreateEnemyMaterial(new Color(0.16f, 0.17f, 0.18f));
            Material asphaltWorn = CreateEnemyMaterial(new Color(0.25f, 0.25f, 0.23f));
            Material stoneRoad = CreateEnemyMaterial(new Color(0.48f, 0.47f, 0.42f));
            Material earthRoad = CreateEnemyMaterial(new Color(0.39f, 0.27f, 0.17f));
            Material rut = CreateEnemyMaterial(new Color(0.22f, 0.17f, 0.12f));
            Material roadside = CreateEnemyMaterial(new Color(0.28f, 0.32f, 0.20f));
            Material paleStone = CreateEnemyMaterial(new Color(0.57f, 0.53f, 0.45f));

            // Main paved artery from the fortress gate to the western and eastern strategic posts.
            CreateRoadSegment("Fortress West Asphalt Approach", new Vector3(0f, 0.045f, 25f),
                new Vector3(-24f, 0.045f, 21f), 4.8f, asphalt);
            CreateRoadSegment("West Outpost Asphalt Link", new Vector3(-24f, 0.045f, 21f),
                new Vector3(-43f, 0.045f, 18f), 4.2f, asphaltWorn);
            CreateRoadSegment("Fortress East Asphalt Approach", new Vector3(1f, 0.045f, 26f),
                new Vector3(23f, 0.045f, 32f), 4.8f, asphalt);
            CreateRoadSegment("East Outpost Asphalt Link", new Vector3(23f, 0.045f, 32f),
                new Vector3(43f, 0.045f, 36f), 4.2f, asphaltWorn);

            // Stone-paved routes lead to the Rova, the lake memorial and the old bridge.
            CreateRoadSegment("Stone Road - Fortress to Rova", new Vector3(-3f, 0.055f, 18f),
                new Vector3(-29f, 0.055f, -17f), 3.5f, stoneRoad);
            CreateRoadSegment("Stone Road - Village to Lake Memorial", new Vector3(13f, 0.055f, -24f),
                new Vector3(27f, 0.055f, -30f), 3.2f, stoneRoad);
            CreateRoadSegment("Stone Road - East Post to River Bridge", new Vector3(43f, 0.055f, 29f),
                new Vector3(39f, 0.055f, 7f), 3.1f, stoneRoad);

            // Rough, uneven laterite tracks connect abandoned places and the waterfall.
            CreateRoadSegment("Damaged Earth Track - West Ruins", new Vector3(-43f, 0.04f, 18f),
                new Vector3(-43f, 0.04f, -13f), 3.0f, earthRoad);
            CreateRoadSegment("Damaged Earth Track - Waterfall", new Vector3(39f, 0.04f, 7f),
                new Vector3(43f, 0.04f, 14f), 2.8f, earthRoad);
            CreateRoadSegment("Damaged Earth Track - Southern Fields", new Vector3(39f, 0.04f, -38f),
                new Vector3(35f, 0.04f, -47f), 2.6f, earthRoad);

            // Broken asphalt patches, wheel ruts and potholes make the rural roads look used.
            CreateRoadSegment("Asphalt Repair Patch West", new Vector3(-32f, 0.09f, 19.7f),
                new Vector3(-37f, 0.09f, 18.9f), 1.15f, asphaltWorn);
            CreateRoadSegment("Asphalt Repair Patch East", new Vector3(29f, 0.09f, 33.1f),
                new Vector3(34f, 0.09f, 34.1f), 1.05f, asphaltWorn);

            CreateRoadWear("West Track Rut A", new Vector3(-44.0f, 0.085f, 5f), 0f, rut);
            CreateRoadWear("West Track Rut B", new Vector3(-42.0f, 0.085f, -3f), 0f, rut);
            CreateRoadWear("West Track Pothole", new Vector3(-43.2f, 0.09f, -8f), 0f, rut);
            CreateRoadWear("Waterfall Track Pothole", new Vector3(41.8f, 0.09f, 10.5f), 32f, rut);
            CreateRoadWear("Southern Track Rut", new Vector3(37f, 0.085f, -43f), 24f, rut);

            // Low shoulders and scattered stones visually define the route edges.
            CreateRoadSegment("West Road Grass Shoulder", new Vector3(-46.0f, 0.015f, 2f),
                new Vector3(-46.0f, 0.015f, 18f), 0.65f, roadside);
            CreateRoadSegment("East Road Grass Shoulder", new Vector3(46.0f, 0.015f, 20f),
                new Vector3(46.0f, 0.015f, 35f), 0.65f, roadside);
            CreateBodyPart("West Roadside Milestone", PrimitiveType.Cube, transformForWorld(),
                new Vector3(-45.3f, 0.48f, 16f), new Vector3(0.35f, 0.9f, 0.35f), paleStone);
            CreateBodyPart("East Roadside Milestone", PrimitiveType.Cube, transformForWorld(),
                new Vector3(45.4f, 0.48f, 34f), new Vector3(0.35f, 0.9f, 0.35f), paleStone);

            // Direction signs help players read the routes at strategic junctions.
            CreateRoadSign("West Junction Direction Sign", new Vector3(-18f, 0f, 20f),
                8f, "FORTERESSE  |  ROYAUME");
            CreateRoadSign("West Ruins Direction Sign", new Vector3(-43f, 0f, 2f),
                0f, "RUINES  |  VIEILLE MAISON");
            CreateRoadSign("East Junction Direction Sign", new Vector3(22f, 0f, 31f),
                -15f, "POSTE EST  |  RIVIERE");
            CreateRoadSign("Lake Road Direction Sign", new Vector3(19f, 0f, -27f),
                25f, "LAC ANOSY  |  VILLAGE");
            CreateRoadSign("Waterfall Trail Direction Sign", new Vector3(42f, 0f, 11f),
                -25f, "CASCADE  |  SENTIER");

            // Drainage channels and simple roadside barriers protect steep or wet sections.
            CreateRoadSegment("West Road Drainage Ditch", new Vector3(-47.2f, 0.02f, 0f),
                new Vector3(-47.2f, 0.02f, 17f), 0.32f, rut);
            CreateRoadSegment("East Road Drainage Ditch", new Vector3(47.2f, 0.02f, 20f),
                new Vector3(47.2f, 0.02f, 35f), 0.32f, rut);
            for (int i = 0; i < 5; i++)
            {
                float z = 8.5f + i * 0.85f;
                CreateBodyPart("River Road Barrier Post", PrimitiveType.Cube, transformForWorld(),
                    new Vector3(41.2f, 0.48f, z), new Vector3(0.22f, 0.95f, 0.22f), paleStone);
            }
            CreateRoadSegment("River Road Timber Barrier", new Vector3(41.2f, 0.92f, 10.2f),
                new Vector3(41.2f, 0.92f, 13.1f), 0.18f, timber);
        }

        private static void CreatePostApocalypticOvergrowth(Material deepLeaves,
            Material brightLeaves, Material earth, Material oldStone, Material timber)
        {
            Material bark = CreateEnemyMaterial(new Color(0.19f, 0.13f, 0.085f));
            Material moss = CreateEnemyMaterial(new Color(0.18f, 0.30f, 0.13f));
            Material fern = CreateEnemyMaterial(new Color(0.24f, 0.39f, 0.16f));
            Material deadLeaves = CreateEnemyMaterial(new Color(0.31f, 0.25f, 0.16f));
            Material darkRuin = CreateEnemyMaterial(new Color(0.27f, 0.29f, 0.25f));

            // Broad forest wall around the playable perimeter; leave the strategic roads readable.
            for (int i = 0; i < 13; i++)
            {
                float z = -43f + i * 7.5f;
                float offset = (i % 3) * 2.1f;
                CreateOvergrowthTree("Western Forest Giant " + i,
                    new Vector3(-59f + offset, 0f, z), 1.0f + (i % 4) * 0.22f,
                    i % 2 == 0 ? deepLeaves : brightLeaves, bark);
                CreateOvergrowthTree("Eastern Forest Giant " + i,
                    new Vector3(59f - offset, 0f, z + 1.8f), 1.05f + (i % 3) * 0.25f,
                    i % 2 == 0 ? brightLeaves : deepLeaves, bark);
            }

            // Additional interior tree clusters make the forest feel continuous, not like a border.
            Vector3[] forestPositions =
            {
                new Vector3(-34f, 0f, 36f), new Vector3(-27f, 0f, 43f),
                new Vector3(-18f, 0f, 51f), new Vector3(18f, 0f, 51f),
                new Vector3(29f, 0f, 45f), new Vector3(34f, 0f, 37f),
                new Vector3(-55f, 0f, -29f), new Vector3(-49f, 0f, -37f),
                new Vector3(52f, 0f, -30f), new Vector3(48f, 0f, -39f),
                new Vector3(-32f, 0f, 8f), new Vector3(33f, 0f, -2f),
                new Vector3(-28f, 0f, -47f), new Vector3(27f, 0f, -52f)
            };
            for (int i = 0; i < forestPositions.Length; i++)
            {
                CreateOvergrowthTree("Interior Reclaimed Tree " + i, forestPositions[i],
                    0.82f + (i % 4) * 0.16f, i % 2 == 0 ? deepLeaves : brightLeaves, bark);
            }

            // Low vegetation, ferns and tangled brush fill empty ground without blocking paths.
            for (int i = 0; i < 42; i++)
            {
                float x = -54f + (i % 7) * 17f + ((i % 2) * 2.4f);
                float z = -49f + (i / 7) * 18f + ((i % 3) * 2.1f);
                if (Mathf.Abs(x) < 7f && z > 10f && z < 31f) continue;
                CreateForestBrush("Overgrown Fern Cluster " + i,
                    new Vector3(x, 0f, z), i % 2 == 0 ? fern : moss, earth);
            }

            // Nature breaks through old roads and covers the abandoned homestead.
            CreateBodyPart("Moss Carpet at Abandoned House", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(-43f, 0.12f, -13f), new Vector3(7.4f, 0.22f, 5.6f), moss);
            CreateBodyPart("Collapsed Wall Moss", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(-45.7f, 1.25f, -13.8f), new Vector3(1.5f, 0.45f, 2.2f), moss);
            CreateBodyPart("Ruin Rubble A", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(-39.7f, 0.32f, -15.1f), new Vector3(1.7f, 0.45f, 1.1f), oldStone);
            CreateBodyPart("Ruin Rubble B", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(-47.3f, 0.28f, -10.4f), new Vector3(1.2f, 0.38f, 1.4f), darkRuin);

            // Vines hang from damaged structures and old roadside barriers.
            for (int i = 0; i < 7; i++)
            {
                float x = -46.5f + i * 1.05f;
                CreateBodyPart("Ruin Hanging Vine " + i, PrimitiveType.Cylinder, transformForWorld(),
                    new Vector3(x, 1.65f - (i % 3) * 0.22f, -15.55f),
                    new Vector3(0.045f, 1.25f + (i % 2) * 0.35f, 0.045f), fern);
            }

            // Fallen trunks and dead trees create a quiet post-apocalyptic atmosphere.
            CreateBodyPart("Fallen Forest Trunk A", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-31f, 0.48f, 30f), new Vector3(0.38f, 3.6f, 0.38f), bark);
            CreateBodyPart("Fallen Forest Trunk B", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(29f, 0.42f, -43f), new Vector3(0.32f, 2.8f, 0.32f), bark);
            CreateDeadTree("Dead Tree Silhouette A", new Vector3(-37f, 0f, -34f), bark);
            CreateDeadTree("Dead Tree Silhouette B", new Vector3(37f, 0f, 39f), bark);

            // Grass and moss reclaim broken sections of asphalt, but keep a drivable center line.
            for (int i = 0; i < 9; i++)
            {
                float z = 18.5f + i * 1.6f;
                CreateBodyPart("Roadside Grass Intrusion West " + i, PrimitiveType.Sphere,
                    transformForWorld(), new Vector3(-26f - (i % 2) * 0.7f, 0.14f, z),
                    new Vector3(0.65f, 0.18f, 0.95f), i % 2 == 0 ? moss : fern);
                CreateBodyPart("Roadside Grass Intrusion East " + i, PrimitiveType.Sphere,
                    transformForWorld(), new Vector3(25f + (i % 2) * 0.7f, 0.14f, z + 4f),
                    new Vector3(0.62f, 0.17f, 0.9f), i % 2 == 0 ? fern : moss);
            }

            // Small debris and leaf piles around forgotten roadside infrastructure.
            for (int i = 0; i < 12; i++)
            {
                float x = -48f + (i % 4) * 2.1f;
                float z = 8f + (i / 4) * 3.2f;
                CreateBodyPart("Old Road Debris " + i, PrimitiveType.Sphere, transformForWorld(),
                    new Vector3(x, 0.16f, z), new Vector3(0.55f, 0.22f, 0.42f),
                    i % 2 == 0 ? deadLeaves : oldStone);
            }
        }

        private static void CreateCivilizationRemnants()
        {
            Material crackedConcrete = CreateEnemyMaterial(new Color(0.34f, 0.33f, 0.29f));
            Material fadedBrick = CreateEnemyMaterial(new Color(0.39f, 0.20f, 0.15f));
            Material rustedMetal = CreateEnemyMaterial(new Color(0.29f, 0.18f, 0.13f));
            Material rottenWood = CreateEnemyMaterial(new Color(0.23f, 0.16f, 0.10f));
            Material dirtyGlass = CreateEnemyMaterial(new Color(0.22f, 0.29f, 0.27f));
            Material fadedSign = CreateEnemyMaterial(new Color(0.39f, 0.36f, 0.27f));

            // A former roadside service stop: a collapsed shelter, bench and broken sign.
            CreateBodyPart("Abandoned Bus Stop Concrete Pad", PrimitiveType.Cube, transformForWorld(),
                new Vector3(-25f, 0.12f, 2f), new Vector3(7f, 0.24f, 4.5f), crackedConcrete);
            CreateBodyPart("Bus Stop Rear Wall", PrimitiveType.Cube, transformForWorld(),
                new Vector3(-27.8f, 1.25f, 2f), new Vector3(0.22f, 2.5f, 4.2f), fadedBrick);
            CreateBodyPart("Bus Stop Broken Roof", PrimitiveType.Cube, transformForWorld(),
                new Vector3(-25f, 2.55f, 2f), new Vector3(6.5f, 0.22f, 4.1f), rustedMetal);
            CreateBodyPart("Bus Stop Fallen Roof Panel", PrimitiveType.Cube, transformForWorld(),
                new Vector3(-23.1f, 0.55f, 3.5f), new Vector3(2.8f, 0.16f, 1.5f), rustedMetal);
            CreateBodyPart("Bus Stop Bench", PrimitiveType.Cube, transformForWorld(),
                new Vector3(-25.2f, 0.58f, 0.7f), new Vector3(2.4f, 0.18f, 0.55f), rottenWood);
            CreateBodyPart("Bus Stop Sign Post", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-21.1f, 1.4f, 0.1f), new Vector3(0.09f, 1.4f, 0.09f), rustedMetal);
            CreateBodyPart("Bus Stop Faded Sign", PrimitiveType.Cube, transformForWorld(),
                new Vector3(-21.1f, 2.65f, 0.1f), new Vector3(1.15f, 0.72f, 0.12f), fadedSign);

            // A small abandoned roadside shop, visibly damaged but still recognizable.
            CreateBodyPart("Ruined Roadside Shop Foundation", PrimitiveType.Cube, transformForWorld(),
                new Vector3(29f, 0.16f, -8f), new Vector3(8f, 0.32f, 6f), crackedConcrete);
            CreateBodyPart("Ruined Shop Left Wall", PrimitiveType.Cube, transformForWorld(),
                new Vector3(25.2f, 1.35f, -8f), new Vector3(0.28f, 2.7f, 5.8f), fadedBrick);
            CreateBodyPart("Ruined Shop Rear Wall", PrimitiveType.Cube, transformForWorld(),
                new Vector3(29f, 1.15f, -10.8f), new Vector3(7.5f, 2.3f, 0.28f), fadedBrick);
            CreateBodyPart("Ruined Shop Torn Roof", PrimitiveType.Cube, transformForWorld(),
                new Vector3(30.2f, 2.65f, -8.1f), new Vector3(4.8f, 0.2f, 5.6f), rustedMetal);
            CreateBodyPart("Ruined Shop Broken Window", PrimitiveType.Cube, transformForWorld(),
                new Vector3(29.8f, 1.55f, -8.15f), new Vector3(1.8f, 0.9f, 0.08f), dirtyGlass);
            CreateBodyPart("Shop Fallen Signboard", PrimitiveType.Cube, transformForWorld(),
                new Vector3(33.6f, 0.55f, -6.2f), new Vector3(2.4f, 0.16f, 0.8f), fadedSign);
            CreateBodyPart("Shop Rubble Pile", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(25.7f, 0.38f, -5.4f), new Vector3(2.1f, 0.65f, 1.5f), crackedConcrete);

            // Old electricity infrastructure: leaning poles and slack, broken cable spans.
            Vector3[] polePositions =
            {
                new Vector3(-18f, 0f, 12f), new Vector3(-31f, 0f, 8f),
                new Vector3(-43f, 0f, 3f), new Vector3(18f, 0f, -2f)
            };
            for (int i = 0; i < polePositions.Length; i++)
            {
                GameObject pole = new GameObject("Abandoned Power Pole " + i);
                pole.transform.position = polePositions[i];
                pole.transform.rotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? -7f : 6f);
                CreateBodyPart("Weathered Utility Post", PrimitiveType.Cylinder, pole.transform,
                    new Vector3(0f, 3.2f, 0f), new Vector3(0.16f, 3.2f, 0.16f), rottenWood);
                CreateBodyPart("Broken Cross Arm", PrimitiveType.Cube, pole.transform,
                    new Vector3(0f, 5.8f, 0f), new Vector3(2.1f, 0.16f, 0.2f), rustedMetal);
                CreateBodyPart("Insulator Left", PrimitiveType.Sphere, pole.transform,
                    new Vector3(-0.82f, 5.95f, 0f), new Vector3(0.22f, 0.28f, 0.22f), dirtyGlass);
                CreateBodyPart("Insulator Right", PrimitiveType.Sphere, pole.transform,
                    new Vector3(0.82f, 5.95f, 0f), new Vector3(0.22f, 0.28f, 0.22f), dirtyGlass);
            }
            CreateBodyPart("Collapsed Utility Pole", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-38f, 0.28f, 1.5f), new Vector3(0.18f, 3.8f, 0.18f), rottenWood);

            // Rural remains: a dry well, damaged fence and a half-buried water tank.
            CreateBodyPart("Abandoned Stone Well Rim", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-49f, 0.42f, -18f), new Vector3(1.2f, 0.42f, 1.2f), crackedConcrete);
            CreateBodyPart("Dry Well Dark Opening", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-49f, 0.86f, -18f), new Vector3(0.78f, 0.035f, 0.78f), rustedMetal);
            for (int i = 0; i < 5; i++)
            {
                CreateBodyPart("Broken Homestead Fence Post " + i, PrimitiveType.Cube, transformForWorld(),
                    new Vector3(-53f + i * 1.6f, 0.55f, -20.8f), new Vector3(0.16f, 1.1f, 0.16f), rottenWood);
            }
            CreateBodyPart("Abandoned Water Tank", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(35f, 0.8f, -14f), new Vector3(1.3f, 0.8f, 1.3f), rustedMetal);
            CreateBodyPart("Water Tank Broken Support", PrimitiveType.Cube, transformForWorld(),
                new Vector3(35f, 0.18f, -14f), new Vector3(3.4f, 0.36f, 2.8f), crackedConcrete);

            // Small traces of daily life left behind: scattered containers and a handcart.
            CreateBarrel("Civilization Remnant Rusted Drum", new Vector3(27f, 0f, -4.5f), rustedMetal);
            CreateBodyPart("Abandoned Handcart Frame", PrimitiveType.Cube, transformForWorld(),
                new Vector3(-45.5f, 0.35f, -7f), new Vector3(2.2f, 0.16f, 1.1f), rustedMetal);
            CreateBodyPart("Handcart Broken Handle", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-46.8f, 0.48f, -7f), new Vector3(0.07f, 1.2f, 0.07f), rottenWood);
        }

        private static void CreateOuterWorldExpansion()
        {
            Material deepForest = CreateEnemyMaterial(new Color(0.08f, 0.20f, 0.10f));
            Material forestGreen = CreateEnemyMaterial(new Color(0.15f, 0.30f, 0.13f));
            Material bark = CreateEnemyMaterial(new Color(0.19f, 0.13f, 0.08f));
            Material oldConcrete = CreateEnemyMaterial(new Color(0.32f, 0.31f, 0.28f));
            Material brick = CreateEnemyMaterial(new Color(0.36f, 0.18f, 0.13f));
            Material rust = CreateEnemyMaterial(new Color(0.27f, 0.16f, 0.11f));
            Material dirt = CreateEnemyMaterial(new Color(0.32f, 0.22f, 0.14f));
            Material deadGrass = CreateEnemyMaterial(new Color(0.27f, 0.29f, 0.16f));

            // The original fortress district remains the central safe pocket.
            // The outer wilderness now spans a 600m x 600m continuous terrain with four remote regions.
            // Four long tracks connect the old map edge to distant points of interest.
            CreateRoadSegment("Outer Track - West Expedition", new Vector3(-56f, 0.045f, 22f),
                new Vector3(-125f, 0.045f, 45f), 3.4f, dirt);
            CreateRoadSegment("Outer Track - North Expedition", new Vector3(-8f, 0.045f, 55f),
                new Vector3(-28f, 0.045f, 125f), 3.2f, dirt);
            CreateRoadSegment("Outer Track - Eastern Expedition", new Vector3(55f, 0.045f, 20f),
                new Vector3(124f, 0.045f, 4f), 3.5f, dirt);
            CreateRoadSegment("Outer Track - Southern Expedition", new Vector3(16f, 0.045f, -55f),
                new Vector3(62f, 0.045f, -124f), 3.2f, dirt);

            // Remote abandoned hamlet: a handful of ruined homes around a silent square.
            CreateBlock("Forgotten Hamlet Cracked Square", new Vector3(91f, 0.10f, -83f),
                new Vector3(18f, 0.2f, 15f), oldConcrete);
            for (int i = 0; i < 4; i++)
            {
                float x = 78f + (i % 2) * 25f;
                float z = -99f + (i / 2) * 28f;
                CreateBlock("Hamlet Ruined House Foundation " + i,
                    new Vector3(x, 0.14f, z), new Vector3(9f, 0.28f, 7f), oldConcrete);
                CreateBlock("Hamlet Broken Wall A " + i,
                    new Vector3(x - 3.9f, 1.35f, z), new Vector3(0.3f, 2.7f, 6.5f), brick);
                CreateBlock("Hamlet Broken Wall B " + i,
                    new Vector3(x, 0.95f, z + 3.2f), new Vector3(7.5f, 1.9f, 0.3f), brick);
                CreateBlock("Hamlet Fallen Roof " + i,
                    new Vector3(x + 1.8f, 0.55f, z - 1.5f), new Vector3(4.5f, 0.18f, 3.2f), rust);
            }
            CreateBodyPart("Hamlet Old Water Pump", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(91f, 0.8f, -82f), new Vector3(0.42f, 0.8f, 0.42f), rust);
            CreateBodyPart("Hamlet Broken Monument Base", PrimitiveType.Cube, transformForWorld(),
                new Vector3(91f, 0.45f, -89f), new Vector3(2.8f, 0.9f, 2.8f), oldConcrete);

            // Northern industrial remains: empty warehouse shell, loading platform and tanks.
            CreateBlock("Old Factory Loading Yard", new Vector3(-91f, 0.12f, 91f),
                new Vector3(24f, 0.24f, 18f), oldConcrete);
            CreateBlock("Factory Rear Wall", new Vector3(-91f, 3.2f, 100f),
                new Vector3(22f, 6.4f, 0.45f), brick);
            CreateBlock("Factory Side Wall", new Vector3(-102f, 2.5f, 91f),
                new Vector3(0.45f, 5f, 18f), brick);
            CreateBlock("Factory Collapsed Roof Slab", new Vector3(-87f, 4.1f, 92f),
                new Vector3(11f, 0.35f, 8f), rust);
            CreateBodyPart("Factory Rusted Storage Tank", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-76f, 2.2f, 99f), new Vector3(2.8f, 2.2f, 2.8f), rust);
            CreateBodyPart("Factory Fallen Chimney", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-106f, 0.55f, 82f), new Vector3(0.55f, 4.2f, 0.55f), oldConcrete)
                .transform.rotation = Quaternion.Euler(0f, 0f, 78f);

            // Eastern checkpoint ruins: a damaged road barrier and a deserted guard hut.
            CreateBlock("Eastern Checkpoint Concrete Pad", new Vector3(113f, 0.12f, 15f),
                new Vector3(13f, 0.24f, 9f), oldConcrete);
            CreateBlock("Eastern Checkpoint Hut Wall", new Vector3(117f, 1.2f, 18f),
                new Vector3(5.5f, 2.4f, 0.3f), brick);
            CreateBlock("Eastern Checkpoint Fallen Roof", new Vector3(113f, 0.48f, 12f),
                new Vector3(6f, 0.2f, 4f), rust);
            CreateBlock("Eastern Checkpoint Broken Barrier", new Vector3(102f, 0.75f, 8f),
                new Vector3(5.5f, 0.18f, 0.25f), rust);

            // A large broken communications mast is visible above the western canopy.
            CreateBodyPart("Old Radio Mast Base", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-119f, 0.45f, 46f), new Vector3(1.2f, 0.45f, 1.2f), oldConcrete);
            CreateBodyPart("Old Radio Mast Fallen Section", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-116f, 5.0f, 43f), new Vector3(0.24f, 8f, 0.24f), rust)
                .transform.rotation = Quaternion.Euler(0f, 0f, 24f);

            // Dense forest belts occupy the spaces between distant locations.
            for (int i = 0; i < 18; i++)
            {
                float z = -132f + i * 15f;
                float offset = (i % 3) * 3.5f;
                CreateOvergrowthTree("Far West Forest Giant " + i,
                    new Vector3(-139f + offset, 0f, z), 1.0f + (i % 4) * 0.18f,
                    i % 2 == 0 ? deepForest : forestGreen, bark);
                CreateOvergrowthTree("Far East Forest Giant " + i,
                    new Vector3(139f - offset, 0f, z + 5f), 1.0f + (i % 3) * 0.2f,
                    i % 2 == 0 ? forestGreen : deepForest, bark);
            }
            for (int i = 0; i < 16; i++)
            {
                float x = -120f + i * 16f;
                CreateOvergrowthTree("Far Northern Forest Giant " + i,
                    new Vector3(x, 0f, 139f - (i % 3) * 3f), 0.95f + (i % 4) * 0.2f,
                    i % 2 == 0 ? deepForest : forestGreen, bark);
                CreateOvergrowthTree("Far Southern Forest Giant " + i,
                    new Vector3(x + 4f, 0f, -139f + (i % 2) * 4f), 1.0f + (i % 3) * 0.2f,
                    i % 2 == 0 ? forestGreen : deepForest, bark);
            }

            // Scattered clearings keep the abandoned landmarks readable from a distance.
            for (int i = 0; i < 28; i++)
            {
                float x = -126f + (i % 7) * 38f;
                float z = -112f + (i / 7) * 72f + (i % 3) * 5f;
                if (Mathf.Abs(x) < 72f && Mathf.Abs(z) < 72f) continue;
                CreateForestBrush("Far Wilderness Brush " + i,
                    new Vector3(x, 0f, z), i % 2 == 0 ? forestGreen : deadGrass, dirt);
            }

            // Broken rural fence lines and roadside debris hint at former farms.
            for (int i = 0; i < 9; i++)
            {
                float x = 58f + i * 2.2f;
                CreateBodyPart("Forgotten Farm Fence Post " + i, PrimitiveType.Cube,
                    transformForWorld(), new Vector3(x, 0.55f, -48f),
                    new Vector3(0.16f, 1.1f, 0.16f), bark);
            }
            CreateBodyPart("Forgotten Farm Fallen Cart", PrimitiveType.Cube, transformForWorld(),
                new Vector3(83f, 0.35f, 58f), new Vector3(3.2f, 0.4f, 1.8f), rust);

            // Three distinct remote biomes break the visual monotony of the wilderness.
            CreateDistinctOuterBiomes();
        }

        private static void CreateDistinctOuterBiomes()
        {
            Material jungleDark = CreateEnemyMaterial(new Color(0.055f, 0.16f, 0.075f));
            Material jungleMid = CreateEnemyMaterial(new Color(0.10f, 0.25f, 0.11f));
            Material jungleBark = CreateEnemyMaterial(new Color(0.16f, 0.105f, 0.065f));
            Material sand = CreateEnemyMaterial(new Color(0.70f, 0.57f, 0.36f));
            Material duneLight = CreateEnemyMaterial(new Color(0.82f, 0.69f, 0.46f));
            Material dryRock = CreateEnemyMaterial(new Color(0.43f, 0.34f, 0.23f));
            Material dryWood = CreateEnemyMaterial(new Color(0.25f, 0.18f, 0.11f));
            Material lakeWater = CreateEnemyMaterial(new Color(0.055f, 0.29f, 0.39f));
            Material lakeShallow = CreateEnemyMaterial(new Color(0.12f, 0.40f, 0.43f));
            Material shore = CreateEnemyMaterial(new Color(0.39f, 0.36f, 0.27f));
            Material reedGreen = CreateEnemyMaterial(new Color(0.28f, 0.34f, 0.13f));

            // GREAT FOREST - a deep, continuous canopy with a few winding clearings.
            CreateBodyPart("Great Forest Moss Clearing", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(-82f, 0.015f, -58f), new Vector3(43f, 0.035f, 39f), jungleDark);
            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 6; col++)
                {
                    if ((row == 2 && col == 2) || (row == 3 && col == 3) ||
                        (row == 1 && col == 4)) continue;
                    float x = -111f + col * 11.5f + (row % 2) * 3.2f;
                    float z = -88f + row * 11.5f;
                    float scale = 1.15f + ((row * 3 + col) % 4) * 0.22f;
                    CreateOvergrowthTree("Great Forest Ancient Tree " + row + "-" + col,
                        new Vector3(x, 0f, z), scale,
                        (row + col) % 2 == 0 ? jungleDark : jungleMid, jungleBark);
                }
            }
            // Ferns and fallen trunks make the forest floor feel crowded and reclaimed.
            for (int i = 0; i < 12; i++)
            {
                float x = -108f + (i % 4) * 17f;
                float z = -96f + (i / 4) * 19f;
                CreateForestBrush("Great Forest Fern Cluster " + i,
                    new Vector3(x, 0f, z), jungleMid, jungleBark);
            }
            CreateDeadTree("Great Forest Fallen Dead Tree", new Vector3(-55f, 0f, -91f), jungleBark);
            CreateBodyPart("Great Forest Fallen Log", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(-72f, 0.55f, -42f), new Vector3(0.42f, 5.8f, 0.42f), jungleBark)
                .transform.rotation = Quaternion.Euler(0f, 0f, 76f);

            // DESERT - pale dunes, exposed rock, dead trees and a forgotten dry well.
            CreateBodyPart("Outer Desert Sand Basin", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(82f, 0.018f, 83f), new Vector3(52f, 0.045f, 45f), sand);
            for (int i = 0; i < 9; i++)
            {
                float x = 48f + (i % 3) * 29f + (i % 2) * 5f;
                float z = 54f + (i / 3) * 28f;
                GameObject dune = CreateBodyPart("Desert Wind Dune " + i,
                    PrimitiveType.Sphere, transformForWorld(),
                    new Vector3(x, 0.35f + (i % 3) * 0.18f, z),
                    new Vector3(13f + (i % 2) * 4f, 0.75f + (i % 3) * 0.2f, 7f + (i % 3) * 2f),
                    i % 2 == 0 ? duneLight : sand);
                dune.transform.rotation = Quaternion.Euler(0f, (i * 23f) % 180f, 0f);
            }
            for (int i = 0; i < 8; i++)
            {
                float x = 45f + (i % 4) * 23f;
                float z = 105f + (i / 4) * 13f;
                CreateBodyPart("Desert Exposed Rock " + i, PrimitiveType.Sphere, transformForWorld(),
                    new Vector3(x, 0.45f, z), new Vector3(2.5f, 0.8f, 2.1f), dryRock);
            }
            CreateBodyPart("Desert Abandoned Dry Well", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(103f, 0.55f, 74f), new Vector3(2.2f, 0.55f, 2.2f), dryRock);
            CreateBodyPart("Desert Well Dark Opening", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(103f, 1.12f, 74f), new Vector3(1.45f, 0.035f, 1.45f), dryWood);
            CreateDeadTree("Desert Dead Tree A", new Vector3(62f, 0f, 66f), dryWood);
            CreateDeadTree("Desert Dead Tree B", new Vector3(118f, 0f, 105f), dryWood);
            CreateBlock("Desert Abandoned Shelter Wall", new Vector3(69f, 1.1f, 111f),
                new Vector3(7f, 2.2f, 0.35f), dryRock);
            CreateBlock("Desert Shelter Fallen Roof", new Vector3(72f, 0.45f, 109f),
                new Vector3(5f, 0.18f, 3.5f), dryWood);

            // GREAT LAKE - broad water surface, irregular-looking banks, shallows and a tiny island.
            CreateBodyPart("Great Outer Lake Water", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(34f, 0.12f, -68f), new Vector3(38f, 0.16f, 28f), lakeWater);
            CreateBodyPart("Great Lake Western Shallows", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(4f, 0.14f, -68f), new Vector3(12f, 0.10f, 22f), lakeShallow);
            CreateBodyPart("Great Lake Eastern Shallows", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(64f, 0.14f, -68f), new Vector3(12f, 0.10f, 21f), lakeShallow);
            CreateBodyPart("Great Lake Island", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(38f, 0.28f, -66f), new Vector3(5.2f, 0.34f, 4.1f), jungleMid);
            CreateTree("Great Lake Island Tree", new Vector3(38f, 0.35f, -66f), jungleMid);
            // Broken landing pier on the northern bank, partly reclaimed by plants.
            CreateBlock("Great Lake Old Pier Deck", new Vector3(34f, 0.42f, -36f),
                new Vector3(8f, 0.28f, 3.5f), dryWood);
            for (int i = 0; i < 4; i++)
                CreateBodyPart("Great Lake Pier Post " + i, PrimitiveType.Cylinder, transformForWorld(),
                    new Vector3(31f + i * 2f, 0.05f, -37f), new Vector3(0.18f, 0.65f, 0.18f), dryWood);
            CreateBlock("Great Lake Broken Pier Plank", new Vector3(39f, 0.58f, -35f),
                new Vector3(3.5f, 0.16f, 0.55f), dryWood);
            for (int i = 0; i < 10; i++)
            {
                float angle = i * 36f * Mathf.Deg2Rad;
                float x = 34f + Mathf.Cos(angle) * (39f + (i % 3) * 2f);
                float z = -68f + Mathf.Sin(angle) * (29f + (i % 2) * 2f);
                CreateBodyPart("Great Lake Shore Boulder " + i, PrimitiveType.Sphere, transformForWorld(),
                    new Vector3(x, 0.38f, z), new Vector3(1.2f, 0.75f, 1.35f), shore);
            }
            for (int i = 0; i < 8; i++)
            {
                float x = 2f + i * 8.5f;
                CreateBodyPart("Great Lake Reeds " + i, PrimitiveType.Capsule, transformForWorld(),
                    new Vector3(x, 0.75f, -39f - (i % 3) * 2f),
                    new Vector3(0.13f, 0.85f, 0.13f), reedGreen);
            }

            CreateBiomeTransitions(jungleMid, jungleBark, dryRock, dryWood, shore, lakeShallow);
        }

        private static void CreateBiomeTransitions(Material forest, Material bark,
            Material desertRock, Material dryWood, Material stone, Material streamWater)
        {
            // A narrow valley opens between the great forest and the lake basin.
            Material valleyEarth = CreateEnemyMaterial(new Color(0.31f, 0.25f, 0.18f));
            Material cliffRock = CreateEnemyMaterial(new Color(0.34f, 0.32f, 0.28f));
            Material gravel = CreateEnemyMaterial(new Color(0.46f, 0.42f, 0.34f));
            CreateRoadSegment("Forest To Lake Winding Stone Trail",
                new Vector3(-55f, 0.05f, -52f), new Vector3(-15f, 0.05f, -43f), 2.5f, gravel);
            CreateRoadSegment("Lake Basin Shore Trail",
                new Vector3(-15f, 0.05f, -43f), new Vector3(28f, 0.05f, -37f), 2.8f, gravel);

            for (int i = 0; i < 7; i++)
            {
                float z = -84f + i * 12f;
                float height = 3.5f + (i % 3) * 1.1f;
                CreateBodyPart("Valley Western Cliff " + i, PrimitiveType.Sphere, transformForWorld(),
                    new Vector3(-27f - (i % 2) * 3f, height, z),
                    new Vector3(5.2f, height, 7.5f), cliffRock);
                CreateBodyPart("Valley Eastern Cliff " + i, PrimitiveType.Sphere, transformForWorld(),
                    new Vector3(-1f + (i % 2) * 2f, height + 0.5f, z + 3f),
                    new Vector3(4.8f, height + 0.5f, 7f), cliffRock);
            }
            for (int i = 0; i < 9; i++)
            {
                float x = -22f + i * 5.3f;
                CreateBodyPart("Valley Stream Stone " + i, PrimitiveType.Sphere, transformForWorld(),
                    new Vector3(x, 0.18f, -59f + (i % 3) * 2.4f),
                    new Vector3(0.9f, 0.32f, 1.1f), stone);
            }
            CreateBodyPart("Valley Shallow Water Run",
                PrimitiveType.Cube, transformForWorld(),
                new Vector3(-1f, 0.035f, -56f), new Vector3(2.1f, 0.055f, 25f), streamWater);
            CreateOvergrowthTree("Valley Lone Giant Tree",
                new Vector3(-18f, 0f, -45f), 1.25f, forest, bark);
            CreateForestBrush("Valley Fern Patch A", new Vector3(-32f, 0f, -49f), forest, bark);
            CreateForestBrush("Valley Fern Patch B", new Vector3(-8f, 0f, -76f), forest, bark);

            // A rugged escarpment marks the gradual change from green land to desert.
            CreateRoadSegment("Eastern Desert Access Track",
                new Vector3(113f, 0.05f, 18f), new Vector3(91f, 0.05f, 57f), 2.7f, gravel);
            for (int i = 0; i < 8; i++)
            {
                float x = 48f + i * 12f;
                float z = 39f + (i % 3) * 4f;
                CreateBodyPart("Desert Border Escarpment " + i, PrimitiveType.Sphere,
                    transformForWorld(), new Vector3(x, 1.0f + (i % 3) * 0.6f, z),
                    new Vector3(5.5f, 2.0f + (i % 3) * 0.8f, 4.2f), desertRock);
            }
            // Dry seasonal riverbed cuts across the sand, with scattered stones.
            CreateRoadSegment("Desert Dry Riverbed North",
                new Vector3(53f, 0.045f, 94f), new Vector3(91f, 0.045f, 118f), 3.8f, valleyEarth);
            CreateRoadSegment("Desert Dry Riverbed South",
                new Vector3(91f, 0.045f, 118f), new Vector3(126f, 0.045f, 94f), 3.2f, valleyEarth);
            for (int i = 0; i < 12; i++)
            {
                float x = 52f + i * 6.1f;
                float z = 93f + (i % 4) * 5.5f;
                CreateBodyPart("Desert Dry Creek Pebble " + i, PrimitiveType.Sphere,
                    transformForWorld(), new Vector3(x, 0.16f, z),
                    new Vector3(0.55f, 0.24f, 0.72f), dryWood);
            }

            // A rocky overlook gives a clear view across the large lake.
            CreateRoadSegment("Great Lake Southern Lookout Trail",
                new Vector3(52f, 0.05f, -111f), new Vector3(42f, 0.05f, -101f), 2.2f, gravel);
            for (int i = 0; i < 5; i++)
            {
                CreateBodyPart("Lake Southern Lookout Rock " + i, PrimitiveType.Sphere,
                    transformForWorld(), new Vector3(12f + i * 13f, 1.2f + (i % 2), -103f),
                    new Vector3(4.2f, 2.3f, 3.8f), cliffRock);
            }

            CreateBiomeLandmarks(forest, bark, desertRock, dryWood, stone);
        }

        private static void CreateBiomeLandmarks(Material forest, Material bark,
            Material desertRock, Material dryWood, Material lakeStone)
        {
            Material rust = CreateEnemyMaterial(new Color(0.34f, 0.16f, 0.09f));
            Material fadedCloth = CreateEnemyMaterial(new Color(0.39f, 0.35f, 0.25f));
            Material paleStone = CreateEnemyMaterial(new Color(0.57f, 0.53f, 0.43f));

            // FOREST: a forgotten field station swallowed by roots and undergrowth.
            CreateBlock("Forest Abandoned Field Station Floor", new Vector3(-99f, 0.16f, -51f),
                new Vector3(8f, 0.32f, 6f), lakeStone);
            CreateBlock("Forest Field Station Rear Wall", new Vector3(-99f, 1.45f, -54f),
                new Vector3(7.5f, 2.6f, 0.3f), bark);
            CreateBlock("Forest Field Station Broken Side Wall", new Vector3(-103f, 1.0f, -51f),
                new Vector3(0.3f, 1.8f, 4.5f), bark);
            CreateBlock("Forest Field Station Fallen Roof", new Vector3(-97f, 2.35f, -50f),
                new Vector3(5.5f, 0.22f, 3.2f), dryWood);
            CreateBodyPart("Forest Field Station Radio Mast", PrimitiveType.Cylinder,
                transformForWorld(), new Vector3(-94f, 3.3f, -54f),
                new Vector3(0.12f, 3.3f, 0.12f), rust);
            CreateBodyPart("Forest Field Station Signal Dish", PrimitiveType.Cylinder,
                transformForWorld(), new Vector3(-94f, 5.9f, -54f),
                new Vector3(0.8f, 0.08f, 0.8f), paleStone);
            CreateBodyPart("Forest Station Overgrown Boulder", PrimitiveType.Sphere,
                transformForWorld(), new Vector3(-104f, 0.7f, -47f),
                new Vector3(2.8f, 1.2f, 2.4f), forest);
            CreateRoadSign("Forest Station Trail Marker", new Vector3(-91f, 0f, -45f),
                28f, "FIELD STATION");

            // DESERT: a half-buried supply truck and a damaged long-range beacon.
            GameObject truck = new GameObject("Desert Half Buried Supply Truck");
            truck.transform.position = new Vector3(91f, 0.18f, 88f);
            truck.transform.rotation = Quaternion.Euler(0f, 24f, -7f);
            CreateBodyPart("Truck Rusted Chassis", PrimitiveType.Cube, truck.transform,
                new Vector3(0f, 0.75f, 0f), new Vector3(5.8f, 0.65f, 2.5f), rust);
            CreateBodyPart("Truck Cab", PrimitiveType.Cube, truck.transform,
                new Vector3(-1.55f, 1.65f, 0f), new Vector3(2.25f, 1.35f, 2.35f), dryWood);
            CreateBodyPart("Truck Windshield", PrimitiveType.Cube, truck.transform,
                new Vector3(-1.55f, 1.8f, -1.19f), new Vector3(1.5f, 0.72f, 0.06f), paleStone);
            for (int i = 0; i < 4; i++)
                CreateBodyPart("Truck Wheel " + i, PrimitiveType.Cylinder, truck.transform,
                    new Vector3(i < 2 ? -1.8f : 1.8f, 0.42f, i % 2 == 0 ? -1.28f : 1.28f),
                    new Vector3(0.72f, 0.22f, 0.72f), rust).transform.rotation =
                    Quaternion.Euler(0f, 0f, 90f);
            CreateBodyPart("Desert Beacon Base", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(118f, 1.1f, 109f), new Vector3(0.8f, 1.1f, 0.8f), rust);
            CreateBodyPart("Desert Beacon Mast", PrimitiveType.Cylinder, transformForWorld(),
                new Vector3(118f, 5.1f, 109f), new Vector3(0.16f, 4.1f, 0.16f), dryWood);
            CreateBodyPart("Desert Beacon Crossbar", PrimitiveType.Cube, transformForWorld(),
                new Vector3(118f, 7.8f, 109f), new Vector3(3.2f, 0.16f, 0.18f), rust);
            CreateBodyPart("Desert Buried Supply Crate", PrimitiveType.Cube, transformForWorld(),
                new Vector3(84f, 0.35f, 96f), new Vector3(1.8f, 0.7f, 1.5f), fadedCloth);
            CreateRoadSign("Desert Beacon Trail Marker", new Vector3(108f, 0f, 96f),
                -18f, "OLD BEACON");

            // LAKE: a stranded wooden boat and a small abandoned fishing shelter.
            GameObject boat = new GameObject("Great Lake Stranded Fishing Boat");
            boat.transform.position = new Vector3(8f, 0.18f, -48f);
            boat.transform.rotation = Quaternion.Euler(0f, -17f, 8f);
            CreateBodyPart("Fishing Boat Hull", PrimitiveType.Cube, boat.transform,
                new Vector3(0f, 0.25f, 0f), new Vector3(5.5f, 0.42f, 1.35f), dryWood);
            CreateBodyPart("Fishing Boat Bow", PrimitiveType.Cube, boat.transform,
                new Vector3(-2.55f, 0.38f, 0f), new Vector3(1.2f, 0.34f, 1.0f), bark);
            CreateBodyPart("Fishing Boat Broken Seat", PrimitiveType.Cube, boat.transform,
                new Vector3(0.5f, 0.65f, 0f), new Vector3(0.22f, 0.65f, 1.1f), lakeStone);
            CreateBlock("Lake Fisher Shelter Floor", new Vector3(65f, 0.12f, -47f),
                new Vector3(5.5f, 0.24f, 4.2f), lakeStone);
            CreateBlock("Lake Fisher Shelter Wall", new Vector3(65f, 1.25f, -49f),
                new Vector3(5.2f, 2.3f, 0.25f), bark);
            CreateBlock("Lake Fisher Shelter Leaning Roof", new Vector3(65f, 2.5f, -47f),
                new Vector3(6.2f, 0.2f, 3.2f), dryWood);
            CreateBodyPart("Lake Fisher Old Net Frame", PrimitiveType.Cube, transformForWorld(),
                new Vector3(69f, 1.0f, -42f), new Vector3(2.8f, 1.8f, 0.12f), rust);

            CreateRoadSign("Lake Shore Trail Marker", new Vector3(49f, 0f, -39f),
                165f, "OLD FISHING CAMP");

            CreateForgottenFootballGround();
            CreateMemorialStones();
            CreateAbandonedMilitaryBase();
            CreateAbandonedAirport();
            CreateBombardmentScars();
            CreateHiddenRemainsAndCrows();
        }

        private static void CreateForgottenFootballGround()
        {
            Material grass = CreateEnemyMaterial(new Color(0.20f, 0.29f, 0.16f));
            Material fadedLine = CreateEnemyMaterial(new Color(0.66f, 0.64f, 0.53f));
            Material concrete = CreateEnemyMaterial(new Color(0.39f, 0.38f, 0.34f));
            Material rust = CreateEnemyMaterial(new Color(0.31f, 0.16f, 0.10f));
            Material fadedBlue = CreateEnemyMaterial(new Color(0.25f, 0.31f, 0.32f));

            // An old regional football ground, now cracked and partly reclaimed.
            Vector3 center = new Vector3(-82f, 0f, 105f);
            CreateBodyPart("Forgotten Football Stadium Pitch", PrimitiveType.Cube,
                transformForWorld(), center + new Vector3(0f, 0.08f, 0f),
                new Vector3(48f, 0.16f, 29f), grass);
            CreateBodyPart("Stadium Pitch Center Line", PrimitiveType.Cube,
                transformForWorld(), center + new Vector3(0f, 0.17f, 0f),
                new Vector3(0.16f, 0.025f, 28f), fadedLine);
            CreateBodyPart("Stadium Center Circle", PrimitiveType.Cylinder,
                transformForWorld(), center + new Vector3(0f, 0.18f, 0f),
                new Vector3(8f, 0.025f, 8f), fadedLine);
            CreateBodyPart("Stadium North Penalty Box", PrimitiveType.Cube,
                transformForWorld(), center + new Vector3(0f, 0.18f, 10f),
                new Vector3(18f, 0.025f, 0.12f), fadedLine);
            CreateBodyPart("Stadium South Penalty Box", PrimitiveType.Cube,
                transformForWorld(), center + new Vector3(0f, 0.18f, -10f),
                new Vector3(18f, 0.025f, 0.12f), fadedLine);

            // Broken goals and rusted floodlight frames.
            for (int side = -1; side <= 1; side += 2)
            {
                float z = side * 14.8f;
                CreateBodyPart("Stadium Goal Crossbar " + side, PrimitiveType.Cube,
                    transformForWorld(), center + new Vector3(0f, 2.2f, z),
                    new Vector3(7.4f, 0.16f, 0.16f), concrete);
                for (int post = -1; post <= 1; post += 2)
                    CreateBodyPart("Stadium Goal Post " + side + " " + post, PrimitiveType.Cube,
                        transformForWorld(), center + new Vector3(post * 3.6f, 1.1f, z),
                        new Vector3(0.16f, 2.2f, 0.16f), concrete);
                CreateBodyPart("Stadium Goal Net Remnant " + side, PrimitiveType.Cube,
                    transformForWorld(), center + new Vector3(0f, 1.05f, z + side * 1.4f),
                    new Vector3(7f, 2f, 0.08f), fadedBlue);
            }

            for (int i = 0; i < 4; i++)
            {
                float x = -108f + i * 17f;
                CreateBodyPart("Stadium Floodlight Tower " + i, PrimitiveType.Cylinder,
                    transformForWorld(), new Vector3(x, 7.5f, 84f),
                    new Vector3(0.22f, 7.5f, 0.22f), rust);
                CreateBodyPart("Stadium Floodlight Frame " + i, PrimitiveType.Cube,
                    transformForWorld(), new Vector3(x, 14.9f, 84f),
                    new Vector3(2.4f, 0.35f, 0.3f), concrete);
            }

            // Uneven terraces and broken seating on the west and east sides.
            for (int row = 0; row < 5; row++)
            {
                for (int seat = 0; seat < 9; seat++)
                {
                    if ((row == 1 && seat == 3) || (row == 3 && seat == 6) ||
                        (row == 4 && seat == 1)) continue;
                    float x = -105f + seat * 5.8f;
                    float z = 86f - row * 2.0f;
                    CreateBodyPart("Stadium West Stand Broken Tier " + row + "-" + seat,
                        PrimitiveType.Cube, transformForWorld(),
                        new Vector3(x, 0.55f + row * 0.42f, z),
                        new Vector3(5.1f, 0.38f, 1.5f), row % 2 == 0 ? concrete : fadedBlue);
                }
            }
            for (int row = 0; row < 3; row++)
            {
                for (int seat = 0; seat < 7; seat++)
                {
                    if ((row == 0 && seat == 2) || (row == 2 && seat == 5)) continue;
                    CreateBodyPart("Stadium East Stand Ruin " + row + "-" + seat,
                        PrimitiveType.Cube, transformForWorld(),
                        new Vector3(-101f + seat * 6.2f, 0.5f + row * 0.45f, 124f + row * 1.8f),
                        new Vector3(5.4f, 0.36f, 1.6f), concrete);
                }
            }

            CreateBlock("Stadium Collapsed Entrance Wall", new Vector3(-82f, 1.0f, 78f),
                new Vector3(18f, 2f, 0.45f), concrete);
            CreateBodyPart("Stadium Fallen Scoreboard", PrimitiveType.Cube,
                transformForWorld(), new Vector3(-108f, 0.7f, 112f),
                new Vector3(5.2f, 0.35f, 2.2f), rust);
            CreateBodyPart("Stadium Abandoned Bench", PrimitiveType.Cube,
                transformForWorld(), new Vector3(-59f, 0.45f, 95f),
                new Vector3(4.2f, 0.18f, 0.55f), rust);
            CreateRoadSign("Forgotten Stadium Trail Sign", new Vector3(-82f, 0f, 72f),
                0f, "OLD FOOTBALL GROUND");
        }

        private static void CreateAbandonedMilitaryBase()
        {
            Material concrete = CreateEnemyMaterial(new Color(0.34f, 0.34f, 0.30f));
            Material darkConcrete = CreateEnemyMaterial(new Color(0.23f, 0.24f, 0.22f));
            Material rust = CreateEnemyMaterial(new Color(0.30f, 0.16f, 0.10f));
            Material fadedGreen = CreateEnemyMaterial(new Color(0.27f, 0.32f, 0.23f));
            Material sandbag = CreateEnemyMaterial(new Color(0.47f, 0.43f, 0.32f));

            // Remote military compound, abandoned after the collapse.
            Vector3 c = new Vector3(105f, 0f, 66f);
            CreateBlock("Abandoned Military Base Parade Ground", c + new Vector3(0f, 0.12f, 0f),
                new Vector3(42f, 0.24f, 34f), darkConcrete);
            CreateBlock("Military Base North Wall", c + new Vector3(0f, 1.3f, 17f),
                new Vector3(42f, 2.6f, 0.8f), concrete);
            CreateBlock("Military Base West Wall", c + new Vector3(-21f, 1.3f, 0f),
                new Vector3(0.8f, 2.6f, 34f), concrete);
            CreateBlock("Military Base East Wall", c + new Vector3(21f, 1.3f, 0f),
                new Vector3(0.8f, 2.6f, 34f), concrete);
            CreateBlock("Military Base Broken South Wall A", c + new Vector3(-15f, 0.8f, -17f),
                new Vector3(12f, 1.6f, 0.8f), concrete);
            CreateBlock("Military Base Broken South Wall B", c + new Vector3(17f, 0.7f, -17f),
                new Vector3(8f, 1.4f, 0.8f), concrete);

            // Cracked entrance and a collapsed checkpoint barrier.
            CreateBlock("Military Gate Left Pillar", c + new Vector3(-4f, 2f, -17f),
                new Vector3(1.2f, 4f, 1.2f), darkConcrete);
            CreateBlock("Military Gate Right Pillar", c + new Vector3(4f, 2f, -17f),
                new Vector3(1.2f, 4f, 1.2f), darkConcrete);
            CreateBodyPart("Fallen Gate Barrier", PrimitiveType.Cube, transformForWorld(),
                c + new Vector3(0f, 0.28f, -18f), new Vector3(8f, 0.22f, 0.35f), rust)
                .transform.rotation = Quaternion.Euler(0f, 0f, 8f);

            // Barracks and command block with damaged roofs and dark openings.
            CreateBlock("Abandoned Barracks Shell", c + new Vector3(-10f, 1.8f, 7f),
                new Vector3(12f, 3.6f, 8f), fadedGreen);
            CreateBlock("Barracks Broken Roof Slab", c + new Vector3(-8f, 3.9f, 8f),
                new Vector3(8f, 0.35f, 7f), rust);
            CreateBlock("Barracks Empty Doorway", c + new Vector3(-10f, 1.1f, 2.85f),
                new Vector3(1.8f, 2.2f, 0.12f), darkConcrete);
            CreateBlock("Abandoned Command Building", c + new Vector3(10f, 2f, 8f),
                new Vector3(10f, 4f, 8f), concrete);
            CreateBlock("Command Building Fallen Roof", c + new Vector3(12f, 4.15f, 8f),
                new Vector3(7f, 0.35f, 6f), rust);

            // Low watch post, sandbag nests, radio mast and damaged antenna.
            CreateBlock("Military Watch Post", c + new Vector3(17f, 3f, 14f),
                new Vector3(5f, 6f, 5f), fadedGreen);
            CreateBlock("Watch Post Roof", c + new Vector3(17f, 6.2f, 14f),
                new Vector3(6f, 0.5f, 6f), rust);
            for (int i = 0; i < 5; i++)
            {
                CreateBodyPart("Abandoned Sandbag " + i, PrimitiveType.Cube, transformForWorld(),
                    c + new Vector3(-15f + i * 1.4f, 0.45f, -7f),
                    new Vector3(1.5f, 0.65f, 0.75f), sandbag);
            }
            CreateBodyPart("Military Radio Mast", PrimitiveType.Cylinder, transformForWorld(),
                c + new Vector3(3f, 7f, 13f), new Vector3(0.12f, 7f, 0.12f), rust);
            CreateBodyPart("Bent Radio Antenna", PrimitiveType.Cylinder, transformForWorld(),
                c + new Vector3(4.1f, 11.4f, 13f), new Vector3(0.07f, 2.2f, 0.07f), rust)
                .transform.rotation = Quaternion.Euler(0f, 0f, 22f);

            // Forgotten transport, fuel storage and scattered equipment.
            CreateBodyPart("Military Utility Truck Chassis", PrimitiveType.Cube, transformForWorld(),
                c + new Vector3(-2f, 0.95f, -5f), new Vector3(6.5f, 1.1f, 2.8f), fadedGreen);
            CreateBodyPart("Military Truck Cabin", PrimitiveType.Cube, transformForWorld(),
                c + new Vector3(0f, 2f, -5f), new Vector3(2.6f, 1.3f, 2.6f), rust);
            for (int i = 0; i < 4; i++)
            {
                CreateBodyPart("Military Truck Wheel " + i, PrimitiveType.Cylinder, transformForWorld(),
                    c + new Vector3(-4.2f + (i % 2) * 4.4f, 0.62f, -6.1f + (i / 2) * 2.2f),
                    new Vector3(0.62f, 0.22f, 0.62f), darkConcrete)
                    .transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            }
            for (int i = 0; i < 3; i++)
            {
                CreateBodyPart("Leaking Fuel Drum " + i, PrimitiveType.Cylinder, transformForWorld(),
                    c + new Vector3(7f + i * 1.5f, 0.65f, -8f),
                    new Vector3(0.48f, 0.65f, 0.48f), rust);
            }
            CreateBlock("Collapsed Military Storage Crate", c + new Vector3(-17f, 0.45f, 10f),
                new Vector3(2.8f, 0.9f, 2.4f), rust);
            CreateRoadSign("Abandoned Military Base Sign", c + new Vector3(0f, 0f, -25f),
                0f, "ABANDONED MILITARY BASE");
        }

        private static void CreateAbandonedAirport()
        {
            Material asphalt = CreateEnemyMaterial(new Color(0.20f, 0.21f, 0.20f));
            Material fadedMarking = CreateEnemyMaterial(new Color(0.68f, 0.65f, 0.52f));
            Material concrete = CreateEnemyMaterial(new Color(0.42f, 0.41f, 0.36f));
            Material rust = CreateEnemyMaterial(new Color(0.31f, 0.17f, 0.11f));
            Material dirtyWhite = CreateEnemyMaterial(new Color(0.57f, 0.56f, 0.49f));
            Material glass = CreateEnemyMaterial(new Color(0.18f, 0.27f, 0.27f));

            // A remote regional airport: runway, apron, terminal, hangar and a grounded wreck.
            Vector3 c = new Vector3(92f, 0f, -103f);
            CreateBlock("Overgrown Airport Runway", c + new Vector3(0f, 0.08f, 0f),
                new Vector3(112f, 0.16f, 15f), asphalt);
            CreateBlock("Airport Runway Center Stripe", c + new Vector3(0f, 0.18f, 0f),
                new Vector3(93f, 0.035f, 0.22f), fadedMarking);
            for (int i = 0; i < 11; i++)
            {
                CreateBlock("Faded Runway Dash " + i, c + new Vector3(-49f + i * 9.8f, 0.2f, 0f),
                    new Vector3(3.2f, 0.035f, 0.16f), fadedMarking);
            }
            CreateBlock("Airport Apron", c + new Vector3(0f, 0.1f, 18f),
                new Vector3(58f, 0.2f, 22f), concrete);

            // Terminal with shattered glazing and a collapsed canopy.
            CreateBlock("Abandoned Airport Terminal", c + new Vector3(-13f, 2.2f, 34f),
                new Vector3(24f, 4.4f, 10f), dirtyWhite);
            CreateBlock("Terminal Dirty Glass Front", c + new Vector3(-13f, 2.1f, 28.85f),
                new Vector3(17f, 2.8f, 0.12f), glass);
            CreateBlock("Terminal Fallen Canopy", c + new Vector3(-7f, 3.9f, 26f),
                new Vector3(12f, 0.35f, 4f), rust);
            CreateBlock("Terminal Broken Wing", c + new Vector3(-27f, 1.5f, 36f),
                new Vector3(4f, 3f, 7f), concrete);

            // Hangar with a torn-open front and rusted roof beams.
            CreateBlock("Airport Hangar Left Wall", c + new Vector3(27f, 4f, 34f),
                new Vector3(2f, 8f, 16f), concrete);
            CreateBlock("Airport Hangar Right Wall", c + new Vector3(48f, 4f, 34f),
                new Vector3(2f, 8f, 16f), concrete);
            CreateBlock("Airport Hangar Rear Wall", c + new Vector3(37f, 4f, 42f),
                new Vector3(22f, 8f, 1.5f), concrete);
            CreateBlock("Airport Hangar Roof Beam", c + new Vector3(37f, 8.1f, 34f),
                new Vector3(24f, 0.55f, 18f), rust);
            CreateBlock("Hangar Fallen Door", c + new Vector3(37f, 0.35f, 25f),
                new Vector3(13f, 0.45f, 2.2f), rust);

            // Control tower, tilted mast and dark observation windows.
            CreateBlock("Airport Control Tower Base", c + new Vector3(-39f, 3f, 34f),
                new Vector3(7f, 6f, 7f), concrete);
            CreateBlock("Airport Control Tower Cabin", c + new Vector3(-39f, 7.2f, 34f),
                new Vector3(9f, 2.2f, 9f), glass);
            CreateBlock("Airport Control Tower Roof", c + new Vector3(-39f, 8.5f, 34f),
                new Vector3(10f, 0.5f, 10f), rust);
            CreateBodyPart("Airport Bent Beacon Mast", PrimitiveType.Cylinder, transformForWorld(),
                c + new Vector3(-42f, 11f, 34f), new Vector3(0.08f, 3f, 0.08f), rust)
                .transform.rotation = Quaternion.Euler(0f, 0f, 14f);

            // Grounded, damaged light aircraft silhouette; no active aircraft or weapons.
            CreateBodyPart("Abandoned Aircraft Fuselage", PrimitiveType.Capsule, transformForWorld(),
                c + new Vector3(3f, 1.5f, 16f), new Vector3(1.05f, 1.1f, 7.5f), dirtyWhite)
                .transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            CreateBodyPart("Abandoned Aircraft Main Wing", PrimitiveType.Cube, transformForWorld(),
                c + new Vector3(3f, 1.55f, 16f), new Vector3(18f, 0.28f, 2.6f), fadedGreen);
            CreateBodyPart("Abandoned Aircraft Tail Wing", PrimitiveType.Cube, transformForWorld(),
                c + new Vector3(3f, 2.2f, 22.3f), new Vector3(7f, 0.22f, 1.5f), rust);
            CreateBodyPart("Aircraft Broken Tail Fin", PrimitiveType.Cube, transformForWorld(),
                c + new Vector3(3f, 2.8f, 22.7f), new Vector3(0.25f, 2.2f, 1.4f), dirtyWhite)
                .transform.rotation = Quaternion.Euler(0f, 0f, -18f);
            CreateBodyPart("Aircraft Missing Engine Cover", PrimitiveType.Cylinder, transformForWorld(),
                c + new Vector3(-5f, 1.4f, 16f), new Vector3(0.7f, 0.8f, 0.7f), rust);
            CreateRoadSign("Abandoned Airport Road Sign", c + new Vector3(-5f, 0f, 55f),
                0f, "ABANDONED AIRPORT");
        }

        private static void CreateBombardmentScars()
        {
            Material soot = CreateEnemyMaterial(new Color(0.095f, 0.085f, 0.075f));
            Material scorchedEarth = CreateEnemyMaterial(new Color(0.19f, 0.16f, 0.12f));
            Material brokenConcrete = CreateEnemyMaterial(new Color(0.38f, 0.36f, 0.31f));
            Material rust = CreateEnemyMaterial(new Color(0.29f, 0.16f, 0.11f));

            // Several old impact craters, scorched ground and scattered debris.
            Vector3[] impacts =
            {
                new Vector3(91f, 0f, 64f),
                new Vector3(119f, 0f, 76f),
                new Vector3(101f, 0f, 48f),
                new Vector3(52f, 0f, -101f),
                new Vector3(119f, 0f, -111f),
                new Vector3(77f, 0f, -82f),
                new Vector3(-70f, 0f, 92f)
            };

            for (int i = 0; i < impacts.Length; i++)
            {
                Vector3 p = impacts[i];
                float radius = 2.8f + (i % 3) * 0.8f;
                CreateBodyPart("Old Bomb Crater " + i, PrimitiveType.Sphere, transformForWorld(),
                    p + new Vector3(0f, 0.035f, 0f),
                    new Vector3(radius * 2f, 0.09f, radius * 1.55f), soot);
                CreateBodyPart("Scorched Soil Ring " + i, PrimitiveType.Sphere, transformForWorld(),
                    p + new Vector3(0f, 0.02f, 0f),
                    new Vector3(radius * 2.8f, 0.045f, radius * 2.2f), scorchedEarth);

                for (int j = 0; j < 5; j++)
                {
                    float angle = (j * 72f + i * 19f) * Mathf.Deg2Rad;
                    Vector3 debrisPosition = p + new Vector3(
                        Mathf.Cos(angle) * (radius + 1.2f), 0.28f,
                        Mathf.Sin(angle) * (radius * 0.8f + 1f));
                    GameObject debris = CreateBodyPart("Blast Debris " + i + "-" + j,
                        PrimitiveType.Cube, transformForWorld(), debrisPosition,
                        new Vector3(0.65f + j * 0.08f, 0.35f, 0.5f), j % 2 == 0 ? brokenConcrete : rust);
                    debris.transform.rotation = Quaternion.Euler(j * 13f, angle * Mathf.Rad2Deg, j * 9f);
                }
            }

            // A direct hit has torn open one corner of the military compound.
            CreateBlock("Bombed Military Wall Breach Rubble", new Vector3(125f, 0.45f, 49f),
                new Vector3(9f, 0.9f, 3f), brokenConcrete);
            CreateBlock("Military Barracks Collapsed Roof Section", new Vector3(94f, 0.28f, 73f),
                new Vector3(8f, 0.45f, 5f), rust);
            CreateBlock("Airport Terminal Blast Rubble", new Vector3(70f, 0.35f, -67f),
                new Vector3(10f, 0.7f, 4f), brokenConcrete);
            CreateBlock("Airport Hangar Fallen Beam", new Vector3(132f, 0.3f, -69f),
                new Vector3(12f, 0.5f, 0.8f), rust);
        }

        private static void CreateHiddenRemainsAndCrows()
        {
            Material bone = CreateEnemyMaterial(new Color(0.67f, 0.62f, 0.49f));
            Material boneShadow = CreateEnemyMaterial(new Color(0.37f, 0.34f, 0.28f));
            Material crowBlack = CreateEnemyMaterial(new Color(0.035f, 0.04f, 0.045f));
            Material beak = CreateEnemyMaterial(new Color(0.30f, 0.23f, 0.13f));
            Material bark = CreateEnemyMaterial(new Color(0.22f, 0.15f, 0.09f));
            Material leaves = CreateEnemyMaterial(new Color(0.12f, 0.25f, 0.13f));

            // Quiet, non-graphic environmental storytelling: old remains partly
            // concealed beneath roots, ferns and fallen branches.
            CreateHiddenSkeleton("Hidden Remains Under Forest Tree A",
                new Vector3(-105f, 0f, 92f), bone, boneShadow, leaves, bark, 0.9f);
            CreateHiddenSkeleton("Hidden Remains Near Military Tree B",
                new Vector3(126f, 0f, 91f), bone, boneShadow, leaves, bark, 0.82f);
            CreateHiddenSkeleton("Hidden Remains At Airport Tree C",
                new Vector3(137f, 0f, -91f), bone, boneShadow, leaves, bark, 0.78f);
            CreateHiddenSkeleton("Hidden Remains Beside Stadium Tree D",
                new Vector3(-57f, 0f, 119f), bone, boneShadow, leaves, bark, 0.86f);

            // Crows perched on branches and watching the deserted compounds.
            CreateCrow("Crow Perched Military Tree A", new Vector3(118f, 5.3f, 88f),
                new Vector3(1f, 0f, 0f), crowBlack, beak);
            CreateCrow("Crow Perched Military Tree B", new Vector3(133f, 4.7f, 61f),
                new Vector3(-1f, 0f, 0f), crowBlack, beak);
            CreateCrow("Crow Perched Airport Tree A", new Vector3(133f, 5.8f, -91f),
                new Vector3(0f, 0f, 1f), crowBlack, beak);
            CreateCrow("Crow Perched Airport Tree B", new Vector3(48f, 5.1f, -87f),
                new Vector3(0f, 0f, -1f), crowBlack, beak);
            CreateCrow("Crow Perched Forest Tree", new Vector3(-112f, 6.2f, 104f),
                new Vector3(1f, 0f, 0f), crowBlack, beak);
            CreateCrow("Crow Perched Stadium Tree", new Vector3(-49f, 5.4f, 123f),
                new Vector3(-1f, 0f, 0f), crowBlack, beak);
        }

        private static void CreateHiddenSkeleton(string name, Vector3 position,
            Material bone, Material shadow, Material leaves, Material bark, float scale)
        {
            GameObject root = new GameObject(name);
            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, 24f, 0f);
            Transform t = root.transform;

            // Skull and jaw are kept partly under foliage; no gore or exposed wounds.
            CreateBodyPart("Old Skull", PrimitiveType.Sphere, t,
                new Vector3(0.48f * scale, 0.34f * scale, 0.48f * scale),
                new Vector3(0.34f, 0.31f, 0.34f) * scale, bone);
            CreateBodyPart("Skull Shadow Opening", PrimitiveType.Sphere, t,
                new Vector3(0.48f * scale, 0.34f * scale, 0.64f * scale),
                new Vector3(0.20f, 0.12f, 0.035f) * scale, shadow);

            CreateBodyPart("Spine Remains", PrimitiveType.Capsule, t,
                new Vector3(0f, 0.22f * scale, 0f),
                new Vector3(0.075f, 0.48f, 0.075f) * scale, bone)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 90f);
            for (int i = 0; i < 5; i++)
            {
                float z = -0.27f * scale + i * 0.13f * scale;
                GameObject ribLeft = CreateBodyPart("Old Rib Left " + i, PrimitiveType.Capsule, t,
                    new Vector3(-0.22f * scale, 0.23f * scale, z),
                    new Vector3(0.045f, 0.25f, 0.045f) * scale, bone);
                ribLeft.transform.localRotation = Quaternion.Euler(0f, 0f, -48f);
                GameObject ribRight = CreateBodyPart("Old Rib Right " + i, PrimitiveType.Capsule, t,
                    new Vector3(0.22f * scale, 0.23f * scale, z),
                    new Vector3(0.045f, 0.25f, 0.045f) * scale, bone);
                ribRight.transform.localRotation = Quaternion.Euler(0f, 0f, 48f);
            }

            for (int side = -1; side <= 1; side += 2)
            {
                CreateBodyPart("Old Arm Bone", PrimitiveType.Capsule, t,
                    new Vector3(side * 0.43f * scale, 0.18f * scale, 0.12f * scale),
                    new Vector3(0.055f, 0.42f, 0.055f) * scale, bone)
                    .transform.localRotation = Quaternion.Euler(0f, 0f, side * 58f);
                CreateBodyPart("Old Leg Bone", PrimitiveType.Capsule, t,
                    new Vector3(side * 0.17f * scale, 0.14f * scale, -0.58f * scale),
                    new Vector3(0.07f, 0.5f, 0.07f) * scale, bone)
                    .transform.localRotation = Quaternion.Euler(0f, 0f, side * 12f);
            }

            // Roots, low branches and fern-like leaves hide portions of each skeleton.
            CreateBodyPart("Covering Fallen Branch", PrimitiveType.Cylinder, t,
                new Vector3(0.08f, 0.43f * scale, -0.04f),
                new Vector3(0.12f, 1.25f, 0.12f) * scale, bark)
                .transform.rotation = Quaternion.Euler(0f, 0f, 68f);
            for (int i = 0; i < 4; i++)
            {
                GameObject leaf = CreateBodyPart("Concealing Forest Leaf " + i,
                    PrimitiveType.Sphere, t,
                    new Vector3(-0.5f + i * 0.32f, 0.45f * scale, 0.52f - i * 0.12f),
                    new Vector3(0.75f, 0.38f, 0.7f) * scale, leaves);
                leaf.transform.rotation = Quaternion.Euler(0f, i * 37f, 18f);
            }
        }

        private static void CreateCrow(string name, Vector3 position, Vector3 facing,
            Material black, Material beak)
        {
            GameObject bird = new GameObject(name);
            bird.transform.position = position;
            if (facing.sqrMagnitude > 0.001f)
                bird.transform.rotation = Quaternion.LookRotation(facing.normalized, Vector3.up);
            Transform t = bird.transform;

            CreateBodyPart("Crow Body", PrimitiveType.Sphere, t,
                Vector3.zero, new Vector3(0.48f, 0.28f, 0.72f), black);
            CreateBodyPart("Crow Head", PrimitiveType.Sphere, t,
                new Vector3(0f, 0.16f, 0.39f), new Vector3(0.29f, 0.29f, 0.29f), black);
            CreateBodyPart("Crow Beak", PrimitiveType.Cube, t,
                new Vector3(0f, 0.1f, 0.63f), new Vector3(0.12f, 0.09f, 0.28f), beak);
            CreateBodyPart("Crow Left Wing", PrimitiveType.Cube, t,
                new Vector3(-0.43f, 0.02f, 0f), new Vector3(0.68f, 0.08f, 0.36f), black)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -12f);
            CreateBodyPart("Crow Right Wing", PrimitiveType.Cube, t,
                new Vector3(0.43f, 0.02f, 0f), new Vector3(0.68f, 0.08f, 0.36f), black)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 12f);
            CreateBodyPart("Crow Tail", PrimitiveType.Cube, t,
                new Vector3(0f, -0.02f, -0.48f), new Vector3(0.22f, 0.08f, 0.62f), black);
        }

        private static void CreateMemorialStones()
        {
            Material stone = CreateEnemyMaterial(new Color(0.48f, 0.45f, 0.38f));
            Material darkStone = CreateEnemyMaterial(new Color(0.28f, 0.29f, 0.27f));
            Material bronze = CreateEnemyMaterial(new Color(0.36f, 0.25f, 0.13f));

            // A small abandoned memorial plaza with Malagasy-style standing stones.
            CreateBlock("Forgotten Memorial Plaza", new Vector3(-20f, 0.12f, 112f),
                new Vector3(25f, 0.24f, 19f), darkStone);
            for (int i = 0; i < 5; i++)
            {
                float x = -28f + i * 4f;
                float height = 2.8f + (i % 3) * 0.65f;
                GameObject stoneMarker = CreateBodyPart("Memorial Standing Stone " + i,
                    PrimitiveType.Cube, transformForWorld(),
                    new Vector3(x, height * 0.5f + 0.25f, 111f),
                    new Vector3(0.72f, height, 0.62f), stone);
                stoneMarker.transform.rotation = Quaternion.Euler(0f, (i % 2) * 8f - 4f, (i % 3) * 2f);
                CreateBodyPart("Memorial Stone Base " + i, PrimitiveType.Cube,
                    transformForWorld(), new Vector3(x, 0.42f, 111f),
                    new Vector3(1.35f, 0.5f, 1.2f), darkStone);
            }
            CreateBlock("Memorial Main Plinth", new Vector3(-20f, 0.85f, 118f),
                new Vector3(3.6f, 1.7f, 1.8f), stone);
            CreateBodyPart("Memorial Bronze Emblem", PrimitiveType.Cylinder,
                transformForWorld(), new Vector3(-20f, 1.85f, 117f),
                new Vector3(0.72f, 0.12f, 0.72f), bronze);
            CreateRoadSign("Memorial Plaza Marker", new Vector3(-20f, 0f, 125f),
                180f, "MEMORIAL SITE");
            for (int i = 0; i < 4; i++)
            {
                CreateBodyPart("Memorial Broken Pillar " + i, PrimitiveType.Cylinder,
                    transformForWorld(), new Vector3(-34f + i * 9f, 0.7f, 102f),
                    new Vector3(0.38f, 0.7f + (i % 2) * 0.35f, 0.38f), stone);
            }
        }

        private static void CreateOvergrowthTree(string name, Vector3 position, float scale,
            Material leaves, Material bark)
        {
            GameObject tree = new GameObject(name);
            tree.transform.position = position;
            tree.transform.localScale = Vector3.one * scale;
            CreateBodyPart("Thick Old Trunk", PrimitiveType.Cylinder, tree.transform,
                new Vector3(0f, 2.1f, 0f), new Vector3(0.52f, 2.1f, 0.52f), bark);
            CreateBodyPart("Large Canopy Core", PrimitiveType.Sphere, tree.transform,
                new Vector3(0f, 4.4f, 0f), new Vector3(3.5f, 3.6f, 3.3f), leaves);
            CreateBodyPart("Canopy Left Mass", PrimitiveType.Sphere, tree.transform,
                new Vector3(-1.55f, 4.0f, 0.35f), new Vector3(2.6f, 2.7f, 2.8f), leaves);
            CreateBodyPart("Canopy Right Mass", PrimitiveType.Sphere, tree.transform,
                new Vector3(1.45f, 4.35f, -0.45f), new Vector3(2.8f, 2.9f, 2.7f), leaves);
            CreateBodyPart("Exposed Root", PrimitiveType.Cylinder, tree.transform,
                new Vector3(-0.62f, 0.25f, 0.45f), new Vector3(0.18f, 1.05f, 0.18f), bark)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 62f);
        }

        private static void CreateForestBrush(string name, Vector3 position,
            Material leaves, Material earth)
        {
            GameObject cluster = new GameObject(name);
            cluster.transform.position = position;
            CreateBodyPart("Brush Base", PrimitiveType.Sphere, cluster.transform,
                new Vector3(0f, 0.28f, 0f), new Vector3(1.65f, 0.48f, 1.35f), earth);
            CreateBodyPart("Fern Frond Left", PrimitiveType.Capsule, cluster.transform,
                new Vector3(-0.35f, 0.72f, 0f), new Vector3(0.22f, 0.78f, 0.22f), leaves)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -42f);
            CreateBodyPart("Fern Frond Right", PrimitiveType.Capsule, cluster.transform,
                new Vector3(0.38f, 0.66f, 0.18f), new Vector3(0.2f, 0.7f, 0.2f), leaves)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 42f);
        }

        private static void CreateDeadTree(string name, Vector3 position, Material bark)
        {
            GameObject tree = new GameObject(name);
            tree.transform.position = position;
            CreateBodyPart("Dead Trunk", PrimitiveType.Cylinder, tree.transform,
                new Vector3(0f, 2.0f, 0f), new Vector3(0.34f, 2.0f, 0.34f), bark);
            CreateBodyPart("Broken Branch Left", PrimitiveType.Cylinder, tree.transform,
                new Vector3(-0.65f, 2.85f, 0f), new Vector3(0.13f, 0.95f, 0.13f), bark)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -58f);
            CreateBodyPart("Broken Branch Right", PrimitiveType.Cylinder, tree.transform,
                new Vector3(0.55f, 3.1f, 0f), new Vector3(0.12f, 0.8f, 0.12f), bark)
                .transform.localRotation = Quaternion.Euler(0f, 0f, 52f);
        }

        private static void CreateRoadSign(string name, Vector3 position, float yaw, string label)
        {
            Material postMaterial = CreateEnemyMaterial(new Color(0.24f, 0.17f, 0.11f));
            Material boardMaterial = CreateEnemyMaterial(new Color(0.20f, 0.29f, 0.22f));
            GameObject sign = new GameObject(name);
            sign.transform.position = position;
            sign.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            CreateBodyPart("Sign Support", PrimitiveType.Cube, sign.transform,
                new Vector3(0f, 1.35f, 0f), new Vector3(0.16f, 2.7f, 0.16f), postMaterial);
            CreateBodyPart("Sign Board", PrimitiveType.Cube, sign.transform,
                new Vector3(0f, 2.25f, 0f), new Vector3(2.8f, 0.82f, 0.18f), boardMaterial);

            GameObject lettering = new GameObject("Sign Lettering");
            lettering.transform.SetParent(sign.transform, false);
            lettering.transform.localPosition = new Vector3(0f, 2.25f, -0.105f);
            TextMesh textMesh = lettering.AddComponent<TextMesh>();
            textMesh.text = label;
            textMesh.fontSize = 42;
            textMesh.characterSize = 0.045f;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.color = new Color(0.92f, 0.88f, 0.72f);
            textMesh.richText = false;
        }

        private static void CreateRoadWear(string name, Vector3 position, float rotation, Material material)
        {
            GameObject wear = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wear.name = name;
            wear.transform.position = position;
            wear.transform.rotation = Quaternion.Euler(0f, rotation, 0f);
            wear.transform.localScale = new Vector3(0.72f, 0.018f, 1.25f);
            Renderer renderer = wear.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = wear.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
            wear.isStatic = true;
        }

        private static void CreateSmallOutpost(string name, Vector3 position,
            Material stone, Material timber, Material roof)
        {
            GameObject root = new GameObject(name);
            root.transform.position = position;
            CreateBlock(name + " Wall North", position + new Vector3(0f, 1.5f, 4f),
                new Vector3(12f, 3f, 0.8f), stone);
            CreateBlock(name + " Wall West", position + new Vector3(-6f, 1.5f, 0f),
                new Vector3(0.8f, 3f, 8f), stone);
            CreateBlock(name + " Wall East", position + new Vector3(6f, 1.5f, 0f),
                new Vector3(0.8f, 3f, 8f), stone);
            CreateBlock(name + " Gate Pillar Left", position + new Vector3(-2f, 1.7f, -4f),
                new Vector3(0.7f, 3.4f, 0.8f), roof);
            CreateBlock(name + " Gate Pillar Right", position + new Vector3(2f, 1.7f, -4f),
                new Vector3(0.7f, 3.4f, 0.8f), roof);
            CreateBlock(name + " Gate Beam", position + new Vector3(0f, 3.25f, -4f),
                new Vector3(4.7f, 0.5f, 0.8f), roof);
            CreateBlock(name + " Guard Shelter", position + new Vector3(0f, 1.1f, 2f),
                new Vector3(4f, 2.2f, 2.6f), timber);
            CreateBlock(name + " Shelter Roof", position + new Vector3(0f, 2.35f, 2f),
                new Vector3(4.8f, 0.35f, 3.2f), roof);
            CreateWatchTower(name + " Lookout", position + new Vector3(4f, 0f, 3f), stone, timber, roof);
            CreateBodyPart("Outpost Signal Fire", PrimitiveType.Cylinder, root.transform,
                new Vector3(-3.6f, 0.3f, 1.4f), new Vector3(0.7f, 0.3f, 0.7f), timber);
            CreateBlock(name + " Supply Crate", position + new Vector3(-3.5f, 0.55f, -1f),
                new Vector3(1f, 1.1f, 1f), timber);
        }

        private static void CreateAbandonedVehicle(Vector3 position, Material rust,
            Material fadedPaint, Material rubber)
        {
            GameObject car = new GameObject("Abandoned Rusted Utility Vehicle");
            car.transform.position = position;
            CreateBodyPart("Vehicle Chassis", PrimitiveType.Cube, car.transform,
                new Vector3(0f, 0.78f, 0f), new Vector3(2.3f, 0.48f, 4.2f), rust);
            CreateBodyPart("Vehicle Cabin", PrimitiveType.Cube, car.transform,
                new Vector3(0f, 1.65f, -0.25f), new Vector3(2.05f, 1.35f, 2.1f), fadedPaint);
            CreateBodyPart("Vehicle Hood", PrimitiveType.Cube, car.transform,
                new Vector3(0f, 1.28f, 1.45f), new Vector3(2.05f, 0.42f, 1.25f), rust);
            CreateBodyPart("Vehicle Windshield", PrimitiveType.Cube, car.transform,
                new Vector3(0f, 1.82f, 0.78f), new Vector3(1.8f, 0.78f, 0.05f),
                CreateEnemyMaterial(new Color(0.12f, 0.20f, 0.22f)));
            for (int side = -1; side <= 1; side += 2)
            {
                for (int axle = -1; axle <= 1; axle += 2)
                {
                    CreateBodyPart("Vehicle Wheel", PrimitiveType.Cylinder, car.transform,
                        new Vector3(side * 1.08f, 0.48f, axle * 1.35f),
                        new Vector3(0.48f, 0.22f, 0.48f), rubber);
                }
            }
            CreateBodyPart("Vehicle Broken Door", PrimitiveType.Cube, car.transform,
                new Vector3(1.05f, 1.25f, -0.2f), new Vector3(0.12f, 1.1f, 1.5f), rust);
            CreateBodyPart("Vehicle Rear Cargo", PrimitiveType.Cube, car.transform,
                new Vector3(0f, 1.18f, -1.55f), new Vector3(1.9f, 0.55f, 1.1f), timber);
        }

        private static void CreateExpeditionLootCaches()
        {
            Material crateWood = CreateEnemyMaterial(new Color(0.31f, 0.20f, 0.11f));
            Material crateMetal = CreateEnemyMaterial(new Color(0.24f, 0.29f, 0.30f));

            CreateExpeditionCache("EXPEDITION - Forest Research Station", "Station de recherche forestière",
                new Vector3(-224f, 0f, 214f), crateWood, new Vector3(2.8f, 1.7f, 2.4f),
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.ResearchData, minimum = 1, maximum = 3, chance = 0.8f },
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.Medicine, minimum = 1, maximum = 3, chance = 0.7f },
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.Cloth, minimum = 2, maximum = 5, chance = 1f });

            CreateExpeditionCache("EXPEDITION - Remote Airport Hangar", "Hangar de l'aéroport abandonné",
                new Vector3(237f, 0f, 222f), crateMetal, new Vector3(3.2f, 1.8f, 2.6f),
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.MechanicalParts, minimum = 2, maximum = 5, chance = 1f },
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.AncientRelic, minimum = 1, maximum = 1, chance = 0.25f },
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.CannedFood, minimum = 1, maximum = 4, chance = 0.65f });

            CreateExpeditionCache("EXPEDITION - Hidden Cave Chamber", "Chambre profonde de la grotte",
                new Vector3(-159.5f, 0f, -157f), crateWood, new Vector3(2.4f, 1.4f, 2.1f),
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.AncientRelic, minimum = 1, maximum = 2, chance = 0.65f },
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.ResearchData, minimum = 1, maximum = 2, chance = 0.5f },
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.MedicalHerb, minimum = 2, maximum = 5, chance = 0.8f });

            CreateExpeditionCache("EXPEDITION - Remote Hamlet Storehouse", "Réserve du hameau isolé",
                new Vector3(166f, 0f, 104f), crateWood, new Vector3(2.6f, 1.5f, 2.2f),
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.Seeds, minimum = 2, maximum = 6, chance = 1f },
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.Fruit, minimum = 2, maximum = 5, chance = 0.8f },
                new WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry
                    { item = WildFrontier.Survival.SurvivalInventory.Item.Water, minimum = 1, maximum = 3, chance = 0.75f });
        }

        private static void CreateExpeditionCache(string id, string label, Vector3 position,
            Material material, Vector3 visualScale,
            params WildFrontier.Exploration.ExpeditionSupplyCache.LootEntry[] loot)
        {
            GameObject cache = new GameObject(id);
            cache.transform.position = position;
            BoxCollider trigger = cache.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(4.5f, 2.8f, 4.5f);
            GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crate.name = "Searchable Supply Crate";
            crate.transform.SetParent(cache.transform, false);
            crate.transform.localPosition = new Vector3(0f, visualScale.y * 0.5f, 0f);
            crate.transform.localScale = visualScale;
            Renderer renderer = crate.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider visualCollider = crate.GetComponent<Collider>();
            if (visualCollider != null) Object.DestroyImmediate(visualCollider);

            WildFrontier.Exploration.ExpeditionSupplyCache searchable =
                cache.AddComponent<WildFrontier.Exploration.ExpeditionSupplyCache>();
            searchable.Configure(id, label, loot);
        }

        private static void CreateExpeditionStockpile()
        {
            Material timber = CreateEnemyMaterial(new Color(0.34f, 0.23f, 0.13f));
            Material canvas = CreateEnemyMaterial(new Color(0.42f, 0.38f, 0.27f));
            GameObject depot = new GameObject("FORTRESS - Expedition Return Stockpile");
            depot.transform.position = new Vector3(0f, 0f, 31f);
            BoxCollider zone = depot.AddComponent<BoxCollider>();
            zone.isTrigger = true;
            zone.size = new Vector3(9f, 3f, 8f);
            zone.center = new Vector3(0f, 1.5f, 0f);
            depot.AddComponent<WildFrontier.Exploration.ExpeditionFortressStockpile>();

            CreateBodyPart("Expedition Stockpile Crate A", PrimitiveType.Cube, depot.transform,
                new Vector3(-2.1f, 0.55f, 0f), new Vector3(1.5f, 1.1f, 1.2f), timber);
            CreateBodyPart("Expedition Stockpile Crate B", PrimitiveType.Cube, depot.transform,
                new Vector3(0f, 0.55f, 0f), new Vector3(1.5f, 1.1f, 1.2f), timber);
            CreateBodyPart("Expedition Stockpile Crate C", PrimitiveType.Cube, depot.transform,
                new Vector3(2.1f, 0.55f, 0f), new Vector3(1.5f, 1.1f, 1.2f), timber);
            CreateBodyPart("Expedition Stockpile Awning", PrimitiveType.Cube, depot.transform,
                new Vector3(0f, 2.1f, 0f), new Vector3(7f, 0.18f, 2.8f), canvas);
        }

        private static void CreateDefenseSupplyCaches()
        {
            Material timber = CreateEnemyMaterial(new Color(0.38f, 0.24f, 0.12f));
            Material stone = CreateEnemyMaterial(new Color(0.42f, 0.43f, 0.40f));
            Material metal = CreateEnemyMaterial(new Color(0.22f, 0.28f, 0.30f));
            Material parts = CreateEnemyMaterial(new Color(0.52f, 0.43f, 0.22f));
            Transform root = transformForWorld();

            CreateSupplyCache(root, "SUPPLY - Forest Lumber", "Réserve de bois humide",
                new Vector3(-96f, 0f, 66f), WildFrontier.World.FortressMaterial.Timber, 18, timber);
            CreateSupplyCache(root, "SUPPLY - Quarry Stones", "Pierres de carrière",
                new Vector3(72f, 0f, 48f), WildFrontier.World.FortressMaterial.Stone, 16, stone);
            CreateSupplyCache(root, "SUPPLY - Abandoned Truck", "Ferraille du camion",
                new Vector3(31f, 0f, 13f), WildFrontier.World.FortressMaterial.ScrapMetal, 14, metal);
            CreateSupplyCache(root, "SUPPLY - Military Depot", "Caisse de composants militaires",
                new Vector3(126f, 0f, 68f), WildFrontier.World.FortressMaterial.Components, 8, parts);
            CreateSupplyCache(root, "SUPPLY - Airport Workshop", "Pièces de l'atelier aéroportuaire",
                new Vector3(113f, 0f, -88f), WildFrontier.World.FortressMaterial.Components, 10, parts);
            CreateSupplyCache(root, "SUPPLY - Desert Fuel", "Bidons de carburant enfouis",
                new Vector3(88f, 0f, 103f), WildFrontier.World.FortressMaterial.Fuel, 12, metal);
            CreateSupplyCache(root, "SUPPLY - River Stone", "Blocs de pierre près de la rivière",
                new Vector3(48f, 0f, -52f), WildFrontier.World.FortressMaterial.Stone, 12, stone);
            CreateSupplyCache(root, "SUPPLY - Roadside Scrap", "Débris métalliques de la route",
                new Vector3(-54f, 0f, 31f), WildFrontier.World.FortressMaterial.ScrapMetal, 10, metal);
        }

        private static void CreateSupplyCache(Transform root, string objectName, string title,
            Vector3 position, WildFrontier.World.FortressMaterial type, int amount, Material material)
        {
            GameObject cache = new GameObject(objectName);
            cache.transform.SetParent(root, false);
            cache.transform.position = position;
            CreateBodyPart("Supply Cache Crate", PrimitiveType.Cube, cache.transform,
                new Vector3(0f, 0.42f, 0f), new Vector3(1.2f, 0.84f, 0.9f), material);
            CreateBodyPart("Supply Cache Lid", PrimitiveType.Cube, cache.transform,
                new Vector3(0f, 0.87f, 0f), new Vector3(1.28f, 0.12f, 0.96f), material);
            WildFrontier.World.FortressSupplyCache supply =
                cache.AddComponent<WildFrontier.World.FortressSupplyCache>();
            string id = objectName.Replace("SUPPLY - ", string.Empty).ToLowerInvariant().Replace(" ", "_");
            supply.Configure(id, title, type, amount);
        }

        private static void CreateSurvivalPickups()
        {
            Material ration = CreateEnemyMaterial(new Color(0.58f, 0.38f, 0.18f));
            Material water = CreateEnemyMaterial(new Color(0.12f, 0.42f, 0.62f));
            Material cloth = CreateEnemyMaterial(new Color(0.62f, 0.60f, 0.48f));
            Material herb = CreateEnemyMaterial(new Color(0.22f, 0.48f, 0.20f));
            Material food = CreateEnemyMaterial(new Color(0.72f, 0.55f, 0.24f));
            Material tent = CreateEnemyMaterial(new Color(0.30f, 0.36f, 0.22f));
            Material leather = CreateEnemyMaterial(new Color(0.34f, 0.20f, 0.12f));
            Material firewood = CreateEnemyMaterial(new Color(0.28f, 0.17f, 0.09f));

            CreateSurvivalPickup("ration_forest_01", "Rations de patrouille", new Vector3(-89f, 0f, 69f),
                WildFrontier.Survival.SurvivalInventory.Item.Ration, 3, ration);
            CreateSurvivalPickup("water_lake_01", "Gourdes près du lac", new Vector3(35f, 0f, -39f),
                WildFrontier.Survival.SurvivalInventory.Item.Water, 3, water);
            CreateSurvivalPickup("cloth_depot_01", "Tissu de l'ancien dépôt", new Vector3(130f, 0f, 72f),
                WildFrontier.Survival.SurvivalInventory.Item.Cloth, 3, cloth);
            CreateSurvivalPickup("herb_airport_01", "Herbes médicinales", new Vector3(108f, 0f, -82f),
                WildFrontier.Survival.SurvivalInventory.Item.MedicalHerb, 4, herb);
            CreateSurvivalPickup("water_desert_01", "Réserve d'eau du désert", new Vector3(82f, 0f, 107f),
                WildFrontier.Survival.SurvivalInventory.Item.Water, 3, water);
            CreateSurvivalPickup("dirty_water_river_01", "Eau brute de la rivière", new Vector3(52f, 0f, -53f),
                WildFrontier.Survival.SurvivalInventory.Item.DirtyWater, 3, water);
            CreateSurvivalPickup("dirty_water_marsh_01", "Eau stagnante du marais", new Vector3(-132f, 0f, 44f),
                WildFrontier.Survival.SurvivalInventory.Item.DirtyWater, 2, water);
            CreateSurvivalPickup("warm_jacket_watch_01", "Veste chaude de garde", new Vector3(-252f, 0f, 247f),
                WildFrontier.Survival.SurvivalInventory.Item.WarmJacket, 1, cloth);
            CreateSurvivalPickup("raincoat_supply_01", "Imperméable de randonnée", new Vector3(174f, 0f, 106f),
                WildFrontier.Survival.SurvivalInventory.Item.RainCoat, 1, tent);
            CreateSurvivalPickup("trail_boots_hunt_01", "Bottes de randonnée", new Vector3(-111f, 0f, 76f),
                WildFrontier.Survival.SurvivalInventory.Item.TrailBoots, 1, leather);
            CreateSurvivalPickup("cloth_ruins_01", "Tissus récupérables des ruines", new Vector3(-48f, 0f, -9f),
                WildFrontier.Survival.SurvivalInventory.Item.Cloth, 2, cloth);
            CreateSurvivalPickup("herb_forest_01", "Plantes médicinales de la forêt", new Vector3(-112f, 0f, 86f),
                WildFrontier.Survival.SurvivalInventory.Item.MedicalHerb, 3, herb);
            CreateSurvivalPickup("ration_cave_01", "Rations du refuge souterrain", new Vector3(-161f, 0f, -147f),
                WildFrontier.Survival.SurvivalInventory.Item.Ration, 4, ration);
            CreateSurvivalPickup("water_hamlet_01", "Gourdes du village oublié", new Vector3(174f, 0f, 104f),
                WildFrontier.Survival.SurvivalInventory.Item.Water, 4, water);
            CreateSurvivalPickup("herb_waterfall_01", "Herbes médicinales de la cascade", new Vector3(88f, 0f, 64f),
                WildFrontier.Survival.SurvivalInventory.Item.MedicalHerb, 4, herb);
            CreateSurvivalPickup("cloth_ranger_01", "Tissu du poste forestier", new Vector3(-267f, 0f, 263f),
                WildFrontier.Survival.SurvivalInventory.Item.Cloth, 3, cloth);
            CreateSurvivalPickup("canned_village_01", "Conserves du village", new Vector3(166f, 0f, 99f),
                WildFrontier.Survival.SurvivalInventory.Item.CannedFood, 3, food);
            CreateSurvivalPickup("dried_meat_hunt_01", "Viande séchée de chasse", new Vector3(-101f, 0f, 78f),
                WildFrontier.Survival.SurvivalInventory.Item.DriedMeat, 3, food);
            CreateSurvivalPickup("fruit_waterfall_01", "Fruits sauvages", new Vector3(94f, 0f, 59f),
                WildFrontier.Survival.SurvivalInventory.Item.Fruit, 4, food);
            CreateSurvivalPickup("tent_ranger_01", "Tente pliée du poste forestier", new Vector3(-259f, 0f, 254f),
                WildFrontier.Survival.SurvivalInventory.Item.Tent, 1, tent);
            CreateSurvivalPickup("leather_hunt_01", "Cuir récupérable", new Vector3(-107f, 0f, 72f),
                WildFrontier.Survival.SurvivalInventory.Item.Leather, 3, leather);
            CreateSurvivalPickup("firewood_hamlet_01", "Bois de chauffage", new Vector3(178f, 0f, 111f),
                WildFrontier.Survival.SurvivalInventory.Item.Firewood, 4, firewood);
            CreateSurvivalPickup("raw_meat_hunt_01", "Viande fraîche de chasse", new Vector3(-116f, 0f, 81f),
                WildFrontier.Survival.SurvivalInventory.Item.RawMeat, 2, food);
            CreateSurvivalPickup("raw_fish_lake_01", "Poissons frais du lac", new Vector3(42f, 0f, -44f),
                WildFrontier.Survival.SurvivalInventory.Item.RawFish, 3, food);
        }

        private static void CreateSurvivalPickup(string id, string title, Vector3 position,
            WildFrontier.Survival.SurvivalInventory.Item item, int amount, Material material)
        {
            GameObject pickup = new GameObject("SURVIVAL - " + title);
            pickup.transform.position = position;
            SphereCollider trigger = pickup.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 1.35f;
            CreateBodyPart("Pickup Visual", item == WildFrontier.Survival.SurvivalInventory.Item.Water
                ? PrimitiveType.Sphere : PrimitiveType.Cube, pickup.transform,
                new Vector3(0f, 0.45f, 0f), new Vector3(0.62f, 0.62f, 0.62f), material);
            WildFrontier.Survival.SurvivalPickup supply =
                pickup.AddComponent<WildFrontier.Survival.SurvivalPickup>();
            supply.Configure(id, title, item, amount);
        }

        private static void CreateFortressWatchtowers()
        {
            Material towerStone = CreateEnemyMaterial(new Color(0.25f, 0.27f, 0.26f));
            Material darkMetal = CreateEnemyMaterial(new Color(0.12f, 0.15f, 0.16f));
            Vector3[] positions =
            {
                new Vector3(-15.5f, 0f, 24f),
                new Vector3(15.5f, 0f, 24f),
                new Vector3(-15.5f, 0f, 51f),
                new Vector3(15.5f, 0f, 51f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject tower = new GameObject("Fortress Automated Watchtower " + (i + 1));
                tower.transform.position = positions[i];
                CreateBodyPart("Watchtower Footing", PrimitiveType.Cylinder, tower.transform,
                    new Vector3(0f, 0.22f, 0f), new Vector3(1.15f, 0.22f, 1.15f), towerStone);
                CreateBodyPart("Watchtower Mast", PrimitiveType.Cylinder, tower.transform,
                    new Vector3(0f, 2.15f, 0f), new Vector3(0.28f, 2.15f, 0.28f), towerStone);
                CreateBodyPart("Watchtower Platform", PrimitiveType.Cube, tower.transform,
                    new Vector3(0f, 4.15f, 0f), new Vector3(2.1f, 0.28f, 2.1f), darkMetal);

                // The whole tower is one repairable fortress structure. Its root collider
                // lets siege enemies damage it; the player can rebuild it through the
                // existing nearby-structure interaction and material economy.
                BoxCollider towerCollider = tower.AddComponent<BoxCollider>();
                towerCollider.center = new Vector3(0f, 2.45f, 0f);
                towerCollider.size = new Vector3(2.5f, 4.9f, 2.5f);
                WildFrontier.World.FortressDefenseStructure defense =
                    tower.AddComponent<WildFrontier.World.FortressDefenseStructure>();
                defense.Configure("watchtower_" + (i + 1).ToString("00"),
                    "Tour de guet " + (i + 1), 190f);

                GameObject head = new GameObject("Watchtower Rotating Gun Head");
                head.transform.SetParent(tower.transform, false);
                head.transform.localPosition = new Vector3(0f, 4.55f, 0f);
                GameObject barrel = CreateBodyPart("Watchtower Barrel", PrimitiveType.Cube,
                    head.transform, new Vector3(0f, 0f, 0.85f),
                    new Vector3(0.22f, 0.22f, 1.55f), darkMetal);

                WildFrontier.World.FortressWatchtowerTurret turret =
                    tower.AddComponent<WildFrontier.World.FortressWatchtowerTurret>();
                turret.Configure("watchtower_" + (i + 1).ToString("00"),
                    head.transform, barrel.transform, 23f, 7f, 1.25f);
                turret.SetTargetPriority(i < 2
                    ? WildFrontier.World.FortressWatchtowerTurret.TargetPriority.Brute
                    : WildFrontier.World.FortressWatchtowerTurret.TargetPriority.Ranged);
            }
        }


        private static void CreateGrandFortressOuterWorks()
        {
            Material lateriteStone = CreateEnemyMaterial(new Color(0.39f, 0.34f, 0.29f));
            Material cutStone = CreateEnemyMaterial(new Color(0.49f, 0.47f, 0.41f));
            Material darkIron = CreateEnemyMaterial(new Color(0.16f, 0.19f, 0.19f));
            Material timber = CreateEnemyMaterial(new Color(0.22f, 0.14f, 0.085f));

            // A second defensive ring expands the compact keep into a true fortress district.
            CreateFortressPerimeterWall("Grand Fortress West Curtain", new Vector3(-48f, 3.2f, 19f), new Vector3(2.8f, 6.4f, 154f), 920f, lateriteStone, cutStone);
            CreateFortressPerimeterWall("Grand Fortress East Curtain", new Vector3(48f, 3.2f, 19f), new Vector3(2.8f, 6.4f, 154f), 920f, lateriteStone, cutStone);
            CreateFortressPerimeterWall("Grand Fortress North Curtain", new Vector3(0f, 3.2f, 96f), new Vector3(98f, 6.4f, 2.8f), 1100f, lateriteStone, cutStone);
            CreateFortressPerimeterWall("Grand Fortress South Curtain West", new Vector3(-30f, 3.2f, -58f), new Vector3(36f, 6.4f, 2.8f), 720f, lateriteStone, cutStone);
            CreateFortressPerimeterWall("Grand Fortress South Curtain East", new Vector3(30f, 3.2f, -58f), new Vector3(36f, 6.4f, 2.8f), 720f, lateriteStone, cutStone);

            // Reinforced outer gate leaves are independent, damageable structures.
            CreateBlock("Grand Fortress Outer Gate Left Leaf", new Vector3(-5.8f, 2.8f, -58f), new Vector3(11.2f, 5.6f, 0.8f), timber);
            CreateBlock("Grand Fortress Outer Gate Right Leaf", new Vector3(5.8f, 2.8f, -58f), new Vector3(11.2f, 5.6f, 0.8f), timber);
            ConfigureFortressStructure("Grand Fortress Outer Gate Left Leaf", "Porte extérieure gauche", 520f);
            ConfigureFortressStructure("Grand Fortress Outer Gate Right Leaf", "Porte extérieure droite", 520f);
            CreateBlock("Grand Fortress Outer Gate Arch", new Vector3(0f, 6.3f, -58f), new Vector3(25f, 1.4f, 3.8f), cutStone);
            CreateRoadSegment("Grand Fortress Outer Gate Laterite Approach", new Vector3(0f, 0.045f, -57f), new Vector3(0f, 0.045f, -11f), 8f, lateriteStone);
            for (int i = -4; i <= 4; i++)
                CreateBlock("Outer Gate Iron Reinforcement " + i, new Vector3(i * 2.3f, 2.8f, -57.48f), new Vector3(0.12f, 5.4f, 0.12f), darkIron);

            // Merlons give the full rampart a readable fortified silhouette.
            for (int i = 0; i < 20; i++)
            {
                float x = -45f + i * 4.75f;
                CreateBlock("North Wall Merlon " + i, new Vector3(x, 6.75f, 94.4f), new Vector3(1.55f, 1.1f, 1.2f), cutStone);
            }
            for (int i = 0; i < 10; i++)
            {
                CreateBlock("South Wall Merlon West " + i, new Vector3(-45f + i * 3.35f, 6.75f, -56.4f), new Vector3(1.45f, 1.1f, 1.2f), cutStone);
                CreateBlock("South Wall Merlon East " + i, new Vector3(14f + i * 3.35f, 6.75f, -56.4f), new Vector3(1.45f, 1.1f, 1.2f), cutStone);
            }
            for (int i = 0; i < 23; i++)
            {
                float z = -55f + i * 6.8f;
                CreateBlock("West Wall Merlon " + i, new Vector3(-48f, 6.75f, z), new Vector3(1.2f, 1.1f, 1.5f), cutStone);
                CreateBlock("East Wall Merlon " + i, new Vector3(48f, 6.75f, z), new Vector3(1.2f, 1.1f, 1.5f), cutStone);
            }

            Vector3[] bastions =
            {
                new Vector3(-48f, 0f, -58f), new Vector3(48f, 0f, -58f),
                new Vector3(-48f, 0f, 96f), new Vector3(48f, 0f, 96f),
                new Vector3(0f, 0f, 96f)
            };
            for (int i = 0; i < bastions.Length; i++)
            {
                GameObject bastion = new GameObject("Grand Fortress Bastion " + (i + 1));
                bastion.transform.position = bastions[i];
                CreateBodyPart("Bastion Stone Foot", PrimitiveType.Cylinder, bastion.transform, new Vector3(0f, 0.65f, 0f), new Vector3(4.8f, 0.65f, 4.8f), lateriteStone);
                CreateBodyPart("Bastion Raised Tower", PrimitiveType.Cylinder, bastion.transform, new Vector3(0f, 4.1f, 0f), new Vector3(3.4f, 3.5f, 3.4f), cutStone);
                CreateBodyPart("Bastion Observation Deck", PrimitiveType.Cylinder, bastion.transform, new Vector3(0f, 7.4f, 0f), new Vector3(4.1f, 0.35f, 4.1f), darkIron);
                CreateBodyPart("Bastion Beacon Mast", PrimitiveType.Cylinder, bastion.transform, new Vector3(0f, 9.1f, 0f), new Vector3(0.12f, 1.4f, 0.12f), timber);
                BoxCollider collider = bastion.AddComponent<BoxCollider>();
                collider.center = new Vector3(0f, 4.1f, 0f);
                collider.size = new Vector3(7.5f, 8.2f, 7.5f);
                WildFrontier.World.FortressDefenseStructure defense = bastion.AddComponent<WildFrontier.World.FortressDefenseStructure>();
                defense.Configure("grand_bastion_" + (i + 1).ToString("00"), "Bastion extérieur " + (i + 1), 780f);
            }

            CreateBlock("West Rampart Walkway", new Vector3(-48f, 6.0f, 19f), new Vector3(3.8f, 0.45f, 150f), cutStone);
            CreateBlock("East Rampart Walkway", new Vector3(48f, 6.0f, 19f), new Vector3(3.8f, 0.45f, 150f), cutStone);
            CreateBlock("North Rampart Walkway", new Vector3(0f, 6.0f, 96f), new Vector3(94f, 0.45f, 3.8f), cutStone);

            // A larger command and service quarter gives the inner courtyard a strategic purpose.
            CreateBlock("Grand Fortress Central Parade Ground", new Vector3(0f, 0.06f, 67f), new Vector3(54f, 0.12f, 20f), CreateEnemyMaterial(new Color(0.36f, 0.31f, 0.24f)));
            CreateBlock("Fortress Command Hall Foundation", new Vector3(0f, 0.22f, 76f), new Vector3(18f, 0.44f, 9f), lateriteStone);
            CreateBlock("Fortress Command Hall Main Building", new Vector3(0f, 3.0f, 76f), new Vector3(15f, 5.2f, 7f), cutStone);
            CreatePitchedRoof("Fortress Command Hall Roof", transformForWorld(), new Vector3(0f, 5.8f, 76f), 17f, 9f, 30f, timber, darkIron);
            CreateBlock("Fortress Infirmary", new Vector3(-25f, 1.7f, 73f), new Vector3(10f, 3.4f, 7f), cutStone);
            CreateBlock("Fortress Workshop", new Vector3(25f, 1.7f, 73f), new Vector3(10f, 3.4f, 7f), lateriteStone);
            CreateBlock("Fortress Water Reservoir", new Vector3(0f, 1.1f, 52f), new Vector3(9f, 2.2f, 7f), CreateEnemyMaterial(new Color(0.24f, 0.31f, 0.30f)));
        }

        private static void CreateInnerCitadelAndFortressDistricts()
        {
            Material laterite = CreateEnemyMaterial(new Color(0.43f, 0.24f, 0.16f));
            Material paleStone = CreateEnemyMaterial(new Color(0.58f, 0.54f, 0.46f));
            Material darkStone = CreateEnemyMaterial(new Color(0.25f, 0.27f, 0.25f));
            Material timber = CreateEnemyMaterial(new Color(0.23f, 0.14f, 0.085f));
            Material roof = CreateEnemyMaterial(new Color(0.36f, 0.13f, 0.10f));
            Material metal = CreateEnemyMaterial(new Color(0.14f, 0.17f, 0.17f));
            Transform world = transformForWorld();

            // Inner citadel: a second defensive line protects command, medical and supply areas.
            CreateFortressPerimeterWall("Inner Citadel West Wall",
                new Vector3(-29f, 2.7f, 24f), new Vector3(1.8f, 5.4f, 54f), 820f, laterite, paleStone);
            CreateFortressPerimeterWall("Inner Citadel East Wall",
                new Vector3(29f, 2.7f, 24f), new Vector3(1.8f, 5.4f, 54f), 820f, laterite, paleStone);
            CreateFortressPerimeterWall("Inner Citadel North Wall West",
                new Vector3(-19f, 2.7f, 51f), new Vector3(20f, 5.4f, 1.8f), 650f, laterite, paleStone);
            CreateFortressPerimeterWall("Inner Citadel North Wall East",
                new Vector3(19f, 2.7f, 51f), new Vector3(20f, 5.4f, 1.8f), 650f, laterite, paleStone);
            CreateFortressPerimeterWall("Inner Citadel South Wall West",
                new Vector3(-19f, 2.7f, -3f), new Vector3(20f, 5.4f, 1.8f), 650f, laterite, paleStone);
            CreateFortressPerimeterWall("Inner Citadel South Wall East",
                new Vector3(19f, 2.7f, -3f), new Vector3(20f, 5.4f, 1.8f), 650f, laterite, paleStone);

            // A narrow protected entrance remains traversable and can be breached during a siege.
            CreateBlock("Inner Citadel Gate Left Leaf", new Vector3(-4.1f, 2.2f, -3f),
                new Vector3(8.2f, 4.4f, 0.65f), timber);
            CreateBlock("Inner Citadel Gate Right Leaf", new Vector3(4.1f, 2.2f, -3f),
                new Vector3(8.2f, 4.4f, 0.65f), timber);
            ConfigureFortressStructure("Inner Citadel Gate Left Leaf", "Porte de la citadelle gauche", 460f);
            ConfigureFortressStructure("Inner Citadel Gate Right Leaf", "Porte de la citadelle droite", 460f);
            CreateBlock("Inner Citadel Gate Lintel", new Vector3(0f, 4.65f, -3f),
                new Vector3(17f, 0.9f, 2.4f), paleStone);

            // Four compact corner towers provide overlapping sight lines over the inner yard.
            Vector3[] towerPositions =
            {
                new Vector3(-29f, 0f, -3f), new Vector3(29f, 0f, -3f),
                new Vector3(-29f, 0f, 51f), new Vector3(29f, 0f, 51f)
            };
            for (int i = 0; i < towerPositions.Length; i++)
            {
                GameObject tower = new GameObject("Inner Citadel Corner Tower " + (i + 1));
                tower.transform.position = towerPositions[i];
                CreateBodyPart("Citadel Tower Stone Base", PrimitiveType.Cylinder, tower.transform,
                    new Vector3(0f, 0.45f, 0f), new Vector3(2.5f, 0.45f, 2.5f), darkStone);
                CreateBodyPart("Citadel Tower Shaft", PrimitiveType.Cylinder, tower.transform,
                    new Vector3(0f, 2.6f, 0f), new Vector3(1.65f, 2.15f, 1.65f), paleStone);
                CreateBodyPart("Citadel Tower Crown", PrimitiveType.Cylinder, tower.transform,
                    new Vector3(0f, 4.8f, 0f), new Vector3(2.05f, 0.28f, 2.05f), metal);
                BoxCollider collider = tower.AddComponent<BoxCollider>();
                collider.center = new Vector3(0f, 2.5f, 0f);
                collider.size = new Vector3(3.6f, 5f, 3.6f);
                WildFrontier.World.FortressDefenseStructure defense = tower.AddComponent<WildFrontier.World.FortressDefenseStructure>();
                defense.Configure("inner_citadel_tower_" + (i + 1).ToString("00"),
                    "Tour de la citadelle " + (i + 1), 540f);
            }

            // Functional inner district: command, infirmary, armoury, stores and a protected well.
            CreateBlock("Citadel Command Annex Foundation", new Vector3(0f, 0.16f, 39f),
                new Vector3(16f, 0.32f, 8f), darkStone);
            CreateBlock("Citadel Command Annex", new Vector3(0f, 2.3f, 39f),
                new Vector3(13f, 4.2f, 6f), laterite);
            CreatePitchedRoof("Citadel Command Annex Roof", world,
                new Vector3(0f, 4.7f, 39f), 15f, 7.5f, 34f, roof, timber);

            CreateBlock("Citadel Field Infirmary Foundation", new Vector3(-18f, 0.12f, 32f),
                new Vector3(9f, 0.24f, 7f), darkStone);
            CreateHighlandHouse("Citadel Field Infirmary", new Vector3(-18f, 0f, 32f),
                laterite, roof, timber);
            CreateBlock("Citadel Armoury", new Vector3(18f, 1.6f, 32f),
                new Vector3(8f, 3.2f, 6f), paleStone);
            CreatePitchedRoof("Citadel Armoury Roof", world,
                new Vector3(18f, 3.5f, 32f), 9f, 7f, 28f, roof, timber);

            CreateBlock("Citadel Protected Food Store", new Vector3(-18f, 1.5f, 12f),
                new Vector3(8f, 3f, 6f), laterite);
            CreatePitchedRoof("Citadel Food Store Roof", world,
                new Vector3(-18f, 3.2f, 12f), 9f, 7f, 28f, roof, timber);
            CreateBlock("Citadel Workshop", new Vector3(18f, 1.5f, 12f),
                new Vector3(8f, 3f, 6f), darkStone);
            CreatePitchedRoof("Citadel Workshop Roof", world,
                new Vector3(18f, 3.2f, 12f), 9f, 7f, 28f, timber, metal);
            CreateCitadelWorkshopStations(timber, metal, paleStone);

            GameObject well = new GameObject("Citadel Stone Well");
            well.transform.position = new Vector3(0f, 0f, 23f);
            CreateBodyPart("Well Outer Ring", PrimitiveType.Cylinder, well.transform,
                new Vector3(0f, 0.55f, 0f), new Vector3(1.5f, 0.55f, 1.5f), paleStone);
            CreateBodyPart("Well Water", PrimitiveType.Cylinder, well.transform,
                new Vector3(0f, 0.78f, 0f), new Vector3(1.12f, 0.06f, 1.12f),
                CreateEnemyMaterial(new Color(0.07f, 0.25f, 0.29f)));

            WildFrontier.World.FortressWellController wellController =
                well.AddComponent<WildFrontier.World.FortressWellController>();
            wellController.Configure("citadel_main", "Puits protégé de la citadelle");

            // Malagasy highland identity: red-earth courtyard, timber verandas and planted shade.
            CreateBlock("Citadel Central Laterite Courtyard", new Vector3(0f, 0.035f, 23f),
                new Vector3(25f, 0.07f, 16f), laterite);
            for (int i = 0; i < 6; i++)
            {
                float x = -20f + i * 8f;
                CreateBodyPart("Citadel Courtyard Timber Post " + i, PrimitiveType.Cylinder,
                    world, new Vector3(x, 1.15f, 45f), new Vector3(0.11f, 1.15f, 0.11f), timber);
            }
            for (int i = 0; i < 5; i++)
            {
                Vector3 planter = new Vector3(-22f + i * 11f, 0.22f, 5f);
                CreateBodyPart("Citadel Courtyard Stone Planter", PrimitiveType.Cube,
                    world, planter, new Vector3(3.2f, 0.44f, 1.5f), paleStone);
                CreateRavinala("Citadel Ravinala " + i,
                    planter + new Vector3(0f, 0.05f, 1.5f), CreateEnemyMaterial(new Color(0.23f, 0.38f, 0.20f)));
            }

            // Secondary parapet details and iron bracing make the defensive silhouette legible.
            for (int i = 0; i < 9; i++)
            {
                float x = -24f + i * 6f;
                CreateBlock("Citadel North Parapet Merlon " + i,
                    new Vector3(x, 5.65f, 50f), new Vector3(1.25f, 0.8f, 1.2f), paleStone);
                CreateBlock("Citadel South Parapet Merlon " + i,
                    new Vector3(x, 5.65f, -2f), new Vector3(1.25f, 0.8f, 1.2f), paleStone);
            }
        }


        private static void CreateCitadelWorkshopStations(Material timber, Material metal, Material stone)
        {
            CreateCitadelWorkshopStation("Bandage Workbench", "Établi de bandages",
                "citadel_workshop_bandage", WildFrontier.World.FortressWorkshopStation.Recipe.Bandage,
                new Vector3(10f, 0f, 7.5f), timber, metal, stone);
            CreateCitadelWorkshopStation("Warm Clothing Workbench", "Établi de veste chaude",
                "citadel_workshop_warm_jacket", WildFrontier.World.FortressWorkshopStation.Recipe.WarmJacket,
                new Vector3(14f, 0f, 7.5f), timber, metal, stone);
            CreateCitadelWorkshopStation("Rain Gear Workbench", "Établi d'imperméables",
                "citadel_workshop_rain_coat", WildFrontier.World.FortressWorkshopStation.Recipe.RainCoat,
                new Vector3(18f, 0f, 7.5f), timber, metal, stone);
            CreateCitadelWorkshopStation("Trail Boots Workbench", "Établi de bottes",
                "citadel_workshop_trail_boots", WildFrontier.World.FortressWorkshopStation.Recipe.TrailBoots,
                new Vector3(22f, 0f, 7.5f), timber, metal, stone);
            CreateCitadelWorkshopStation("Backpack Workbench", "Établi d'amélioration du sac",
                "citadel_workshop_backpack", WildFrontier.World.FortressWorkshopStation.Recipe.BackpackUpgrade,
                new Vector3(26f, 0f, 7.5f), timber, metal, stone);
        }

        private static void CreateCitadelWorkshopStation(string objectName, string displayName,
            string stationId, WildFrontier.World.FortressWorkshopStation.Recipe recipe,
            Vector3 position, Material timber, Material metal, Material stone)
        {
            GameObject bench = new GameObject(objectName);
            bench.transform.position = position;
            CreateBodyPart(objectName + " Legs", PrimitiveType.Cube, bench.transform,
                new Vector3(0f, 0.42f, 0f), new Vector3(1.25f, 0.84f, 0.62f), timber);
            CreateBodyPart(objectName + " Worktop", PrimitiveType.Cube, bench.transform,
                new Vector3(0f, 0.9f, 0f), new Vector3(1.55f, 0.12f, 0.82f), stone);
            CreateBodyPart(objectName + " Tool Rack", PrimitiveType.Cube, bench.transform,
                new Vector3(0f, 1.25f, 0.32f), new Vector3(1.1f, 0.58f, 0.08f), metal);
            WildFrontier.World.FortressWorkshopStation station =
                bench.AddComponent<WildFrontier.World.FortressWorkshopStation>();
            station.Configure(stationId, displayName, recipe);
        }

        private static void CreateFortressFoothillRiceTerraces()
        {
            Material redLaterite = CreateEnemyMaterial(new Color(0.51f, 0.27f, 0.16f));
            Material compactEarth = CreateEnemyMaterial(new Color(0.34f, 0.25f, 0.17f));
            Material terraceStone = CreateEnemyMaterial(new Color(0.49f, 0.47f, 0.41f));
            Material paddyWater = CreateEnemyMaterial(new Color(0.12f, 0.31f, 0.29f));
            Material riceGreen = CreateEnemyMaterial(new Color(0.24f, 0.39f, 0.19f));
            Material granite = CreateEnemyMaterial(new Color(0.39f, 0.40f, 0.37f));
            Transform world = transformForWorld();

            // A visible cultivated slope on the east approach gives the fortress a lived-in
            // highland setting instead of leaving the ramparts isolated on a flat test plane.
            for (int terrace = 0; terrace < 5; terrace++)
            {
                float x = 72f + terrace * 5.4f;
                float z = 20f + terrace * 1.7f;
                float width = 24f - terrace * 1.4f;
                float level = 0.18f + terrace * 0.28f;
                CreateBodyPart("Fortress Foothill Laterite Terrace " + terrace,
                    PrimitiveType.Cube, world, new Vector3(x, level, z),
                    new Vector3(width, 0.38f, 5.8f), redLaterite);
                CreateBodyPart("Fortress Foothill Rice Water " + terrace,
                    PrimitiveType.Cube, world, new Vector3(x, level + 0.205f, z),
                    new Vector3(width - 1.4f, 0.035f, 3.8f), paddyWater);
                CreateBodyPart("Fortress Foothill Stone Retaining Edge " + terrace,
                    PrimitiveType.Cube, world, new Vector3(x, level + 0.35f, z - 2.85f),
                    new Vector3(width + 0.4f, 0.55f, 0.38f), terraceStone);
                for (int row = 0; row < 5; row++)
                {
                    float seedX = x - width * 0.38f + row * (width * 0.19f);
                    CreateBodyPart("Foothill Rice Seedling " + terrace + " " + row,
                        PrimitiveType.Capsule, world, new Vector3(seedX, level + 0.55f, z + 0.15f),
                        new Vector3(0.075f, 0.20f, 0.075f), riceGreen);
                }
            }

            // Weathered granite shoulders and red-earth cuts frame the approach road.
            for (int i = 0; i < 9; i++)
            {
                float z = -22f + i * 10.5f;
                float side = i % 2 == 0 ? -1f : 1f;
                Vector3 boulderPosition = new Vector3(side * (67f + (i % 3) * 4f),
                    0.9f + (i % 2) * 0.25f, z);
                GameObject boulder = CreateBodyPart("Fortress Foothill Granite Outcrop",
                    PrimitiveType.Sphere, world, boulderPosition,
                    new Vector3(3.2f + (i % 3), 1.8f + (i % 2) * 0.5f, 2.7f + (i % 2)),
                    granite);
                boulder.transform.rotation = Quaternion.Euler(i * 5f, i * 31f, i * 7f);
                CreateBodyPart("Fortress Foothill Eroded Laterite Cut",
                    PrimitiveType.Cube, world,
                    new Vector3(side * (59f + (i % 2) * 2f), 0.12f, z + 3.5f),
                    new Vector3(3.5f, 0.24f, 6.8f), compactEarth);
            }

            // Ravinala and shade trees make the cultivated approach readable at ground level.
            for (int i = 0; i < 4; i++)
            {
                Vector3 planting = new Vector3(61f + i * 8f, 0f, 82f + (i % 2) * 5f);
                CreateRavinala("Fortress Foothill Ravinala " + i, planting, riceGreen);
            }
            CreateRoadSegment("Fortress Foothill Laterite Track",
                new Vector3(51f, 0.045f, 13f), new Vector3(91f, 0.045f, 70f),
                3.6f, redLaterite);
        }

        private static void CreateFortressGarrisonAndWaterworks()
        {
            Material laterite = CreateEnemyMaterial(new Color(0.47f, 0.24f, 0.15f));
            Material stone = CreateEnemyMaterial(new Color(0.48f, 0.46f, 0.40f));
            Material timber = CreateEnemyMaterial(new Color(0.22f, 0.14f, 0.085f));
            Material roof = CreateEnemyMaterial(new Color(0.34f, 0.13f, 0.10f));
            Material iron = CreateEnemyMaterial(new Color(0.15f, 0.18f, 0.18f));
            Transform world = transformForWorld();

            // Garrison yard outside the inner citadel: defenders can muster without blocking
            // the central courtyard or the two inner gate leaves.
            CreateBlock("Fortress Garrison Muster Ground",
                new Vector3(-43f, 0.045f, 31f), new Vector3(23f, 0.09f, 19f), laterite);
            CreateHighlandHouse("Fortress West Garrison Barracks",
                new Vector3(-49f, 0f, 34f), laterite, roof, timber);
            CreateHighlandHouse("Fortress East Garrison Barracks",
                new Vector3(-36f, 0f, 34f), laterite, roof, timber);

            // Covered stable and hitching rails support the horse/cart logistics already in the prototype.
            GameObject stable = new GameObject("Fortress Highland Stable");
            stable.transform.position = new Vector3(43f, 0f, -18f);
            CreateBodyPart("Stable Laterite Floor", PrimitiveType.Cube, stable.transform,
                new Vector3(0f, 0.12f, 0f), new Vector3(16f, 0.24f, 9f), stone);
            CreateBodyPart("Stable Rear Wall", PrimitiveType.Cube, stable.transform,
                new Vector3(0f, 1.6f, 4.2f), new Vector3(15f, 3.2f, 0.5f), laterite);
            CreateBodyPart("Stable Left Wall", PrimitiveType.Cube, stable.transform,
                new Vector3(-7.4f, 1.6f, 0f), new Vector3(0.5f, 3.2f, 8.5f), laterite);
            CreateBodyPart("Stable Right Wall", PrimitiveType.Cube, stable.transform,
                new Vector3(7.4f, 1.6f, 0f), new Vector3(0.5f, 3.2f, 8.5f), laterite);
            CreatePitchedRoof("Stable Timber Roof", stable.transform,
                new Vector3(0f, 3.5f, 0f), 16.8f, 9.8f, 24f, roof, timber);
            for (int stall = 0; stall < 3; stall++)
            {
                float x = -4.8f + stall * 4.8f;
                CreateBodyPart("Stable Stall Divider", PrimitiveType.Cube, stable.transform,
                    new Vector3(x, 1.1f, 0.5f), new Vector3(0.16f, 2.2f, 5.8f), timber);
                CreateBodyPart("Stable Hitching Rail", PrimitiveType.Cylinder, stable.transform,
                    new Vector3(x + 1.6f, 0.85f, -2.7f), new Vector3(0.09f, 0.09f, 2.2f), timber);
            }

            // Protected cistern and rain collection channel make the fortress water system legible.
            GameObject cistern = new GameObject("Fortress Rainwater Cistern");
            cistern.transform.position = new Vector3(41f, 0f, 18f);
            CreateBodyPart("Cistern Stone Base", PrimitiveType.Cylinder, cistern.transform,
                new Vector3(0f, 0.18f, 0f), new Vector3(3.6f, 0.18f, 3.6f), stone);
            CreateBodyPart("Cistern Outer Wall", PrimitiveType.Cylinder, cistern.transform,
                new Vector3(0f, 1.2f, 0f), new Vector3(3.1f, 1.05f, 3.1f), laterite);
            CreateBodyPart("Cistern Water Surface", PrimitiveType.Cylinder, cistern.transform,
                new Vector3(0f, 1.48f, 0f), new Vector3(2.65f, 0.06f, 2.65f),
                CreateEnemyMaterial(new Color(0.08f, 0.27f, 0.30f)));
            CreateBodyPart("Cistern Timber Cover Beam", PrimitiveType.Cube, cistern.transform,
                new Vector3(0f, 2.45f, 0f), new Vector3(7.2f, 0.16f, 0.2f), timber);
            CreateBodyPart("Cistern Iron Pulley", PrimitiveType.Cylinder, cistern.transform,
                new Vector3(0f, 2.15f, 0f), new Vector3(0.14f, 0.35f, 0.14f), iron);

            // Signal bell tower provides a strong skyline landmark and a visible siege warning point.
            GameObject signalTower = new GameObject("Fortress Signal Bell Tower");
            signalTower.transform.position = new Vector3(43f, 0f, 43f);
            CreateBodyPart("Signal Tower Footing", PrimitiveType.Cube, signalTower.transform,
                new Vector3(0f, 0.25f, 0f), new Vector3(5.5f, 0.5f, 5.5f), stone);
            CreateBodyPart("Signal Tower Shaft", PrimitiveType.Cube, signalTower.transform,
                new Vector3(0f, 4f, 0f), new Vector3(3.2f, 7.5f, 3.2f), laterite);
            CreateBodyPart("Signal Tower Bell Chamber", PrimitiveType.Cube, signalTower.transform,
                new Vector3(0f, 8.1f, 0f), new Vector3(4.6f, 1.4f, 4.6f), timber);
            CreateBodyPart("Signal Tower Roof", PrimitiveType.Cube, signalTower.transform,
                new Vector3(0f, 9.15f, 0f), new Vector3(5.4f, 0.35f, 5.4f), roof);
            CreateBodyPart("Signal Bell", PrimitiveType.Sphere, signalTower.transform,
                new Vector3(0f, 7.95f, -1.2f), new Vector3(0.8f, 0.8f, 0.8f), iron);

            // Defensive earth berms and staggered timber stakes break up a straight enemy run.
            for (int segment = 0; segment < 6; segment++)
            {
                float z = 4f + segment * 7.2f;
                float x = 58f + (segment % 2) * 2.5f;
                CreateBlock("Fortress East Approach Earth Berm " + segment,
                    new Vector3(x, 0.55f, z), new Vector3(3.2f, 1.1f, 5.8f), compactEarthMaterial());
                for (int stake = 0; stake < 3; stake++)
                {
                    CreateBodyPart("Fortress Approach Timber Stake", PrimitiveType.Cube, world,
                        new Vector3(x - 1.1f + stake * 1.1f, 1.45f, z - 1.6f),
                        new Vector3(0.18f, 1.7f, 0.18f), timber);
                }
            }

            // Store yard for carts, repair timber and expedition loading.
            CreateBlock("Fortress Logistics Yard",
                new Vector3(43f, 0.05f, -35f), new Vector3(21f, 0.1f, 12f), laterite);
            for (int stack = 0; stack < 4; stack++)
            {
                Vector3 p = new Vector3(35f + stack * 5.2f, 0.55f, -35f);
                CreateBodyPart("Fortress Timber Supply Stack", PrimitiveType.Cube, world,
                    p, new Vector3(3.6f, 0.8f, 1.15f), timber);
                CreateBodyPart("Fortress Stone Supply Crate", PrimitiveType.Cube, world,
                    p + new Vector3(0f, 0.95f, 1.7f),
                    new Vector3(2.1f, 1.8f, 1.8f), stone);
            }
        }

        private static Material compactEarthMaterial()
        {
            return CreateEnemyMaterial(new Color(0.31f, 0.23f, 0.16f));
        }

        private static void CreateFortressPerimeterPatrolAndMedicalQuarter()
        {
            Material laterite = CreateEnemyMaterial(new Color(0.46f, 0.24f, 0.15f));
            Material stone = CreateEnemyMaterial(new Color(0.49f, 0.47f, 0.41f));
            Material timber = CreateEnemyMaterial(new Color(0.22f, 0.14f, 0.085f));
            Material roof = CreateEnemyMaterial(new Color(0.35f, 0.14f, 0.11f));
            Material iron = CreateEnemyMaterial(new Color(0.16f, 0.18f, 0.17f));
            Transform world = transformForWorld();

            // A dedicated medical quarter sits behind the garrison yard, away from the main gate.
            CreateBlock("Fortress Medical Quarter Yard", new Vector3(-70f, 0.04f, 28f),
                new Vector3(26f, 0.08f, 22f), laterite);
            CreateHighlandHouse("Fortress Medical Ward A", new Vector3(-77f, 0f, 33f),
                stone, roof, timber);
            CreateHighlandHouse("Fortress Medical Ward B", new Vector3(-63f, 0f, 33f),
                laterite, roof, timber);
            GameObject medicalDesk = new GameObject("Fortress Medical Service Desk");
            medicalDesk.transform.position = new Vector3(-70f, 0f, 25f);
            WildFrontier.World.FortressMedicalStation medicalStation =
                medicalDesk.AddComponent<WildFrontier.World.FortressMedicalStation>();
            medicalStation.Configure("Infirmerie de campagne");
            CreateBlock("Medical Quarter Covered Triage Veranda",
                new Vector3(-70f, 2.55f, 22f), new Vector3(22f, 0.22f, 4.5f), timber);
            for (int post = 0; post < 6; post++)
            {
                float x = -80f + post * 4f;
                CreateBodyPart("Medical Veranda Support Post", PrimitiveType.Cylinder,
                    world, new Vector3(x, 1.25f, 20f),
                    new Vector3(0.12f, 1.25f, 0.12f), timber);
            }

            // Raised patrol walkways link the outer watch positions; stairs are represented
            // by short ramp segments so the route is visible in the generated blockout.
            Vector3[] patrolNodes =
            {
                new Vector3(-82f, 0f, 8f), new Vector3(-54f, 0f, 8f),
                new Vector3(-25f, 0f, 8f), new Vector3(8f, 0f, 8f),
                new Vector3(39f, 0f, 8f), new Vector3(67f, 0f, 8f)
            };
            for (int i = 0; i < patrolNodes.Length - 1; i++)
            {
                Vector3 a = patrolNodes[i] + Vector3.up * 3.1f;
                Vector3 b = patrolNodes[i + 1] + Vector3.up * 3.1f;
                CreateRoadSegment("Fortress Outer Patrol Walkway " + i,
                    a, b, 1.8f, stone);
                Vector3 mid = (a + b) * 0.5f;
                CreateBodyPart("Patrol Walkway Timber Handrail", PrimitiveType.Cube,
                    world, mid + new Vector3(0f, 0.55f, 0.95f),
                    new Vector3(Vector3.Distance(a, b), 0.12f, 0.12f), timber);
                CreateBodyPart("Patrol Walkway Timber Handrail", PrimitiveType.Cube,
                    world, mid + new Vector3(0f, 0.55f, -0.95f),
                    new Vector3(Vector3.Distance(a, b), 0.12f, 0.12f), timber);
            }

            // Two secondary checkpoints make the approaches readable and give guards cover.
            Vector3[] checkpointPositions =
            {
                new Vector3(-86f, 0f, -7f), new Vector3(78f, 0f, 12f)
            };
            for (int i = 0; i < checkpointPositions.Length; i++)
            {
                Vector3 p = checkpointPositions[i];
                CreateBlock("Fortress Secondary Checkpoint Floor " + i,
                    p + Vector3.up * 0.08f, new Vector3(12f, 0.16f, 9f), stone);
                CreateBlock("Fortress Secondary Checkpoint Rear Cover " + i,
                    p + new Vector3(0f, 1.6f, 4.2f), new Vector3(11f, 3.2f, 0.45f), laterite);
                CreateBlock("Fortress Secondary Checkpoint Side Cover " + i,
                    p + new Vector3(-5.2f, 1.2f, 0f), new Vector3(0.45f, 2.4f, 8.5f), laterite);
                CreateBlock("Fortress Secondary Checkpoint Roof " + i,
                    p + new Vector3(0f, 3.35f, 0f), new Vector3(12f, 0.3f, 9f), roof);
                CreateBodyPart("Checkpoint Signal Lantern " + i, PrimitiveType.Sphere,
                    world, p + new Vector3(0f, 3.8f, -3.2f),
                    new Vector3(0.35f, 0.35f, 0.35f), iron);
                CreateBlock("Checkpoint Timber Barrier " + i,
                    p + new Vector3(0f, 0.85f, -5.8f), new Vector3(9f, 1.7f, 0.35f), timber);
            }

            // A dry defensive ditch and stone-faced berm slow direct approaches.
            CreateBlock("Fortress Outer Defensive Ditch",
                new Vector3(0f, -0.18f, -19f), new Vector3(148f, 0.36f, 4.8f), compactEarthMaterial());
            CreateBlock("Fortress Outer Defensive Berm",
                new Vector3(0f, 0.58f, -22.2f), new Vector3(148f, 1.16f, 2.1f), laterite);
            for (int i = 0; i < 18; i++)
            {
                float x = -70f + i * 8.2f;
                CreateBodyPart("Outer Berm Stone Facing", PrimitiveType.Cube,
                    world, new Vector3(x, 0.62f, -23.3f),
                    new Vector3(2.4f, 1.05f, 0.35f), stone);
            }

            // Protected ammunition and repair-material lockers sit near, but not inside, the gate.
            for (int i = 0; i < 5; i++)
            {
                Vector3 p = new Vector3(-42f + i * 5.2f, 0.8f, -7f);
                CreateBodyPart("Fortress Guard Supply Locker", PrimitiveType.Cube,
                    world, p, new Vector3(2.2f, 1.6f, 1.4f), timber);
                CreateBodyPart("Fortress Locker Iron Band", PrimitiveType.Cube,
                    world, p + new Vector3(0f, 0f, -0.74f),
                    new Vector3(2.25f, 0.12f, 0.08f), iron);
            }
        }

        private static void CreateFortressPerimeterWall(string name, Vector3 position, Vector3 scale,
            float health, Material stone, Material trim)
        {
            GameObject wall = CreateBlock(name, position, scale, stone);
            WildFrontier.World.FortressDefenseStructure defense = wall.AddComponent<WildFrontier.World.FortressDefenseStructure>();
            defense.Configure(name.ToLowerInvariant().Replace(" ", "_"), name, health);
            bool horizontal = scale.x > scale.z;
            int count = horizontal ? Mathf.Max(2, Mathf.FloorToInt(scale.x / 12f)) : Mathf.Max(2, Mathf.FloorToInt(scale.z / 12f));
            for (int i = 0; i <= count; i++)
            {
                float t = -0.5f + (float)i / count;
                Vector3 bracePosition = position + (horizontal
                    ? new Vector3(t * scale.x, -0.65f, scale.z * 0.58f)
                    : new Vector3(scale.x * 0.58f, -0.65f, t * scale.z));
                CreateBlock(name + " Stone Buttress " + i, bracePosition, new Vector3(1.1f, 5.1f, 1.1f), trim);
            }
        }

        private static void CreateFortressApproachBarricades()
        {
            // Repairable defensive obstacles cover the most exposed approaches.
            Material timber = CreateEnemyMaterial(new Color(0.30f, 0.19f, 0.10f));
            Material iron = CreateEnemyMaterial(new Color(0.24f, 0.29f, 0.31f));
            CreateApproachBarricade("North Approach Barricade", "Barricade nord",
                new Vector3(0f, 0.85f, 18.2f), new Vector3(5.4f, 1.7f, 0.55f),
                150f, timber, iron, 0f);
            CreateApproachBarricade("West Approach Barricade", "Barricade ouest",
                new Vector3(-14.4f, 0.8f, 31f), new Vector3(0.55f, 1.6f, 4.8f),
                135f, timber, iron, 0f);
            CreateApproachBarricade("East Approach Barricade", "Barricade est",
                new Vector3(14.4f, 0.8f, 31f), new Vector3(0.55f, 1.6f, 4.8f),
                135f, timber, iron, 0f);
            CreateApproachBarricade("South Yard Barricade", "Barricade arrière",
                new Vector3(0f, 0.75f, 55.2f), new Vector3(6.5f, 1.5f, 0.5f),
                120f, timber, iron, 0f);
        }

        private static void CreateApproachBarricade(string objectName, string title,
            Vector3 position, Vector3 size, float health, Material timber, Material iron, float yaw)
        {
            GameObject barricade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barricade.name = objectName;
            barricade.transform.position = position;
            barricade.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            barricade.transform.localScale = size;
            barricade.GetComponent<Renderer>().material = timber;
            WildFrontier.World.FortressDefenseStructure defense =
                barricade.AddComponent<WildFrontier.World.FortressDefenseStructure>();
            string id = objectName.ToLowerInvariant().Replace(" ", "_");
            defense.Configure(id, title, health);

            Renderer[] braceRenderers = new Renderer[3];
            for (int i = -1; i <= 1; i++)
            {
                GameObject brace = GameObject.CreatePrimitive(PrimitiveType.Cube);
                brace.name = objectName + " - Metal Brace";
                brace.transform.SetParent(barricade.transform, false);
                brace.transform.localPosition = new Vector3(i * 0.32f / size.x, 0f, -0.53f / size.z);
                brace.transform.localScale = new Vector3(0.09f / size.x, 1.12f / size.y, 0.08f / size.z);
                brace.GetComponent<Renderer>().material = iron;
                braceRenderers[i + 1] = brace.GetComponent<Renderer>();
                Collider braceCollider = brace.GetComponent<Collider>();
                if (braceCollider != null) Object.DestroyImmediate(braceCollider);
            }
            WildFrontier.World.FortressBarricadeVisual damageVisual =
                barricade.AddComponent<WildFrontier.World.FortressBarricadeVisual>();
            damageVisual.Configure(defense, braceRenderers);
        }

        private static void CreateEmergencyShelterMarkers()
        {
            Material markerMaterial = CreateEnemyMaterial(new Color(0.22f, 0.38f, 0.24f));
            Vector3[] points = { new Vector3(-1f, 0.03f, 37f), new Vector3(10f, 0.03f, 43f) };
            string[] names = { "Primary Evacuation Shelter", "Secondary Evacuation Shelter" };
            for (int i = 0; i < points.Length; i++)
            {
                GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                marker.name = names[i];
                marker.transform.position = points[i];
                marker.transform.localScale = new Vector3(2.8f, 0.035f, 2.8f);
                Renderer renderer = marker.GetComponent<Renderer>();
                if (renderer != null) renderer.material = markerMaterial;
                Collider collider = marker.GetComponent<Collider>();
                if (collider != null) Object.DestroyImmediate(collider);
                GameObject sign = CreateBodyPart(names[i] + " Sign", PrimitiveType.Cube,
                    marker.transform, new Vector3(0f, 0.85f, 0f),
                    new Vector3(0.9f, 0.65f, 0.12f), markerMaterial);
            }
        }

        private static Light CreateFortressAlarm()
        {
            GameObject beacon = new GameObject("Fortress Siege Alarm Beacon");
            beacon.transform.position = new Vector3(0f, 6.2f, 24f);
            Light alarm = beacon.AddComponent<Light>();
            alarm.type = LightType.Point;
            alarm.color = new Color(1f, 0.08f, 0.035f);
            alarm.range = 20f;
            alarm.intensity = 0f;
            alarm.enabled = false;
            return alarm;
        }

        private static void CreateFortressLife()
        {
            Material stone = CreateEnemyMaterial(new Color(0.34f, 0.36f, 0.37f));
            Material darkWood = CreateEnemyMaterial(new Color(0.22f, 0.13f, 0.075f));
            Material wood = CreateEnemyMaterial(new Color(0.42f, 0.27f, 0.13f));
            Material roof = CreateEnemyMaterial(new Color(0.30f, 0.16f, 0.12f));
            Material grass = CreateEnemyMaterial(new Color(0.24f, 0.38f, 0.18f));

            // First compact stone fortress beyond the starting approach.
            CreateBlock("Fortress Front Wall Left", new Vector3(-10f, 2f, 24f), new Vector3(16f, 4f, 1.5f), stone);
            CreateBlock("Fortress Front Wall Right", new Vector3(10f, 2f, 24f), new Vector3(16f, 4f, 1.5f), stone);
            CreateBlock("Fortress Rear Wall", new Vector3(0f, 2f, 52f), new Vector3(36f, 4f, 1.5f), stone);
            CreateBlock("Fortress Left Wall", new Vector3(-18f, 2f, 38f), new Vector3(1.5f, 4f, 28f), stone);
            CreateBlock("Fortress Right Wall", new Vector3(18f, 2f, 38f), new Vector3(1.5f, 4f, 28f), stone);

            CreateBlock("Gate Left Pillar", new Vector3(-3.5f, 2.5f, 24f), new Vector3(1.3f, 5f, 2f));
            CreateBlock("Gate Right Pillar", new Vector3(3.5f, 2.5f, 24f), new Vector3(1.3f, 5f, 2f));
            CreateBlock("Gate Lintel", new Vector3(0f, 4.8f, 24f), new Vector3(8.3f, 0.8f, 2f));

            // Heavy double-leaf timber gate; each leaf has its own solid collider.
            Material gateWood = CreateEnemyMaterial(new Color(0.19f, 0.12f, 0.075f));
            Material gateIron = CreateEnemyMaterial(new Color(0.25f, 0.28f, 0.29f));
            Transform leftGate = CreateFortressGateLeaf("Fortress Gate Left Leaf",
                new Vector3(-2.85f, 0f, 24f), new Vector3(1.425f, 1.7f, 0f), gateWood, gateIron);
            Transform rightGate = CreateFortressGateLeaf("Fortress Gate Right Leaf",
                new Vector3(2.85f, 0f, 24f), new Vector3(-1.425f, 1.7f, 0f), gateWood, gateIron);

            CreateWatchTower("Northwest Watchtower", new Vector3(-16f, 0f, 26f), stone, darkWood, roof);
            CreateWatchTower("Northeast Watchtower", new Vector3(16f, 0f, 26f), stone, darkWood, roof);
            CreateWatchTower("Southwest Watchtower", new Vector3(-16f, 0f, 50f), stone, darkWood, roof);
            CreateWatchTower("Southeast Watchtower", new Vector3(16f, 0f, 50f), stone, darkWood, roof);

            CreateBlock("Barracks", new Vector3(-8f, 1.5f, 39f), new Vector3(8f, 3f, 6f));
            CreatePitchedRoof("Barracks Roof", transformForWorld(),
                new Vector3(-8f, 4.05f, 39f), 8.8f, 6.8f, 27f, roof, darkWood);
            CreateBlock("Storehouse", new Vector3(8f, 1.2f, 43f), new Vector3(6f, 2.4f, 5f));
            CreatePitchedRoof("Storehouse Roof", transformForWorld(),
                new Vector3(8f, 3.25f, 43f), 6.8f, 5.8f, 27f, roof, darkWood);

            CreateBlock("Training Yard Fence North", new Vector3(0f, 0.7f, 47f), new Vector3(7f, 1.4f, 0.25f));
            CreateBlock("Training Yard Fence West", new Vector3(-3.4f, 0.7f, 44f), new Vector3(0.25f, 1.4f, 6f));
            CreateBlock("Training Yard Fence East", new Vector3(3.4f, 0.7f, 44f), new Vector3(0.25f, 1.4f, 6f));

            CreateBlock("Supply Crate A", new Vector3(5f, 0.55f, 32f), new Vector3(1.1f, 1.1f, 1.1f));
            CreateBlock("Supply Crate B", new Vector3(6.2f, 0.45f, 32.2f), new Vector3(0.9f, 0.9f, 0.9f));
            CreateBlock("Water Trough", new Vector3(11f, 0.35f, 35f), new Vector3(2.2f, 0.7f, 0.8f));
            CreateBlock("Market Stall Counter", new Vector3(2f, 0.65f, 36f), new Vector3(3.2f, 1.3f, 1f));
            CreateBlock("Market Stall Canopy", new Vector3(2f, 2f, 36f), new Vector3(3.8f, 0.25f, 1.8f));

            CreateGuard("Gate Guard Left", new Vector3(-4.8f, 0f, 22f), new Color(0.18f, 0.28f, 0.36f), 0f, true, 1.25f, WildFrontier.World.MilitaryBranch.GuardBattalion);
            CreateGuard("Gate Guard Right", new Vector3(4.8f, 0f, 22f), new Color(0.18f, 0.28f, 0.36f), 180f, true, 1.25f, WildFrontier.World.MilitaryBranch.GuardBattalion);
            CreateGuard("Courtyard Guard", new Vector3(0f, 0f, 41f), new Color(0.22f, 0.32f, 0.40f), 90f, true, 2f, WildFrontier.World.MilitaryBranch.PoliceService);
            CreateGuard("Field Engineer Guard", new Vector3(8f, 0f, 43f), new Color(0.46f, 0.38f, 0.20f), 270f, true, 1.1f, WildFrontier.World.MilitaryBranch.FieldEngineers);
            CreateGuard("West Tower Guard", new Vector3(-16f, 4.1f, 26f), new Color(0.28f, 0.30f, 0.34f), 35f, false, 0f, WildFrontier.World.MilitaryBranch.ExploitationBattalion);
            CreateGuard("East Tower Guard", new Vector3(16f, 4.1f, 26f), new Color(0.28f, 0.30f, 0.34f), -35f, false, 0f, WildFrontier.World.MilitaryBranch.GuardBattalion);

            // Command staff: one officer for each corps, visibly distinct from enlisted guards.
            CreateGuard("Commandant de garnison", new Vector3(-8f, 0f, 33f), Color.white, 180f, false, 0f,
                WildFrontier.World.MilitaryBranch.GuardBattalion, "Commandant");
            CreateGuard("Capitaine d’exploitation", new Vector3(13f, 0f, 45f), Color.white, 225f, false, 0f,
                WildFrontier.World.MilitaryBranch.ExploitationBattalion, "Capitaine");
            CreateGuard("Commissaire du territoire", new Vector3(-1f, 0f, 45f), Color.white, 0f, false, 0f,
                WildFrontier.World.MilitaryBranch.PoliceService, "Commissaire");
            CreateGuard("Chef du génie", new Vector3(8f, 0f, 46f), Color.white, 90f, false, 0f,
                WildFrontier.World.MilitaryBranch.FieldEngineers, "Chef de corps");

            CreateCivilian("Fortress Merchant", new Vector3(2f, 0f, 34f), new Color(0.52f, 0.30f, 0.14f), 210f, 0.25f, 0.08f, WildFrontier.World.FortressNPCWander.NPCActivity.Merchant);
            CreateCivilian("Fortress Resident A", new Vector3(-5f, 0f, 34f), new Color(0.36f, 0.43f, 0.24f), 20f, 2.8f, 0.36f);
            CreateCivilian("Fortress Resident B", new Vector3(10f, 0f, 39f), new Color(0.46f, 0.24f, 0.28f), 140f, 3.2f, 0.32f);

            CreateAnimal("Horse Chestnut", new Vector3(11f, 0f, 34f), new Color(0.38f, 0.20f, 0.10f), 1.15f, false);
            CreateAnimal("Horse Grey", new Vector3(13.5f, 0f, 35f), new Color(0.48f, 0.50f, 0.52f), 1.08f, false);
            CreateAnimal("Sheep A", new Vector3(-11f, 0f, 43f), new Color(0.82f, 0.80f, 0.72f), 0.62f, true);
            CreateAnimal("Sheep B", new Vector3(-12.5f, 0f, 45f), new Color(0.72f, 0.70f, 0.64f), 0.58f, true);

            CreateTorch("Gate Torch Left", new Vector3(-5.2f, 0f, 24.5f), darkWood);
            CreateTorch("Gate Torch Right", new Vector3(5.2f, 0f, 24.5f), darkWood);
            CreateTree("Courtyard Tree", new Vector3(13f, 0f, 47f), grass);
            CreateBarrel("Barrel A", new Vector3(7f, 0f, 33f), wood);
            CreateBarrel("Barrel B", new Vector3(8f, 0f, 33.8f), wood);

            ConfigureFortressStructure("Fortress Front Wall Left", "Mur avant gauche", 320f);
            ConfigureFortressStructure("Fortress Front Wall Right", "Mur avant droit", 320f);
            ConfigureFortressStructure("Fortress Rear Wall", "Mur arrière", 380f);
            ConfigureFortressStructure("Fortress Left Wall", "Mur ouest", 360f);
            ConfigureFortressStructure("Fortress Right Wall", "Mur est", 360f);
            ConfigureFortressStructure("Gate Left Pillar", "Pilier gauche de la porte", 220f);
            ConfigureFortressStructure("Gate Right Pillar", "Pilier droit de la porte", 220f);
            ConfigureFortressStructure("Gate Lintel", "Traverse de la porte", 180f);
            ConfigureFortressStructure("Fortress Gate Left Panel", "Vantail gauche", 260f);
            ConfigureFortressStructure("Fortress Gate Right Panel", "Vantail droit", 260f);
            // The player owns the gate controller; it watches the siege alarm and animates both leaves.

        }

        private static Transform CreateFortressGateLeaf(string name, Vector3 pivotPosition,
            Vector3 panelLocalPosition, Material wood, Material iron)
        {
            GameObject pivot = new GameObject(name + " Pivot");
            pivot.transform.position = pivotPosition;
            GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = name.Replace(" Leaf", " Panel");
            panel.transform.SetParent(pivot.transform, false);
            panel.transform.localPosition = panelLocalPosition;
            panel.transform.localScale = new Vector3(2.85f, 3.4f, 0.42f);
            panel.GetComponent<Renderer>().sharedMaterial = wood;

            for (int i = 0; i < 4; i++)
            {
                GameObject brace = GameObject.CreatePrimitive(PrimitiveType.Cube);
                brace.name = "Gate Iron Brace";
                brace.transform.SetParent(panel.transform, false);
                brace.transform.localPosition = new Vector3(-0.43f + i * 0.29f, 0f, -0.22f);
                brace.transform.localScale = new Vector3(0.045f, 3.35f, 0.035f);
                brace.GetComponent<Renderer>().sharedMaterial = iron;
                Object.DestroyImmediate(brace.GetComponent<Collider>());
            }

            WildFrontier.World.FortressDefenseStructure structure =
                panel.AddComponent<WildFrontier.World.FortressDefenseStructure>();
            structure.Configure(panel.name.ToLowerInvariant().Replace(" ", "_"),
                name.Contains("Left") ? "Vantail gauche" : "Vantail droit", 260f);
            return pivot.transform;
        }

        private static void ConfigureFortressStructure(string objectName, string title, float health)
        {
            GameObject target = GameObject.Find(objectName);
            if (target == null) return;
            WildFrontier.World.FortressDefenseStructure structure =
                target.GetComponent<WildFrontier.World.FortressDefenseStructure>();
            if (structure == null)
                structure = target.AddComponent<WildFrontier.World.FortressDefenseStructure>();
            structure.Configure(objectName.ToLowerInvariant().Replace(" ", "_"), title, health);
        }

        private static void CreateWatchTower(string name, Vector3 position, Material stone, Material wood, Material roof)
        {
            CreateBlock(name + " Base", position + new Vector3(0f, 1.5f, 0f), new Vector3(4f, 3f, 4f), stone);
            CreateBlock(name + " Platform", position + new Vector3(0f, 4f, 0f), new Vector3(5f, 0.5f, 5f), wood);
            CreatePitchedRoof(name + " Roof", transformForWorld(),
                position + new Vector3(0f, 7.05f, 0f), 5.8f, 5.8f, 30f, roof, wood);
            CreateBlock(name + " Post A", position + new Vector3(-2f, 5.2f, -2f), new Vector3(0.25f, 2f, 0.25f));
            CreateBlock(name + " Post B", position + new Vector3(2f, 5.2f, -2f), new Vector3(0.25f, 2f, 0.25f));
            CreateBlock(name + " Post C", position + new Vector3(-2f, 5.2f, 2f), new Vector3(0.25f, 2f, 0.25f));
            CreateBlock(name + " Post D", position + new Vector3(2f, 5.2f, 2f), new Vector3(0.25f, 2f, 0.25f));
        }

        private static void CreateGuard(string name, Vector3 position, Color uniform, float yaw, bool patrol, float patrolRadius,
            WildFrontier.World.MilitaryBranch branch, string rank = "Soldat")
        {
            GameObject guard = new GameObject(name);
            guard.transform.position = position;
            WildFrontier.Combat.HealthComponent guardHealth = guard.AddComponent<WildFrontier.Combat.HealthComponent>();
            guardHealth.SetMaxHealth(140f);
            WildFrontier.World.FortressNPCInteraction guardInteraction =
                guard.AddComponent<WildFrontier.World.FortressNPCInteraction>();
            guardInteraction.Configure(name, WildFrontier.World.NPCDialogueType.Guard,
                WildFrontier.World.NPCQuestRole.None, branch, rank);
            guard.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            // Each military branch has its own uniform silhouette and equipment.
            Color armorColor;
            Color trimColor;
            switch (branch)
            {
                case WildFrontier.World.MilitaryBranch.GuardBattalion:
                    uniform = new Color(0.10f, 0.20f, 0.34f);       // dark fortress blue
                    armorColor = new Color(0.42f, 0.48f, 0.55f);
                    trimColor = new Color(0.76f, 0.78f, 0.78f);
                    break;
                case WildFrontier.World.MilitaryBranch.ExploitationBattalion:
                    uniform = new Color(0.24f, 0.31f, 0.18f);       // field olive
                    armorColor = new Color(0.38f, 0.34f, 0.23f);
                    trimColor = new Color(0.68f, 0.56f, 0.34f);
                    break;
                case WildFrontier.World.MilitaryBranch.PoliceService:
                    uniform = new Color(0.16f, 0.18f, 0.21f);       // charcoal police uniform
                    armorColor = new Color(0.28f, 0.30f, 0.34f);
                    trimColor = new Color(0.72f, 0.16f, 0.14f);
                    break;
                default:
                    uniform = new Color(0.46f, 0.34f, 0.16f);       // engineer ochre
                    armorColor = new Color(0.34f, 0.25f, 0.14f);
                    trimColor = new Color(0.82f, 0.68f, 0.30f);
                    break;
            }

            float bodyHeight = rank == "Soldat" ? 1.8f : 1.9f;
            CreateHumanoidVisual(guard.transform, bodyHeight, rank == "Soldat" ? 1f : 1.06f, uniform,
                new Color(0.68f, 0.48f, 0.34f), armorColor, name);

            if (branch == WildFrontier.World.MilitaryBranch.GuardBattalion)
            {
                CreateBodyPart("Guard Steel Helmet", PrimitiveType.Sphere, guard.transform,
                    new Vector3(0f, 1.78f, 0f), new Vector3(0.34f, 0.20f, 0.32f),
                    CreateEnemyMaterial(armorColor));
                CreateBodyPart("Guard Helmet Crest", PrimitiveType.Cube, guard.transform,
                    new Vector3(0f, 1.96f, 0f), new Vector3(0.22f, 0.035f, 0.08f),
                    CreateEnemyMaterial(trimColor));
            }
            else if (branch == WildFrontier.World.MilitaryBranch.ExploitationBattalion)
            {
                CreateBodyPart("Scout Field Cap", PrimitiveType.Cube, guard.transform,
                    new Vector3(0f, 1.83f, 0f), new Vector3(0.56f, 0.12f, 0.48f),
                    CreateEnemyMaterial(uniform));
                CreateBodyPart("Scout Expedition Pack", PrimitiveType.Cube, guard.transform,
                    new Vector3(0f, 1.05f, 0.30f), new Vector3(0.48f, 0.58f, 0.25f),
                    CreateEnemyMaterial(trimColor));
                CreateBodyPart("Scout Bedroll", PrimitiveType.Cylinder, guard.transform,
                    new Vector3(0f, 1.34f, 0.43f), new Vector3(0.13f, 0.28f, 0.13f),
                    CreateEnemyMaterial(new Color(0.42f, 0.29f, 0.16f)));
            }
            else if (branch == WildFrontier.World.MilitaryBranch.PoliceService)
            {
                CreateBodyPart("Police Beret", PrimitiveType.Sphere, guard.transform,
                    new Vector3(0f, 1.84f, 0f), new Vector3(0.34f, 0.10f, 0.31f),
                    CreateEnemyMaterial(uniform));
                CreateBodyPart("Police Chest Badge", PrimitiveType.Cube, guard.transform,
                    new Vector3(0.12f, 1.36f, -0.22f), new Vector3(0.12f, 0.16f, 0.045f),
                    CreateEnemyMaterial(trimColor));
                CreateBodyPart("Police Shoulder Stripe", PrimitiveType.Cube, guard.transform,
                    new Vector3(0.31f, 1.48f, -0.02f), new Vector3(0.12f, 0.24f, 0.18f),
                    CreateEnemyMaterial(trimColor));
            }
            else
            {
                CreateBodyPart("Engineer Work Helmet", PrimitiveType.Cube, guard.transform,
                    new Vector3(0f, 1.82f, 0f), new Vector3(0.58f, 0.13f, 0.48f),
                    CreateEnemyMaterial(trimColor));
                CreateBodyPart("Engineer Tool Pack", PrimitiveType.Cube, guard.transform,
                    new Vector3(0f, 1.03f, 0.30f), new Vector3(0.50f, 0.52f, 0.24f),
                    CreateEnemyMaterial(armorColor));
                CreateBodyPart("Engineer Belt Pouch", PrimitiveType.Cube, guard.transform,
                    new Vector3(0.34f, 0.83f, -0.05f), new Vector3(0.18f, 0.22f, 0.16f),
                    CreateEnemyMaterial(trimColor));
            }

            if (rank != "Soldat")
            {
                // Officer shoulder boards and chest bars make command ranks readable at a glance.
                Material officerMetal = CreateEnemyMaterial(new Color(0.88f, 0.72f, 0.30f));
                CreateBodyPart("Officer Left Shoulder Board", PrimitiveType.Cube, guard.transform,
                    new Vector3(-0.31f, 1.55f, -0.02f), new Vector3(0.25f, 0.08f, 0.20f), officerMetal);
                CreateBodyPart("Officer Right Shoulder Board", PrimitiveType.Cube, guard.transform,
                    new Vector3(0.31f, 1.55f, -0.02f), new Vector3(0.25f, 0.08f, 0.20f), officerMetal);
                CreateBodyPart("Officer Chest Bar", PrimitiveType.Cube, guard.transform,
                    new Vector3(0.13f, 1.43f, -0.22f), new Vector3(0.20f, 0.07f, 0.045f), officerMetal);
                if (rank == "Commandant" || rank == "Commissaire" || rank == "Chef de corps")
                    CreateBodyPart("Senior Officer Collar Mark", PrimitiveType.Cube, guard.transform,
                        new Vector3(-0.16f, 1.57f, -0.18f), new Vector3(0.12f, 0.09f, 0.045f), officerMetal);
            }

            GameObject spearShaft = CreateBodyPart("Guard Spear Shaft", PrimitiveType.Cylinder, guard.transform,
                new Vector3(0.55f, 1.05f, 0f), new Vector3(0.035f, 0.95f, 0.035f),
                CreateEnemyMaterial(new Color(0.24f, 0.15f, 0.08f)));
            CreateBodyPart("Guard Spear Tip", PrimitiveType.Cylinder, guard.transform,
                new Vector3(0.55f, 2.02f, 0f), new Vector3(0.09f, 0.22f, 0.09f),
                CreateEnemyMaterial(new Color(0.62f, 0.64f, 0.66f)));
            Color branchColor = branch == WildFrontier.World.MilitaryBranch.GuardBattalion
                ? new Color(0.22f, 0.48f, 0.72f)
                : branch == WildFrontier.World.MilitaryBranch.ExploitationBattalion
                    ? new Color(0.28f, 0.62f, 0.34f)
                    : branch == WildFrontier.World.MilitaryBranch.PoliceService
                        ? new Color(0.72f, 0.24f, 0.18f)
                        : new Color(0.72f, 0.58f, 0.22f);
            CreateBodyPart("Military Branch Insignia", PrimitiveType.Cube, guard.transform,
                new Vector3(0f, 1.32f, -0.205f), new Vector3(0.22f, 0.22f, 0.055f),
                CreateEnemyMaterial(branchColor));
            CreateBodyPart("Guard Shield", PrimitiveType.Cube, guard.transform,
                new Vector3(-0.48f, 0.95f, 0.1f), new Vector3(0.48f, 0.72f, 0.12f),
                CreateEnemyMaterial(new Color(0.38f, 0.22f, 0.12f)));

            if (patrol)
            {
                WildFrontier.World.FortressGuardPatrol guardPatrol =
                    guard.AddComponent<WildFrontier.World.FortressGuardPatrol>();
                guardPatrol.Configure(patrolRadius, 0.65f, true);
                if (name.Contains("Gate Guard"))
                    guardPatrol.ConfigureWatchPost("Porte principale", 20f, 88f);
                guardPatrol.SetSpear(spearShaft.transform);
            }
            else
            {
                WildFrontier.World.FortressGuardPatrol watch =
                    guard.AddComponent<WildFrontier.World.FortressGuardPatrol>();
                watch.Configure(0.1f, 0.1f, false);
                watch.ConfigureWatchPost(name, 24f, 82f);
                watch.SetSpear(spearShaft.transform);
            }
        }

        private static void CreateCivilian(string name, Vector3 position, Color clothing,
            float yaw, float wanderRadius = 1.25f, float moveSpeed = 0.55f,
            WildFrontier.World.FortressNPCWander.NPCActivity activity = WildFrontier.World.FortressNPCWander.NPCActivity.Resident)
        {
            GameObject npc = new GameObject(name);
            npc.transform.position = position;
            WildFrontier.World.FortressNPCInteraction interaction =
                npc.AddComponent<WildFrontier.World.FortressNPCInteraction>();
            WildFrontier.World.NPCDialogueType dialogueType =
                name == "Remote Hamlet Ranger"
                    ? WildFrontier.World.NPCDialogueType.RadioOperator
                    : name.StartsWith("Remote Hamlet Resident")
                        ? WildFrontier.World.NPCDialogueType.Witness
                        : (name.Contains("Merchant") || name.Contains("Seller"))
                            ? WildFrontier.World.NPCDialogueType.Merchant
                            : WildFrontier.World.NPCDialogueType.Resident;
            WildFrontier.World.NPCQuestRole questRole = WildFrontier.World.NPCQuestRole.None;
            if (name == "Village Resident A") questRole = WildFrontier.World.NPCQuestRole.SupplyGiver;
            if (name == "Fortress Merchant") questRole = WildFrontier.World.NPCQuestRole.SupplyReceiver;
            interaction.Configure(name, dialogueType, questRole);
            npc.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            Transform visual = CreateHumanoidVisual(npc.transform, 1.68f, 0.94f, clothing,
                new Color(0.70f, 0.50f, 0.36f), new Color(0.30f, 0.24f, 0.18f), name);
            AttachProceduralMotion(npc, visual);

            WildFrontier.World.FortressNPCWander wander =
                npc.AddComponent<WildFrontier.World.FortressNPCWander>();
            wander.Configure(wanderRadius, moveSpeed, activity);
        }

        private static void CreateAnimal(string name, Vector3 position, Color coat, float scale, bool woolly)
        {
            GameObject animal = new GameObject(name);
            animal.transform.position = position;
            Material coatMaterial = CreateEnemyMaterial(coat);
            Material darkMaterial = CreateEnemyMaterial(new Color(0.20f, 0.17f, 0.14f));
            Material skinMaterial = CreateEnemyMaterial(new Color(0.52f, 0.36f, 0.25f));

            CreateBodyPart("Animal Body", PrimitiveType.Capsule, animal.transform,
                new Vector3(0f, 0.78f * scale, 0f),
                new Vector3((woolly ? 0.34f : 0.28f) * scale, 0.34f * scale, 0.62f * scale), coatMaterial);
            animal.transform.Find("Animal Body").localRotation = Quaternion.Euler(90f, 0f, 0f);
            CreateBodyPart("Animal Head", PrimitiveType.Sphere, animal.transform,
                new Vector3(0f, 1.12f * scale, 0.48f * scale),
                new Vector3(0.22f * scale, 0.24f * scale, 0.25f * scale), woolly ? coatMaterial : skinMaterial);
            CreateBodyPart("Animal Muzzle", PrimitiveType.Sphere, animal.transform,
                new Vector3(0f, 1.04f * scale, 0.68f * scale),
                new Vector3(0.13f * scale, 0.12f * scale, 0.12f * scale), darkMaterial);

            for (int side = -1; side <= 1; side += 2)
            {
                for (int front = -1; front <= 1; front += 2)
                {
                    CreateBodyPart("Animal Leg", PrimitiveType.Cylinder, animal.transform,
                        new Vector3(side * 0.17f * scale, 0.32f * scale, front * 0.35f * scale),
                        new Vector3(0.055f * scale, 0.32f * scale, 0.055f * scale), darkMaterial);
                }
            }

            if (!woolly)
            {
                CreateBodyPart("Horse Mane", PrimitiveType.Cube, animal.transform,
                    new Vector3(0f, 1.28f * scale, 0.22f * scale),
                    new Vector3(0.12f * scale, 0.28f * scale, 0.42f * scale), darkMaterial);
                CreateBodyPart("Horse Tail", PrimitiveType.Capsule, animal.transform,
                    new Vector3(0f, 0.92f * scale, -0.58f * scale),
                    new Vector3(0.07f * scale, 0.28f * scale, 0.07f * scale), darkMaterial);
            }
            else
            {
                CreateBodyPart("Sheep Wool", PrimitiveType.Sphere, animal.transform,
                    new Vector3(0f, 0.98f * scale, -0.08f * scale),
                    new Vector3(0.34f * scale, 0.29f * scale, 0.48f * scale), coatMaterial);
            }

            WildFrontier.World.FortressNPCWander wander =
                animal.AddComponent<WildFrontier.World.FortressNPCWander>();
            wander.Configure(woolly ? 2.2f : 1.4f, woolly ? 0.45f : 0.7f,
                WildFrontier.World.FortressNPCWander.NPCActivity.Livestock);
        }

        private static void CreateTorch(string name, Vector3 position, Material wood)
        {
            GameObject torch = new GameObject(name);
            torch.transform.position = position;
            CreateBodyPart("Torch Pole", PrimitiveType.Cylinder, torch.transform,
                new Vector3(0f, 1.1f, 0f), new Vector3(0.08f, 1.1f, 0.08f), wood);
            CreateBodyPart("Torch Flame", PrimitiveType.Sphere, torch.transform,
                new Vector3(0f, 2.25f, 0f), new Vector3(0.16f, 0.28f, 0.16f),
                CreateEnemyMaterial(new Color(1f, 0.48f, 0.12f)));
        }

        private static void CreateTree(string name, Vector3 position, Material leaves)
        {
            GameObject tree = new GameObject(name);
            tree.transform.position = position;
            CreateBodyPart("Tree Trunk", PrimitiveType.Cylinder, tree.transform,
                new Vector3(0f, 1.4f, 0f), new Vector3(0.28f, 1.4f, 0.28f),
                CreateEnemyMaterial(new Color(0.25f, 0.16f, 0.09f)));
            CreateBodyPart("Tree Crown", PrimitiveType.Sphere, tree.transform,
                new Vector3(0f, 3.1f, 0f), new Vector3(1.7f, 2f, 1.7f), leaves);
        }

        private static void CreateBarrel(string name, Vector3 position, Material wood)
        {
            GameObject barrel = new GameObject(name);
            barrel.transform.position = position;
            CreateBodyPart("Barrel Body", PrimitiveType.Cylinder, barrel.transform,
                new Vector3(0f, 0.55f, 0f), new Vector3(0.38f, 0.55f, 0.38f), wood);
        }

        private static Transform CreateHumanoidVisual(Transform actor, float height, float width,
            Color clothingColor, Color skinColor, Color armorColor, string label)
        {
            GameObject rootObject = new GameObject(label + " Humanoid Visual");
            rootObject.transform.SetParent(actor, false);
            Transform root = rootObject.transform;

            Material clothing = CreateEnemyMaterial(clothingColor);
            Material skin = CreateEnemyMaterial(skinColor);
            Material armor = CreateEnemyMaterial(armorColor);
            Material darkFabric = CreateEnemyMaterial(Color.Lerp(clothingColor, Color.black, 0.48f));
            Material darkMetal = CreateEnemyMaterial(Color.Lerp(armorColor, Color.black, 0.42f));
            Material hair = CreateEnemyMaterial(new Color(0.075f, 0.055f, 0.045f));
            Material eye = CreateEnemyMaterial(new Color(0.035f, 0.028f, 0.022f));

            // Main body silhouette: torso, waist, neck and head.
            CreateBodyPart("Torso", PrimitiveType.Capsule, root,
                new Vector3(0f, height * 0.59f, 0f),
                new Vector3(0.43f * width, 0.55f * height, 0.30f * width), clothing);
            CreateBodyPart("Chest Armor", PrimitiveType.Sphere, root,
                new Vector3(0f, height * 0.67f, -0.005f),
                new Vector3(0.49f * width, 0.255f * height, 0.315f * width), armor);
            CreateBodyPart("Neck", PrimitiveType.Cylinder, root,
                new Vector3(0f, height * 0.82f, 0f),
                new Vector3(0.105f * width, 0.075f * height, 0.105f * width), skin);
            CreateBodyPart("Head", PrimitiveType.Sphere, root,
                new Vector3(0f, height * 0.91f, 0f),
                new Vector3(0.275f * width, 0.235f * height, 0.255f * width), skin);
            CreateBodyPart("Hair Cap", PrimitiveType.Sphere, root,
                new Vector3(0f, height * 0.982f, -0.018f * width),
                new Vector3(0.282f * width, 0.105f * height, 0.265f * width), hair);
            CreateBodyPart("Left Ear", PrimitiveType.Sphere, root,
                new Vector3(-0.276f * width, height * 0.91f, 0f),
                new Vector3(0.055f * width, 0.075f * height, 0.06f * width), skin);
            CreateBodyPart("Right Ear", PrimitiveType.Sphere, root,
                new Vector3(0.276f * width, height * 0.91f, 0f),
                new Vector3(0.055f * width, 0.075f * height, 0.06f * width), skin);

            // Small facial features make the head readable from the normal third-person camera.
            for (int side = -1; side <= 1; side += 2)
            {
                CreateBodyPart("Eye", PrimitiveType.Sphere, root,
                    new Vector3(side * 0.105f * width, height * 0.925f, 0.225f * width),
                    new Vector3(0.035f * width, 0.025f * height, 0.018f * width), eye);
                CreateBodyPart("Eyebrow", PrimitiveType.Cube, root,
                    new Vector3(side * 0.105f * width, height * 0.948f, 0.222f * width),
                    new Vector3(0.075f * width, 0.018f * height, 0.025f * width), hair);
            }
            CreateBodyPart("Nose", PrimitiveType.Sphere, root,
                new Vector3(0f, height * 0.895f, 0.247f * width),
                new Vector3(0.048f * width, 0.062f * height, 0.05f * width), skin);
            CreateBodyPart("Mouth", PrimitiveType.Cube, root,
                new Vector3(0f, height * 0.862f, 0.238f * width),
                new Vector3(0.075f * width, 0.012f * height, 0.018f * width), hair);
            CreateBodyPart("Collar", PrimitiveType.Cylinder, root,
                new Vector3(0f, height * 0.805f, 0f),
                new Vector3(0.16f * width, 0.035f * height, 0.16f * width), darkFabric);
            CreateBodyPart("Chest Utility Buckle", PrimitiveType.Cube, root,
                new Vector3(0f, height * 0.64f, 0.176f * width),
                new Vector3(0.085f * width, 0.075f * height, 0.025f * width), darkMetal);

            // Field equipment: shoulder protection, chest straps, radio and utility pouches.
            CreateBodyPart("Left Shoulder", PrimitiveType.Sphere, root,
                new Vector3(-0.28f * width, height * 0.77f, 0f),
                new Vector3(0.18f * width, 0.16f * height, 0.18f * width), armor);
            CreateBodyPart("Right Shoulder", PrimitiveType.Sphere, root,
                new Vector3(0.28f * width, height * 0.77f, 0f),
                new Vector3(0.18f * width, 0.16f * height, 0.18f * width), armor);
            GameObject leftStrap = CreateBodyPart("Chest Harness Left Strap", PrimitiveType.Cube, root,
                new Vector3(-0.13f * width, height * 0.67f, 0.155f * width),
                new Vector3(0.055f * width, 0.28f * height, 0.035f * width), darkFabric);
            leftStrap.transform.localRotation = Quaternion.Euler(0f, 0f, -17f);
            GameObject rightStrap = CreateBodyPart("Chest Harness Right Strap", PrimitiveType.Cube, root,
                new Vector3(0.13f * width, height * 0.67f, 0.155f * width),
                new Vector3(0.055f * width, 0.28f * height, 0.035f * width), darkFabric);
            rightStrap.transform.localRotation = Quaternion.Euler(0f, 0f, 17f);
            CreateBodyPart("Radio Pouch", PrimitiveType.Cube, root,
                new Vector3(-0.27f * width, height * 0.58f, 0.17f * width),
                new Vector3(0.12f * width, 0.16f * height, 0.09f * width), darkMetal);
            CreateBodyPart("Utility Pouch Left", PrimitiveType.Cube, root,
                new Vector3(-0.25f * width, height * 0.43f, 0.17f * width),
                new Vector3(0.14f * width, 0.13f * height, 0.11f * width), darkFabric);
            CreateBodyPart("Utility Pouch Right", PrimitiveType.Cube, root,
                new Vector3(0.25f * width, height * 0.43f, 0.17f * width),
                new Vector3(0.14f * width, 0.13f * height, 0.11f * width), darkFabric);
            CreateBodyPart("Backpack Main", PrimitiveType.Cube, root,
                new Vector3(0f, height * 0.61f, -0.22f * width),
                new Vector3(0.31f * width, 0.34f * height, 0.18f * width), darkFabric);
            CreateBodyPart("Backpack Top Roll", PrimitiveType.Capsule, root,
                new Vector3(0f, height * 0.79f, -0.22f * width),
                new Vector3(0.25f * width, 0.07f * height, 0.12f * width), armor);
            CreateBodyPart("Belt", PrimitiveType.Cube, root,
                new Vector3(0f, height * 0.39f, 0f),
                new Vector3(0.44f * width, 0.07f * height, 0.32f * width), darkMetal);

            Transform leftArm = CreateLimb("Left Arm", root, new Vector3(-0.27f * width, height * 0.76f, 0f),
                new Vector3(0.13f * width, 0.17f * height, 0.13f * width), clothing);
            Transform rightArm = CreateLimb("Right Arm", root, new Vector3(0.27f * width, height * 0.76f, 0f),
                new Vector3(0.13f * width, 0.17f * height, 0.13f * width), clothing);
            Transform leftLeg = CreateLimb("Left Leg", root, new Vector3(-0.12f * width, height * 0.34f, 0f),
                new Vector3(0.16f * width, 0.17f * height, 0.17f * width), clothing);
            Transform rightLeg = CreateLimb("Right Leg", root, new Vector3(0.12f * width, height * 0.34f, 0f),
                new Vector3(0.16f * width, 0.17f * height, 0.17f * width), clothing);

            // Gloves, reinforced knees and boots add a practical survival-combat silhouette.
            CreateBodyPart("Left Glove", PrimitiveType.Sphere, root,
                new Vector3(-0.27f * width, height * 0.43f, 0.025f),
                new Vector3(0.12f * width, 0.075f * height, 0.12f * width), darkMetal);
            CreateBodyPart("Right Glove", PrimitiveType.Sphere, root,
                new Vector3(0.27f * width, height * 0.43f, 0.025f),
                new Vector3(0.12f * width, 0.075f * height, 0.12f * width), darkMetal);
            CreateBodyPart("Left Knee Pad", PrimitiveType.Cube, leftLeg,
                new Vector3(0f, -height * 0.095f, 0.135f * width),
                new Vector3(0.18f * width, 0.11f * height, 0.07f * width), armor);
            CreateBodyPart("Right Knee Pad", PrimitiveType.Cube, rightLeg,
                new Vector3(0f, -height * 0.095f, 0.135f * width),
                new Vector3(0.18f * width, 0.11f * height, 0.07f * width), armor);
            CreateBodyPart("Left Boot", PrimitiveType.Cube, leftLeg,
                new Vector3(0f, -height * 0.285f, 0.075f * width),
                new Vector3(0.19f * width, 0.11f * height, 0.31f * width), darkMetal);
            CreateBodyPart("Right Boot", PrimitiveType.Cube, rightLeg,
                new Vector3(0f, -height * 0.285f, 0.075f * width),
                new Vector3(0.19f * width, 0.11f * height, 0.31f * width), darkMetal);
            CreateBodyPart("Left Boot Sole", PrimitiveType.Cube, leftLeg,
                new Vector3(0f, -height * 0.322f, 0.085f * width),
                new Vector3(0.195f * width, 0.025f * height, 0.32f * width), hair);
            CreateBodyPart("Right Boot Sole", PrimitiveType.Cube, rightLeg,
                new Vector3(0f, -height * 0.322f, 0.085f * width),
                new Vector3(0.195f * width, 0.025f * height, 0.32f * width), hair);

            // Heavy enemies get a broader, more aggressive outline without changing their AI.
            if (label.IndexOf("Brute", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                CreateBodyPart("Brute Chest Plate", PrimitiveType.Sphere, root,
                    new Vector3(0f, height * 0.68f, 0.15f * width),
                    new Vector3(0.57f * width, 0.31f * height, 0.12f * width), darkMetal);
                CreateBodyPart("Brute Shoulder Guard Left", PrimitiveType.Cube, root,
                    new Vector3(-0.29f * width, height * 0.78f, 0f),
                    new Vector3(0.25f * width, 0.19f * height, 0.24f * width), darkMetal);
                CreateBodyPart("Brute Shoulder Guard Right", PrimitiveType.Cube, root,
                    new Vector3(0.29f * width, height * 0.78f, 0f),
                    new Vector3(0.25f * width, 0.19f * height, 0.24f * width), darkMetal);
            }

            WildFrontier.Animation.ProceduralHumanoidAnimator animator =
                actor.gameObject.AddComponent<WildFrontier.Animation.ProceduralHumanoidAnimator>();
            animator.Initialize(leftArm, rightArm, leftLeg, rightLeg);
            return root;
        }

        private static Transform CreateLimb(string name, Transform parent, Vector3 position,
            Vector3 scale, Material material)
        {
            GameObject pivot = new GameObject(name + " Pivot");
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = position;
            CreateBodyPart(name, PrimitiveType.Capsule, pivot.transform,
                new Vector3(0f, -scale.y, 0f), scale, material);
            return pivot.transform;
        }

        private static GameObject CreateBodyPart(string name, PrimitiveType type, Transform parent,
            Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
            return part;
        }

        private static Material CreateEnemyMaterial(Color color)
        {
            if (SharedMaterials.TryGetValue(color, out Material cached) && cached != null)
                return cached;

            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                throw new System.InvalidOperationException(
                    "No compatible Lit shader is available. Check the project's render pipeline and included shaders.");
            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Metallic"))
                material.SetFloat("_Metallic", 0.02f);
            if (material.HasProperty("_Glossiness"))
                material.SetFloat("_Glossiness", 0.24f);
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", 0.24f);
            material.enableInstancing = true;
            SharedMaterials[color] = material;
            return material;
        }

        private static void ClearSharedMaterials()
        {
            foreach (Material material in SharedMaterials.Values)
                if (material != null) Object.DestroyImmediate(material);
            SharedMaterials.Clear();
        }

        private static Camera CreateCamera(Transform player)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.allowMSAA = true;
            camera.allowHDR = false;
            camera.useOcclusionCulling = true;
            camera.fieldOfView = 65f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 720f;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<WildFrontier.Rendering.MobileVisualQualityController>();

            ThirdPersonCameraRig rig = cameraObject.AddComponent<ThirdPersonCameraRig>();
            SetObjectReference(rig, "target", player);
            SetFloat(rig, "distance", 4.2f);
            SetFloat(rig, "height", 1.6f);
            SetFloat(rig, "sensitivity", 0.12f);
            WildFrontier.Options.GameOptionsController options =
                player.GetComponent<WildFrontier.Options.GameOptionsController>();
            if (options != null) options.ConfigureCamera(rig);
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

            GameObject gameplayRoot = new GameObject("Gameplay HUD", typeof(RectTransform), typeof(CanvasGroup));
            gameplayRoot.transform.SetParent(canvasObject.transform, false);
            RectTransform gameplayRect = gameplayRoot.GetComponent<RectTransform>();
            gameplayRect.anchorMin = Vector2.zero;
            gameplayRect.anchorMax = Vector2.one;
            gameplayRect.offsetMin = Vector2.zero;
            gameplayRect.offsetMax = Vector2.zero;
            Transform hudRoot = gameplayRoot.transform;

            GameObject healthBackground = CreateImage("Player Health Background", hudRoot,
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

            GameObject damageOverlay = CreateImage("Player Damage Feedback", canvasObject.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
                new Color(0.78f, 0.08f, 0.04f, 0f));
            RectTransform damageRect = damageOverlay.GetComponent<RectTransform>();
            damageRect.offsetMin = Vector2.zero;
            damageRect.offsetMax = Vector2.zero;
            Image damageImage = damageOverlay.GetComponent<Image>();
            damageImage.raycastTarget = false;
            WildFrontier.UI.PlayerDamageFeedback damageFeedback =
                canvasObject.AddComponent<WildFrontier.UI.PlayerDamageFeedback>();
            damageFeedback.Initialize(player.GetComponent<WildFrontier.Combat.HealthComponent>(), damageImage);

            GameObject staminaBackground = CreateImage("Player Stamina Background", hudRoot,
                new Vector2(0.17f, 0.875f), new Vector2(0.17f, 0.875f), Vector2.zero,
                new Vector2(300f, 11f), new Color(0.035f, 0.045f, 0.05f, 0.72f));
            GameObject staminaFillObject = CreateImage("Player Stamina Fill", staminaBackground.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
                new Color(0.22f, 0.62f, 0.82f, 1f));
            RectTransform staminaFillRect = staminaFillObject.GetComponent<RectTransform>();
            staminaFillRect.offsetMin = new Vector2(2f, 2f);
            staminaFillRect.offsetMax = new Vector2(-2f, -2f);
            Image staminaFill = staminaFillObject.GetComponent<Image>();
            staminaFill.type = Image.Type.Filled;
            staminaFill.fillMethod = Image.FillMethod.Horizontal;
            staminaFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            WildFrontier.UI.PlayerStaminaBar staminaBar =
                canvasObject.AddComponent<WildFrontier.UI.PlayerStaminaBar>();
            staminaBar.Initialize(player.GetComponent<ThirdPersonPlayerMotor>(), staminaFill);

            GameObject joystick = CreateImage("Movement Joystick", hudRoot,
                new Vector2(0.14f, 0.17f), new Vector2(0.14f, 0.17f), Vector2.zero,
                new Vector2(190f, 190f), new Color(0.08f, 0.1f, 0.12f, 0.45f));
            FloatingJoystick floatingJoystick = joystick.AddComponent<FloatingJoystick>();

            GameObject handle = CreateImage("Joystick Handle", joystick.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(78f, 78f), new Color(0.85f, 0.88f, 0.9f, 0.85f));
            SetObjectReference(floatingJoystick, "background", joystick.GetComponent<RectTransform>());
            SetObjectReference(floatingJoystick, "handle", handle.GetComponent<RectTransform>());

            GameObject lookArea = CreateImage("Camera Look Area", hudRoot,
                new Vector2(0.48f, 0.08f), new Vector2(1f, 1f), Vector2.zero,
                Vector2.zero, new Color(1f, 1f, 1f, 0.015f));
            lookArea.GetComponent<Image>().raycastTarget = true;
            lookArea.AddComponent<MobileLookArea>();

            PlayerMobileInputAdapter adapter = gameplayRoot.AddComponent<PlayerMobileInputAdapter>();
            SetObjectReference(adapter, "movementJoystick", floatingJoystick);
            SetObjectReference(adapter, "lookArea", lookArea.GetComponent<MobileLookArea>());
            SetObjectReference(adapter, "playerMotor", player.GetComponent<ThirdPersonPlayerMotor>());
            SetObjectReference(adapter, "cameraRig", camera.GetComponent<ThirdPersonCameraRig>());

            WildFrontier.UI.WorldMapController worldMap =
                gameplayRoot.AddComponent<WildFrontier.UI.WorldMapController>();
            worldMap.Initialize(hudRoot, player.transform);

            WildFrontier.World.FrontierCharacterProgression progression =
                player.AddComponent<WildFrontier.World.FrontierCharacterProgression>();
            progression.Initialize(hudRoot);

            player.AddComponent<WildFrontier.World.FrontierFactionReputation>();

            WildFrontier.Companions.SquadCommandController squadCommands =
                player.GetComponent<WildFrontier.Companions.SquadCommandController>();
            CreateSquadCommandButton("Order Follow", "SUIVRE", hudRoot,
                new Vector2(0.42f, 0.92f), squadCommands, squadCommands.OrderFollow,
                WildFrontier.Companions.SquadCommandController.SquadCommand.Follow,
                new Color(0.12f, 0.32f, 0.48f, 0.88f));
            CreateSquadCommandButton("Order Defend", "DEFENDRE", hudRoot,
                new Vector2(0.52f, 0.92f), squadCommands, squadCommands.OrderDefend,
                WildFrontier.Companions.SquadCommandController.SquadCommand.Defend,
                new Color(0.42f, 0.34f, 0.12f, 0.88f));
            CreateSquadCommandButton("Order Attack", "ATTAQUER", hudRoot,
                new Vector2(0.62f, 0.92f), squadCommands, squadCommands.OrderAttack,
                WildFrontier.Companions.SquadCommandController.SquadCommand.Attack,
                new Color(0.52f, 0.16f, 0.12f, 0.88f));
            CreateSquadCommandButton("Order Hold", "TENIR", hudRoot,
                new Vector2(0.72f, 0.92f), squadCommands, squadCommands.OrderHold,
                WildFrontier.Companions.SquadCommandController.SquadCommand.Hold,
                new Color(0.34f, 0.36f, 0.16f, 0.88f));
            WildFrontier.UI.SquadCommandStatusHUD squadStatus =
                gameplayRoot.AddComponent<WildFrontier.UI.SquadCommandStatusHUD>();
            squadStatus.Initialize(hudRoot);

            WildFrontier.Survival.SurvivalInventoryHUD survivalHud =
                gameplayRoot.AddComponent<WildFrontier.Survival.SurvivalInventoryHUD>();
            survivalHud.Initialize(player.GetComponent<WildFrontier.Survival.SurvivalInventory>(),
                player.GetComponent<WildFrontier.Combat.HealthComponent>());

            WildFrontier.Survival.SurvivalNeedsHUD needsHud =
                gameplayRoot.AddComponent<WildFrontier.Survival.SurvivalNeedsHUD>();
            needsHud.Initialize(player.GetComponent<WildFrontier.Survival.SurvivalNeedsController>(),
                hudRoot);

            WildFrontier.Survival.SurvivalFieldcraftHUD fieldcraftHud =
                gameplayRoot.AddComponent<WildFrontier.Survival.SurvivalFieldcraftHUD>();
            fieldcraftHud.Initialize(
                player.GetComponent<WildFrontier.Survival.SurvivalInventory>(),
                player.GetComponent<WildFrontier.Survival.PortableTentController>(),
                player.GetComponent<WildFrontier.Survival.PortableCampfireController>(),
                hudRoot);

            WildFrontier.Survival.SurvivalClothingHUD clothingHud =
                gameplayRoot.AddComponent<WildFrontier.Survival.SurvivalClothingHUD>();
            clothingHud.Initialize(
                player.GetComponent<WildFrontier.Survival.SurvivalInventory>(),
                player.GetComponent<WildFrontier.Survival.SurvivalClothingController>(),
                hudRoot);

            WildFrontier.Exploration.ExpeditionMissionHUD expeditionHud =
                gameplayRoot.AddComponent<WildFrontier.Exploration.ExpeditionMissionHUD>();
            expeditionHud.Initialize(
                player.GetComponent<WildFrontier.Exploration.ExpeditionMissionTracker>(),
                hudRoot);

            GameObject attack = CreateImage("Attack Button", hudRoot,
                new Vector2(0.72f, 0.18f), new Vector2(0.72f, 0.18f), Vector2.zero,
                new Vector2(150f, 110f), new Color(0.62f, 0.16f, 0.12f, 0.88f));
            WildFrontier.InputSystem.PlayerAttackButton attackButton =
                attack.AddComponent<WildFrontier.InputSystem.PlayerAttackButton>();
            attackButton.SetController(player.GetComponent<WildFrontier.Combat.PlayerCombatController>());
            AddButtonLabel(attack.transform, "ATTAQUER");

            GameObject dodge = CreateImage("Dodge Button", hudRoot,
                new Vector2(0.87f, 0.34f), new Vector2(0.87f, 0.34f), Vector2.zero,
                new Vector2(132f, 96f), new Color(0.12f, 0.34f, 0.52f, 0.88f));
            WildFrontier.InputSystem.PlayerDodgeButton dodgeButton =
                dodge.AddComponent<WildFrontier.InputSystem.PlayerDodgeButton>();
            dodgeButton.SetController(player.GetComponent<WildFrontier.Player.SurvivorDodgeController>());
            AddButtonLabel(dodge.transform, "ESQUIVE");

            GameObject sprint = CreateImage("Sprint Button", hudRoot,
                new Vector2(0.87f, 0.18f), new Vector2(0.87f, 0.18f), Vector2.zero,
                new Vector2(150f, 110f), new Color(0.12f, 0.42f, 0.24f, 0.78f));
            sprint.AddComponent<SprintHoldButton>();
            SetObjectReference(sprint.GetComponent<SprintHoldButton>(), "inputAdapter", adapter);
            AddButtonLabel(sprint.transform, "SPRINT");

            WildFrontier.UI.HomeScreenController homeScreen =
                canvasObject.AddComponent<WildFrontier.UI.HomeScreenController>();
            homeScreen.Initialize(canvas, gameplayRoot.GetComponent<CanvasGroup>(),
                player.GetComponent<WildFrontier.Options.GameOptionsController>());
        }

        private static void CreateSquadCommandButton(string name, string label, Transform parent,
            Vector2 anchor, WildFrontier.Companions.SquadCommandController controller,
            UnityEngine.Events.UnityAction action,
            WildFrontier.Companions.SquadCommandController.SquadCommand command, Color color)
        {
            GameObject buttonObject = CreateImage(name, parent, anchor, anchor, Vector2.zero,
                new Vector2(118f, 52f), color);
            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = buttonObject.GetComponent<Image>();
            button.onClick.AddListener(action);
            WildFrontier.UI.SquadCommandButtonVisual visual =
                buttonObject.AddComponent<WildFrontier.UI.SquadCommandButtonVisual>();
            visual.Configure(command, buttonObject.GetComponent<Image>());
            AddButtonLabel(buttonObject.transform, label);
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
            text.fontSize = 21;
            text.fontStyle = FontStyle.Bold;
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

        private static void CreateBlock(string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.position = position;
            block.transform.localScale = scale;
            Renderer renderer = block.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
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

        private static void CreateFrontierWildlife()
        {
            // Small, separated wildlife groups keep distant sectors inhabited without crowding the player.
            CreateAnimal("Wild Highland Sheep A", new Vector3(48f, 0f, 158f),
                new Color(0.58f, 0.54f, 0.45f), 0.92f, true);
            CreateAnimal("Wild Highland Sheep B", new Vector3(54f, 0f, 164f),
                new Color(0.68f, 0.63f, 0.53f), 0.86f, true);
            CreateAnimal("Wild Highland Sheep C", new Vector3(43f, 0f, 166f),
                new Color(0.38f, 0.35f, 0.30f), 0.9f, true);

            CreateAnimal("Forest Wild Horse A", new Vector3(-205f, 0f, 174f),
                new Color(0.30f, 0.20f, 0.13f), 1.02f, false);
            CreateAnimal("Forest Wild Horse B", new Vector3(-213f, 0f, 181f),
                new Color(0.48f, 0.32f, 0.19f), 0.96f, false);

            CreateAnimal("Canyon Wild Sheep A", new Vector3(225f, 0f, -246f),
                new Color(0.55f, 0.47f, 0.34f), 0.88f, true);
            CreateAnimal("Canyon Wild Sheep B", new Vector3(232f, 0f, -251f),
                new Color(0.42f, 0.39f, 0.32f), 0.92f, true);

            CreateZebu("Remote Hamlet Zebu", new Vector3(181f, 0f, 91f),
                new Color(0.43f, 0.27f, 0.16f), 0.9f);
            CreateCivilian("Remote Hamlet Resident A", new Vector3(159f, 0f, 111f),
                new Color(0.38f, 0.28f, 0.18f), 25f, 3.5f, 0.38f);
            CreateCivilian("Remote Hamlet Resident B", new Vector3(174f, 0f, 95f),
                new Color(0.25f, 0.36f, 0.27f), 190f, 2.8f, 0.34f);
            CreateCivilian("Remote Hamlet Ranger", new Vector3(-220f, 0f, 212f),
                new Color(0.28f, 0.34f, 0.22f), 135f, 2.2f, 0.42f);

            Material birdBlack = CreateEnemyMaterial(new Color(0.045f, 0.05f, 0.045f));
            Material birdBeak = CreateEnemyMaterial(new Color(0.42f, 0.29f, 0.14f));
            CreateCrow("Crow - Forest Research Station", new Vector3(-222f, 0.45f, 207f),
                new Vector3(1f, 0f, 0.3f), birdBlack, birdBeak);
            CreateCrow("Crow - Airport Wreckage", new Vector3(211f, 0.45f, 238f),
                new Vector3(-0.6f, 0f, 1f), birdBlack, birdBeak);
            CreateCrow("Crow - Southern Canyon", new Vector3(239f, 0.45f, -221f),
                new Vector3(-1f, 0f, 0.2f), birdBlack, birdBeak);
        }

        private static void CreateRegionalClimateZones()
        {
            CreateClimateZone("Climate Zone - Eastern Rainforest", new Vector3(-224f, 0f, 214f),
                68f, WildFrontier.World.FrontierAtmosphereController.ClimateRegion.EastRainforest);
            CreateClimateZone("Climate Zone - Southern Drylands", new Vector3(218f, 0f, -228f),
                68f, WildFrontier.World.FrontierAtmosphereController.ClimateRegion.SouthernDrylands);
            CreateClimateZone("Climate Zone - Eastern Coastal", new Vector3(258f, 0f, 160f),
                62f, WildFrontier.World.FrontierAtmosphereController.ClimateRegion.Coastal);
        }

        private static void CreateClimateZone(string zoneName, Vector3 position, float radius,
            WildFrontier.World.FrontierAtmosphereController.ClimateRegion region)
        {
            GameObject zone = new GameObject(zoneName);
            zone.transform.position = position;
            SphereCollider trigger = zone.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = radius;
            WildFrontier.World.FrontierClimateZone climateZone =
                zone.AddComponent<WildFrontier.World.FrontierClimateZone>();
            climateZone.Configure(region);
        }

        private static void CreateFarFrontierRegions()
        {
            Material road = CreateEnemyMaterial(new Color(0.34f, 0.24f, 0.15f));
            Material concrete = CreateEnemyMaterial(new Color(0.31f, 0.31f, 0.28f));
            Material rust = CreateEnemyMaterial(new Color(0.29f, 0.17f, 0.12f));
            Material forest = CreateEnemyMaterial(new Color(0.10f, 0.24f, 0.11f));
            Material dryGrass = CreateEnemyMaterial(new Color(0.48f, 0.40f, 0.24f));
            Material water = CreateEnemyMaterial(new Color(0.06f, 0.28f, 0.38f));

            // Remote airfield in the north-east: runway, hangar and abandoned aircraft.
            CreateRoadSegment("Far Frontier - Airport Access Road", new Vector3(116f, 0.05f, 112f),
                new Vector3(218f, 0.05f, 206f), 4.2f, road);
            CreateBlock("Remote Airport Runway", new Vector3(220f, 0.10f, 228f),
                new Vector3(24f, 0.20f, 112f), concrete);
            for (int i = 0; i < 11; i++)
                CreateBlock("Runway Centre Marking " + i, new Vector3(220f, 0.215f, 181f + i * 9f),
                    new Vector3(0.45f, 0.025f, 4.2f), CreateEnemyMaterial(Color.white));
            CreateBlock("Remote Airport Hangar Rear", new Vector3(244f, 4f, 222f),
                new Vector3(0.45f, 8f, 30f), rust);
            CreateBlock("Remote Airport Hangar Side", new Vector3(230f, 3f, 222f),
                new Vector3(28f, 6f, 0.45f), rust);
            CreateBlock("Remote Airport Hangar Roof", new Vector3(237f, 7.1f, 222f),
                new Vector3(15f, 0.35f, 30f), concrete);
            CreateBodyPart("Remote Airport Wrecked Aircraft Fuselage", PrimitiveType.Capsule,
                transformForWorld(), new Vector3(205f, 1.2f, 242f),
                new Vector3(1.15f, 1.1f, 8.5f), rust);
            CreateBodyPart("Remote Airport Aircraft Wing", PrimitiveType.Cube, transformForWorld(),
                new Vector3(205f, 1.4f, 242f), new Vector3(13f, 0.22f, 2.1f), concrete);
            CreateBodyPart("Remote Airport Control Tower", PrimitiveType.Cylinder,
                transformForWorld(), new Vector3(249f, 4.5f, 197f),
                new Vector3(2.2f, 4.5f, 2.2f), concrete);
            CreateBlock("Remote Airport Control Room", new Vector3(249f, 9.4f, 197f),
                new Vector3(5.5f, 2.3f, 5.5f), rust);

            // North-west research station deep in the forest.
            CreateRoadSegment("Far Frontier - Forest Research Track", new Vector3(-110f, 0.05f, 112f),
                new Vector3(-218f, 0.05f, 205f), 3.4f, road);
            CreateBlock("Forest Research Station Foundation", new Vector3(-224f, 0.14f, 214f),
                new Vector3(22f, 0.28f, 17f), concrete);
            CreateBlock("Forest Research Station Rear Wall", new Vector3(-224f, 2.1f, 222f),
                new Vector3(21f, 4.2f, 0.35f), rust);
            CreateBlock("Forest Research Station Left Wall", new Vector3(-234.5f, 1.8f, 214f),
                new Vector3(0.35f, 3.6f, 16f), rust);
            CreateBlock("Forest Research Station Roof", new Vector3(-224f, 4.35f, 214f),
                new Vector3(22f, 0.25f, 17f), concrete);
            for (int i = 0; i < 13; i++)
            {
                float x = -258f + (i % 5) * 15f;
                float z = 174f + (i / 5) * 24f;
                CreateOvergrowthTree("Remote Northern Forest Tree " + i,
                    new Vector3(x, 0f, z), 1.1f + (i % 4) * 0.15f,
                    i % 2 == 0 ? forest : dryGrass, rust);
            }
            CreateBodyPart("Research Station Satellite Dish", PrimitiveType.Cylinder,
                transformForWorld(), new Vector3(-211f, 8f, 218f),
                new Vector3(0.18f, 8f, 0.18f), rust);

            // Southern canyon outpost and dry river bed.
            CreateRoadSegment("Far Frontier - Southern Canyon Road", new Vector3(62f, 0.05f, -124f),
                new Vector3(205f, 0.05f, -218f), 3.8f, road);
            CreateBodyPart("Southern Canyon Dry Riverbed", PrimitiveType.Cube, transformForWorld(),
                new Vector3(218f, 0.025f, -228f), new Vector3(76f, 0.05f, 13f), dryGrass);
            for (int i = 0; i < 12; i++)
            {
                float x = 180f + i * 7.1f;
                CreateBodyPart("Southern Canyon Rock " + i, PrimitiveType.Sphere, transformForWorld(),
                    new Vector3(x, 0.7f, -218f + (i % 3) * 9f),
                    new Vector3(3.2f, 1.3f + (i % 2), 2.8f), rust);
            }
            CreateBlock("Southern Canyon Ranger Shelter", new Vector3(246f, 1.6f, -226f),
                new Vector3(12f, 3.2f, 8f), concrete);
            CreateBlock("Southern Canyon Shelter Roof", new Vector3(246f, 3.3f, -226f),
                new Vector3(13f, 0.25f, 9f), rust);

            // South-west flooded valley and a broken crossing.
            CreateRoadSegment("Far Frontier - Valley Track", new Vector3(-16f, 0.05f, -124f),
                new Vector3(-207f, 0.05f, -211f), 3.5f, road);
            CreateBodyPart("South-West Valley Lake", PrimitiveType.Cube, transformForWorld(),
                new Vector3(-220f, 0.06f, -225f), new Vector3(72f, 0.12f, 42f), water);
            CreateBlock("Valley Broken Bridge Deck", new Vector3(-220f, 0.65f, -201f),
                new Vector3(9f, 0.35f, 14f), concrete);
            for (int i = 0; i < 6; i++)
                CreateBodyPart("Valley Shore Tree " + i, PrimitiveType.Cylinder,
                    transformForWorld(), new Vector3(-255f + i * 12f, 2.4f, -196f),
                    new Vector3(0.35f, 2.4f, 0.35f), forest);

            // Secondary trails create alternate approaches instead of four isolated spokes.
            CreateRoadSegment("Forest Station - Northern Ridge Trail",
                new Vector3(-224f, 0.04f, 214f), new Vector3(-264f, 0.04f, 264f), 2.5f, road);
            CreateRoadSegment("Airport - Eastern Service Track",
                new Vector3(220f, 0.04f, 228f), new Vector3(274f, 0.04f, 164f), 2.7f, road);
            CreateRoadSegment("Canyon - Southern Switchback",
                new Vector3(246f, 0.04f, -226f), new Vector3(168f, 0.04f, -274f), 2.6f, road);
            CreateRoadSegment("Flooded Valley - Western Shore Track",
                new Vector3(-220f, 0.04f, -225f), new Vector3(-274f, 0.04f, -154f), 2.4f, road);
            CreateRoadSegment("Central Cross-Country Track",
                new Vector3(-92f, 0.04f, 18f), new Vector3(104f, 0.04f, -42f), 2.2f, road);
            CreateRoadSegment("Northern Forest Connector",
                new Vector3(-112f, 0.04f, 118f), new Vector3(62f, 0.04f, 148f), 2.0f, road);

            // Small abandoned field stations reward exploration away from the main routes.
            CreateBlock("Northern Trail Ranger Shelter", new Vector3(-267f, 1.25f, 263f),
                new Vector3(7f, 2.5f, 6f), concrete);
            CreateBlock("Eastern Service Checkpoint", new Vector3(274f, 1.4f, 163f),
                new Vector3(8f, 2.8f, 6f), rust);
            CreateBlock("Southern Canyon Supply Ruin", new Vector3(165f, 1.2f, -275f),
                new Vector3(9f, 2.4f, 7f), concrete);
            CreateBlock("Western Shore Watch Post", new Vector3(-275f, 1.5f, -153f),
                new Vector3(7f, 3f, 7f), rust);

            // Three remote exploration landmarks: cave, isolated hamlet and waterfall basin.
            CreateRoadSegment("Hidden Cave - Approach Trail",
                new Vector3(-112f, 0.04f, -92f), new Vector3(-164f, 0.04f, -132f), 2.4f, road);
            CreateBlock("Hidden Cave Approach Left Cliff", new Vector3(-168f, 3.5f, -137f),
                new Vector3(12f, 7f, 4f), rust);
            CreateBlock("Hidden Cave Approach Right Cliff", new Vector3(-151f, 3.2f, -137f),
                new Vector3(12f, 6.4f, 4f), rust);
            CreateBlock("Hidden Cave Roof Overhang", new Vector3(-159.5f, 7.1f, -137f),
                new Vector3(22f, 1.8f, 5f), concrete);
            CreateBlock("Hidden Cave Interior Floor", new Vector3(-159.5f, 0.12f, -144f),
                new Vector3(18f, 0.24f, 26f), road);
            CreateBlock("Hidden Cave Interior Left Wall", new Vector3(-168.2f, 2f, -151f),
                new Vector3(1.2f, 4f, 18f), rust);
            CreateBlock("Hidden Cave Interior Right Wall", new Vector3(-150.8f, 2f, -151f),
                new Vector3(1.2f, 4f, 18f), rust);
            CreateBlock("Hidden Cave Deep Chamber Roof", new Vector3(-159.5f, 4.1f, -157f),
                new Vector3(18f, 0.8f, 10f), concrete);
            CreateBodyPart("Hidden Cave Ancient Stone", PrimitiveType.Sphere, transformForWorld(),
                new Vector3(-159.5f, 0.8f, -158f), new Vector3(1.8f, 1.6f, 1.4f), dryGrass);

            CreateRoadSegment("Isolated Hamlet - Southern Trade Track",
                new Vector3(104f, 0.04f, -42f), new Vector3(166f, 0.04f, 104f), 2.8f, road);
            CreateBlock("Remote Hamlet Central Yard", new Vector3(166f, 0.12f, 104f),
                new Vector3(28f, 0.24f, 24f), dryGrass);
            for (int i = 0; i < 4; i++)
            {
                float x = 154f + (i % 2) * 24f;
                float z = 96f + (i / 2) * 18f;
                CreateBlock("Remote Hamlet House " + i, new Vector3(x, 1.4f, z),
                    new Vector3(7f, 2.8f, 6f), i % 2 == 0 ? rust : concrete);
                CreateBlock("Remote Hamlet Roof " + i, new Vector3(x, 3.1f, z),
                    new Vector3(8f, 0.35f, 7f), road);
                CreateBlock("Remote Hamlet Door " + i, new Vector3(x, 0.95f, z - 3.08f),
                    new Vector3(1.2f, 1.9f, 0.12f), concrete);
            }
            CreateRoadSegment("Remote Hamlet - Waterfall Footpath",
                new Vector3(166f, 0.04f, 104f), new Vector3(72f, 0.04f, 52f), 1.8f, road);

            CreateBlock("Hidden Waterfall Upper Pool", new Vector3(70f, 0.08f, 48f),
                new Vector3(30f, 0.16f, 22f), water);
            CreateBodyPart("Hidden Waterfall Flow", PrimitiveType.Cube, transformForWorld(),
                new Vector3(70f, 3.4f, 58f), new Vector3(5f, 6.8f, 0.8f), water);
            CreateBlock("Waterfall West Rock Face", new Vector3(57f, 3.1f, 58f),
                new Vector3(7f, 6.2f, 3f), rust);
            CreateBlock("Waterfall East Rock Face", new Vector3(83f, 3.1f, 58f),
                new Vector3(7f, 6.2f, 3f), rust);
            CreateBlock("Waterfall Lower Basin", new Vector3(70f, 0.08f, 67f),
                new Vector3(34f, 0.16f, 20f), water);

            // Sparse landmark beacons make distant destinations readable from ridgelines.
            Vector3[] beaconPositions =
            {
                new Vector3(220f, 0f, 170f), new Vector3(-224f, 0f, 190f),
                new Vector3(246f, 0f, -210f), new Vector3(-220f, 0f, -190f)
            };
            string[] beaconNames = { "AEROPORT", "STATION FORESTIÈRE", "CANYON", "VALLÉE INONDÉE" };
            for (int i = 0; i < beaconPositions.Length; i++)
            {
                CreateBodyPart("Far Frontier Landmark Beacon " + i, PrimitiveType.Cylinder,
                    transformForWorld(), beaconPositions[i] + Vector3.up * 2.4f,
                    new Vector3(0.18f, 2.4f, 0.18f), rust);
                CreateRoadSign("Far Frontier Sign " + i, beaconPositions[i] + Vector3.up * 0.1f,
                    i * 90f, beaconNames[i]);
            }
        }

    }
}