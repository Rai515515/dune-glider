// Dying fades to black and wakes you at the nearest checkpoint tent (or home). Cargo is kept;
// only time is lost (timePenaltySeconds skipped) and a short notice is shown.
// T58: the worm can hold the fade back so its whole strike is seen.
using DuneGlider.CameraRig;
using DuneGlider.Creatures;
using DuneGlider.Survival;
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
        public string noticeText = "You wake at the checkpoint. 2 hours lost.";

        Health health;
        DayNightCycle dayNight;
        float deadTime = -1f;
        float fade;
        float hold;                               // s to keep watching before the fade
        bool swallowed;
        const float SwallowSeconds = 0.35f;       // s until the worm's body covers Sora
        float noticeUntil;
        GUIStyle noticeStyle;

        void Awake()
        {
            health = GetComponent<Health>();
            health.Died += () => { deadTime = 0f; Freeze(true); };
        }

        // Call just before the kill: the fade waits, the camera backs off and Sora is swallowed.
        public void ShowDeathFor(float seconds)
        {
            hold = Mathf.Max(0f, seconds);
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
            else fade = Mathf.MoveTowards(fade, 0f, Time.deltaTime);
        }

        void Respawn()
        {
            deadTime = -1f;
            hold = 0f;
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
            if (point != null) transform.position = point.position;
            controller.enabled = true;

            health.Revive();
            var meters = GetComponent<SurvivalMeters>();
            if (meters != null) meters.SetMeters(60f, 60f);

            if (dayNight == null) dayNight = FindAnyObjectByType<DayNightCycle>();
            if (dayNight != null) dayNight.SkipRealSeconds(timePenaltySeconds);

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
            float scale = Screen.height / 720f;
            if (scale <= 0f) return;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;

            if (fade > 0f)
            {
                GUI.color = new Color(0f, 0f, 0f, fade);
                GUI.DrawTexture(new Rect(0f, 0f, width, 720f), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }

            if (Time.time < noticeUntil)
            {
                if (noticeStyle == null)
                {
                    noticeStyle = new GUIStyle(GUI.skin.label)
                    {
                        fontSize = 22,
                        alignment = TextAnchor.MiddleCenter,
                        wordWrap = true
                    };
                    noticeStyle.normal.textColor = Color.white;
                }
                GUI.color = new Color(0.04f, 0.03f, 0.02f, 0.75f);
                GUI.DrawTexture(new Rect(width * 0.5f - 340f, 292f, 680f, 64f), Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(new Rect(width * 0.5f - 320f, 304f, 640f, 44f), noticeText, noticeStyle);
            }
        }
    }
}
