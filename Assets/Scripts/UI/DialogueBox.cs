// Bottom-of-screen dialogue box. Static Show(); Interact or tap advances the lines.
using DuneGlider.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DuneGlider.UI
{
    public class DialogueBox : MonoBehaviour
    {
        static DialogueBox instance;

        string speaker;
        string[] lines;
        int index;
        System.Action onDone;
        GameObject owner;
        bool open;
        int openedFrame;
        PlayerInputReader input;
        GUIStyle speakerStyle, lineStyle, hintStyle;

        // True while anything that needs the player's hands is open: talking, a menu (T66) or the map (T71).
        public static bool IsOpen => (instance != null && instance.open) || ChoiceMenu.IsOpen || MapScreen.IsOpen;

        // T66: the press that closed a box or menu must not use the thing in front of Sora again.
        public static int ClosedFrame = -1;

        // The GameObject whose dialogue is open (used by NpcAnimator to play the talk clip).
        public static GameObject Owner => instance != null && instance.open ? instance.owner : null;

        public static void Show(string speaker, string[] lines, System.Action onDone)
        {
            Show(speaker, lines, onDone, null);
        }

        public static void Show(string speaker, string[] lines, System.Action onDone, GameObject owner)
        {
            if (lines == null || lines.Length == 0) { onDone?.Invoke(); return; }
            if (instance == null)
                instance = new GameObject("DialogueBox").AddComponent<DialogueBox>();
            instance.speaker = speaker;
            instance.lines = lines;
            instance.index = 0;
            instance.onDone = onDone;
            instance.owner = owner;
            instance.open = true;
            instance.openedFrame = Time.frameCount;
        }

        // Closes the box without calling onDone (used by the photo tour).
        public static void ForceClose()
        {
            if (instance == null) return;
            instance.open = false;
            instance.lines = null;
            instance.onDone = null;
            instance.owner = null;
        }

        void Update()
        {
            if (!open) return;
            if (input == null) input = FindAnyObjectByType<PlayerInputReader>();
            if (Time.frameCount == openedFrame) return; // the press that opened it must not skip line 1

            bool advance = input != null && input.enabled && input.InteractPressed;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) advance = true;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) advance = true;
            if (advance) Next();
        }

        void Next()
        {
            index++;
            if (index < lines.Length) return;
            open = false;
            ClosedFrame = Time.frameCount;
            var done = onDone;
            onDone = null;
            lines = null;
            owner = null;
            if (done != null) done();
        }

        void OnGUI()
        {
            if (!open || lines == null) return;
            float scale = Screen.height / 720f;
            if (scale <= 0f) return;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;

            if (speakerStyle == null)
            {
                speakerStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
                lineStyle = new GUIStyle(GUI.skin.label) { fontSize = 19, wordWrap = true };
                hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, alignment = TextAnchor.LowerRight };
            }

            float w = Mathf.Min(width - 120f, 900f);
            float x = (width - w) / 2f;
            float y = 510f;
            float h = 180f;
            GUI.color = new Color(0.05f, 0.04f, 0.03f, 0.82f);
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(x + 24f, y + 12f, w - 48f, 30f), speaker ?? "", speakerStyle);
            int i = Mathf.Clamp(index, 0, lines.Length - 1);
            GUI.Label(new Rect(x + 24f, y + 46f, w - 48f, 86f), lines[i] ?? "", lineStyle);
            GUI.Label(new Rect(x + 24f, y + 140f, w - 48f, 26f), "[E] / tap: next", hintStyle);
        }
    }
}
