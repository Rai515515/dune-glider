// Talking: the words at the bottom, letter by letter, while the camera looks at the speaker's face (T81).
// T82: a line may say who speaks: "Sora|words". "|words" is told by nobody. The camera cuts to the speaker.
// Static Show(); Interact or a tap first finishes the line, then goes on to the next one.
using DuneGlider.CameraRig;
using DuneGlider.Player;
using DuneGlider.Sound;
using DuneGlider.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DuneGlider.UI
{
    public class DialogueBox : MonoBehaviour
    {
        const float LettersPerSecond = 58f;

        static DialogueBox instance;

        string speaker;
        string[] lines;
        int index;
        System.Action onDone;
        GameObject owner;
        GameObject focus;     // who speaks this line
        Transform head;
        bool open, black;
        string who, words;    // this line: name and words
        int openedFrame;
        float openedAt, lineAt;
        PlayerInputReader input;
        readonly RaycastHit[] shotHits = new RaycastHit[16];
        readonly Collider[] shotOverlaps = new Collider[16];

        // True while anything that needs the player's hands is open: talking, a menu, the map or the title/pause screen.
        public static bool IsOpen => (instance != null && instance.open) || ChoiceMenu.IsOpen || MapScreen.IsOpen || GameMenu.IsOpen || ActCard.StoryOpen;

        // T66: the press that closed a box or menu must not use the thing in front of Sora again.
        public static int ClosedFrame = -1;

        // T85: for the automatic test.
        public static bool Talking => instance != null && instance.open;
        public static string[] Lines => Talking ? instance.lines : null;
        public static string Unseen => Talking && !instance.black && !string.IsNullOrEmpty(instance.who) && instance.focus == null ? instance.who : null;

        public static string Words => Talking ? instance.words : null;

        // Where the talking camera stands for a speaker with this head, facing "ahead" (flat, length 1).
        public static Vector3 ShotFrom(Vector3 head, Vector3 ahead, out Vector3 face)
        {
            face = head + Vector3.up * 0.06f;
            return face + ahead * 1.3f + Vector3.Cross(Vector3.up, ahead) * 0.42f + Vector3.up * 0.03f;
        }

        // P3: a soft light by the camera so a face in shade can be read. The test switches it off to compare.
        public static bool FillOn = true;
        public static Transform Head => Talking && !instance.black ? instance.head : null;
        Light fill;

        void Fill(bool on, Vector3 place)
        {
            if (!on) { if (fill != null) fill.enabled = false; return; }
            if (fill == null)
            {
                fill = new GameObject("FaceFill").AddComponent<Light>();
                fill.transform.SetParent(transform, false);
                fill.type = LightType.Point;
                fill.color = new Color(1f, 0.9f, 0.78f);
                fill.range = 3.2f;
                fill.intensity = 1.6f;
                fill.shadows = LightShadows.None;
            }
            fill.transform.position = place + Vector3.up * 0.25f;
            fill.enabled = FillOn;
        }

        // The GameObject whose dialogue is open (used by NpcAnimator to play the talk clip).
        public static GameObject Owner => instance != null && instance.open ? instance.focus : null;

        public static void Show(string speaker, string[] lines, System.Action onDone)
        {
            Show(speaker, lines, onDone, null);
        }

        public static void Show(string speaker, string[] lines, System.Action onDone, GameObject owner)
        {
            if (lines == null || lines.Length == 0) { onDone?.Invoke(); return; }
            if (instance == null)
                instance = new GameObject("DialogueBox").AddComponent<DialogueBox>();
            var me = instance;
            if (!me.open) me.openedAt = Ui.Now;
            me.useGUILayout = false;
            me.speaker = speaker;
            me.lines = lines;
            me.index = 0;
            me.onDone = onDone;
            me.owner = owner;
            me.focus = owner;
            me.black = false;
            me.head = HeadOf(owner);
            me.Speak();
            me.open = true;
            me.openedFrame = Time.frameCount;
            Sfx.Play(Sfx.Open, 0.25f);
        }

        // T82: a story scene. black = it happens far away, so only the words are shown.
        public static void Scene(string[] lines, bool black, System.Action onDone, GameObject owner)
        {
            Show("", lines, onDone, owner);
            if (instance != null && instance.open) instance.black = black;
        }

        // Splits "Name|words" and turns the camera to that person.
        void Speak()
        {
            string line = lines[index] ?? "";
            int cut = line.IndexOf('|');
            who = cut >= 0 ? line.Substring(0, cut) : speaker;
            words = cut >= 0 ? line.Substring(cut + 1) : line;
            lineAt = Ui.Now;
            // Narration belongs to nobody: stop the previous actor talking and release the close-up.
            if (cut == 0 || string.IsNullOrEmpty(who)) { focus = null; head = null; return; }
            focus = cut < 0 || who == speaker ? owner : StoryActor.Find(who, Sora());
            head = HeadOf(focus);
        }

        GameObject Sora()
        {
            if (input == null) input = FindAnyObjectByType<PlayerInputReader>();
            return input != null ? input.gameObject : null;
        }

        static Transform HeadOf(GameObject who)
        {
            var body = who != null ? who.GetComponentInChildren<Animator>() : null;
            return body != null && body.isHuman ? body.GetBoneTransform(HumanBodyBones.Head) : null;
        }

        // Closes the box without calling onDone (used by the photo tour).
        public static void ForceClose()
        {
            if (instance == null) return;
            instance.open = false;
            instance.Fill(false, default);
            instance.lines = null;
            instance.onDone = null;
            instance.owner = instance.focus = null;
        }

        int Shown => Mathf.FloorToInt((Ui.Now - lineAt) * LettersPerSecond);

        void Update()
        {
            if (!open) return;
            LookAtSpeaker();
            if (input == null) input = FindAnyObjectByType<PlayerInputReader>();
            if (Time.frameCount == openedFrame) return; // the press that opened it must not skip line 1

            bool advance = input != null && input.enabled && input.InteractPressed;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) advance = true;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) advance = true;
            if (!advance) return;
            if (Shown < words.Length) { lineAt = -999f; return; }
            Next();
        }

        // Over Sora's shoulder, close to the face. People without a head bone keep the normal camera.
        void LookAtSpeaker()
        {
            if (black || focus == null || head == null) { Fill(false, default); return; }
            if (!DialogueShot.TryFind(head.position, focus.transform.forward, focus.transform,
                    shotHits, shotOverlaps, out var place, out var face))
            {
                Fill(false, default);   // no stale light from the last successful close-up
                return;
            }
            // Keep the face above the dialogue panel, whichever shoulder has space.
            ThirdPersonCamera.Shot(place, face + Vector3.down * 0.19f, 43f, 3.2f);
            Fill(true, place);
        }

        void Next()
        {
            index++;
            if (index < lines.Length) { Speak(); Sfx.Play(Sfx.Tick, 0.18f); return; }
            open = false;
            Fill(false, default);
            ClosedFrame = Time.frameCount;
            var done = onDone;
            onDone = null;
            lines = null;
            owner = focus = null;
            if (done != null) done();
        }

        void OnGUI()
        {
            if (!open || lines == null || !Ui.Painting) return;
            GUI.depth = 0;
            float width = Ui.Width, ease = Ui.Ease(openedAt, 0.4f);
            if (black) Ui.Fill(new Rect(0f, 0f, width, 720f), Color.black);
            // Cinema bars.
            Ui.Fill(new Rect(0f, 0f, width, 54f * ease), Color.black);
            Ui.Image("fade_down", new Rect(0f, 430f, width, 290f), new Color(0.02f, 0.02f, 0.06f, 0.82f * ease));

            float w = Mathf.Min(width - 150f, 960f), x = (width - w) * 0.5f, y = 528f;
            Ui.Alpha = ease;
            Ui.Shift = new Vector2(0f, 40f * (1f - ease));
            Ui.Panel(new Rect(x, y, w, 160f));
            Ui.Band(new Rect(x + 34f, y - 1f, w - 68f, 14f));
            if (!string.IsNullOrEmpty(who))
            {
                float name = Ui.Measure(who, Face.Head, 25f) + 52f;
                Ui.Plate(new Rect(x + 34f, y - 28f, name, 44f), who == StoryActor.Sora ? Ui.Indigo : Ui.Madder, 11f);
                Ui.Edge(new Rect(x + 34f, y - 28f, name, 44f), Ui.Brass, 11f);
                Ui.Text(new Rect(x + 34f, y - 28f, name, 44f), who, Face.Head, 25f, Ui.Ivory, TextAnchor.MiddleCenter);
            }

            string line = words;
            int n = Shown;
            // The hidden rest of the line stays in place, clear, so words never jump to the next row.
            string shown = n >= line.Length ? line : line.Substring(0, WordEnd(line, n));
            Ui.Text(new Rect(x + 40f, y + 34f, w - 80f, 92f), shown, Face.Body, 26f, string.IsNullOrEmpty(who) ? Ui.Fade(Ui.Ivory, 0.72f) : Ui.Ivory, TextAnchor.UpperLeft, true);

            for (int i = 0; i < lines.Length && lines.Length > 1; i++)
                Ui.Icon("diamond", x + 46f + i * Mathf.Min(18f, 640f / lines.Length), y + 136f, 14f, i <= index ? Ui.Brass : Ui.Fade(Ui.Ivory, 0.28f));
            if (n >= line.Length)
            {
                float nod = Ui.Pulse(5f);
                if (PlayerInputReader.TouchMode)
                    Ui.Text(new Rect(x + w - 190f, y + 122f, 130f, 28f), "Tap", Face.Bold, 17f, Ui.Fade(Ui.Ivory, 0.75f), TextAnchor.MiddleRight);
                else Ui.KeyCap(x + w - 88f, y + 123f, "E", 26f);
                Ui.IconTurned("arrow", x + w - 40f + nod * 5f, y + 136f, 22f, 90f, Ui.Brass);
            }
            Ui.Alpha = 1f;
            Ui.Shift = Vector2.zero;
        }

        // Whole words appear, so a half word never wraps and jumps.
        static int WordEnd(string line, int n)
        {
            n = Mathf.Clamp(n, 0, line.Length);
            while (n < line.Length && line[n] != ' ') n++;
            return n;
        }
    }
}
