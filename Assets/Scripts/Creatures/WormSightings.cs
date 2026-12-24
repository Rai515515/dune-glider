// T74: makes the worm something you see. Far away: a moving ridge of sand and sometimes a leap out of the desert.
// When it hunts you, the ridge follows you and comes closer as its alert rises.
using DuneGlider.CameraRig;
using DuneGlider.Player;
using DuneGlider.Sound;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Creatures
{
    [RequireComponent(typeof(BurrowerAI))]
    public class WormSightings : MonoBehaviour
    {
        public float seenWithin = 480f;        // m from the middle of its ground
        public float minWait = 25f;            // s between leaps far away
        public float maxWait = 45f;
        public float runSeconds = 3.5f;        // s the ridge runs before the leap

        BurrowerAI worm;
        Transform player;
        Survival.Health life;
        float wait = 3f, run = -1f, dust, angle;
        bool first = true;
        int lastLevel;
        Vector3 from, to;

        void Start()
        {
            worm = GetComponent<BurrowerAI>();
            var motor = FindAnyObjectByType<PlayerMotor>();
            if (motor == null) { enabled = false; return; }
            player = motor.transform;
            life = motor.GetComponent<Survival.Health>();
        }

        void Update()
        {
            if (worm.strike == null || (life != null && life.IsDead) || DialogueBox.IsOpen) return;
            float dt = Time.deltaTime;
            int level = TerritoryMath.WarningLevel(worm.Alert);
            if (level >= 2 && lastLevel < 2) Warn();
            lastLevel = level;
            if (level >= 2 && !SafeZoneQuery.OnSafeRock(player.position)) { Hunt(dt); return; }
            FarAway(dt);
        }

        void Warn()
        {
            Sfx.Play(Sfx.Roar, 0.35f, 0.7f);
            Toast.Show("The worm hears you! Reach rock, or brake and stay still", 4f);
        }

        // The ridge circles in: about 85 m away at first, 14 m just before the end.
        void Hunt(float dt)
        {
            run = -1f;
            wait = Mathf.Max(wait, 20f);
            float near = Mathf.InverseLerp(0.4f, 1f, worm.Alert);
            float radius = Mathf.Lerp(85f, 14f, near);
            angle += dt * Mathf.Lerp(0.35f, 1.3f, near);
            var view = Camera.main;
            float front = view != null ? Mathf.Atan2(view.transform.forward.x, view.transform.forward.z) : 0f;
            // It swings from one side of your view to the other, so you see it coming.
            float a = front + Mathf.Sin(angle) * Mathf.Lerp(0.9f, 2.4f, near);
            Ridge(OnSand(player.position + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * radius), dt);
        }

        void FarAway(float dt)
        {
            if (run >= 0f)
            {
                run += dt;
                Ridge(OnSand(Vector3.Lerp(from, to, run / runSeconds)), dt);
                if (run < runSeconds) return;
                run = -1f;
                Vector3 way = to - from;
                worm.strike.Strike(OnSand(to), Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                worm.Spray(to, 50);
                float metres = Vector3.Distance(to, player.position);
                ThirdPersonCamera.Shake = Mathf.Max(ThirdPersonCamera.Shake, Mathf.Lerp(0.8f, 0.2f, metres / 250f));
                Sfx.Play(Sfx.Roar, Mathf.Lerp(0.8f, 0.3f, metres / 250f));
                if (first) Toast.Show("Worm ground. Only rock is safe", 4.5f);
                first = false;
                return;
            }
            var here = new Vector2(player.position.x, player.position.z);
            if (Vector2.Distance(here, worm.TerritoryCenter) > seenWithin ||
                Vector2.Distance(here, CityLayout.Center) < CityLayout.WallRadius + 25f ||
                player.position.y < OnSand(player.position).y - 5f) return;
            wait -= dt;
            if (wait > 0f || worm.strike.Busy) return;
            if (PickPlace()) wait = Random.Range(minWait, maxWait);
            else wait = 2f;
        }

        // For the automatic test only.
        public void ShowNow() { wait = 0f; }

        // In front of the camera, 60 to 115 m away, never on a safe place.
        bool PickPlace()
        {
            var view = Camera.main;
            if (view == null) return false;
            Vector3 ahead = view.transform.forward;
            ahead.y = 0f;
            for (int i = 0; i < 24; i++)
            {
                Vector3 dir = Quaternion.Euler(0f, Random.Range(-32f, 32f), 0f) * ahead.normalized;
                to = OnSand(player.position + dir * Random.Range(60f, 115f));
                if (SafeZoneQuery.OnSafeRock(to) || Hidden(view.transform.position, to + Vector3.up * 8f)) continue;
                Vector3 side = Vector3.Cross(Vector3.up, dir) * (Random.value < 0.5f ? -1f : 1f);
                from = OnSand(to + side * 65f);
                run = 0f;
                Debug.Log("[Worm] sighting " + Vector3.Distance(to, player.position).ToString("0") + " m away");
                return true;
            }
            return false;
        }

        static bool Hidden(Vector3 eye, Vector3 spot)
        {
            return Physics.Linecast(eye, spot, ~0, QueryTriggerInteraction.Ignore);
        }

        void Ridge(Vector3 at, float dt)
        {
            worm.strike.Travel(at);
            dust -= dt;
            if (dust > 0f) return;
            dust = 0.12f;
            worm.Spray(at, 5);
        }

        static Vector3 OnSand(Vector3 p)
        {
            var land = Terrain.activeTerrain;
            if (land != null) p.y = land.SampleHeight(p) + land.transform.position.y;
            return p;
        }
    }
}
