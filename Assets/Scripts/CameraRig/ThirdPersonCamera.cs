// Third-person camera. On foot you turn it yourself (it helps slowly); on the board it stays behind the ride (T74).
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
        public float collisionRadius = 0.3f; // m
        public LayerMask collisionMask = ~0;

        public float baseFov = 55f;
        public float maxFov = 74f;
        public float fovFullSpeed = 32f;     // m/s

        // Set by scripts (e.g. the worm rumble) each frame; the camera shakes and then decays it.
        public static float Shake;

        // T81: a film shot (talking close-up, title screen). Call it every frame while it lasts; the camera
        // glides there at "speed" (1 = one second) and glides back by itself.
        static Vector3 shotPlace, shotLook;
        static float shotFov, shotSpeed;
        static int shotFrame = -10;
        float shot, fovNow;

        public static void Shot(Vector3 place, Vector3 lookAt, float fov, float speed)
        {
            Vector3 near = BeforeCloth(lookAt, place, 0.25f, 1 << World.CameraRoof.Layer);
            // If a roof leaves too little room, use the ordinary camera, not a shot inside a face.
            if ((near - lookAt).sqrMagnitude < 0.8f * 0.8f) return;
            shotPlace = near;
            shotLook = lookAt;
            shotFov = fov;
            shotSpeed = speed;
            shotFrame = Time.frameCount;
        }

        // T58: extra metres to back off (the worm strike). Set back to 0 when done.
        public static float PullBack;

        public float rideExtraDistance = 0.7f;   // m
        public float ridePitch = 10f;            // degrees it settles at behind the board
        public float rideFollowSeconds = 0.3f;   // s to swing behind the board
        public float lookHoldSeconds = 1.2f;     // s after you look around before it swings back

        public float indoorDistance = 2.8f;  // m: compact shoulder view under roofs
        public float indoorFov = 65f;       // degrees: preserve context at this distance
        public float roofSearchHeight = 4f; // m above capsule centre to detect roof
        float sheltered, roofUntil;

        PlayerMotor motor;
        SlideController slide;
        float yaw, pitch = 15f, pull, ride, roll, reachNow, pivotY, yawSpeed, pitchSpeed, ySpeed, lookedAt = -10f;
        readonly RaycastHit[] hits = new RaycastHit[16];
        Camera view;

        // The player's position is the middle of the capsule, so the feet are 1 m lower.
        Vector3 Pivot => target.position + Vector3.up * (height - 1f);

        void Start()
        {
            PullBack = 0f;
            view = GetComponent<Camera>();
            if (target == null) return;
            motor = target.GetComponent<PlayerMotor>();
            slide = target.GetComponent<SlideController>();
            Face(target.eulerAngles.y);
            pitch = 15f;
        }

        // Jumps behind the target, looking along yaw (used by stairs, so the camera never flies through walls).
        public void Face(float newYaw)
        {
            yaw = newYaw;
            pitch = 12f;
            reachNow = 1f;
            sheltered = 0f;
            roofUntil = -1f;
            if (target == null) return;
            pivotY = Pivot.y;
            transform.position = Pivot - Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward * reachNow;
        }

        void LateUpdate()
        {
            if (target == null) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            bool riding = slide != null && slide.IsSliding;
            float speed = riding ? slide.SlideSpeed : motor != null ? motor.CurrentSpeed : 0f;

            if (input != null && !UI.DialogueBox.IsOpen)
            {
                Vector2 look = input.Look * UI.GameSettings.Look;
                yaw += look.x;
                pitch = Mathf.Clamp(pitch - look.y, minPitch, maxPitch);
                if (look.sqrMagnitude > 0.0004f) lookedAt = Time.time;
                if (Time.time - lookedAt > lookHoldSeconds) FollowBehind(riding, speed, dt);
            }

            // Height is smoothed, sideways is exact: no swimming and no shaking.
            Vector3 pivot = Pivot;
            if (Mathf.Abs(pivot.y - pivotY) > 5f) { pivotY = pivot.y; ySpeed = 0f; }
            pivotY = Mathf.SmoothDamp(pivotY, pivot.y, ref ySpeed, riding ? 0.09f : 0.05f, 200f, dt);
            pivot.y = pivotY;
            int roofMask = collisionMask & (1 << World.CameraRoof.Layer);
            bool overhead = Physics.Raycast(target.position, Vector3.up, out var roof,
                roofSearchHeight, roofMask, QueryTriggerInteraction.Ignore);
            if (overhead) pivot.y = RoofCameraMath.SafePivot(pivot.y, roof.point.y, collisionRadius, roof.normal.y);

            ride = Mathf.MoveTowards(ride, riding ? 1f : 0f, dt * 1.5f);
            float ease = Mathf.SmoothStep(0f, 1f, ride);
            pull = Mathf.Lerp(pull, PullBack, 1f - Mathf.Exp(-5f * dt));
            if (PullBack <= 0f && pull < 0.05f) pull = 0f;
            float reach = distance + pull + ease * (rideExtraDistance + Mathf.InverseLerp(12f, 32f, speed) * 1.2f);

            float outdoorPitch = Mathf.Lerp(pitch, Mathf.Max(pitch, 0f), ease);
            Vector3 outdoorBack = Quaternion.Euler(outdoorPitch, yaw, 0f) * Vector3.back;
            // A roof ahead of the outdoor view (including a tent at the doorway) also requests the
            // compact view. Hold it briefly over the edge so crossing back and forth never flickers.
            bool roofAhead = Physics.SphereCast(pivot, collisionRadius, outdoorBack, out _,
                reach, roofMask, QueryTriggerInteraction.Ignore);
            if (overhead || roofAhead) roofUntil = Time.time + 0.2f;
            sheltered = RoofCameraMath.Blend(sheltered, Time.time <= roofUntil, dt);
            reach = Mathf.Lerp(reach, Mathf.Min(reach, indoorDistance), sheltered);
            float cameraPitch = Mathf.Lerp(outdoorPitch, Mathf.Clamp(outdoorPitch, -12f, 8f), sheltered);
            if (overhead)
                cameraPitch = RoofCameraMath.SafePitch(cameraPitch, reach, roof.point.y - pivot.y - RoofCameraMath.VerticalClearance(collisionRadius, roof.normal.y));
            Vector3 back = Quaternion.Euler(cameraPitch, yaw, 0f) * Vector3.back;
            float free = FreeReach(pivot, back, reach);
            // Sloped cloth can still obstruct a nominally clear view. Try a lower angle without
            // changing the player's yaw, accepting it only if it actually creates more room.
            if ((overhead || roofAhead) && free < Mathf.Min(2.2f, reach) && cameraPitch > -8f)
            {
                Vector3 lower = Quaternion.Euler(-8f, yaw, 0f) * Vector3.back;
                float lowerFree = FreeReach(pivot, lower, reach);
                if (lowerFree > free + 0.15f) { back = lower; free = lowerFree; }
            }
            reachNow = free < reachNow ? free : Mathf.Lerp(reachNow, free, 1f - Mathf.Exp(-5f * dt));
            Vector3 place = pivot + back * reachNow;
            var land = Terrain.activeTerrain;
            if (land != null && target.position.y > land.SampleHeight(target.position) + land.transform.position.y - 5f)
                place.y = Mathf.Max(place.y, land.SampleHeight(place) + land.transform.position.y + 0.5f);
            // Terrain correction can raise the camera again. Retest against cloth from the safe pivot.
            place = BeforeCloth(pivot, place, collisionRadius, roofMask);
            transform.position = place;

            roll = Mathf.Lerp(roll, riding ? -slide.LeanDegrees * 0.14f : 0f, 1f - Mathf.Exp(-6f * dt));
            Vector3 aim = pivot + Vector3.up * (pull * 0.3f * (1f - sheltered));
            Vector3 direction = aim - place;
            if (direction.sqrMagnitude < 0.0001f) direction = -back;
            transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 0f, roll);

            if (view != null)
            {
                float wide = Mathf.Lerp(baseFov, maxFov, Mathf.Clamp01(speed / fovFullSpeed)) +
                             (riding && slide.Boosting ? 4f : 0f);
                wide = Mathf.Lerp(wide, Mathf.Max(wide, indoorFov), sheltered);
                fovNow = fovNow < 1f ? wide : Mathf.Lerp(fovNow, wide, 1f - Mathf.Exp(-4f * dt));
                view.fieldOfView = fovNow;
            }
            TakeShot(dt);
            ApplyShake(dt);
        }

        void TakeShot(float dt)
        {
            bool on = Time.frameCount - shotFrame <= 1;
            shot = Mathf.MoveTowards(shot, on ? 1f : 0f, dt * (on ? shotSpeed : shotSpeed > 50f ? 0.7f : 2.6f));
            if (shot <= 0f) return;
            float k = Mathf.SmoothStep(0f, 1f, shot);
            Vector3 place = Vector3.Lerp(transform.position, shotPlace, k);
            int roofMask = collisionMask & (1 << World.CameraRoof.Layer);
            Vector3 clear = BeforeCloth(shotLook, place, collisionRadius, roofMask);
            // The transition itself may cross cloth even though both endpoints are clear.
            if ((clear - place).sqrMagnitude > 0.01f) return;
            transform.position = place;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(shotLook - shotPlace), k);
            if (view != null) view.fieldOfView = Mathf.Lerp(fovNow, shotFov, k);
        }

        void FollowBehind(bool riding, float speed, float dt)
        {
            float behind = target.eulerAngles.y;
            if (riding)
            {
                yaw = Mathf.SmoothDampAngle(yaw, behind, ref yawSpeed, rideFollowSeconds, 220f, dt);
                float slope = Vector3.SignedAngle(Vector3.up, slide.GroundUp, target.right);   // plus = downhill
                float wanted = Mathf.Clamp(ridePitch + slope * 0.55f, 0f, 28f);
                pitch = Mathf.SmoothDamp(pitch, wanted, ref pitchSpeed, 0.5f, 60f, dt);
                return;
            }
            // On foot: a slow, gentle turn while running away from the camera, never while running towards it.
            float off = Mathf.DeltaAngle(yaw, behind);
            if (speed < 3f || Mathf.Abs(off) > 125f) { yawSpeed = 0f; return; }
            yaw += Mathf.Clamp(off, -60f, 60f) * 0.7f * dt;
        }

        static Vector3 BeforeCloth(Vector3 from, Vector3 to, float margin, int mask)
        {
            Vector3 way = to - from;
            float distance = way.magnitude;
            if (distance < 0.0001f || mask == 0) return to;
            float reach = distance;
            // Sphere catches a roof edge grazing the lens; ray fallback catches initial overlaps
            // that Unity's sphere query can miss.
            if (Physics.SphereCast(from, margin, way / distance, out var sphere, distance, mask, QueryTriggerInteraction.Ignore))
                reach = RoofCameraMath.SafeReach(reach, sphere.distance, 0.02f);
            if (Physics.Linecast(from, to, out var cloth, mask, QueryTriggerInteraction.Ignore))
                reach = Mathf.Min(reach, RoofCameraMath.SafeReach(distance, cloth.distance, margin));
            return from + way * (reach / distance);
        }

        // How far back the camera can go before something solid.
        float FreeReach(Vector3 pivot, Vector3 back, float reach)
        {
            float free = reach;
            int count = Physics.SphereCastNonAlloc(pivot, collisionRadius, back, hits, reach,
                collisionMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].transform.root == target.root) continue;
                if (hits[i].collider is TerrainCollider) continue;   // dunes only lift the camera, they never pull it in
                if (hits[i].collider.gameObject.layer == World.CameraRoof.Layer)
                {
                    free = Mathf.Min(free, RoofCameraMath.SafeReach(reach, hits[i].distance, 0.05f));
                    continue;
                }
                if (hits[i].distance <= 0f) continue;
                free = Mathf.Min(free, Mathf.Max(0.5f, hits[i].distance - 0.2f));
            }
            return free;
        }

        void ApplyShake(float dt)
        {
            if (!UI.GameSettings.Shake) Shake = 0f;
            if (Shake <= 0.0001f) return;
            float t = Time.time * 35f;
            Vector3 offset = new Vector3(Mathf.PerlinNoise(t, 0.3f) - 0.5f, Mathf.PerlinNoise(0.7f, t) - 0.5f, 0f) *
                             (Shake * 0.35f);
            transform.position += transform.rotation * offset * (1f - sheltered);
            Shake = Mathf.MoveTowards(Shake, 0f, dt * 2.5f);
        }
    }
}
