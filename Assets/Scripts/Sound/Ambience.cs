// P4: each place sounds like itself: the busy city, water at the oasis, insects in the open at night.
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Sound
{
    public class Ambience : MonoBehaviour
    {
        AudioSource town, night, water;
        DayNightCycle clock;
        Transform ears;
        Vector2? pool;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            if (FindAnyObjectByType<Courier.CourierState>() != null) new GameObject("Ambience").AddComponent<Ambience>();
        }

        void Start()
        {
            town = Sfx.Loop(gameObject, Sfx.Town);
            night = Sfx.Loop(gameObject, Sfx.Crickets);
            water = Sfx.Loop(gameObject, Sfx.Water);
            clock = FindAnyObjectByType<DayNightCycle>();
            var oasis = Courier.JobBook.Elder;
            var at = MapPlace.TargetPosition(oasis);
            if (at.HasValue) pool = new Vector2(at.Value.x, at.Value.z);
        }

        void Update()
        {
            if (ears == null) { var cam = Camera.main; if (cam == null) return; ears = cam.transform; }
            var here = new Vector2(ears.position.x, ears.position.z);
            bool dark = clock != null && DayClock.IsNight(clock.Hour);
            float city = 1f - Mathf.InverseLerp(20f, 110f, Vector2.Distance(here, CityLayout.Center));
            float near = pool.HasValue ? 1f - Mathf.InverseLerp(8f, 55f, Vector2.Distance(here, pool.Value)) : 0f;
            bool on = !GameFeel.Plain;
            Fade(town, on ? city * (dark ? 0.12f : 0.4f) : 0f);
            Fade(night, on && dark ? 0.35f * (1f - city) : 0f);
            Fade(water, on ? near * 0.45f : 0f);
        }

        static void Fade(AudioSource s, float to) { s.volume = Mathf.MoveTowards(s.volume, to, Time.deltaTime * 0.4f); }
    }
}
