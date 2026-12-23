// Walking, running and jumping with a CharacterController, relative to the camera.
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        public float walkSpeed = 2f;      // m/s, stick pushed a little
        public float jogSpeed = 5f;       // m/s, stick pushed fully (T74: walking at 4 m/s made the feet skate)
        public float runSpeed = 7.5f;     // m/s, sprint
        public float gravity = -20f;      // m/s²
        public float jumpHeight = 1.2f;   // m
        public float turnSpeed = 720f;    // degrees per second
        public float acceleration = 20f;  // m/s² while a move key is held (T47)
        public float deceleration = 26f;  // m/s² while stopping (T47)
        public Transform cameraTransform;
        public bool externalControl;      // true while another script (sliding) moves the player

        CharacterController controller;
        PlayerInputReader input;
        Vector3 planarVelocity;
        float verticalSpeed;

        public Vector3 Velocity { get; private set; }
        public bool IsGrounded => controller != null && controller.isGrounded;
        public float CurrentSpeed => new Vector2(Velocity.x, Velocity.z).magnitude;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputReader>();
        }

        void Start()
        {
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        }

        // Used after a slide so the player keeps falling or rising smoothly.
        public void SetVelocity(Vector3 velocity)
        {
            Velocity = velocity;
            planarVelocity = new Vector3(velocity.x, 0f, velocity.z);
            verticalSpeed = velocity.y;
        }

        void Update()
        {
            if (externalControl || input == null) return;
            if (DialogueBox.IsOpen)
            {
                planarVelocity = Vector3.zero;
                Velocity = Vector3.zero;
                return;
            }

            float yaw = cameraTransform != null ? cameraTransform.eulerAngles.y : 0f;
            Vector3 direction = MovementMath.CameraRelative(input.Move, yaw);
            Vector3 target = direction.normalized *
                MovementMath.FootSpeed(direction.magnitude, input.SprintHeld, walkSpeed, jogSpeed, runSpeed);
            bool moving = direction.sqrMagnitude > 0.01f;

            // T47: ease in and out of movement instead of snapping to full speed.
            float rate = moving ? acceleration : deceleration;
            planarVelocity = MovementMath.Approach(planarVelocity, target, rate * Time.deltaTime);

            if (moving)
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);

            if (controller.isGrounded)
            {
                // A small downward push keeps the player stuck to slopes.
                if (verticalSpeed < 0f) verticalSpeed = -5f;
                if (input.JumpPressed) verticalSpeed = MovementMath.JumpVelocity(jumpHeight, gravity);
            }
            verticalSpeed += gravity * Time.deltaTime;

            controller.Move((planarVelocity + Vector3.up * verticalSpeed) * Time.deltaTime);
            Velocity = new Vector3(planarVelocity.x, verticalSpeed, planarVelocity.z);
        }
    }
}
