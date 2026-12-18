// Moves the sun and changes light and haze over a 25 min day + 6 min night. Night is blue, never black.
using UnityEngine;

namespace DuneGlider.World
{
    public class DayNightCycle : MonoBehaviour
    {
        public Light sun;
        public float realSeconds = 107.14f; // real s since 06:00; 107.14 = game opens at 07:00

        static readonly Color Moon = new Color(0.45f, 0.55f, 0.9f);
        static readonly Color Golden = new Color(1f, 0.62f, 0.32f);
        static readonly Color Noon = new Color(1f, 0.92f, 0.8f);
        static readonly Color NightFog = new Color(0.12f, 0.16f, 0.27f);
        static readonly Color DayFog = new Color(0.86f, 0.74f, 0.58f);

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

        void Apply()
        {
            if (sun == null) return;
            float pitch = SunMath.SunPitch(TimeOfDay01);
            float day = SunMath.DayFactor(TimeOfDay01);
            bool night = pitch < -3f;

            // At night the same light acts as the moon, coming from above.
            float lightPitch = night ? Mathf.Max(20f, -pitch) : Mathf.Max(3f, pitch);
            sun.transform.rotation = Quaternion.Euler(lightPitch, TimeOfDay01 * 360f - 140f, 0f);

            Color dayColor = Color.Lerp(Golden, Noon, Mathf.InverseLerp(5f, 40f, pitch));
            sun.color = Color.Lerp(Moon, dayColor, day);
            sun.intensity = night ? 0.25f : Mathf.Lerp(0.25f, 1.6f, day);

            Color dusk = Color.Lerp(DayFog, Golden, 1f - Mathf.InverseLerp(5f, 30f, pitch));
            RenderSettings.fogColor = Color.Lerp(NightFog, dusk, day);
            RenderSettings.ambientSkyColor = Color.Lerp(new Color(0.22f, 0.27f, 0.45f),
                new Color(0.62f, 0.66f, 0.75f), day);
            RenderSettings.ambientEquatorColor = Color.Lerp(new Color(0.16f, 0.18f, 0.28f),
                new Color(0.78f, 0.66f, 0.52f), day);
            RenderSettings.ambientGroundColor = Color.Lerp(new Color(0.08f, 0.08f, 0.12f),
                new Color(0.45f, 0.36f, 0.27f), day);
        }
    }
}
