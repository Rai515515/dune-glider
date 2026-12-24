// T77: a burning campfire: flames in code, and a warm light that flickers at night (or always, indoors).
using UnityEngine;

namespace DuneGlider.World
{
    public class FireGlow : MonoBehaviour
    {
        public Material flame;
        public bool alwaysLit;                 // under the ground there is no day
        public float nearDistance = 70f;       // m: far fires cost nothing

        ParticleSystem fire;
        Light glow;
        DayNightCycle clock;
        float nextCheck;

        void Start()
        {
            clock = FindAnyObjectByType<DayNightCycle>();
            nextCheck = Random.value * 0.4f;
        }

        void Update()
        {
            if (glow != null && glow.enabled)
                glow.intensity = 14f * (0.8f + 0.4f * Mathf.PerlinNoise(Time.time * 5f, 3f));
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + 0.4f;
            var cam = Camera.main;
            bool near = cam != null && (cam.transform.position - transform.position).sqrMagnitude < nearDistance * nearDistance;
            if (near && fire == null) Build();
            if (fire == null) return;
            if (near && !fire.isPlaying) fire.Play();
            else if (!near && fire.isPlaying) fire.Stop();
            glow.enabled = near && (alwaysLit || (clock != null && DayClock.IsNight(clock.Hour)));
        }

        void Build()
        {
            fire = gameObject.AddComponent<ParticleSystem>();
            transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            var main = fire.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.3f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.42f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.80f, 0.42f), new Color(1f, 0.40f, 0.10f));
            main.maxParticles = 50;
            var emission = fire.emission;
            emission.rateOverTime = 38f;
            var shape = fire.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 8f;
            shape.radius = 0.22f;
            var size = fire.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.1f));
            GetComponent<ParticleSystemRenderer>().sharedMaterial = flame;
            glow = new GameObject("Glow").AddComponent<Light>();
            glow.transform.SetParent(transform, false);
            glow.transform.position = transform.position + Vector3.up * 0.9f;
            glow.type = LightType.Point;
            glow.color = new Color(1f, 0.58f, 0.26f);
            glow.range = 13f;
            glow.shadows = LightShadows.None;
            glow.enabled = false;
        }
    }
}
