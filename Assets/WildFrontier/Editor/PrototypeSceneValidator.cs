using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WildFrontier.EditorTools
{
    /// <summary>Editor-only structural validation for the generated first playable scene.</summary>
    public static class PrototypeSceneValidator
    {
        private const string ScenePath = "Assets/WildFrontier/Scenes/Prototype_Area.unity";

        [MenuItem("Wild Frontier/Validate First Playable Scene")]
        public static void Validate()
        {
            ValidateScene();
        }

        public static bool ValidateScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                Debug.LogError("Wild Frontier validation failed: scene asset is missing at " + ScenePath);
                return false;
            }

            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedForValidation = !scene.IsValid() || !scene.isLoaded;
            if (openedForValidation)
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);

            int errors = 0;
            int warnings = 0;
            GameObject player = null;
            int enemies = 0;
            int mythicCreatures = 0;
            int mythicMotions = 0;
            int enemyAnimators = 0;
            int guards = 0;
            int companions = 0;
            int artifacts = 0;
            int caches = 0;
            int waveDirectors = 0;
            int defenseStructures = 0;
            int medicalStations = 0;
            int fortressWells = 0;
            int workshopStations = 0;
            int climateZones = 0;
            int missingScripts = 0;

            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                GameObject root = roots[i];
                if (root.name == "Player") player = root;
                enemies += root.GetComponentsInChildren<WildFrontier.Enemies.BasicEnemyAI>(true).Length;
                mythicCreatures += root.GetComponentsInChildren<WildFrontier.Creatures.MythicCreatureIdentity>(true).Length;
                mythicMotions += root.GetComponentsInChildren<WildFrontier.Creatures.MythicCreatureMotion>(true).Length;
                enemyAnimators += root.GetComponentsInChildren<WildFrontier.Animation.ProceduralHumanoidAnimator>(true).Length;
                guards += root.GetComponentsInChildren<WildFrontier.World.FortressGuardPatrol>(true).Length;
                companions += root.GetComponentsInChildren<WildFrontier.Companions.CompanionFollowerAI>(true).Length;
                artifacts += root.GetComponentsInChildren<WildFrontier.World.MysteryArtifact>(true).Length;
                caches += root.GetComponentsInChildren<WildFrontier.World.FortressSupplyCache>(true).Length
                    + root.GetComponentsInChildren<WildFrontier.Survival.SurvivalPickup>(true).Length;
                waveDirectors += root.GetComponentsInChildren<WildFrontier.World.FortressSiegeWaveDirector>(true).Length;
                defenseStructures += root.GetComponentsInChildren<WildFrontier.World.FortressDefenseStructure>(true).Length;
                medicalStations += root.GetComponentsInChildren<WildFrontier.World.FortressMedicalStation>(true).Length;
                fortressWells += root.GetComponentsInChildren<WildFrontier.World.FortressWellController>(true).Length;
                workshopStations += root.GetComponentsInChildren<WildFrontier.World.FortressWorkshopStation>(true).Length;
                climateZones += root.GetComponentsInChildren<WildFrontier.World.FrontierClimateZone>(true).Length;

                Transform[] children = root.GetComponentsInChildren<Transform>(true);
                for (int child = 0; child < children.Length; child++)
                    missingScripts += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(children[child].gameObject);
            }

            if (player == null)
            {
                Debug.LogError("Wild Frontier validation: Player root is missing.");
                errors++;
            }
            else
            {
                RequireComponent<CharacterController>(player, ref errors);
                RequireComponent<WildFrontier.Combat.HealthComponent>(player, ref errors);
                RequireComponent<WildFrontier.Combat.PlayerCombatController>(player, ref errors);
                RequireComponent<WildFrontier.Combat.PlayerRespawnController>(player, ref errors);
                RequireComponent<WildFrontier.World.FrontierAtmosphereController>(player, ref errors);
                RequireComponent<WildFrontier.World.FrontierSkyAndBirdsController>(player, ref errors);
                RequireComponent<WildFrontier.Player.ThirdPersonPlayerMotor>(player, ref errors);
                RequireComponent<WildFrontier.Survival.PlayerInjuryController>(player, ref errors);
                RequireComponent<WildFrontier.Survival.SurvivalConditionController>(player, ref errors);
                RequireComponent<WildFrontier.Survival.SurvivalNeedsController>(player, ref errors);
                RequireComponent<WildFrontier.Survival.SurvivalExposureController>(player, ref errors);
                RequireComponent<WildFrontier.Survival.SurvivalClothingController>(player, ref errors);
                RequireComponent<WildFrontier.Survival.PortableTentController>(player, ref errors);
                RequireComponent<WildFrontier.Survival.PortableCampfireController>(player, ref errors);
                RequireComponent<WildFrontier.Companions.SquadCommandController>(player, ref errors);
                RequireComponent<WildFrontier.Survival.SurvivalInventory>(player, ref errors);
                RequireComponent<WildFrontier.Options.GameOptionsController>(player, ref errors);
                RequireComponent<WildFrontier.Performance.AndroidPerformanceGuard>(player, ref errors);
                RequireComponent<WildFrontier.World.LocalGameSaveManager>(player, ref errors);
                RequireComponent<WildFrontier.World.FrontierCharacterProgression>(player, ref errors);
                WildFrontier.Combat.PlayerRespawnController respawn =
                    player.GetComponent<WildFrontier.Combat.PlayerRespawnController>();
                if (respawn != null && !respawn.HasConfiguredSafeRespawnPoint)
                {
                    Debug.LogError("Wild Frontier validation: infirmary respawn point is not configured.");
                    errors++;
                }
                RequireComponent<WildFrontier.World.WorldInteractionController>(player, ref errors);
                RequireComponent<WildFrontier.World.FrontierAtmosphereController>(player, ref errors);
                RequireComponent<WildFrontier.World.FrontierCharacterProgression>(player, ref errors);
                RequireComponent<WildFrontier.World.FrontierFactionReputation>(player, ref errors);
            }

            if (enemies < 5) { Debug.LogWarning("Wild Frontier validation: fewer than five enemy actors found."); warnings++; }
            if (mythicCreatures < 7) { Debug.LogError("Wild Frontier validation: expected seven folklore-inspired creature archetypes, found " + mythicCreatures + "."); errors++; }
            if (mythicMotions < mythicCreatures) { Debug.LogError("Wild Frontier validation: some mythic creatures have no species motion component."); errors++; }
            if (enemyAnimators < mythicCreatures) { Debug.LogError("Wild Frontier validation: some mythic enemies are missing their procedural humanoid animator."); errors++; }
            if (guards < 4) { Debug.LogWarning("Wild Frontier validation: fewer than four guard actors found."); warnings++; }
            if (companions != 3)
            {
                Debug.LogError("Wild Frontier validation: expected exactly three squad companions, found " + companions + ".");
                errors++;
            }
            if (artifacts < 3) { Debug.LogWarning("Wild Frontier validation: fewer than three mystery artifacts found."); warnings++; }
            if (caches < 8) { Debug.LogWarning("Wild Frontier validation: fewer than eight supply/pickup caches found."); warnings++; }
            if (waveDirectors < 1)
            {
                Debug.LogError("Wild Frontier validation: fortress siege wave director is missing.");
                errors++;
            }
            if (defenseStructures < 3)
            {
                Debug.LogWarning("Wild Frontier validation: fewer than three damageable fortress structures found.");
                warnings++;
            }
            if (medicalStations < 1)
            {
                Debug.LogError("Wild Frontier validation: fortress medical station is missing.");
                errors++;
            }
            if (fortressWells < 1)
            {
                Debug.LogError("Wild Frontier validation: interactive fortress well is missing.");
                errors++;
            }
            if (workshopStations < 5)
            {
                Debug.LogError("Wild Frontier validation: expected five functional workshop stations, found " + workshopStations + ".");
                errors++;
            }
            if (climateZones < 3) { Debug.LogError("Wild Frontier validation: expected three automatic regional climate zones, found " + climateZones + "."); errors++; }
            if (missingScripts > 0) { Debug.LogError("Wild Frontier validation: missing script components = " + missingScripts); errors++; }

            if (player != null)
                RequireComponent<WildFrontier.Player.SurvivorDodgeController>(player, ref errors);

            Camera camera = FindInScene<Camera>(roots);
            EventSystem eventSystem = FindInScene<EventSystem>(roots);
            Canvas canvas = FindInScene<Canvas>(roots);
            if (camera == null)
            {
                Debug.LogError("Wild Frontier validation: camera missing.");
                errors++;
            }
            else
            {
                if (!camera.CompareTag("MainCamera"))
                {
                    Debug.LogError("Wild Frontier validation: gameplay camera is not tagged MainCamera.");
                    errors++;
                }

                RequireComponent<WildFrontier.Rendering.MobileVisualQualityController>(camera.gameObject, ref errors);

                WildFrontier.CameraSystem.ThirdPersonCameraRig cameraRig =
                    camera.GetComponent<WildFrontier.CameraSystem.ThirdPersonCameraRig>();
                if (cameraRig == null)
                {
                    Debug.LogError("Wild Frontier validation: third-person camera rig missing.");
                    errors++;
                }
                else
                {
                    SerializedObject serializedRig = new SerializedObject(cameraRig);
                    SerializedProperty target = serializedRig.FindProperty("target");
                    if (target == null || target.objectReferenceValue != (player != null ? player.transform : null))
                    {
                        Debug.LogError("Wild Frontier validation: camera rig is not linked to Player.");
                        errors++;
                    }
                }
            }

            if (eventSystem == null)
            {
                Debug.LogError("Wild Frontier validation: EventSystem missing.");
                errors++;
            }
            else
                RequireComponent<StandaloneInputModule>(eventSystem.gameObject, ref errors);

            if (canvas == null)
            {
                Debug.LogError("Wild Frontier validation: Canvas missing.");
                errors++;
            }
            else
            {
                RequireComponent<GraphicRaycaster>(canvas.gameObject, ref errors);
                RequireComponent<WildFrontier.UI.PlayerHealthBar>(canvas.gameObject, ref errors);
                RequireComponent<WildFrontier.UI.PlayerStaminaBar>(canvas.gameObject, ref errors);
                RequireComponent<WildFrontier.UI.PlayerDamageFeedback>(canvas.gameObject, ref errors);
                RequireComponent<WildFrontier.UI.HomeScreenController>(canvas.gameObject, ref errors);
                Transform gameplayHudTransform = canvas.transform.Find("Gameplay HUD");
                GameObject gameplayHud = gameplayHudTransform != null ? gameplayHudTransform.gameObject : null;
                if (gameplayHud == null)
                {
                    Debug.LogError("Wild Frontier validation: Gameplay HUD root missing.");
                    errors++;
                }
                else
                {
                    RequireComponent<CanvasGroup>(gameplayHud, ref errors);
                    RequireComponent<WildFrontier.InputSystem.PlayerMobileInputAdapter>(gameplayHud, ref errors);
                    RequireComponent<WildFrontier.Survival.SurvivalInventoryHUD>(gameplayHud, ref errors);
                    RequireComponent<WildFrontier.Survival.SurvivalNeedsHUD>(gameplayHud, ref errors);
                    RequireComponent<WildFrontier.Survival.SurvivalFieldcraftHUD>(gameplayHud, ref errors);
                    RequireComponent<WildFrontier.Survival.SurvivalClothingHUD>(gameplayHud, ref errors);
                    RequireComponent<WildFrontier.UI.SquadCommandStatusHUD>(gameplayHud, ref errors);
                    RequireComponent<WildFrontier.UI.WorldMapController>(gameplayHud, ref errors);
                    // Narrative/chapter director is intentionally excluded from the survival sandbox.
                    WildFrontier.UI.SquadCommandButtonVisual[] orderButtons =
                        gameplayHud.GetComponentsInChildren<WildFrontier.UI.SquadCommandButtonVisual>(true);
                    if (orderButtons.Length != 4)
                    {
                        Debug.LogError("Wild Frontier validation: expected four highlighted squad order buttons, found " + orderButtons.Length + ".");
                        errors++;
                    }
                }
            }

            RequireSceneComponent<WildFrontier.InputSystem.FloatingJoystick>(roots, "movement joystick", ref errors);
            RequireSceneComponent<WildFrontier.InputSystem.MobileLookArea>(roots, "camera look area", ref errors);
            RequireSceneComponent<WildFrontier.InputSystem.PlayerAttackButton>(roots, "attack button", ref errors);
            RequireSceneComponent<WildFrontier.InputSystem.SprintHoldButton>(roots, "sprint button", ref errors);
            RequireSceneComponent<WildFrontier.InputSystem.PlayerDodgeButton>(roots, "dodge button", ref errors);

            bool inBuildSettings = false;
            EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;
            for (int i = 0; i < buildScenes.Length; i++)
                if (buildScenes[i].path == ScenePath && buildScenes[i].enabled) inBuildSettings = true;
            if (!inBuildSettings) { Debug.LogError("Wild Frontier validation: prototype scene is not enabled in Build Settings."); errors++; }

            if (openedForValidation) EditorSceneManager.CloseScene(scene, true);
            Debug.Log("Wild Frontier validation complete | errors: " + errors +
                " | warnings: " + warnings + " | enemies: " + enemies +
                " | mythic motion: " + mythicMotions + " | enemy animators: " + enemyAnimators + " | guards: " + guards + " | artifacts: " + artifacts + " | pickups: " + caches
                + " | wave directors: " + waveDirectors + " | defense structures: " + defenseStructures
                + " | medical stations: " + medicalStations + " | fortress wells: " + fortressWells
                + " | workshop stations: " + workshopStations + " | climate zones: " + climateZones);
            return errors == 0;
        }

        private static void RequireComponent<T>(GameObject target, ref int errors) where T : Component
        {
            if (target.GetComponent<T>() == null)
            {
                Debug.LogError("Wild Frontier validation: Player missing component " + typeof(T).Name);
                errors++;
            }
        }

        private static void RequireSceneComponent<T>(GameObject[] roots, string description,
            ref int errors) where T : Component
        {
            if (FindInScene<T>(roots) == null)
            {
                Debug.LogError("Wild Frontier validation: " + description + " missing.");
                errors++;
            }
        }

        private static T FindInScene<T>(GameObject[] roots) where T : Component
        {
            for (int i = 0; i < roots.Length; i++)
            {
                T found = roots[i].GetComponentInChildren<T>(true);
                if (found != null) return found;
            }
            return null;
        }
    }
}