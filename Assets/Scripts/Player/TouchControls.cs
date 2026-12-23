// On-screen controls for phones: stick on the left, buttons and look-drag on the right.
using System.Collections.Generic;
using DuneGlider.UI;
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
        public float stickRadius = 80f;      // screen units (screen is 720 high)
        public float buttonSize = 132f;      // screen units: about half an inch on a 6-inch phone
        public float lookDegrees = 0.25f;    // camera degrees per screen unit dragged

        public float smallButton = 84f;      // MAP and BAG (T71)

        enum Role { Stick, Look, Jump, Board, Boost, Use, Map, Bag }

        readonly Dictionary<int, Role> fingers = new Dictionary<int, Role>();
        PlayerInputReader input;
        SlideController slide;
        Vector2 stickCentre, stickKnob;
        GUIStyle label;

        void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            slide = GetComponent<SlideController>();
        }

        bool Riding => slide != null && slide.IsSliding;
        // T74: BOOST exists only on the board; the BOARD button becomes a small OFF button there.
        bool Shown(Role role) { return role != Role.Boost || Riding; }

        string Name(Role role)
        {
            if (role == Role.Board) return Riding ? "OFF" : "BOARD";
            if (role == Role.Jump && Riding) return slide.InAir ? "FLIP" : "HOP";
            return role.ToString().ToUpperInvariant();
        }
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
                case Role.Boost: return new Vector2(w - 230f, 630f);
                case Role.Board: return Riding ? new Vector2(w - 252f, 122f) : new Vector2(w - 230f, 630f);
                case Role.Use: return new Vector2(w - 90f, 450f);
                case Role.Map: return new Vector2(w - 60f, 122f);
                case Role.Bag: return new Vector2(w - 156f, 122f);
                default: return new Vector2(w - 370f, 610f);
            }
        }

        float SizeOf(Role role) { return role == Role.Map || role == Role.Bag || (role == Role.Board && Riding) ? smallButton : buttonSize; }

        Role Pick(Vector2 p)
        {
            for (Role r = Role.Jump; r <= Role.Bag; r++)
                if (Shown(r) && Vector2.Distance(p, Button(r)) < SizeOf(r) * 0.6f) return r;
            return p.x < Width * 0.4f ? Role.Stick : Role.Look;
        }

        void Update()
        {
            input.touchMove = Vector2.zero;
            input.touchLook = Vector2.zero;
            input.touchSprint = input.touchBoost = false;

            // The map closes with any tap (T71).
            if (MapScreen.IsOpen && Touch.activeTouches.Count > 0 &&
                Touch.activeTouches[0].phase == TouchPhase.Began)
                input.touchMapFrame = Time.frameCount;

            // While talking, the DialogueBox itself takes taps to advance lines.
            if (DialogueBox.IsOpen)
            {
                fingers.Clear();
                return;
            }
            if (!Application.isMobilePlatform && Touch.activeTouches.Count == 0)
                PlayerInputReader.TouchMode = false;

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
                    bool began = touch.phase == TouchPhase.Began;   // a finger still down from a menu must not press again
                    if (began && role == Role.Jump) input.touchJumpFrame = Time.frameCount;
                    if (began && role == Role.Board) input.touchBoardFrame = Time.frameCount;
                    if (began && role == Role.Use) input.touchInteractFrame = Time.frameCount;
                    if (began && role == Role.Map) input.touchMapFrame = Time.frameCount;
                    if (began && role == Role.Bag) input.touchBagFrame = Time.frameCount;
                }

                if (role == Role.Stick)
                {
                    Vector2 d = (p - stickCentre) / stickRadius;
                    stickKnob = stickCentre + Vector2.ClampMagnitude(d, 1f) * stickRadius;
                    input.touchMove = Vector2.ClampMagnitude(new Vector2(d.x, -d.y), 1f);
                    input.touchSprint = d.magnitude > 1.25f && !Riding;   // drag past the ring to run
                }
                else if (role == Role.Look)
                {
                    Vector2 d = touch.delta / Scale;
                    input.touchLook += d * lookDegrees;
                }
                else if (role == Role.Boost) input.touchBoost = !ended;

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

            if (DialogueBox.IsOpen) return;
            for (Role r = Role.Jump; r <= Role.Bag; r++)
                if (Shown(r)) Box(Button(r), SizeOf(r), Name(r));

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
