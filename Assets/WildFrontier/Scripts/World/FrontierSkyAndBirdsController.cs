using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>
    /// Lightweight local sky dressing: moving Malagasy-highland bird silhouettes,
    /// drifting cloud banks and stars that appear during the night phase.
    /// All visuals are generated from simple primitives and follow the player.
    /// </summary>
    public sealed class FrontierSkyAndBirdsController : MonoBehaviour
    {
        [SerializeField] private int starCount = 72;
        [SerializeField] private int birdCount = 6;
        [SerializeField] private int cloudCount = 5;
        [SerializeField] private float skyRadius = 105f;

        private sealed class Bird
        {
            public Transform root;
            public Transform leftWing;
            public Transform rightWing;
            public Vector3 orbitOffset;
            public float speed;
            public float phase;
            public float flapSpeed;
        }

        private ParticleSystem starParticles;
        private ParticleSystemRenderer starRenderer;
        private readonly List<Transform> cloudBanks = new List<Transform>();
        private readonly List<Bird> birds = new List<Bird>();
        private Transform focus;
        private Material starMaterial;
        private Material cloudMaterial;
        private Material birdMaterial;
        private Material wingMaterial;
        private Material windMaterial;
        private Material skyboxInstance;
        private ParticleSystem windLeaves;
        private ParticleSystem.VelocityOverLifetimeModule windVelocity;
        private FrontierAtmosphereController atmosphere;
        private Material previousSkybox;
        private float elapsed;

        public void Configure(Transform playerFocus)
        {
            focus = playerFocus != null ? playerFocus : transform;
            starCount = Mathf.Clamp(starCount, 24, 120);
            birdCount = Mathf.Clamp(birdCount, 3, 16);
            cloudCount = Mathf.Clamp(cloudCount, 3, 12);
            skyRadius = Mathf.Clamp(skyRadius, 70f, 150f);

            starMaterial = CreateMaterial(new Color(0.88f, 0.94f, 1f), true);
            cloudMaterial = CreateMaterial(new Color(0.72f, 0.76f, 0.75f), false);
            birdMaterial = CreateMaterial(new Color(0.055f, 0.065f, 0.06f), false);
            wingMaterial = CreateMaterial(new Color(0.075f, 0.085f, 0.08f), false);
            windMaterial = CreateMaterial(new Color(0.57f, 0.48f, 0.27f), false);
            atmosphere = focus.GetComponent<FrontierAtmosphereController>();
            CreateWindParticles();
            CreateStars();
            CreateClouds();
            CreateBirds();
            SetupSkybox();
        }

        private Material CreateMaterial(Color color, bool emissive)
        {
            Shader shader = Shader.Find("Unlit/Color");
            if (shader == null)
                shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            if (emissive && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.8f);
            }
            return material;
        }

        private void CreateWindParticles()
        {
            GameObject windObject = new GameObject("Wind - Floating Leaves and Dust");
            windObject.transform.SetParent(transform, false);
            windLeaves = windObject.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = windLeaves.main;
            main.loop = true;
            main.playOnAwake = true;
            main.maxParticles = 24;
            main.startLifetime = 3.2f;
            main.startSpeed = 0.1f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.085f);
            main.startColor = new Color(0.62f, 0.54f, 0.34f, 0.68f);
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            ParticleSystem.ShapeModule shape = windLeaves.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(38f, 3f, 38f);
            shape.position = new Vector3(0f, 1.8f, 0f);

            windVelocity = windLeaves.velocityOverLifetime;
            windVelocity.enabled = true;
            windVelocity.space = ParticleSystemSimulationSpace.Local;
            windVelocity.x = new ParticleSystem.MinMaxCurve(0.45f, 1.5f);
            windVelocity.y = new ParticleSystem.MinMaxCurve(0.05f, 0.35f);
            windVelocity.z = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f);

            ParticleSystem.EmissionModule emission = windLeaves.emission;
            emission.enabled = true;
            emission.rateOverTime = 5f;

            ParticleSystemRenderer renderer = windLeaves.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = windMaterial;
            windLeaves.Play();
        }

        private void CreateStars()
        {
            GameObject starObject = new GameObject("Night Sky - Star Field");
            starObject.transform.SetParent(transform, false);
            starParticles = starObject.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = starParticles.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = 0.2f;
            main.maxParticles = starCount;
            main.startLifetime = 100000f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.055f, 0.13f);
            main.startColor = new Color(0.9f, 0.95f, 1f, 0.95f);
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            ParticleSystem.ShapeModule shape = starParticles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = skyRadius;
            shape.position = new Vector3(0f, 0f, 0f);

            ParticleSystem.EmissionModule emission = starParticles.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new ParticleSystem.Burst[]
            {
                new ParticleSystem.Burst(0f, (short)starCount)
            });

            starRenderer = starParticles.GetComponent<ParticleSystemRenderer>();
            starRenderer.renderMode = ParticleSystemRenderMode.Billboard;
            starRenderer.sharedMaterial = starMaterial;
            starParticles.Play();
        }

        private void CreateClouds()
        {
            Random.State previous = Random.state;
            Random.InitState(271206);
            for (int i = 0; i < cloudCount; i++)
            {
                GameObject bank = new GameObject("Drifting Highland Cloud Bank");
                bank.transform.SetParent(transform, false);
                float angle = i * Mathf.PI * 2f / cloudCount;
                bank.transform.localPosition = new Vector3(Mathf.Cos(angle) * 76f,
                    Random.Range(38f, 54f), Mathf.Sin(angle) * 76f);
                bank.transform.localScale = Vector3.one * Random.Range(0.85f, 1.35f);
                cloudBanks.Add(bank.transform);
                for (int puff = 0; puff < 3; puff++)
                {
                    GameObject cloud = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    cloud.name = "Soft Cloud Volume";
                    cloud.transform.SetParent(bank.transform, false);
                    cloud.transform.localPosition = new Vector3(
                        (puff - 1f) * 2.0f, Random.Range(-0.35f, 0.45f),
                        Random.Range(-0.65f, 0.65f));
                    cloud.transform.localScale = new Vector3(
                        Random.Range(3.0f, 5.0f), Random.Range(1.0f, 1.65f),
                        Random.Range(2.3f, 3.7f));
                    Renderer renderer = cloud.GetComponent<Renderer>();
                    renderer.sharedMaterial = cloudMaterial;
                     Collider collider = cloud.GetComponent<Collider>();
                    if (collider != null)
                        Destroy(collider);
                }
            }
            Random.state = previous;
        }

        private void CreateBirds()
        {
            for (int i = 0; i < birdCount; i++)
            {
                GameObject root = new GameObject(i % 3 == 0
                    ? "Highland Bird - Gliding"
                    : "Highland Bird - Flock");
                root.transform.SetParent(transform, false);

                GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                body.name = "Bird Body";
                body.transform.SetParent(root.transform, false);
                body.transform.localScale = new Vector3(0.20f, 0.14f, 0.48f);
                body.GetComponent<Renderer>().sharedMaterial = birdMaterial;
                Collider bodyCollider = body.GetComponent<Collider>();
                if (bodyCollider != null) Destroy(bodyCollider);

                Transform left = CreateWing(root.transform, -1f);
                Transform right = CreateWing(root.transform, 1f);
                float angle = i * 2.3999632f;
                birds.Add(new Bird
                {
                    root = root.transform,
                    leftWing = left,
                    rightWing = right,
                    orbitOffset = new Vector3(Mathf.Cos(angle) * 22f,
                        17f + (i % 3) * 2.5f, Mathf.Sin(angle) * 22f),
                    speed = 2.4f + (i % 4) * 0.38f,
                    phase = i * 1.7f,
                    flapSpeed = 5.2f + (i % 3) * 1.1f
                });
            }
        }

        private Transform CreateWing(Transform parent, float side)
        {
            GameObject pivot = new GameObject(side < 0f ? "Left Wing Pivot" : "Right Wing Pivot");
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = new Vector3(side * 0.09f, 0.015f, 0f);
            GameObject wing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wing.name = "Bird Wing";
            wing.transform.SetParent(pivot.transform, false);
            wing.transform.localPosition = new Vector3(side * 0.38f, 0f, 0.02f);
            wing.transform.localScale = new Vector3(0.78f, 0.045f, 0.24f);
            wing.GetComponent<Renderer>().sharedMaterial = wingMaterial;
            Collider collider = wing.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            return pivot.transform;
        }

        private void SetupSkybox()
        {
            previousSkybox = RenderSettings.skybox;
            if (previousSkybox == null)
                return;
            skyboxInstance = new Material(previousSkybox);
            RenderSettings.skybox = skyboxInstance;
        }

        private void Update()
        {
            if (focus == null)
                return;
            float delta = Time.deltaTime;
            elapsed += delta;

            float daylight = Mathf.Clamp01(Mathf.Sin((elapsed / 720f + 0.28f) *
                Mathf.PI * 2f) * 1.35f + 0.18f);
            float night = 1f - Mathf.InverseLerp(0.02f, 0.32f, daylight);
            bool showStars = night > 0.48f;
            if (starRenderer != null) starRenderer.enabled = showStars;

            Color cloudColor = Color.Lerp(new Color(0.20f, 0.23f, 0.30f),
                new Color(0.78f, 0.82f, 0.81f), daylight);
            if (atmosphere != null && atmosphere.IsStormy)
                cloudColor = Color.Lerp(cloudColor, new Color(0.16f, 0.19f, 0.24f), 0.78f);
            cloudMaterial.color = cloudColor;

            if (windVelocity.enabled)
            {
                float wind = atmosphere != null ? atmosphere.CurrentWindStrength : 0.22f;
                float gust = Mathf.Lerp(0.45f, 2.1f, Mathf.InverseLerp(0.1f, 0.8f, wind));
                windVelocity.x = new ParticleSystem.MinMaxCurve(gust * 0.75f, gust * 1.25f);
            }

            if (skyboxInstance != null)
            {
                Color skyTint = Color.Lerp(new Color(0.20f, 0.25f, 0.42f),
                    Color.white, daylight);
                if (skyboxInstance.HasProperty("_Tint"))
                    skyboxInstance.SetColor("_Tint", skyTint);
                if (skyboxInstance.HasProperty("_SkyTint"))
                    skyboxInstance.SetColor("_SkyTint", skyTint);
                if (skyboxInstance.HasProperty("_Exposure"))
                    skyboxInstance.SetFloat("_Exposure", Mathf.Lerp(0.12f, 1f, daylight));
            }

            for (int i = 0; i < birds.Count; i++)
            {
                Bird bird = birds[i];
                float angle = elapsed * bird.speed * 0.035f + bird.phase;
                Vector3 orbit = new Vector3(Mathf.Cos(angle) * 27f,
                    Mathf.Sin(elapsed * 0.7f + bird.phase) * 2.2f,
                    Mathf.Sin(angle) * 27f);
                bird.root.position = focus.position + bird.orbitOffset + orbit;
                Vector3 tangent = new Vector3(-Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                bird.root.rotation = Quaternion.LookRotation(tangent, Vector3.up);
                float flap = Mathf.Sin(elapsed * bird.flapSpeed + bird.phase) * 34f;
                bird.leftWing.localRotation = Quaternion.Euler(0f, 0f, flap);
                bird.rightWing.localRotation = Quaternion.Euler(0f, 0f, -flap);
            }

            // Cloud banks drift slowly across the sky without per-frame scene searches.
            for (int i = 0; i < cloudBanks.Count; i++)
            {
                Transform bank = cloudBanks[i];
                Vector3 position = bank.localPosition;
                position.x += delta * 1.35f;
                if (position.x > 105f) position.x = -105f;
                bank.localPosition = position;
            }
        }

        private void OnDestroy()
        {
            if (skyboxInstance != null)
            {
                RenderSettings.skybox = previousSkybox;
                Destroy(skyboxInstance);
            }
            if (starMaterial != null) Destroy(starMaterial);
            if (cloudMaterial != null) Destroy(cloudMaterial);
            if (birdMaterial != null) Destroy(birdMaterial);
            if (wingMaterial != null) Destroy(wingMaterial);
            if (windMaterial != null) Destroy(windMaterial);
        }
    }
}
