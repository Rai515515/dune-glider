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

        // Set every frame by TouchControls on phones.
        public static bool TouchMode;
        [System.NonSerialized] public Vector2 touchMove, touchLook;
        [System.NonSerialized] public bool touchSprint, touchSlide, touchAim;
        [System.NonSerialized] public int touchJumpFrame = -1, touchAttackFrame = -1,
            touchInteractFrame = -1, touchAimReleaseFrame = -1;

        public Vector2 Move => Vector2.ClampMagnitude(move.ReadValue<Vector2>() + touchMove, 1f);
        // Phones also report fake mouse movement, so the mouse is ignored once a finger is used.
        public Vector2 Look => (TouchMode ? touchLook : mouseLook.ReadValue<Vector2>() * mouseLookScale)
                             + padLook.ReadValue<Vector2>() * (gamepadLookSpeed * Time.deltaTime);
        public bool SprintHeld => sprint.IsPressed() || touchSprint;
        public bool SlideHeld => slide.IsPressed() || touchSlide;
        public bool AimHeld => (!TouchMode && aim.IsPressed()) || touchAim;
        public bool JumpPressed => jump.WasPressedThisFrame() || touchJumpFrame == Time.frameCount;
        public bool AttackPressed => (!TouchMode && attack.WasPressedThisFrame()) || touchAttackFrame == Time.frameCount;
        public bool InteractPressed => interact.WasPressedThisFrame() || touchInteractFrame == Time.frameCount;
        public bool AimReleased => (!TouchMode && aim.WasReleasedThisFrame()) || touchAimReleaseFrame == Time.frameCount;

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

        void Start()
        {
            TouchMode = Application.isMobilePlatform;
            if (!TouchMode) Cursor.lockState = CursorLockMode.Locked;
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
        }
    }
}
