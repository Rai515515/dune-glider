// T66: one simple list menu for everything (shops, job board, bag, sleeping). Keys 1-9, W/S + E, Q to leave,
// mouse, gamepad and touch. While it is open the player stands still (DialogueBox.IsOpen is true).
using System;
using System.Collections.Generic;
using DuneGlider.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DuneGlider.UI
{
    public class ChoiceMenu : MonoBehaviour
    {
        public class Row
        {
            public string label, right, detail;
            public bool enabled = true;
            public Action pick;      // called after the menu has closed; it may open the menu again

            public Row(string label, string right, string detail, bool enabled, Action pick)
            {
                this.label = label; this.right = right; this.detail = detail;
                this.enabled = enabled; this.pick = pick;
            }
        }

        const float RowHeight = 46f, Top = 118f;

        static ChoiceMenu instance;
        static string lastTitle;

        string title, note;
        List<Row> rows;
        int index;
        int openedFrame;
        bool open;
        PlayerInputReader input;
        GUIStyle titleStyle, rowStyle, rightStyle, noteStyle;

        public static bool IsOpen => instance != null && instance.open;

        // The last row should always be a way out ("Leave").
        public static void Show(string title, string note, List<Row> rows)
        {
            if (rows == null || rows.Count == 0) return;
            if (instance == null) instance = new GameObject("ChoiceMenu").AddComponent<ChoiceMenu>();
            var m = instance;
            m.index = title == lastTitle ? Mathf.Clamp(m.index, 0, rows.Count - 1) : 0;
            lastTitle = title;
            m.title = title;
            m.note = note;
            m.rows = rows;
            m.open = true;
            m.openedFrame = Time.frameCount;
            if (!PlayerInputReader.TouchMode) Cursor.lockState = CursorLockMode.None;
        }

        static void Close()
        {
            if (instance == null || !instance.open) return;
            instance.open = false;
            DialogueBox.ClosedFrame = Time.frameCount;
            if (!PlayerInputReader.TouchMode) Cursor.lockState = CursorLockMode.Locked;
        }

        void Pick(int i)
        {
            if (rows == null || i < 0 || i >= rows.Count) return;
            index = i;
            var row = rows[i];
            if (!row.enabled) return;
            Close();
            row.pick?.Invoke();
        }

        static float Scale => Mathf.Max(1f, Screen.height) / 720f;

        static Rect Box()
        {
            float width = Screen.width / Scale;
            float w = Mathf.Min(width - 60f, 820f);
            return new Rect((width - w) * 0.5f, 60f, w, 600f);
        }

        Rect RowRect(int i)
        {
            Rect b = Box();
            return new Rect(b.x + 20f, b.y + Top + i * RowHeight, b.width - 40f, RowHeight - 6f);
        }

        int RowAt(Vector2 screen)
        {
            if (rows == null) return -1;
            Vector2 p = new Vector2(screen.x, Screen.height - screen.y) / Scale;
            for (int i = 0; i < rows.Count; i++) if (RowRect(i).Contains(p)) return i;
            return -1;
        }

        void Update()
        {
            if (!open || rows == null || Time.frameCount == openedFrame) return;
            if (input == null) input = FindAnyObjectByType<PlayerInputReader>();

            var touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.wasPressedThisFrame)
            {
                Pick(RowAt(touch.primaryTouch.position.ReadValue()));
                return;
            }
            var mouse = Mouse.current;
            if (mouse != null)
            {
                int over = RowAt(mouse.position.ReadValue());
                if (over >= 0 && mouse.delta.ReadValue().sqrMagnitude > 0f) index = over;
                if (over >= 0 && mouse.leftButton.wasPressedThisFrame) { Pick(over); return; }
            }

            int step = 0;
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame) step = -1;
                if (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame) step = 1;
                if (k.qKey.wasPressedThisFrame) { Pick(rows.Count - 1); return; }
                if (k.enterKey.wasPressedThisFrame) { Pick(index); return; }
                for (int i = 0; i < rows.Count && i < 9; i++)
                    if (k[Key.Digit1 + i].wasPressedThisFrame) { Pick(i); return; }
            }
            var pad = Gamepad.current;
            if (pad != null)
            {
                if (pad.dpad.up.wasPressedThisFrame) step = -1;
                if (pad.dpad.down.wasPressedThisFrame) step = 1;
                if (pad.buttonEast.wasPressedThisFrame) { Pick(rows.Count - 1); return; }
            }
            if (step != 0) index = (index + step + rows.Count) % rows.Count;
            if (input != null && input.enabled && input.InteractPressed) Pick(index);
        }

        void OnGUI()
        {
            if (!open || rows == null) return;
            GUI.matrix = Matrix4x4.Scale(new Vector3(Scale, Scale, 1f));
            if (titleStyle == null)
            {
                titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold };
                rowStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.MiddleLeft };
                rightStyle = new GUIStyle(rowStyle) { alignment = TextAnchor.MiddleRight };
                noteStyle = new GUIStyle(GUI.skin.label) { fontSize = 17, wordWrap = true };
            }
            Rect b = Box();
            Fill(b, new Color(0.07f, 0.05f, 0.035f, 0.93f));
            GUI.Label(new Rect(b.x + 24f, b.y + 14f, b.width - 48f, 36f), title ?? "", titleStyle);
            GUI.Label(new Rect(b.x + 24f, b.y + 54f, b.width - 48f, 56f), note ?? "", noteStyle);
            for (int i = 0; i < rows.Count; i++)
            {
                Rect r = RowRect(i);
                Fill(r, i == index ? new Color(0.72f, 0.42f, 0.2f, 0.85f) : new Color(1f, 0.9f, 0.75f, 0.08f));
                GUI.color = rows[i].enabled ? Color.white : new Color(1f, 1f, 1f, 0.45f);
                GUI.Label(new Rect(r.x + 14f, r.y, r.width - 28f, r.height), (i + 1) + ".  " + rows[i].label, rowStyle);
                GUI.Label(new Rect(r.x + 14f, r.y, r.width - 28f, r.height), rows[i].right ?? "", rightStyle);
                GUI.color = Color.white;
            }
            GUI.Label(new Rect(b.x + 24f, b.yMax - 62f, b.width - 48f, 52f), rows[index].detail ?? "", noteStyle);
        }

        static void Fill(Rect r, Color c)
        {
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
