// Moves the sun and changes light, sky and haze over a 25 min day + 6 min night.
// T45: hour-keyed warm palette (dawn, golden morning, noon, dusk, blue night), skybox colours,
// distance haze and ambient follow the game clock. Night is blue, never black.
using UnityEngine;

namespace DuneGlider.World
{
    public class DayNightCycle : MonoBehaviour
    {
        public Light sun;
        public float realSeconds = 107.14f; // real s since 06:00; 107.14 = game opens at 07:00

        // Common hour keys (0, 6, 18.5, 21 and 24 are the important ones).
        static readonly float[] H = { 0f, 5f, 6f, 7f, 9f, 12f, 15f, 17.5f, 18.5f, 19.25f, 20f, 21f, 24f };

        // NOTE on _SkyTint: Unity's procedural sky uses the tint inverted to pick scattering
        // wavelengths, so values far from 0.5 (like 0.9 blue) scatter blue out and turn the sky
        // yellow-green. Keep tints near 0.45-0.58 and carry mood in exposure/atmosphere/fog.
        static readonly Color[] SunColor =
        {
            new Color(0.55f, 0.66f, 1.00f), new Color(0.55f, 0.66f, 1.00f),
            new Color(1.00f, 0.56f, 0.40f), new Color(1.00f, 0.76f, 0.52f),
            new Color(1.00f, 0.88f, 0.72f), new Color(1.00f, 0.95f, 0.88f),
            new Color(1.00f, 0.90f, 0.78f), new Color(1.00f, 0.76f, 0.50f),
            new Color(1.00f, 0.54f, 0.34f), new Color(0.68f, 0.52f, 0.74f),
            new Color(0.55f, 0.66f, 1.00f), new Color(0.55f, 0.66f, 1.00f),
            new Color(0.55f, 0.66f, 1.00f)
        };
        static readonly float[] SunIntensity =
            { 0.55f, 0.55f, 0.70f, 1.10f, 1.40f, 1.65f, 1.55f, 1.20f, 0.85f, 0.60f, 0.55f, 0.55f, 0.55f };

        // T45 sky colours tuned so Rayleigh scattering stays blue instead of turning
        // yellow-green at low angles (strong blue tints over-scatter and crush blue at the horizon).
        static readonly Color[] SkyTint =
        {
            new Color(0.44f, 0.48f, 0.56f), new Color(0.44f, 0.48f, 0.56f),
            new Color(0.70f, 0.54f, 0.46f), new Color(0.58f, 0.57f, 0.54f),
            new Color(0.55f, 0.53f, 0.50f), new Color(0.47f, 0.49f, 0.53f),
            new Color(0.50f, 0.52f, 0.54f), new Color(0.90f, 0.50f, 0.40f),
            new Color(0.98f, 0.45f, 0.36f), new Color(0.80f, 0.43f, 0.50f),
            new Color(0.52f, 0.48f, 0.56f), new Color(0.44f, 0.48f, 0.56f),
            new Color(0.44f, 0.48f, 0.56f)
        };
        static readonly Color[] SkyGround =
        {
            new Color(0.15f, 0.18f, 0.30f), new Color(0.15f, 0.18f, 0.30f),
            new Color(0.55f, 0.38f, 0.32f), new Color(0.66f, 0.50f, 0.36f),
            new Color(0.68f, 0.54f, 0.39f), new Color(0.68f, 0.56f, 0.42f),
            new Color(0.68f, 0.54f, 0.40f), new Color(0.66f, 0.49f, 0.34f),
            new Color(0.62f, 0.42f, 0.28f), new Color(0.42f, 0.30f, 0.36f),
            new Color(0.20f, 0.22f, 0.36f), new Color(0.16f, 0.20f, 0.34f),
            new Color(0.15f, 0.18f, 0.30f)
        };
        static readonly float[] SkyExposure =
            { 0.50f, 0.50f, 0.45f, 0.70f, 1.15f, 1.35f, 1.15f, 0.70f, 0.50f, 0.44f, 0.48f, 0.50f, 0.50f };
        static readonly float[] Atmosphere =
            { 0.70f, 0.70f, 1.15f, 1.12f, 1.05f, 1.05f, 1.08f, 1.20f, 1.30f, 1.25f, 0.95f, 0.70f, 0.70f };

        static readonly Color[] FogColor =
        {
            new Color(0.10f, 0.14f, 0.28f), new Color(0.11f, 0.15f, 0.30f),
            new Color(0.72f, 0.50f, 0.42f), new Color(0.86f, 0.74f, 0.60f),
            new Color(0.86f, 0.80f, 0.68f), new Color(0.86f, 0.82f, 0.72f),
            new Color(0.86f, 0.79f, 0.66f), new Color(0.84f, 0.68f, 0.50f),
            new Color(0.80f, 0.48f, 0.34f), new Color(0.40f, 0.32f, 0.46f),
            new Color(0.16f, 0.20f, 0.38f), new Color(0.10f, 0.14f, 0.28f),
            new Color(0.10f, 0.14f, 0.28f)
        };
        static readonly float[] FogDensity =
            { 0.0032f, 0.0032f, 0.0030f, 0.0026f, 0.0022f, 0.0020f, 0.0022f, 0.0026f, 0.0029f, 0.0031f, 0.0032f, 0.0032f, 0.0032f };

