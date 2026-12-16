// On-screen controls for phones: stick on the left, buttons and look-drag on the right.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace DuneGlider.Player
{
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(PlayerInputReader))]
    public class TouchControls : MonoBehaviour
    {
        public bool showCombat;              // STAB and THROW buttons
        public float stickRadius = 80f;      // screen units (screen is 720 high)
        public float lookDegrees = 0.25f;    // camera degrees per screen unit dragged

        enum Role { Stick, Look, Jump, Slide, Use, Stab, Throw }

        readonly Dictionary<int, Role> fingers = new Dictionary<int, Role>();
        PlayerInputReader input;
        Vector2 stickCentre, stickKnob;
        GUIStyle label;

        void Awake() { input = GetComponent<PlayerInputReader>(); }
        void OnEnable() { EnhancedTouchSupport.Enable(); }
        void OnDisable() { EnhancedTouchSupport.Disable(); }

        static float Scale => Mathf.Max(1f, Screen.height) / 720f;
        static float Width => Screen.width / Scale;

        Vector2 Button(Role role)
        {
            float w = Width;
            switch (role)
            {
                case Role.Jump: return new Vector2(w - 90f, 600f);
                case Role.Slide: return new Vector2(w - 230f, 630f);
                case Role.Use: return new Vector2(w - 90f, 460f);
                case Role.Stab: return new Vector2(w - 230f, 490f);
                default: return new Vector2(w - 370f, 610f);
            }
        }

        bool Shown(Role role) { return showCombat || (role != Role.Stab && role != Role.Throw); }

        Role Pick(Vector2 p)
        {
            for (Role r = Role.Jump; r <= Role.Throw; r++)
                if (Shown(r) && Vector2.Distance(p, Button(r)) < 68f) return r;
            return p.x < Width * 0.4f ? Role.Stick : Role.Look;
        }

        void Update()
        {
            input.touchMove = Vector2.zero;
            input.touchLook = Vector2.zero;
            input.touchSprint = input.touchSlide = input.touchAim = false;

            foreach (var touch in Touch.activeTouches)
            {
                PlayerInputReader.TouchMode = true;
                Vector2 p = new Vector2(touch.screenPosition.x, Screen.height - touch.screenPosition.y) / Scale;
                int id = touch.touchId;
                bool ended = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;

                if (!fingers.TryGetValue(id, out Role role))
                {
                    role = Pick(p);
                    fingers[id] = role;
                    if (role == Role.Stick) stickCentre = stickKnob = p;
                    if (role == Role.Jump) input.touchJumpFrame = Time.frameCount;
                    if (role == Role.Use) input.touchInteractFrame = Time.frameCount;
                    if (role == Role.Stab) input.touchAttackFrame = Time.frameCount;
                }

                if (role == Role.Stick)
                {
                    Vector2 d = (p - stickCentre) / stickRadius;
                    stickKnob = stickCentre + Vector2.ClampMagnitude(d, 1f) * stickRadius;
                    input.touchMove = Vector2.ClampMagnitude(new Vector2(d.x, -d.y), 1f);
                    input.touchSprint = d.magnitude > 1.3f;   // drag well past the ring to run
                }
                else if (role == Role.Look)
                {
                    Vector2 d = touch.delta / Scale;
                    input.touchLook += d * lookDegrees;
                }
                else if (role == Role.Slide) input.touchSlide = !ended;
                else if (role == Role.Throw)
                {
                    if (ended) input.touchAimReleaseFrame = Time.frameCount;
                    input.touchAim = !ended;
                }

                if (ended) fingers.Remove(id);
            }
        }

        void OnGUI()
        {
            if (!PlayerInputReader.TouchMode && !Application.isMobilePlatform) return;
            GUI.matrix = Matrix4x4.Scale(new Vector3(Scale, Scale, 1f));
            if (label == null)
                label = new GUIStyle(GUI.skin.box) { fontSize = 22, alignment = TextAnchor.MiddleCenter };

            if (Screen.height > Screen.width)
                GUI.Box(new Rect(Width / 2f - 180f, 300f, 360f, 50f), "Turn your phone sideways", label);

            for (Role r = Role.Jump; r <= Role.Throw; r++)
                if (Shown(r)) Box(Button(r), 116f, r.ToString().ToUpperInvariant());

            bool held = fingers.ContainsValue(Role.Stick);
            Vector2 centre = held ? stickCentre : new Vector2(150f, 570f);
            Box(centre, stickRadius * 2f, "");
            Box(held ? stickKnob : centre, 60f, "");
        }

        void Box(Vector2 centre, float size, string text)
        {
            GUI.color = new Color(1f, 1f, 1f, 0.65f);
            GUI.Box(new Rect(centre.x - size / 2f, centre.y - size / 2f, size, size), text, label);
            GUI.color = Color.white;
        }
    }
}
