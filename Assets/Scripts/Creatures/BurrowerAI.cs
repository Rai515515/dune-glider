// The Burrower: a hidden territory under the basin. Alert rises on sand (faster with noise and
// cargo, faster at night) and falls outside or on safe ground. Four warnings build up;
// at full alert there are 3 seconds to reach rock, then the worm bursts up and kills.
using System.Collections.Generic;
using DuneGlider.CameraRig;
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Creatures
{
    public class BurrowerAI : MonoBehaviour
    {
        public Vector2 territoryCenter = new Vector2(850f, 850f);
        public float territoryRadius = 220f;      // m
        public float driftSpeed = 0.5f;           // m/s
        public float finalWarningSeconds = 3f;    // s to reach rock at alert 1

        // All built locally in SliceSceneBuilder; every one is optional (null-safe).
        public Transform sandPatches;             // ~40 flat dark-sand quads moving with the territory
        public ParticleSystem birds;              // small dark quads lifting off ahead of the player
        public ParticleSystem spray;              // dust bursts circling toward the player
        public Transform burstColumn;             // tall sand column placeholder for the worm strike

        public WormStrike strike;                 // T53: real worm model, sand burst and ridge
        public BirdFlock flock;                   // T53: real birds instead of the dark quads

        PlayerInputReader input;
        PlayerMotor motor;
        SlideController slide;
        Health health;
        CourierState courier;
        DayNightCycle dayNight;

        Vector2 driftDir = new Vector2(1f, 0.35f);
        readonly List<Rect> safeZones = new List<Rect>();
        Rect driftBounds;

        float alert;
        float finalTimer;
        float birdsTimer;
        float sprayTimer;
        float finalSprayTimer;
        float sprayAngle;
        float sprayRadius = 24f;
        float sandRefresh;
        float rumbleTarget;

        float burstTimer;
        Vector3 burstPoint;

        AudioSource rumble;

        public float Alert => alert;
        public Vector2 TerritoryCenter => territoryCenter;

        void Start()
        {
            input = FindAnyObjectByType<PlayerInputReader>();
            if (input != null)
            {
                motor = input.GetComponent<PlayerMotor>();
                slide = input.GetComponent<SlideController>();
                health = input.GetComponent<Health>();
            }
            courier = FindAnyObjectByType<CourierState>();
            dayNight = FindAnyObjectByType<DayNightCycle>();

            // The centre roams inside the basin around (850, 850).
            // T74: at most 110 m, so the direct road always leads through its ground.
            driftBounds = new Rect(territoryCenter.x - 110f, territoryCenter.y - 110f, 220f, 220f);

            foreach (var zone in FindObjectsByType<SafeZone>(FindObjectsSortMode.None))
            {
                var box = zone.GetComponent<BoxCollider>();
                if (box == null || !box.isTrigger) continue;
                Vector3 c = zone.transform.position + box.center;
                Vector3 s = box.size;
                if (s.x < 20f) continue;   // T74: small rock islands lie inside its ground
                safeZones.Add(new Rect(c.x - s.x * 0.5f, c.z - s.z * 0.5f, s.x, s.z));
            }

            if (sandPatches != null)
                sandPatches.position = new Vector3(territoryCenter.x, 0f, territoryCenter.y);
            if (birds != null) birds.Play();
            if (spray != null) spray.Play();
            if (burstColumn != null) burstColumn.gameObject.SetActive(false);
            SetupRumble();
            gameObject.AddComponent<ThreatSense>().worm = this;    // P4
        }

        static float Ground(Vector3 p)
        {
            var t = Terrain.activeTerrain;
            return t == null ? 0f : t.SampleHeight(p) + t.transform.position.y;
        }

        // Wakes at a checkpoint: alert drops to zero and the final warning is cancelled.
        public void Calm()
        {
            alert = 0f;
            finalTimer = 0f;
            rumbleTarget = 0f;
            if (rumble != null) rumble.volume = 0f;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            UpdateBurst(dt);
            if (input == null || health == null || health.IsDead)
            {
                FadeRumble(dt, 0f);
                return;
            }

            UpdateTerritoryDrift(dt);
            UpdateSandHeights(dt);

            Vector3 player = input.transform.position;
            Vector2 flat = new Vector2(player.x, player.z);
            bool onSafe = SafeZoneQuery.OnSafeRock(player);
            // T66/T67: only the powder draws worms; the sealed case and quiet wraps help.
            float pull = courier != null && courier.HasCargo
                ? courier.CurrentJob.wormPull * ItemBook.CargoScale(courier.Data) : 0f;
            bool sliding = slide != null && slide.IsSliding;
            float speed = sliding ? slide.SlideSpeed : (motor != null ? motor.CurrentSpeed : 0f);
            float noise = (sliding ? slide.Noise : WormMath.PlayerNoise(false, input.SprintHeld, speed)) *
                (courier != null ? ItemBook.NoiseScale(courier.Data) : 1f) * (1f - 0.6f * DayNightCycle.Storm);
            float depth = TerritoryMath.Depth01(flat, territoryCenter, territoryRadius);

            // Night makes the alert rise 1.5x faster.
            float hour = dayNight != null ? dayNight.Hour : 12f;
            float gain = DayClock.IsNight(hour) ? 1.5f : 1f;

            if (finalTimer <= 0f)
            {
                float before = alert;
                alert = TerritoryMath.AlertStep(alert, noise, pull, depth, onSafe, dt);
                if (gain > 1f && alert > before)
                    alert = Mathf.Clamp01(before + (alert - before) * gain);
            }
            else
            {
                alert = 1f;
            }

            int level = TerritoryMath.WarningLevel(alert);
            UpdateWarnings(level, player, onSafe, dt);

            if (alert >= 1f && finalTimer <= 0f)
            {
                finalTimer = finalWarningSeconds;
                finalSprayTimer = 0f;
            }

            if (finalTimer > 0f)
            {
                finalTimer -= dt;
                ThirdPersonCamera.Shake = Mathf.Max(ThirdPersonCamera.Shake, 1.1f);
                rumbleTarget = 1f;
                finalSprayTimer -= dt;
                if (finalSprayTimer <= 0f)
                {
                    finalSprayTimer = 0.2f;
                    SprayAt(player.x, player.z, 12);
                }
                if (depth <= 0f && !onSafe)
                {
                    Calm();                     // T74: out of its ground just in time
                    alert = 0.5f;
                    Toast.Show("You are out of its ground!", 3f);
                    return;
                }
                if (finalTimer <= 0f)
                {
                    finalTimer = 0f;
                    if (onSafe) Toast.Show("Safe on rock", 2.5f);
                    if (!onSafe)
                    {
                        Burst(player);
                        health.Kill();
                    }
                    Calm();
                }
            }
        }

        void UpdateTerritoryDrift(float dt)
        {
            Vector2 next = TerritoryMath.Drift(territoryCenter, ref driftDir, driftSpeed, dt, driftBounds, 0f);

            // Never enter a SafeZone area: turn around before the edge.
            for (int i = 0; i < safeZones.Count; i++)
            {
                Rect r = safeZones[i];
                const float margin = 10f;
                if (next.x > r.xMin - margin && next.x < r.xMax + margin &&
                    next.y > r.yMin - margin && next.y < r.yMax + margin)
                {
                    if (territoryCenter.x <= r.xMin || territoryCenter.x >= r.xMax)
                        driftDir.x = -driftDir.x;
                    if (territoryCenter.y <= r.yMin || territoryCenter.y >= r.yMax)
                        driftDir.y = -driftDir.y;
                    if (Mathf.Abs(driftDir.x) < 0.01f && Mathf.Abs(driftDir.y) < 0.01f)
                        driftDir = new Vector2(1f, 1f);
                    next = territoryCenter;
                    break;
                }
            }

            territoryCenter = next;
            if (sandPatches != null)
                sandPatches.position = new Vector3(territoryCenter.x, 0f, territoryCenter.y);
        }

        void UpdateSandHeights(float dt)
        {
            if (sandPatches == null) return;
            sandRefresh -= dt;
            if (sandRefresh > 0f) return;
            sandRefresh = 0.4f;
            for (int i = 0; i < sandPatches.childCount; i++)
            {
                var child = sandPatches.GetChild(i);
                Vector3 p = child.position;
                p.y = Ground(p) + 0.07f;
                child.position = p;
            }
        }

        void UpdateWarnings(int level, Vector3 player, bool onSafe, float dt)
        {
            // 1. Sand patches are always visible (a clue).

            // 2. Rumble: low audio + camera shake.
            if (level >= 2)
            {
                float strength = level == 2 ? 0.3f : level == 3 ? 0.55f : 0.85f;
                ThirdPersonCamera.Shake = Mathf.Max(ThirdPersonCamera.Shake, strength * alert);
                rumbleTarget = Mathf.Clamp01((alert - 0.35f) / 0.65f) * 0.6f;
            }
            else
            {
                rumbleTarget = 0f;
            }
            FadeRumble(dt, onSafe ? 0f : rumbleTarget);

            // 3. Birds lift off 30-60 m ahead of the player.
            if (level >= 3 && (birds != null || flock != null))
            {
                birdsTimer -= dt;
                if (birdsTimer <= 0f)
                {
                    birdsTimer = 0.8f;
                    Vector3 forward = input.transform.forward;
                    forward.y = 0f;
                    if (forward.sqrMagnitude < 0.01f)
                    {
                        forward = new Vector3(territoryCenter.x - player.x, 0f, territoryCenter.y - player.z);
                        if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
                    }
                    forward.Normalize();
                    Vector3 ahead = player + forward * Random.Range(30f, 60f) +
                        Vector3.Cross(Vector3.up, forward) * Random.Range(-14f, 14f);
                    ahead.y = Ground(ahead) + 0.4f;
                    if (flock != null) flock.Launch(ahead);
                    else
                    {
                        birds.transform.position = ahead;
                        birds.Emit(Random.Range(14, 24));
                    }
                }
            }

            // 4. Spray: dust bursts along a hidden path circling toward the player.
            if (level >= 4)
            {
                sprayTimer -= dt;
                if (sprayTimer <= 0f)
                {
                    sprayTimer = 0.28f;
                    sprayAngle += 0.55f;
                    sprayRadius = Mathf.Max(4f, sprayRadius - 6f);
                    if (sprayRadius <= 4.5f) sprayRadius = 24f;
                    float x = player.x + Mathf.Cos(sprayAngle) * sprayRadius;
                    float z = player.z + Mathf.Sin(sprayAngle) * sprayRadius;
                    SprayAt(x, z, 14);
                }
            }
            else
            {
                sprayTimer = 0f;
            }
        }

        public void Spray(Vector3 at, int count) { SprayAt(at.x, at.z, count); }

        void SprayAt(float x, float z, int count)
        {
            if (spray == null) return;
            float y = Ground(new Vector3(x, 0f, z)) + 0.2f;
            spray.transform.position = new Vector3(x, y, z);
            spray.Emit(count);
        }

        void Burst(Vector3 player)
        {
            float ground = Ground(player);
            float yaw = input != null ? input.transform.eulerAngles.y : 0f;
            if (strike != null && strike.Strike(new Vector3(player.x, ground, player.z), yaw))
            {
                SprayAt(player.x, player.z, 60);
                var respawn = input != null ? input.GetComponent<RespawnManager>() : null;
                if (respawn != null) respawn.ShowDeathFor(strike.TotalSeconds - 0.8f);
                ThirdPersonCamera.Shake = Mathf.Max(ThirdPersonCamera.Shake, 1.6f);
                return;
            }
            if (burstColumn == null) return;
            burstPoint = new Vector3(player.x, ground, player.z);
            burstTimer = 0.0001f;
            burstColumn.position = burstPoint + Vector3.up * 0.05f;
            burstColumn.localScale = new Vector3(2.6f, 0.1f, 2.6f);
            burstColumn.gameObject.SetActive(true);
            SprayAt(player.x, player.z, 30);
            ThirdPersonCamera.Shake = Mathf.Max(ThirdPersonCamera.Shake, 1.6f);
        }

        void UpdateBurst(float dt)
        {
            if (burstTimer <= 0f) return;
            burstTimer += dt;
            float t = Mathf.Clamp01(burstTimer / 0.6f);
            if (burstColumn != null)
            {
                float h = Mathf.Lerp(0.1f, 11f, t);
                float w = Mathf.Lerp(2.6f, 1.8f, t);
                burstColumn.localScale = new Vector3(w, h, w);
                burstColumn.position = burstPoint + Vector3.up * (h * 0.5f);
            }
            if (burstTimer >= 1.2f)
            {
                burstTimer = 0f;
                if (burstColumn != null) burstColumn.gameObject.SetActive(false);
            }
        }

        void SetupRumble()
        {
            rumble = gameObject.AddComponent<AudioSource>();
            rumble.loop = true;
            rumble.playOnAwake = false;
            rumble.spatialBlend = 0f;
            rumble.volume = 0f;

            const int rate = 22050;
            const int samples = rate * 2;
            var clip = AudioClip.Create("WormRumble", samples, 1, rate, false);
            var data = new float[samples];
            var rng = new System.Random(777);
            float phase = 0f;
            float low = 0f;
            for (int i = 0; i < samples; i++)
            {
                phase += 2f * Mathf.PI * 40f / rate;
                if (phase > Mathf.PI * 2f) phase -= Mathf.PI * 2f;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                low += (noise - low) * 0.02f;
                data[i] = Mathf.Sin(phase) * 0.45f + low * 1.1f;
            }
            clip.SetData(data, 0);
            rumble.clip = clip;
            rumble.Play();
        }

        void FadeRumble(float dt, float target)
        {
            if (rumble == null) return;
            if (!rumble.isPlaying && target > 0f) rumble.Play();
            rumble.volume = Mathf.MoveTowards(rumble.volume, target, dt * 0.9f);
        }
    }
}
