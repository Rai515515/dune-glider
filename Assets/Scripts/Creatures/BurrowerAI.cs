// The Burrower: hears noise on soft sand, races underground toward you, bursts up.
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Creatures
{
    public class BurrowerAI : MonoBehaviour
    {
        public enum Mood { Dormant, Hunting, Lunge, Cooldown }

        public float huntSpeed = 14f;       // m/s
        public float giveUpOnRock = 8f;     // s
        public float cooldownTime = 30f;    // s
        public float startDistance = 90f;   // m, the dust trail appears this far from you
        public Transform body;              // the part you can see
        public ParticleSystem dust;

        Health health;
        PlayerInputReader input;
        PlayerMotor motor;
        SlideController slide;
        float timer, rockTime;
        Vector3 strikePoint;
        bool struck;

        public Mood State { get; private set; }
        public float Alert { get; private set; }

        void Start()
        {
            input = FindAnyObjectByType<PlayerInputReader>();
            if (input != null)
            {
                motor = input.GetComponent<PlayerMotor>();
                slide = input.GetComponent<SlideController>();
                health = input.GetComponent<Health>();
            }
            Show(false);
        }

        static float Ground(Vector3 p)
        {
            var t = Terrain.activeTerrain;
            return t == null ? 0f : t.SampleHeight(p) + t.transform.position.y;
        }

        static float FlatDistance(Vector3 a, Vector3 b)
        {
            return Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
        }

        void Show(bool visible)
        {
            if (body != null) body.gameObject.SetActive(visible);
            if (dust == null) return;
            if (visible) dust.Play();
            else dust.Stop();
        }

        public void Calm()
        {
            State = Mood.Cooldown;
            timer = cooldownTime;
            Alert = 0f;
            Show(false);
        }

        void Update()
        {
            if (input == null || health == null || health.IsDead) return;
            float dt = Time.deltaTime;
            Vector3 player = input.transform.position;
            bool onRock = SafeZoneQuery.OnSafeRock(player);
            bool sliding = slide != null && slide.IsSliding;
            float speed = sliding ? slide.SlideSpeed : motor.CurrentSpeed;

            if (State == Mood.Dormant)
            {
                // It wanders under the basin, so it is always within earshot on sand.
                float noise = WormMath.PlayerNoise(sliding, input.SprintHeld, speed);
                Alert = WormMath.AlertStep(Alert, noise, onRock, 100f, dt);
                if (Alert > 0.5f) DebugHud.ShowPrompt("Something stirs beneath the sand…");
                if (Alert >= 1f) BeginHunt(player);
            }
            else if (State == Mood.Hunting) Hunt(player, onRock, dt);
            else if (State == Mood.Lunge) Lunge(player, onRock, dt);
            else
            {
                timer -= dt;
                if (timer <= 0f) State = Mood.Dormant;
            }
        }

        void BeginHunt(Vector3 player)
        {
            Vector2 side = Random.insideUnitCircle.normalized * startDistance;
            Vector3 at = player + new Vector3(side.x, 0f, side.y);
            at.y = Ground(at) - 0.5f;
            transform.position = at;
            State = Mood.Hunting;
            rockTime = 0f;
            Show(true);
        }

        void Hunt(Vector3 player, bool onRock, float dt)
        {
            DebugHud.ShowPrompt(onRock ? "Stay on the rock…" : "RUN! Slide to the rock!");
            rockTime = onRock ? rockTime + dt : 0f;
            if (rockTime >= giveUpOnRock) { Calm(); return; }

            Vector3 to = player - transform.position;
            to.y = 0f;
            // It cannot pass under rock: it circles and waits.
            float keep = onRock ? 40f : 0f;
            Vector3 next = transform.position;
            if (to.magnitude > keep) next += to.normalized * (huntSpeed * dt);
            next.y = Ground(next) - 0.5f;
            transform.position = next;
            if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(to.normalized);

            if (!onRock && FlatDistance(next, player) < 6f)
            {
                State = Mood.Lunge;
                strikePoint = new Vector3(player.x, Ground(player), player.z);
                timer = 0f;
                struck = false;
            }
        }

        void Lunge(Vector3 player, bool onRock, float dt)
        {
            timer += dt;
            float t = Mathf.Clamp01(timer / 0.8f);
            transform.position = strikePoint + Vector3.up * Mathf.Lerp(-3f, 6f, t);
            transform.rotation = Quaternion.Euler(-80f, transform.eulerAngles.y, 0f);
            if (!struck && t >= 0.6f)
            {
                struck = true;
                if (WormMath.IsCaught(FlatDistance(player, strikePoint), onRock)) health.Kill();
            }
            if (timer >= 1.6f)
            {
                transform.rotation = Quaternion.identity;
                Calm();
            }
        }
    }
}