        static readonly Color[] AmbientSky =
        {
            new Color(0.30f, 0.38f, 0.62f), new Color(0.30f, 0.38f, 0.62f),
            new Color(0.54f, 0.44f, 0.50f), new Color(0.60f, 0.65f, 0.78f),
            new Color(0.61f, 0.68f, 0.82f), new Color(0.63f, 0.70f, 0.84f),
            new Color(0.62f, 0.68f, 0.82f), new Color(0.62f, 0.58f, 0.66f),
            new Color(0.58f, 0.44f, 0.48f), new Color(0.36f, 0.32f, 0.50f),
            new Color(0.30f, 0.38f, 0.62f), new Color(0.30f, 0.38f, 0.62f),
            new Color(0.30f, 0.38f, 0.62f)
        };
        static readonly Color[] AmbientEquator =
        {
            new Color(0.22f, 0.28f, 0.46f), new Color(0.22f, 0.28f, 0.46f),
            new Color(0.52f, 0.38f, 0.34f), new Color(0.68f, 0.60f, 0.50f),
            new Color(0.76f, 0.68f, 0.55f), new Color(0.78f, 0.70f, 0.57f),
            new Color(0.76f, 0.67f, 0.54f), new Color(0.74f, 0.58f, 0.44f),
            new Color(0.64f, 0.38f, 0.28f), new Color(0.34f, 0.28f, 0.38f),
            new Color(0.22f, 0.28f, 0.46f), new Color(0.22f, 0.28f, 0.46f),
            new Color(0.22f, 0.28f, 0.46f)
        };
        static readonly Color[] AmbientGround =
        {
            new Color(0.14f, 0.18f, 0.30f), new Color(0.14f, 0.18f, 0.30f),
            new Color(0.36f, 0.27f, 0.24f), new Color(0.44f, 0.37f, 0.30f),
            new Color(0.47f, 0.39f, 0.30f), new Color(0.48f, 0.40f, 0.31f),
            new Color(0.47f, 0.39f, 0.30f), new Color(0.45f, 0.35f, 0.26f),
            new Color(0.38f, 0.25f, 0.20f), new Color(0.22f, 0.19f, 0.26f),
            new Color(0.14f, 0.18f, 0.30f), new Color(0.14f, 0.18f, 0.30f),
            new Color(0.14f, 0.18f, 0.30f)
        };

        public static float Storm;          // T74: 0 clear, 1 full sandstorm (set by TripEvents)

        public float TimeOfDay01 { get; private set; }
        public float Hour => DayClock.HourAt(realSeconds);

        void Start() { TimeOfDay01 = DayClock.HourAt(realSeconds) / 24f; Apply(); }

        void Update()
        {
            realSeconds += Time.deltaTime;
            TimeOfDay01 = DayClock.HourAt(realSeconds) / 24f;
            Apply();
        }

        // Jump the game clock forward (used by death time cost later). Clock never pauses.
        public void SkipRealSeconds(float s)
        {
            realSeconds += s;
            TimeOfDay01 = DayClock.HourAt(realSeconds) / 24f;
        }

        static float Key(float hour, float[] values)
        {
            hour = Mathf.Repeat(hour, 24f);
            for (int i = 0; i < H.Length - 1; i++)
            {
                if (hour <= H[i + 1])
                {
                    float t = Mathf.InverseLerp(H[i], H[i + 1], hour);
                    return Mathf.Lerp(values[i], values[i + 1], t);
                }
            }
            return values[values.Length - 1];
        }

        static Color Key(float hour, Color[] values)
        {
            hour = Mathf.Repeat(hour, 24f);
            for (int i = 0; i < H.Length - 1; i++)
            {
                if (hour <= H[i + 1])
                {
                    float t = Mathf.InverseLerp(H[i], H[i + 1], hour);
                    return Color.Lerp(values[i], values[i + 1], t);
                }
            }
            return values[values.Length - 1];
        }

        void Apply()
        {
            float hour = Hour;
            float time01 = hour / 24f;
            float pitch = SunMath.SunPitch(time01);

            // Dusk afterglow: while the sun is just below the horizon the same light stays low and warm.
            // Deep night: it becomes a cool moon coming from above.
            float moonBlend = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-12f, -28f, pitch));
            float sunPitch = Mathf.Max(5f, pitch);
            float moonPitch = Mathf.Max(50f, -pitch)   /* T77: a low moon made the night horizon green */;
            float lightPitch = Mathf.Lerp(sunPitch, moonPitch, moonBlend);

            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(lightPitch, time01 * 360f - 140f, 0f);
                sun.color = Key(hour, SunColor);
                sun.intensity = Key(hour, SunIntensity);
            }

            RenderSettings.fog = true;
            RenderSettings.fogColor = Key(hour, FogColor);
            RenderSettings.fogDensity = Key(hour, FogDensity) * (1f + 16f * Storm);
            if (Storm > 0f) RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, RenderSettings.fogColor * new Color(0.92f, 0.76f, 0.56f), Storm);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Key(hour, AmbientSky);
            RenderSettings.ambientEquatorColor = Key(hour, AmbientEquator);
            RenderSettings.ambientGroundColor = Key(hour, AmbientGround);

            var sky = RenderSettings.skybox;
            if (sky != null && sky.HasProperty("_SkyTint"))
            {
                sky.SetColor("_SkyTint", Key(hour, SkyTint));
                // T76: below the horizon the sky has the haze colour, so the edge of the world is not a brown wall.
                sky.SetColor("_GroundColor", Color.Lerp(Key(hour, SkyGround), RenderSettings.fogColor, 0.85f));
                sky.SetFloat("_Exposure", Key(hour, SkyExposure));
                sky.SetFloat("_AtmosphereThickness", Key(hour, Atmosphere));
            }
        }
    }
}
