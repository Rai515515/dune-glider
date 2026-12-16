// Reads keyboard, mouse and gamepad with the new Input System (all bindings defined here in code).
// Other scripts read the public properties; they never touch devices themselves.
using UnityEngine;
using UnityEngine.InputSystem;

namespace DuneGlider.Player
{
    [DefaultExecutionOrder(-50)]
    public class PlayerInputReader : MonoBehaviour
    {
        public float mouseLookScale = 0.1f;      // degrees per mouse pixel
        public float gamepadLookSpeed = 180f;    // degrees per second at full stick

        InputAction move, mouseLook, padLook, jump, sprint, slide, attack, aim, interact;

        public Vector2 Move => move.ReadValue<Vector2>();
        public Vector2 Look => mouseLook.ReadValue<Vector2>() * mouseLookScale
                             + padLook.ReadValue<Vector2>() * (gamepadLookSpeed * Time.deltaTime);
        public bool SprintHeld => sprint.IsPressed();
        public bool SlideHeld => slide.IsPressed();
        public bool AimHeld => aim.IsPressed();
        public bool JumpPressed => jump.WasPressedThisFrame();
        public bool AttackPressed => attack.WasPressedThisFrame();
        public bool InteractPressed => interact.WasPressedThisFrame();
        public bool AimReleased => aim.WasReleasedThisFrame();

        void Awake()
        {
            move = new InputAction("Move", InputActionType.Value);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            move.AddBinding("<Gamepad>/leftStick");
            mouseLook = new InputAction("MouseLook", InputActionType.Value, "<Mouse>/delta");
            padLook = new InputAction("PadLook", InputActionType.Value, "<Gamepad>/rightStick");
            jump = Button("Jump", "<Keyboard>/space", "<Gamepad>/buttonSouth");
            sprint = Button("Sprint", "<Keyboard>/leftShift", "<Gamepad>/leftStickPress");
            slide = Button("Slide", "<Keyboard>/leftCtrl", "<Keyboard>/c", "<Gamepad>/buttonEast");
            attack = Button("Attack", "<Mouse>/leftButton", "<Gamepad>/rightTrigger");
            aim = Button("Aim", "<Mouse>/rightButton", "<Gamepad>/leftTrigger");
            interact = Button("Interact", "<Keyboard>/e", "<Gamepad>/buttonWest");
        }

        static InputAction Button(string name, params string[] paths)
        {
            var action = new InputAction(name, InputActionType.Button);
            foreach (var path in paths) action.AddBinding(path);
            return action;
        }

        InputAction[] All => new[] { move, mouseLook, padLook, jump, sprint, slide, attack, aim, interact };

        void OnEnable() { foreach (var a in All) a.Enable(); }
        void OnDisable() { foreach (var a in All) a.Disable(); }
        void OnDestroy() { foreach (var a in All) a.Dispose(); }

        void Start() { Cursor.lockState = CursorLockMode.Locked; }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
        }
    }
}
