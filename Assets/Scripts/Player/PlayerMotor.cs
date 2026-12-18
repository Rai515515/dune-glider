// Walking, running and jumping with a CharacterController, relative to the camera.
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        public float walkSpeed = 4f;      // m/s
        public float runSpeed = 7f;       // m/s
        public float gravity = -20f;      // m/s²
        public float jumpHeight = 1.2f;   // m
        public float turnSpeed = 720f;    // degrees per second
        public Transform cameraTransform;
        public bool externalControl;      // true while another script (sliding) moves the player

        CharacterController controller;
        PlayerInputReader input;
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
            verticalSpeed = velocity.y;
        }

        void Update()
        {
            if (externalControl || input == null) return;
            if (DialogueBox.IsOpen) { Velocity = Vector3.zero; return; }

            float yaw = cameraTransform != null ? cameraTransform.eulerAngles.y : 0f;
            Vector3 direction = MovementMath.CameraRelative(input.Move, yaw);
            Vector3 flat = direction * (input.SprintHeld ? runSpeed : walkSpeed);

            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);

            if (controller.isGrounded)
            {
                // A small downward push keeps the player stuck to slopes.
                if (verticalSpeed < 0f) verticalSpeed = -5f;
                if (input.JumpPressed) verticalSpeed = MovementMath.JumpVelocity(jumpHeight, gravity);
            }
            verticalSpeed += gravity * Time.deltaTime;

            controller.Move((flat + Vector3.up * verticalSpeed) * Time.deltaTime);
            Velocity = new Vector3(flat.x, verticalSpeed, flat.z);
        }
    }
}
