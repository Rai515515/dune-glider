// T74: gives every ride something to meet: coin trails, lost parcels, wind gates, dust devils and sandstorms.
// Things appear 150 m ahead of the board every 150 to 260 m and vanish behind it.
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Sound;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    public class TripEvents : MonoBehaviour
    {
        // Built by TripBuilder; hidden templates that are copied.
        public GameObject parcel, coin, pole;
        public Material dust;
        public float ahead = 150f;              // m in front of the board
        public float minGap = 150f, maxGap = 260f;   // m ridden between two things
        public float stormSeconds = 38f;

        class Thing
        {
            public TripMath.Kind kind;
            public GameObject go;
            public Vector3 side;
            public bool used;
        }

        readonly List<Thing> things = new List<Thing>();
        SlideController slide;
        CourierState courier;
        DayNightCycle clock;
        ParticleSystem stormDust;
        TripMath.Kind last = TripMath.Kind.Storm;
        float ridden, gap = 90f, storm = -1f, lastStorm = -999f, payAt;
        int purse, chain, forced = -1;
        Vector3 before;

        void Start()
        {
            DayNightCycle.Storm = 0f;
            var player = FindAnyObjectByType<SlideController>();
            if (player == null) { enabled = false; return; }
            slide = player;
            courier = player.GetComponent<CourierState>();
            clock = FindAnyObjectByType<DayNightCycle>();
            before = player.transform.position;
            slide.Landed += OnLanded;
        }

        void OnLanded(float air, int flips, bool clean)
        {
            if (!clean) Toast.Show("Rough landing", 1.4f);
            else if (flips > 1) Toast.Show(flips + " BACKFLIPS!  Extra speed", 2f);
            else if (flips == 1) Toast.Show("BACKFLIP!  Extra speed", 1.8f);
            if (flips > 0) Sfx.Play(Sfx.Good, 0.35f, 1.2f);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            Vector3 here = slide.transform.position;
            Vector3 step = here - before;
            before = here;
            step.y = 0f;
            if (slide.IsSliding && !slide.InCity && step.magnitude < 30f)
            {
                ridden += step.magnitude;
                if (ridden > gap) Next(here, slide.transform.forward);
            }
            UpdateStorm(dt, here);
            for (int i = things.Count - 1; i >= 0; i--)
            {
                var t = things[i];
                Animate(t, dt);
                Vector3 off = t.go.transform.position - here;
                float far = new Vector2(off.x, off.z).magnitude;
                if (!t.used && Mathf.Abs(off.y) < 6f) Touch(t, far, here);
                bool behind = far > 70f && Vector3.Dot(off, slide.transform.forward) < 0f;
                if (!t.used && !behind && far < 330f) continue;
                Destroy(t.go);
                things.RemoveAt(i);
            }
            if (purse > 0 && Time.time > payAt)
            {
                courier.Earn(purse);
                Toast.Show("+" + purse + " coins", 2f);
                purse = chain = 0;
            }
        }

        // For the automatic test only.
        public void ForceNext(string kind)
        {
            forced = (int)(TripMath.Kind)System.Enum.Parse(typeof(TripMath.Kind), kind);
            Next(slide.transform.position, slide.transform.forward);
        }

        void Next(Vector3 here, Vector3 way)
        {
            ridden = 0f;
            var kind = TripMath.Pick(Random.value, last, Time.time - lastStorm > 240f && Time.time > 150f);
            if (forced >= 0) kind = (TripMath.Kind)forced;
            forced = -1;
            if (kind == TripMath.Kind.Storm)
            {
                storm = 0f;
                lastStorm = Time.time;
                Toast.Show("Sandstorm! Hard to see, but the worm hears less", 5f);
            }
            else
            {
                Vector3 side = Vector3.Cross(Vector3.up, way).normalized;
                Vector3 at = here + way * ahead + side * Random.Range(-10f, 10f);
                if (!Free(at)) { gap = 35f; return; }
                Spawn(kind, at, way, side);
            }
            last = kind;
            gap = Random.Range(minGap, maxGap);
        }

        static bool Free(Vector3 at)
        {
            var land = Terrain.activeTerrain;
            if (land == null) return false;
            Vector3 p = at - land.transform.position, size = land.terrainData.size;
            if (p.x < 60f || p.z < 60f || p.x > size.x - 60f || p.z > size.z - 60f) return false;
            if (Vector2.Distance(new Vector2(at.x, at.z), CityLayout.Center) < 135f) return false;
            return !SafeZoneQuery.OnSafeRock(OnSand(at) + Vector3.up);
        }

        void Spawn(TripMath.Kind kind, Vector3 at, Vector3 way, Vector3 side)
        {
            switch (kind)
            {
                case TripMath.Kind.Crate: Add(kind, Copy(parcel, at, Random.value * 360f), side); break;
                case TripMath.Kind.Devil: Add(kind, Whirl(at), side * (Random.value < 0.5f ? 2.5f : -2.5f)); break;
                case TripMath.Kind.Wind:
                {
                    var gate = new GameObject("WindGate");
                    gate.transform.position = OnSand(at);
                    float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
                    Copy(pole, at + side * 5.5f, yaw).transform.SetParent(gate.transform, true);
                    Copy(pole, at - side * 5.5f, yaw + 180f).transform.SetParent(gate.transform, true);
                    Add(kind, gate, side);
                    break;
                }
                default:
                {
                    float bend = Random.Range(-9f, 9f);
                    for (int i = 0; i < 9; i++)
                        Add(kind, Copy(coin, at + way * (i * 7f) + side * (Mathf.Sin(i * 0.4f) * bend), i * 25f), side);
                    break;
                }
            }
        }

        void Add(TripMath.Kind kind, GameObject go, Vector3 side)
        {
            things.Add(new Thing { kind = kind, go = go, side = side });
        }

        static GameObject Copy(GameObject template, Vector3 at, float yaw)
        {
            float lift = template.transform.position.y;   // a template keeps its height above zero
            var go = Instantiate(template, OnSand(at) + Vector3.up * lift,
                Quaternion.Euler(0f, yaw, 0f) * template.transform.rotation);
            go.SetActive(true);
            return go;
        }

        void Animate(Thing t, float dt)
        {
            if (t.kind == TripMath.Kind.Coins) t.go.transform.Rotate(0f, 200f * dt, 0f, Space.World);
            if (t.kind == TripMath.Kind.Devil && !t.used) t.go.transform.position = OnSand(t.go.transform.position + t.side * dt);
        }

        void Touch(Thing t, float far, Vector3 here)
        {
            switch (t.kind)
            {
                case TripMath.Kind.Coins:
                    if (far > 2.6f) return;
                    purse += Night ? 4 : 2;
                    payAt = Time.time + 1.4f;
                    Sfx.Play(Sfx.Coin, 0.4f, 1f + 0.06f * chain++);
                    break;
                case TripMath.Kind.Crate:
                    if (far > 3.6f) return;
                    int found = TripMath.Parcel(Random.value, Night);
                    courier.Earn(found);
                    Toast.Show("Lost parcel: +" + found + " coins", 2.6f);
                    Sfx.Play(Sfx.Good, 0.45f);
                    Puff(t.go.transform.position + Vector3.up, 26);
                    break;
                case TripMath.Kind.Wind:
                    if (!slide.IsSliding || far > 5.6f) return;
                    slide.Push(6f, 5f);
                    slide.Refuel(0.6f);
                    Toast.Show("Tail wind!", 1.8f);
                    Sfx.Play(Sfx.Boost, 0.5f, 1.3f);
                    t.kind = TripMath.Kind.Storm;   // passed: it only stands there now
                    return;
                case TripMath.Kind.Devil:
                    if (!slide.IsSliding || far > 4.6f) return;
                    slide.Lift(14.5f);
                    slide.Refuel(1f);
                    Toast.Show("Dust devil! Time to flip", 2f);
                    Sfx.Play(Sfx.Hop, 0.6f, 0.7f);
                    break;
                default: return;
            }
            t.used = true;
        }

        bool Night => clock != null && DayClock.IsNight(clock.Hour);

        void UpdateStorm(float dt, Vector3 here)
        {
            if (storm < 0f) return;
            storm += dt;
            DayNightCycle.Storm = TripMath.Storm01(storm, stormSeconds);
            if (stormDust == null)
            {
                stormDust = Particles("StormDust", 60f, 1.4f, 0.25f, 0.8f, 420);
                var shape = stormDust.shape;
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.scale = new Vector3(50f, 9f, 50f);
                var speed = stormDust.velocityOverLifetime;
                speed.enabled = true;
                speed.x = 24f; speed.y = 0.5f; speed.z = 9f;
                // Long flying streaks, not round clouds.
                var look = stormDust.GetComponent<ParticleSystemRenderer>();
                look.renderMode = ParticleSystemRenderMode.Stretch;
                look.lengthScale = 5f;
                look.velocityScale = 0.12f;
            }
            stormDust.transform.position = here + new Vector3(-14f, 3f, -4f);
            var emission = stormDust.emission;
            emission.rateOverTime = 300f * DayNightCycle.Storm;
            if (storm < stormSeconds) return;
            storm = -1f;
            DayNightCycle.Storm = 0f;
        }

        // The sky has no fog, so a thin sand-coloured veil covers the whole view.
        void OnGUI()
        {
            if (DayNightCycle.Storm <= 0.01f || Event.current.type != EventType.Repaint) return;
            GUI.depth = 20;
            Color fog = RenderSettings.fogColor;
            GUI.color = new Color(fog.r, fog.g * 0.92f, fog.b * 0.8f, (0.36f + 0.06f * Mathf.Sin(Time.time * 1.7f)) * DayNightCycle.Storm);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        GameObject Whirl(Vector3 at)
        {
            var p = Particles("DustDevil", 55f, 2.4f, 1.4f, 3.4f, 150);
            p.transform.position = OnSand(at);
            var shape = p.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 1.6f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            var v = p.velocityOverLifetime;
            v.enabled = true;
            v.x = 0f; v.y = 5.5f; v.z = 0f;
            v.orbitalX = 0f; v.orbitalY = 5f; v.orbitalZ = 0f;
            v.radial = 0.5f;
            return p.gameObject;
        }

        void Puff(Vector3 at, int count)
        {
            var p = Particles("Puff", 0f, 0.9f, 0.6f, 1.6f, count);
            var main = p.main;
            main.startSpeed = 6f;
            main.loop = false;
            p.transform.position = at;
            p.Emit(count);
            Destroy(p.gameObject, 1.5f);
        }

        ParticleSystem Particles(string name, float rate, float life, float small, float big, int most)
        {
            var go = new GameObject(name);
            var p = go.AddComponent<ParticleSystem>();
            var main = p.main;
            main.startLifetime = life;
            main.startSpeed = 0.3f;
            main.startSize = new ParticleSystem.MinMaxCurve(small, big);
            main.startColor = new Color(0.97f, 0.84f, 0.62f, 0.55f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
            main.maxParticles = most;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = p.emission;
            emission.rateOverTime = rate;
            var fade = p.colorOverLifetime;
            fade.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
            fade.color = g;
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = dust;
            return p;
        }

        static Vector3 OnSand(Vector3 p)
        {
            var land = Terrain.activeTerrain;
            if (land != null) p.y = land.SampleHeight(p) + land.transform.position.y;
            return p;
        }
    }
}
