// Sliding on the legs: gains speed downhill, can be carved left/right, flies off dune crests.
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.Player
{
    [RequireComponent(typeof(CharacterController), typeof(PlayerMotor), typeof(PlayerInputReader))]
    public class SlideController : MonoBehaviour
    {
        public float friction = 0.12f;
        public float maxSpeed = 28f;                 // m/s
        public float steerDegreesPerSecond = 70f;
        public float crestLaunchBoost = 3f;          // m/s upward added when jumping off a slide
        public float groundCheckDistance = 1.5f;     // m below the capsule's middle
        public float maxLeanDeg = 25f;               // degrees at full steer and 20 m/s or more
        public float carveDrag = 0.04f;              // speed fraction bled per second at full steer
        public float crouchSpeedThreshold = 15f;     // m/s: crouch above this speed
        public float crouchLerpSpeed = 4f;           // 1/s

        CharacterController controller;
        PlayerMotor motor;
        PlayerInputReader input;
        Vector3 direction;
        float verticalSpeed;
        float lastSlope;
        bool crestArmed;
        readonly RaycastHit[] hits = new RaycastHit[8];

        public bool IsSliding { get; private set; }
        public float SlideSpeed { get; private set; }
        public float LeanDegrees { get; private set; }
        public bool InAir { get; private set; }
        public float Crouch01 { get; private set; }

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            motor = GetComponent<PlayerMotor>();
            input = GetComponent<PlayerInputReader>();
        }

        bool GroundNormal(out Vector3 normal)
        {
            normal = Vector3.up;
            int count = Physics.RaycastNonAlloc(transform.position, Vector3.down, hits, groundCheckDistance,
                ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].transform.root == transform.root || hits[i].distance >= best) continue;
                best = hits[i].distance;
                normal = hits[i].normal;
            }
            return best < float.MaxValue;
        }

        // Degrees; positive when moving this way goes downhill.
        static float SignedSlope(Vector3 normal, Vector3 heading)
        {
            float angle = Vector3.Angle(normal, Vector3.up);
            Vector3 downhill = Vector3.ProjectOnPlane(Vector3.down, normal);
            return Vector3.Dot(heading, downhill) > 0f ? angle : -angle;
        }

        void Update()
        {
            // Talking pauses sliding too, so the player never drifts away from an NPC.
            if (DialogueBox.IsOpen)
            {
                if (IsSliding) Stop();
                return;
            }

            if (!IsSliding)
            {
                TryStart();
                LeanDegrees = Mathf.MoveTowards(LeanDegrees, 0f, 180f * Time.deltaTime);
                Crouch01 = Mathf.MoveTowards(Crouch01, 0f, crouchLerpSpeed * Time.deltaTime);
            }
            else Slide(Time.deltaTime);
        }

        void TryStart()
        {
            if (!input.SlideHeld || !motor.IsGrounded || !GroundNormal(out Vector3 normal)) return;

            Vector3 heading = motor.CurrentSpeed > 0.5f
                ? new Vector3(motor.Velocity.x, 0f, motor.Velocity.z).normalized
                : transform.forward;
            if (!SlideMath.CanStartSlide(SignedSlope(normal, heading), motor.CurrentSpeed))
            {
                // Standing still facing the wrong way on a slope: turn downhill and go.
                Vector3 downhill = Vector3.ProjectOnPlane(Vector3.down, normal);
                if (motor.CurrentSpeed > 0.5f || Vector3.Angle(normal, Vector3.up) < 8f) return;
                heading = new Vector3(downhill.x, 0f, downhill.z).normalized;
            }

            direction = heading;
            SlideSpeed = Mathf.Max(motor.CurrentSpeed, 3f);
            verticalSpeed = -5f;
            IsSliding = true;
            motor.externalControl = true;
        }

        void Slide(float dt)
        {
            bool onGround = GroundNormal(out Vector3 normal) && verticalSpeed <= 0f;
            Vector3 move;

            float steer = input.Move.x;
            if (onGround)
            {
                direction = Quaternion.Euler(0f, steer * steerDegreesPerSecond * dt, 0f) * direction;
                Vector3 downhill = Vector3.ProjectOnPlane(Vector3.down, normal);
                downhill.y = 0f;
                if (downhill.sqrMagnitude > 0.001f)
                    direction = Vector3.Slerp(direction, downhill.normalized, 0.5f * dt).normalized;

                float slope = SignedSlope(normal, direction);
                SlideSpeed = SlideMath.StepSpeed(SlideSpeed, slope, dt, friction, maxSpeed);
                SlideSpeed = SlideMath.Carve(SlideSpeed, steer, carveDrag, dt);
                move = Vector3.ProjectOnPlane(direction, normal).normalized * SlideSpeed;
                verticalSpeed = -5f;

                // T47: small air off a crest when the downhill slope suddenly flattens.
                if (slope > lastSlope + 2f) crestArmed = true;
                if (crestArmed && lastSlope > 7f && slope < lastSlope - 5f && SlideSpeed > 10f)
                {
                    verticalSpeed = Mathf.Min(1.8f, SlideSpeed * 0.06f);
                    crestArmed = false;
                    move = direction * SlideSpeed;
                }
                lastSlope = slope;

                if (input.JumpPressed)
                {
                    verticalSpeed = MovementMath.JumpVelocity(motor.jumpHeight, motor.gravity) + crestLaunchBoost;
                    crestArmed = false;
                    move = direction * SlideSpeed;
                }
                move.y += verticalSpeed;
            }
            else
            {
                verticalSpeed += motor.gravity * dt;
                move = direction * SlideSpeed + Vector3.up * verticalSpeed;
            }

            controller.Move(move * dt);
            if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -5f;

            LeanDegrees = SlideMath.Lean(steer, SlideSpeed, maxLeanDeg);
            bool inAir = !onGround || verticalSpeed > 0f;
            InAir = inAir;
            float crouchTarget = (SlideSpeed > crouchSpeedThreshold || inAir) ? 1f : 0f;
            Crouch01 = Mathf.MoveTowards(Crouch01, crouchTarget, crouchLerpSpeed * dt);
            transform.rotation = Quaternion.RotateTowards(transform.rotation,
                Quaternion.LookRotation(direction), motor.turnSpeed * dt);

            if (!input.SlideHeld || SlideMath.ShouldStopSlide(SlideSpeed)) Stop();
        }

        // Give control back to the walking script (also used on respawn).
        public void Stop()
        {
            if (!IsSliding) return;
            IsSliding = false;
            InAir = false;
            motor.SetVelocity(direction * SlideSpeed + Vector3.up * Mathf.Min(verticalSpeed, 8f));
            motor.externalControl = false;
            SlideSpeed = 0f;
            LeanDegrees = 0f;
            Crouch01 = 0f;
            lastSlope = 0f;
            crestArmed = false;
        }
    }
}
