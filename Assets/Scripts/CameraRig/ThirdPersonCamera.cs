// Third-person camera that orbits the player and does not go inside dunes.
using DuneGlider.Player;
using UnityEngine;

namespace DuneGlider.CameraRig
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public PlayerInputReader input;
        public float distance = 5f;          // m
        public float height = 1.6f;          // m above the target's feet
        public float minPitch = -20f;        // degrees
        public float maxPitch = 70f;         // degrees
        public float followSmooth = 12f;
        public float collisionRadius = 0.3f; // m
        public LayerMask collisionMask = ~0;

        // T47: FOV widens gently as the player speeds up.
        public float baseFov = 55f;
        public float maxFov = 66f;
        public float fovFullSpeed = 18f;
        public float fovSmooth = 5f;

        // Set by scripts (e.g. the worm rumble) each frame; the camera shakes and then decays it.
        public static float Shake;

        // T58: extra metres to back off (the worm strike). Set back to 0 when done.
        public static float PullBack;
        float pull;

        // T60: while boarding the camera backs off a little and never looks so far up that the board is hidden.
        public float rideExtraDistance = 1.4f;   // m
        public float rideMinPitch = 13f;         // degrees
        float ride;

        PlayerMotor motor;
        SlideController slide;
        float yaw;
        float pitch = 15f;
        readonly RaycastHit[] hits = new RaycastHit[16];

        // The player's position is the middle of the capsule, so the feet are 1 m lower.
        Vector3 Pivot => target.position + Vector3.up * (height - 1f);

        void Start()
        {
            PullBack = 0f;
            if (target == null) return;
            motor = target.GetComponent<PlayerMotor>();
            slide = target.GetComponent<SlideController>();
            yaw = target.eulerAngles.y;
            transform.position = Pivot - Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward * distance;
            transform.LookAt(Pivot);
        }

        // Jumps behind the target, looking along yaw (used by stairs, so the camera never flies through walls).
        public void Face(float newYaw)
        {
            yaw = newYaw;
            pitch = 12f;
            if (target != null)
                transform.position = Pivot - Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward * 1f;
        }

        void LateUpdate()
        {
            if (target == null) return;
            if (input != null && !DuneGlider.UI.ChoiceMenu.IsOpen && !DuneGlider.UI.MapScreen.IsOpen)
            {
                Vector2 look = input.Look;
                yaw += look.x;
                pitch = Mathf.Clamp(pitch - look.y, minPitch, maxPitch);
            }

            Vector3 pivot = Pivot;
            ride = Mathf.MoveTowards(ride, slide != null && slide.IsSliding ? 1f : 0f, Time.deltaTime * 1.5f);
            float easeRide = Mathf.SmoothStep(0f, 1f, ride);
            float usedPitch = Mathf.Lerp(pitch, Mathf.Max(pitch, rideMinPitch), easeRide);
            Vector3 back = -(Quaternion.Euler(usedPitch, yaw, 0f) * Vector3.forward);
            pull = Mathf.Lerp(pull, PullBack, 1f - Mathf.Exp(-5f * Time.deltaTime));
            if (PullBack <= 0f && pull < 0.05f) pull = 0f;
            float reach = distance + pull + rideExtraDistance * easeRide;
            float wanted = reach;
            int count = Physics.SphereCastNonAlloc(pivot, collisionRadius, back, hits, reach,
                collisionMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].transform.root == target.root || hits[i].distance <= 0f) continue;
                wanted = Mathf.Min(wanted, Mathf.Max(0.5f, hits[i].distance - 0.2f));
            }

            Vector3 goal = pivot + back * wanted;
            transform.position = Vector3.Lerp(transform.position, goal,
                1f - Mathf.Exp(-followSmooth * Time.deltaTime));
            transform.LookAt(pivot + Vector3.up * (pull * 0.3f));

            float speed = motor != null ? motor.CurrentSpeed : 0f;
            if (slide != null && slide.IsSliding) speed = Mathf.Max(speed, slide.SlideSpeed);
            float wantedFov = Mathf.Lerp(baseFov, maxFov, Mathf.Clamp01(speed / Mathf.Max(0.01f, fovFullSpeed)));
            var camera = GetComponent<Camera>();
            if (camera != null)
                camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, wantedFov,
                    1f - Mathf.Exp(-fovSmooth * Time.deltaTime));

            if (Shake > 0.0001f)
            {
                float t = Time.time * 35f;
                Vector3 offset = new Vector3(Mathf.PerlinNoise(t, 0.3f) - 0.5f,
                    Mathf.PerlinNoise(0.7f, t) - 0.5f, 0f) * (Shake * 0.35f);
                transform.position += transform.rotation * offset;
                Shake = Mathf.MoveTowards(Shake, 0f, Time.deltaTime * 2.5f);
            }
        }
    }
}
