// T77: a street lamp that is lit at night, and only when the player is near (cheap on a phone).
using UnityEngine;

namespace DuneGlider.World
{
    public class NightLamp : MonoBehaviour
    {
        // The lamp is only lit when the camera is nearer than this (m).
        public float nearDistance = 45f;

        Light lamp;
        DayNightCycle clock;
        float nextCheck;

        void Start()
        {
            clock = FindAnyObjectByType<DayNightCycle>();
            nextCheck = Random.value * 0.5f;
        }

        void Update()
        {
            if (Time.time < nextCheck || clock == null) return;
            nextCheck = Time.time + 0.5f;
            var cam = Camera.main;
            bool on = cam != null && DayClock.IsNight(clock.Hour)
                && (cam.transform.position - transform.position).sqrMagnitude < nearDistance * nearDistance;
            if (on && lamp == null)
            {
                lamp = gameObject.AddComponent<Light>();
                lamp.type = LightType.Point;
                lamp.color = new Color(1f, 0.72f, 0.42f);
                lamp.range = 11f;
                lamp.intensity = 9f;
                lamp.shadows = LightShadows.None;
            }
            if (lamp != null && lamp.enabled != on) lamp.enabled = on;
        }
    }
}
