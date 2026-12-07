using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>
    /// Lightweight local day/night and weather cycle for the open-world scene.
    /// Uses one bounded rain emitter and changes global lighting without per-frame allocations.
    /// </summary>
    public sealed class FrontierAtmosphereController : MonoBehaviour
    {
        private enum WeatherState { Clear, Overcast, Rain, Mist }

        [SerializeField] private float dayCycleSeconds = 720f;
        [SerializeField] private float weatherChangeSeconds = 105f;
        [SerializeField] private float transitionSpeed = 0.12f;

        private Light sun;
        private WindZone wind;
        private Transform focus;
        private ParticleSystem rain;
        private ParticleSystem.EmissionModule rainEmission;
        private WeatherState weather;
        private float dayClock;
        private float nextWeatherChange;
        private float fogDensity;
        private float targetFogDensity;
        private float windStrength;
        private float targetWindStrength;
        private float weatherSunMultiplier = 1f;
        private float targetWeatherSunMultiplier = 1f;
        private float rainRate;
        private float targetRainRate;
        private Color fogColor;
        private Color targetFogColor;

        public bool IsRaining => weather == WeatherState.Rain;
        public float CurrentWindStrength => windStrength;

        public void Configure(Light directionalSun, WindZone windZone, Transform playerFocus)
        {
            sun = directionalSun;
            wind = windZone;
            focus = playerFocus;
            dayCycleSeconds = Mathf.Clamp(dayCycleSeconds, 240f, 2400f);
            weatherChangeSeconds = Mathf.Clamp(weatherChangeSeconds, 45f, 300f);
            transitionSpeed = Mathf.Clamp(transitionSpeed, 0.03f, 0.5f);

            fogDensity = RenderSettings.fogDensity;
            targetFogDensity = fogDensity;
            fogColor = RenderSettings.fogColor;
            targetFogColor = fogColor;
            windStrength = wind != null ? wind.windMain : 0.22f;
            targetWindStrength = windStrength;

            CreateRainEmitter();
            weather = WeatherState.Clear;
            SetWeatherTargets(weather);
            nextWeatherChange = Time.time + weatherChangeSeconds;
            dayClock = 0.28f;
            ApplyDayNight(0f);
        }

        private void CreateRainEmitter()
        {
            GameObject rainObject = new GameObject("Dynamic Weather - Rain");
            if (focus != null)
                rainObject.transform.SetParent(focus, false);
            rainObject.transform.localPosition = Vector3.zero;
            rain = rainObject.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = rain.main;
            main.loop = true;
            main.playOnAwake = false;
            main.duration = 5f;
            main.maxParticles = 420;
            main.startLifetime = 1.45f;
            main.startSpeed = 0f;
            main.startSize = 0.035f;
            main.startColor = new Color(0.72f, 0.80f, 0.88f, 0.72f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0f;

            ParticleSystem.ShapeModule shape = rain.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(42f, 0.2f, 42f);
            shape.position = new Vector3(0f, 13f, 0f);

            ParticleSystem.VelocityOverLifetimeModule velocity = rain.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(0f, 1.1f);
            velocity.y = new ParticleSystem.MinMaxCurve(-16f, -12f);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 1.1f);

            rainEmission = rain.emission;
            rainEmission.enabled = true;
            rainEmission.rateOverTime = 0f;

            ParticleSystemRenderer renderer = rain.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 2.2f;
            renderer.velocityScale = 0.15f;
        }

        private void Update()
        {
            if (sun == null)
                return;

            float delta = Time.deltaTime;
            if (delta <= 0f)
                return;

            dayClock = Mathf.Repeat(dayClock + delta / dayCycleSeconds, 1f);
            ApplyDayNight(delta);

            if (Time.time >= nextWeatherChange)
            {
                WeatherState next = (WeatherState)Random.Range(0, 4);
                if (next == weather)
                    next = (WeatherState)(((int)next + 1) % 4);
                weather = next;
                SetWeatherTargets(weather);
                nextWeatherChange = Time.time + weatherChangeSeconds * Random.Range(0.8f, 1.25f);
            }

            float blend = 1f - Mathf.Exp(-transitionSpeed * delta * 8f);
            fogDensity = Mathf.Lerp(fogDensity, targetFogDensity, blend);
            fogColor = Color.Lerp(fogColor, targetFogColor, blend);
            windStrength = Mathf.Lerp(windStrength, targetWindStrength, blend);
            weatherSunMultiplier = Mathf.Lerp(weatherSunMultiplier, targetWeatherSunMultiplier, blend);
            rainRate = Mathf.Lerp(rainRate, targetRainRate, blend);

            RenderSettings.fogDensity = fogDensity;
            RenderSettings.fogColor = fogColor;
            if (wind != null)
                wind.windMain = windStrength;
            rainEmission.rateOverTime = rainRate;
            if (rain != null && rainRate > 2f && !rain.isPlaying)
                rain.Play();
            else if (rain != null && rainRate <= 2f && rain.isPlaying)
                rain.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        private void ApplyDayNight(float delta)
        {
            float sunAngle = dayClock * 360f - 90f;
            sun.transform.rotation = Quaternion.Euler(sunAngle, -30f, 0f);
            float daylight = Mathf.Clamp01(Mathf.Sin(dayClock * Mathf.PI * 2f) * 1.35f + 0.18f);
            sun.intensity = Mathf.Lerp(0.10f, 1.12f, daylight) * weatherSunMultiplier;
            sun.color = Color.Lerp(new Color(0.48f, 0.56f, 0.72f),
                new Color(1f, 0.91f, 0.76f), daylight);
            RenderSettings.ambientLight = Color.Lerp(
                new Color(0.12f, 0.16f, 0.22f),
                new Color(0.39f, 0.42f, 0.36f), daylight);
        }

        private void SetWeatherTargets(WeatherState state)
        {
            switch (state)
            {
                case WeatherState.Overcast:
                    targetFogDensity = 0.00095f;
                    targetFogColor = new Color(0.40f, 0.44f, 0.43f);
                    targetWindStrength = 0.42f;
                    targetWeatherSunMultiplier = 0.78f;
                    targetRainRate = 0f;
                    break;
                case WeatherState.Rain:
                    targetFogDensity = 0.00115f;
                    targetFogColor = new Color(0.34f, 0.40f, 0.43f);
                    targetWindStrength = 0.72f;
                    targetWeatherSunMultiplier = 0.66f;
                    targetRainRate = 250f;
                    break;
                case WeatherState.Mist:
                    targetFogDensity = 0.00155f;
                    targetFogColor = new Color(0.48f, 0.51f, 0.48f);
                    targetWindStrength = 0.12f;
                    targetWeatherSunMultiplier = 0.82f;
                    targetRainRate = 0f;
                    break;
                default:
                    targetFogDensity = 0.00072f;
                    targetFogColor = new Color(0.42f, 0.46f, 0.39f);
                    targetWindStrength = 0.22f;
                    targetWeatherSunMultiplier = 1f;
                    targetRainRate = 0f;
                    break;
            }
        }

        private void OnDisable()
        {
            if (rain != null && rain.isPlaying)
                rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
