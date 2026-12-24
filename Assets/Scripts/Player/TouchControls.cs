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

        enum Role { Stick, Look, Jump, Board, Boost, Use, Map, Bag, Pause }

        readonly Dictionary<int, Role> fingers = new Dictionary<int, Role>();
        PlayerInputReader input;
        SlideController slide;
        Survival.Health life;
        Vector2 stickCentre, stickKnob;

        void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            slide = GetComponent<SlideController>();
            life = GetComponent<Survival.Health>();
            useGUILayout = false;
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
                case Role.Boost: return new Vector2(w - 236f, 630f);
                case Role.Board: return Riding ? new Vector2(w - 362f, 660f) : new Vector2(w - 236f, 630f);
                case Role.Use: return new Vector2(w - 90f, 450f);
                case Role.Map: return new Vector2(w - 156f, 168f);
                case Role.Bag: return new Vector2(w - 254f, 168f);
                case Role.Pause: return new Vector2(w - 58f, 168f);
                default: return new Vector2(w - 370f, 610f);
            }
        }

        float SizeOf(Role role) { return role == Role.Map || role == Role.Bag || role == Role.Pause || (role == Role.Board && Riding) ? smallButton : buttonSize; }

        Role Pick(Vector2 p)
        {
            for (Role r = Role.Jump; r <= Role.Pause; r++)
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
                    if (began && role == Role.Pause) input.touchPauseFrame = Time.frameCount;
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
            if (!Ui.Painting || (!PlayerInputReader.TouchMode && !Application.isMobilePlatform)) return;
            GUI.depth = 8;
            if (Screen.height > Screen.width)
            {
                Ui.Fill(new Rect(0f, 0f, Width, 720f), Ui.Fade(Ui.Ink, 0.9f));
                Ui.Icon("flip", Width * 0.5f, 300f, 90f, Ui.Brass);
                Ui.Text(new Rect(0f, 360f, Width, 40f), "Turn your phone sideways", Face.Head, Mathf.Min(26f, Width / 15f), Ui.Ivory, TextAnchor.MiddleCenter);
                return;
            }

            if (DialogueBox.IsOpen || (life != null && life.IsDead)) return;
            for (Role r = Role.Jump; r <= Role.Pause; r++)
                if (Shown(r)) Disc(r);

            bool held = fingers.ContainsValue(Role.Stick);
            Vector2 centre = held ? stickCentre : new Vector2(150f, 570f), knob = held ? stickKnob : centre;
            float big = stickRadius * 2.35f;
            Ui.Image("stick", new Rect(centre.x - big * 0.5f, centre.y - big * 0.5f, big, big), Ui.Fade(Color.white, held ? 0.95f : 0.7f));
            Ui.Image(held ? "disc_on" : "disc", new Rect(knob.x - 38f, knob.y - 38f, 76f, 76f), Ui.Fade(Color.white, held ? 1f : 0.85f));
        }

        string Picture(Role role)
        {
            switch (role)
            {
                case Role.Jump: return Riding && slide.InAir ? "flip" : "hop";
                case Role.Board: return "board";
                case Role.Boost: return "boost";
                case Role.Use: return DebugHud.PromptActive && DebugHud.Prompt.StartsWith("Talk") ? "talk" : "use";
                case Role.Map: return "map";
                case Role.Bag: return "bag";
                default: return "pause";
            }
        }

        void Disc(Role role)
        {
            Vector2 c = Button(role);
            bool small = SizeOf(role) == smallButton, down = fingers.ContainsValue(role);
            bool call = role == Role.Use && DebugHud.PromptActive;      // something to use right here
            float size = SizeOf(role) * (small ? 0.94f : 0.93f) * (down ? 0.93f : 1f);
            if (call) Ui.Image("glow", new Rect(c.x - size, c.y - size, size * 2f, size * 2f), Ui.Fade(Ui.Brass, 0.5f + 0.4f * Ui.Pulse(4f)));
            Ui.Image(down || call ? "disc_on" : "disc", new Rect(c.x - size * 0.5f, c.y - size * 0.5f, size, size), Color.white);
            if (role == Role.Boost) Ui.Ring(c.x, c.y, size * 1.12f, slide.Fuel, slide.Boosting ? new Color(1f, 0.55f, 0.2f) : slide.Fuel > 0.98f ? Ui.Teal : Ui.Brass);
            bool quiet = role == Role.Boost && slide.InCity;
            Color ink = quiet ? Ui.Fade(Ui.Ivory, 0.4f) : Ui.Ivory;
            if (small)
            {
                if (role == Role.Board)
                {
                    Ui.Icon("board", c.x, c.y - 7f, 34f, ink);
                    Ui.Text(new Rect(c.x - 40f, c.y + 8f, 80f, 20f), "OFF", Face.Head, 14f, ink, TextAnchor.MiddleCenter);
                }
                else Ui.Icon(Picture(role), c.x, c.y, 44f, ink);
                return;
            }
            Ui.Icon(Picture(role), c.x, c.y - 10f, 60f, ink);
            Ui.Text(new Rect(c.x - 60f, c.y + 21f, 120f, 24f), Name(role), Face.Head, 18f, ink, TextAnchor.MiddleCenter);
        }
    }
}
