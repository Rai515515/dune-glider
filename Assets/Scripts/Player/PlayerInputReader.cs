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

        InputAction move, mouseLook, padLook, jump, sprint, boost, slide, interact, map, bag, pause;

        // Set every frame by TouchControls on phones.
        public static bool TouchMode;
        [System.NonSerialized] public Vector2 touchMove, touchLook;
        [System.NonSerialized] public bool touchSprint, touchBoost;
        [System.NonSerialized] public int touchJumpFrame = -1, touchInteractFrame = -1, touchBoardFrame = -1;
        [System.NonSerialized] public int touchMapFrame = -1, touchBagFrame = -1, touchPauseFrame = -1;

        public Vector2 Move => Vector2.ClampMagnitude(move.ReadValue<Vector2>() + touchMove, 1f);
        // Phones also report fake mouse movement, so phones ignore the mouse; on desktop the mouse
        // always wins over touch (a stale TouchMode or a touchscreen must never eat mouse look).
        public Vector2 Look
        {
            get
            {
                Vector2 pad = padLook.ReadValue<Vector2>() * (gamepadLookSpeed * Time.deltaTime);
                if (Application.isMobilePlatform) return touchLook + pad;
                Vector2 mouse = mouseLook.ReadValue<Vector2>() * mouseLookScale;
                if (mouse.sqrMagnitude > 1e-8f || touchLook.sqrMagnitude <= 1e-8f) return mouse + pad;
                return touchLook + pad;
            }
        }
        public bool SprintHeld => sprint.IsPressed() || touchSprint;
        public bool BoostHeld => boost.IsPressed() || touchBoost;
        public bool BoardPressed => slide.WasPressedThisFrame() || touchBoardFrame == Time.frameCount;
        public bool JumpPressed => jump.WasPressedThisFrame() || touchJumpFrame == Time.frameCount;
        public bool InteractPressed => interact.WasPressedThisFrame() || touchInteractFrame == Time.frameCount;
        public bool MapPressed => map.WasPressedThisFrame() || touchMapFrame == Time.frameCount;
        public bool BagPressed => bag.WasPressedThisFrame() || touchBagFrame == Time.frameCount;

        public bool PausePressed => pause.WasPressedThisFrame() || touchPauseFrame == Time.frameCount;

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
            boost = Button("Boost", "<Keyboard>/leftShift", "<Gamepad>/rightTrigger");
            slide = Button("Board", "<Keyboard>/leftCtrl", "<Keyboard>/c", "<Keyboard>/f", "<Gamepad>/buttonEast");
            interact = Button("Interact", "<Keyboard>/e", "<Gamepad>/buttonWest");
            map = Button("Map", "<Keyboard>/m", "<Gamepad>/select");
            bag = Button("Bag", "<Keyboard>/b", "<Gamepad>/buttonNorth");
            pause = Button("Pause", "<Keyboard>/escape", "<Keyboard>/p", "<Gamepad>/start");
        }

        static InputAction Button(string name, params string[] paths)
        {
            var action = new InputAction(name, InputActionType.Button);
            foreach (var path in paths) action.AddBinding(path);
            return action;
        }

        InputAction[] All => new[] { move, mouseLook, padLook, jump, sprint, boost, slide, interact, map, bag, pause };

        void OnEnable() { foreach (var a in All) a.Enable(); }
        void OnDisable() { foreach (var a in All) a.Disable(); }
        void OnDestroy() { foreach (var a in All) a.Dispose(); }

        void Start()
        {
            TouchMode = Application.isMobilePlatform;
            if (!TouchMode && !DuneGlider.UI.GameMenu.IsOpen) Cursor.lockState = CursorLockMode.Locked;
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
            // Clicking the view locks the cursor again (web/desktop); mouse look stays independent of WASD.
            var mouse = Mouse.current;
            if (!TouchMode && !DuneGlider.UI.ChoiceMenu.IsOpen && !DuneGlider.UI.GameMenu.IsOpen && mouse != null && mouse.leftButton.wasPressedThisFrame &&
                Cursor.lockState != CursorLockMode.Locked)
                Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
