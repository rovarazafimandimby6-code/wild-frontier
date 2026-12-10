using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>
    /// Lightweight local day/night and weather cycle for the open-world scene.
    /// Uses one bounded rain emitter and changes global lighting without per-frame allocations.
    /// </summary>
    public sealed class FrontierAtmosphereController : MonoBehaviour
    {
        private enum WeatherState { Clear, Overcast, Rain, Mist, Thunderstorm }
        public enum ClimateRegion { Highlands, EastRainforest, SouthernDrylands, Coastal }

        [SerializeField] private float dayCycleSeconds = 720f;
        [SerializeField] private float weatherChangeSeconds = 105f;
        [SerializeField] private float transitionSpeed = 0.12f;
        [SerializeField] private float lightningIntervalMin = 9f;
        [SerializeField] private float lightningIntervalMax = 24f;

        private Light sun;
        private WindZone wind;
        private Transform focus;
        private ParticleSystem rain;
        private ParticleSystem.EmissionModule rainEmission;
        private WeatherState weather;
        private ClimateRegion climateRegion = ClimateRegion.Highlands;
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
        private float lightningTimer;
        private float lightningFlash;
        private float lightningNextFlash;
        private AudioSource thunderAudio;
        private AudioClip thunderClip;
        private Color fogColor;
        private Color targetFogColor;

        public bool IsRaining => weather == WeatherState.Rain || weather == WeatherState.Thunderstorm;
        public bool IsStormy => weather == WeatherState.Thunderstorm;
        public float CurrentWindStrength => windStrength;
        public ClimateRegion CurrentRegion => climateRegion;

        public void SetRegion(ClimateRegion region)
        {
            if (climateRegion == region)
                return;
            climateRegion = region;
            SetWeatherTargets(weather);
        }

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
            CreateThunderAudio();
            lightningIntervalMin = Mathf.Clamp(lightningIntervalMin, 5f, 30f);
            lightningIntervalMax = Mathf.Clamp(lightningIntervalMax, lightningIntervalMin + 1f, 60f);
            lightningNextFlash = Random.Range(lightningIntervalMin, lightningIntervalMax);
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
                WeatherState next = (WeatherState)Random.Range(0, 5);
                if (next == weather)
                    next = (WeatherState)(((int)next + 1) % 4);
                weather = next;
                SetWeatherTargets(weather);
                nextWeatherChange = Time.time + weatherChangeSeconds * Random.Range(0.8f, 1.25f);
            }

            UpdateLightning(delta);

            float blend = 1f - Mathf.Exp(-transitionSpeed * delta * 8f);
            fogDensity = Mathf.Lerp(fogDensity, targetFogDensity, blend);
            fogColor = Color.Lerp(fogColor, targetFogColor, blend);
            windStrength = Mathf.Lerp(windStrength, targetWindStrength, blend);
            weatherSunMultiplier = Mathf.Lerp(weatherSunMultiplier, targetWeatherSunMultiplier, blend);
            rainRate = Mathf.Lerp(rainRate, targetRainRate, blend);

            RenderSettings.fogDensity = fogDensity + GetTwilightFactor() * 0.00022f;
            RenderSettings.fogColor = fogColor;
            if (wind != null)
                wind.windMain = windStrength;
            rainEmission.rateOverTime = rainRate;
            if (rain != null && rainRate > 2f && !rain.isPlaying)
                rain.Play();
            else if (rain != null && rainRate <= 2f && rain.isPlaying)
                rain.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        private void CreateThunderAudio()
        {
            GameObject audioObject = new GameObject("Dynamic Weather - Distant Thunder");
            audioObject.transform.SetParent(transform, false);
            thunderAudio = audioObject.AddComponent<AudioSource>();
            thunderAudio.playOnAwake = false;
            thunderAudio.loop = false;
            thunderAudio.spatialBlend = 0f;
            thunderAudio.volume = 0.38f;
            thunderAudio.dopplerLevel = 0f;
            thunderClip = BuildThunderClip();
            thunderAudio.clip = thunderClip;
        }

        private AudioClip BuildThunderClip()
        {
            const int sampleRate = 22050;
            const float duration = 3.8f;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];
            float lowNoise = 0f;
            uint seed = 0x51A7C3u;
            for (int i = 0; i < sampleCount; i++)
            {
                float time = i / (float)sampleRate;
                seed = 1664525u * seed + 1013904223u;
                float noise = ((seed >> 8) / 16777216f) * 2f - 1f;
                lowNoise = Mathf.Lerp(lowNoise, noise, 0.035f);
                float attack = Mathf.Clamp01(time / 0.12f);
                float decay = Mathf.Exp(-time * 0.82f);
                float distantRumble = Mathf.Sin(time * 2f * Mathf.PI * 43f) * 0.22f +
                    Mathf.Sin(time * 2f * Mathf.PI * 61f) * 0.12f;
                float crackle = noise * Mathf.Exp(-time * 5.5f) * 0.32f;
                samples[i] = Mathf.Clamp((lowNoise * 0.72f + distantRumble + crackle) *
                    attack * decay * 0.72f, -1f, 1f);
            }
            AudioClip clip = AudioClip.Create("Procedural Distant Thunder", sampleCount, 1,
                sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void UpdateLightning(float delta)
        {
            if (weather != WeatherState.Thunderstorm)
            {
                lightningFlash = Mathf.MoveTowards(lightningFlash, 0f, delta * 5f);
                lightningTimer = 0f;
                return;
            }

            lightningTimer += delta;
            if (lightningTimer >= lightningNextFlash)
            {
                lightningTimer = 0f;
                lightningNextFlash = Random.Range(lightningIntervalMin, lightningIntervalMax);
                lightningFlash = Random.Range(0.78f, 1f);
                if (thunderAudio != null && !thunderAudio.isPlaying)
                    thunderAudio.Play();
            }
            else
            {
                lightningFlash = Mathf.MoveTowards(lightningFlash, 0f, delta * 7f);
            }
        }

        private float GetTwilightFactor()
        {
            float angle = dayClock * 360f;
            float dawnDistance = Mathf.Abs(Mathf.DeltaAngle(angle, 180f));
            float duskDistance = Mathf.Abs(Mathf.DeltaAngle(angle, 0f));
            float dawn = 1f - Mathf.SmoothStep(0f, 34f, dawnDistance);
            float dusk = 1f - Mathf.SmoothStep(0f, 34f, duskDistance);
            return Mathf.Clamp01(Mathf.Max(dawn, dusk));
        }

        private void ApplyDayNight(float delta)
        {
            float sunAngle = dayClock * 360f - 90f;
            sun.transform.rotation = Quaternion.Euler(sunAngle, -30f, 0f);
            float daylight = Mathf.Clamp01(Mathf.Sin(dayClock * Mathf.PI * 2f) * 1.35f + 0.18f);
            float flashMultiplier = 1f + lightningFlash * 7.5f;
            sun.intensity = Mathf.Lerp(0.10f, 1.12f, daylight) * weatherSunMultiplier * flashMultiplier;
            Color baseSunColor = Color.Lerp(new Color(0.48f, 0.56f, 0.72f),
                new Color(1f, 0.91f, 0.76f), daylight);
            Color horizonGold = new Color(1f, 0.58f, 0.32f);
            sun.color = Color.Lerp(baseSunColor, horizonGold, GetTwilightFactor() * 0.58f);
            Color ambient = Color.Lerp(
                new Color(0.12f, 0.16f, 0.22f),
                new Color(0.39f, 0.42f, 0.36f), daylight);
            RenderSettings.ambientLight = Color.Lerp(ambient, new Color(0.82f, 0.88f, 1f), lightningFlash * 0.85f);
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
                case WeatherState.Thunderstorm:
                    targetFogDensity = 0.00135f;
                    targetFogColor = new Color(0.25f, 0.30f, 0.35f);
                    targetWindStrength = 0.95f;
                    targetWeatherSunMultiplier = 0.42f;
                    targetRainRate = 390f;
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

            // Regional modifiers are applied to the weather baseline, never accumulated.
            switch (climateRegion)
            {
                case ClimateRegion.EastRainforest:
                    targetFogDensity *= 1.28f;
                    targetFogColor = Color.Lerp(targetFogColor, new Color(0.34f, 0.43f, 0.39f), 0.28f);
                    targetWindStrength *= 0.82f;
                    targetRainRate *= 1.22f;
                    break;
                case ClimateRegion.SouthernDrylands:
                    targetFogDensity *= 0.52f;
                    targetFogColor = Color.Lerp(targetFogColor, new Color(0.68f, 0.48f, 0.30f), 0.42f);
                    targetWindStrength *= 1.18f;
                    targetRainRate *= 0.18f;
                    break;
                case ClimateRegion.Coastal:
                    targetFogDensity *= 1.12f;
                    targetFogColor = Color.Lerp(targetFogColor, new Color(0.43f, 0.56f, 0.61f), 0.34f);
                    targetWindStrength *= 1.28f;
                    targetRainRate *= 0.88f;
                    break;
                default:
                    break;
            }
            targetFogDensity = Mathf.Clamp(targetFogDensity, 0.00025f, 0.0022f);
            targetWindStrength = Mathf.Clamp(targetWindStrength, 0.05f, 1.25f);
            targetRainRate = Mathf.Clamp(targetRainRate, 0f, 420f);
        }

        private void OnDisable()
        {
            if (rain != null && rain.isPlaying)
                rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
