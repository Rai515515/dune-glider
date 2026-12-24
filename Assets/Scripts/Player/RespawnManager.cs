// Dying fades to black and wakes you at the nearest checkpoint tent (or home). Cargo is kept;
// only time is lost (timePenaltySeconds skipped) and a short notice is shown.
// T58: the worm can hold the fade back so its whole strike is seen.
using DuneGlider.CameraRig;
using DuneGlider.Creatures;
using DuneGlider.Survival;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Player
{
    [RequireComponent(typeof(Health))]
    public class RespawnManager : MonoBehaviour
    {
        public Transform camp;                    // fallback home point
        public float fadeSeconds = 2f;
        public float timePenaltySeconds = 120f;   // real s skipped on death
        public float noticeSeconds = 4f;
        public string noticeText = "You wake at the nearest tent. Two hours are gone.";

        Health health;
        DayNightCycle dayNight;
        float deadTime = -1f;
        float fade;
        float hold;                               // s to keep watching before the fade
        bool swallowed;
        const float SwallowSeconds = 0.35f;       // s until the worm's body covers Sora
        float noticeUntil;
        bool eaten;
        string shownNotice = "";

        void Awake()
        {
            health = GetComponent<Health>();
            health.Died += () => { deadTime = 0f; Freeze(true); };
        }

        // Call just before the kill: the fade waits, the camera backs off and Sora is swallowed.
        public void ShowDeathFor(float seconds)
        {
            hold = Mathf.Max(0f, seconds);
            eaten = true;
        }

        // 0 = clear, 1 = black.
        public static float Fade01(float dead, float hold, float fadeSeconds)
        {
            return Mathf.Clamp01((dead - hold) / Mathf.Max(0.01f, fadeSeconds * 0.5f));
        }

        // The dead do not walk.
        void Freeze(bool on)
        {
            var slide = GetComponent<SlideController>();
            if (slide != null)
            {
                if (on) slide.Stop();
                slide.enabled = !on;
            }
            var motor = GetComponent<PlayerMotor>();
            if (motor == null) return;
            if (on) motor.SetVelocity(Vector3.zero);
            motor.enabled = !on;
        }

        void Swallow(bool on)
        {
            swallowed = on;
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.forceRenderingOff = on;
        }

        void Start()
        {
            dayNight = FindAnyObjectByType<DayNightCycle>();
        }

        void Update()
        {
            if (deadTime >= 0f)
            {
                deadTime += Time.deltaTime;
                fade = Fade01(deadTime, hold, fadeSeconds);
                if (hold > 0f)
                {
                    ThirdPersonCamera.PullBack = 17f;
                    if (!swallowed && deadTime >= SwallowSeconds) Swallow(true);
                }
                if (deadTime >= hold + fadeSeconds) Respawn();
            }
            else
            {
                fade = Mathf.MoveTowards(fade, 0f, Time.deltaTime);
                CatchFall();
            }
        }

        // T73: safety net. Nobody falls out of the world for ever.
        void CatchFall()
        {
            var terrain = Terrain.activeTerrain;
            if (terrain == null) return;
            float ground = terrain.SampleHeight(transform.position) + terrain.transform.position.y;
            if (transform.position.y > ground - 60f) return;
            var controller = GetComponent<CharacterController>();
            controller.enabled = false;
            transform.position = new Vector3(transform.position.x, ground + 1.1f, transform.position.z);
            controller.enabled = true;
            var motor = GetComponent<PlayerMotor>();
            if (motor != null) motor.SetVelocity(Vector3.zero);
        }

        void Respawn()
        {
            deadTime = -1f;
            hold = 0f;
            eaten = false;
            ThirdPersonCamera.PullBack = 0f;
            if (swallowed) Swallow(false);
            Freeze(false);
            var slide = GetComponent<SlideController>();
            if (slide != null) slide.Stop();
            var motor = GetComponent<PlayerMotor>();
            if (motor != null) motor.SetVelocity(Vector3.zero);

            Transform point = FindRespawnPoint();
            var controller = GetComponent<CharacterController>();
            controller.enabled = false;
            if (point != null)
            {
                Vector3 p = point.position;
                var terrain = Terrain.activeTerrain;
                if (terrain != null) p.y = terrain.SampleHeight(p) + terrain.transform.position.y + 1.05f;
                transform.position = p;
                float yaw = point.eulerAngles.y;
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                var view = Camera.main != null ? Camera.main.GetComponent<ThirdPersonCamera>() : null;
                if (view != null) view.Face(yaw);
            }
            controller.enabled = true;

            health.Revive();
            var meters = GetComponent<SurvivalMeters>();
            if (meters != null) meters.SetMeters(60f, 60f);

            if (dayNight == null) dayNight = FindAnyObjectByType<DayNightCycle>();
            if (dayNight != null) dayNight.SkipRealSeconds(timePenaltySeconds);

            var load = GetComponent<Courier.CourierState>();
            shownNotice = load != null && load.HasCargo ? noticeText.TrimEnd('.') + ", but your cargo is safe." : noticeText;
            noticeUntil = Time.time + noticeSeconds;

            // Cargo is kept: CourierState is not touched.
            var worm = FindAnyObjectByType<BurrowerAI>();
            if (worm != null) worm.Calm();
        }

        Transform FindRespawnPoint()
        {
            Transform best = camp;
            float bestDistance = float.MaxValue;
            Vector3 here = transform.position;
            foreach (var tent in FindObjectsByType<CheckpointTent>(FindObjectsSortMode.None))
            {
                if (tent == null || tent.point == null) continue;
                float distance = Vector3.Distance(here, tent.point.position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = tent.point;
                }
            }
            return best;
        }

        void OnGUI()
        {
            if (!Ui.Painting) return;
            GUI.depth = -8;
            float width = Ui.Width;
            if (fade > 0f)
            {
                Ui.Fill(new Rect(0f, 0f, width, 720f), new Color(0f, 0f, 0f, fade));
                if (deadTime >= 0f)
                {
                    Ui.Alpha = Mathf.Clamp01(fade * 1.6f - 0.5f);
                    Ui.Icon(eaten ? "worm" : "skull", width * 0.5f, 286f, 96f, Ui.Madder);
                    Ui.Text(new Rect(0f, 344f, width, 60f), eaten ? "The worm was faster" : "The desert took you", Face.Head, 44f, Ui.Ivory, TextAnchor.MiddleCenter);
                    Ui.Ornament(width * 0.5f, 418f, 420f, Ui.Fade(Ui.Brass, 0.8f));
                    Ui.Alpha = 1f;
                }
            }

            float left = noticeUntil - Time.time;
            if (left <= 0f || DialogueBox.IsOpen) return;
            Ui.Alpha = Mathf.Clamp01(left * 2f);
            float text = Ui.Measure(shownNotice, Face.Bold, 23f), w = text + 84f;
            Ui.Plate(new Rect(width * 0.5f - w * 0.5f, 290f, w, 50f), Ui.Fade(Ui.Ink, 0.88f), 11f);
            Ui.Edge(new Rect(width * 0.5f - w * 0.5f, 290f, w, 50f), Ui.Fade(Ui.Brass, 0.7f), 11f);
            Ui.Icon("tent", width * 0.5f - w * 0.5f + 34f, 315f, 34f, Ui.Brass);
            Ui.Text(new Rect(width * 0.5f - w * 0.5f + 64f, 290f, text + 10f, 50f), shownNotice, Face.Bold, 23f, Ui.Ivory);
            Ui.Alpha = 1f;
        }
    }
}
