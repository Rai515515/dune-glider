// T66: one simple list menu for everything (shops, job board, bag, sleeping). Keys 1-9, W/S + E, Q to leave,
// mouse, gamepad and touch. T81: list on the left, the chosen thing on the right. While it is open the player stands still (DialogueBox.IsOpen is true).
using System;
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Sound;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DuneGlider.UI
{
    public class ChoiceMenu : MonoBehaviour
    {
        public class Row
        {
            public string label, right, detail, icon;   // icon: empty = chosen from the words (Ui.IconFor)
            public bool enabled = true;
            public Action pick;      // called after the menu has closed; it may open the menu again

            public Row(string label, string right, string detail, bool enabled, Action pick)
            {
                this.label = label; this.right = right; this.detail = detail;
                this.enabled = enabled; this.pick = pick;
            }
        }

        static ChoiceMenu instance;
        static string lastTitle;

        string title, note;
        List<Row> rows;
        int index;
        int openedFrame;
        bool open;
        PlayerInputReader input;
        CourierState courier;
        float openedAt, movedAt, closedAt = -9f;

        public static bool IsOpen => instance != null && instance.open;

        // T85: for the automatic test: what is offered, and choosing it.
        public static List<Row> Rows => IsOpen ? instance.rows : null;
        public static void Choose(int i) { if (IsOpen) instance.Pick(i); }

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
            m.useGUILayout = false;
            m.movedAt = Ui.Now;
            if (Ui.Now - m.closedAt > 0.25f) { m.openedAt = Ui.Now; Sfx.Play(Sfx.Open, 0.3f); }   // buying opens it again: no new flight
            m.open = true;
            m.openedFrame = Time.frameCount;
            if (!PlayerInputReader.TouchMode) Cursor.lockState = CursorLockMode.None;
        }

        static void Close()
        {
            if (instance == null || !instance.open) return;
            instance.open = false;
            instance.closedAt = Ui.Now;
            DialogueBox.ClosedFrame = Time.frameCount;
            if (!PlayerInputReader.TouchMode) Cursor.lockState = CursorLockMode.Locked;
        }

        void Pick(int i)
        {
            if (rows == null || i < 0 || i >= rows.Count) return;
            index = i;
            var row = rows[i];
            if (!row.enabled) { Sfx.Play(Sfx.Bad, 0.2f); return; }
            Sfx.Play(Sfx.Tick, 0.35f);
            Close();
            row.pick?.Invoke();
        }

        // List on the left, the chosen thing big on the right.
        static Rect Box()
        {
            float w = Mathf.Min(Ui.Width - 70f, 1040f);
            return new Rect((Ui.Width - w) * 0.5f, 62f, w, 598f);
        }

        const float ListTop = 146f;

        Rect RowRect(int i)
        {
            Rect b = Box();
            float step = Mathf.Min(60f, (b.height - ListTop - 28f) / Mathf.Max(1, rows.Count));
            return new Rect(b.x + 32f, b.y + ListTop + i * step, b.width * 0.60f - 44f, step - 7f);
        }

        int RowAt(Vector2 screen)
        {
            if (rows == null) return -1;
            Vector2 p = new Vector2(screen.x, Screen.height - screen.y) / Ui.Scale;
            for (int i = 0; i < rows.Count; i++) if (RowRect(i).Contains(p)) return i;
            return -1;
        }

        static bool OnCard(Vector2 screen)
        {
            Rect b = Box();
            Vector2 p = new Vector2(screen.x, Screen.height - screen.y) / Ui.Scale;
            return p.x > b.x + b.width * 0.60f && p.x < b.xMax && p.y > b.y + ListTop && p.y < b.yMax;
        }

        void Update()
        {
            if (!open || rows == null || Time.frameCount == openedFrame) return;
            if (input == null) input = FindAnyObjectByType<PlayerInputReader>();

            var touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.wasPressedThisFrame)
            {
                // First tap shows what it is, a second tap (or a tap on the big card) takes it.
                Vector2 finger = touch.primaryTouch.position.ReadValue();
                int hit = RowAt(finger);
                if (hit < 0) { if (OnCard(finger)) Pick(index); return; }
                if (hit == index || string.IsNullOrEmpty(rows[hit].detail)) Pick(hit); else Move(hit);
                return;
            }
            var mouse = Mouse.current;
            if (mouse != null)
            {
                int over = RowAt(mouse.position.ReadValue());
                if (over >= 0 && over != index && mouse.delta.ReadValue().sqrMagnitude > 0f) Move(over);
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
            if (step != 0) Move((index + step + rows.Count) % rows.Count);
            if (input != null && input.enabled && input.InteractPressed) Pick(index);
        }

        void Move(int to)
        {
            index = to;
            movedAt = Ui.Now;
            Sfx.Play(Sfx.Tick, 0.16f);
        }

        void OnGUI()
        {
            if (!open || rows == null || !Ui.Painting) return;
            GUI.depth = -5;
            float ease = Ui.Ease(openedAt, 0.32f);
            Ui.Fill(new Rect(0f, 0f, Ui.Width, 720f), new Color(0.02f, 0.02f, 0.06f, 0.5f * ease));
            Ui.Alpha = ease;
            Ui.Shift = new Vector2(0f, 26f * (1f - ease));
            Rect b = Box();
            Ui.Panel(b);
            Ui.Band(new Rect(b.x + 32f, b.y + 100f, b.width - 64f, 26f));
            Purse(b);
            float note = b.width - 250f;
            bool plain = string.IsNullOrEmpty(this.note);
            Ui.Text(new Rect(b.x + 36f, b.y + (plain ? 22f : 14f), note, 52f), title, Face.Head, 36f, Ui.Brass);
            Ui.Text(new Rect(b.x + 38f, b.y + 58f, note, 40f), this.note, Face.Body, this.note != null && this.note.Length > 90 ? 17f : 19f, Ui.Ivory, TextAnchor.UpperLeft, true);
            for (int i = 0; i < rows.Count; i++) DrawRow(i);
            Detail(b);
            Ui.Alpha = 1f;
            Ui.Shift = Vector2.zero;
        }

        // Your coins, always in the same corner.
        void Purse(Rect b)
        {
            if (courier == null) courier = FindAnyObjectByType<CourierState>();
            if (courier == null) return;
            string text = courier.Money.ToString();
            float w = 58f + Ui.Measure(text, Face.Head, 27f);
            var r = new Rect(b.xMax - w - 38f, b.y + 32f, w, 42f);
            Ui.Plate(r, Ui.Indigo);
            Ui.Edge(r, Ui.Fade(Ui.Brass, 0.6f));
            Ui.Icon("coin", r.x + 24f, r.y + 21f, 30f, Ui.Brass);
            Ui.Text(new Rect(r.x + 44f, r.y, w, 42f), text, Face.Head, 27f, Ui.Ivory);
        }

        static string Plain(string label, out bool story)
        {
            story = label.StartsWith("* ");
            return story ? label.Substring(2) : label;
        }

        void DrawRow(int i)
        {
            Rect r = RowRect(i);
            var row = rows[i];
            bool on = i == index;
            string words = Plain(row.label, out bool story);
            if (on)
            {
                float slide = Ui.Ease(movedAt, 0.16f);
                Ui.Plate(new Rect(r.x, r.y, r.width * (0.92f + 0.08f * slide), r.height), Ui.Madder);
                Ui.Edge(new Rect(r.x, r.y, r.width * (0.92f + 0.08f * slide), r.height), Ui.Brass);
            }
            else Ui.Plate(r, Ui.Fade(Ui.Indigo, 0.8f));
            Color c = row.enabled ? Ui.Ivory : Ui.Fade(Ui.Ivory, on ? 0.6f : 0.4f);
            float mid = r.y + r.height * 0.5f, size = Mathf.Min(36f, r.height - 10f);
            Ui.Icon(row.icon ?? Ui.IconFor(words), r.x + 30f, mid, size, row.enabled ? (on ? Ui.Ivory : Ui.Brass) : c);
            float right = 0f;
            if (!string.IsNullOrEmpty(row.right))
            {
                bool price = row.right.EndsWith(" coins");
                string t = price ? row.right.Substring(0, row.right.Length - 6) : row.right;
                right = Ui.Measure(t, Face.Head, 21f) + (price ? 34f : 8f);
                Ui.Text(new Rect(r.xMax - right - 14f, r.y, right, r.height), t, Face.Head, 21f, c);
                if (price) Ui.Icon("coin", r.xMax - 28f, mid, 25f, row.enabled ? Ui.Brass : c);
            }
            float room = r.width - 70f - right - 24f - (story ? 26f : 0f), font = 23f, need = Ui.Measure(words, Face.Bold, font);
            if (need > room) font *= Mathf.Max(0.72f, room / need);
            if (story) Ui.Icon("diamond", r.x + 64f, mid, 19f, Ui.Brass);
            Ui.Text(new Rect(r.x + (story ? 80f : 58f), r.y, room + 20f, r.height), words, Face.Bold, font, c);
        }

        void Detail(Rect b)
        {
            var row = rows[index];
            string words = Plain(row.label, out bool story);
            float x = b.x + b.width * 0.60f + 6f, w = b.xMax - 32f - x, y = b.y + ListTop, h = b.height - ListTop - 34f;
            Ui.Plate(new Rect(x, y, w, h), Ui.Fade(Ui.Indigo, 0.62f), 14f);
            Ui.Edge(new Rect(x, y, w, h), Ui.Fade(Ui.Brass, 0.28f), 14f);
            float pop = Ui.Ease(movedAt, 0.25f), cx = x + w * 0.5f, disc = 134f * (0.86f + 0.14f * pop);
            Ui.Image("glow", new Rect(cx - 150f, y - 45f, 300f, 270f), Ui.Fade(Ui.Brass, 0.22f));
            Ui.Image("disc", new Rect(cx - disc * 0.5f, y + 90f - disc * 0.5f, disc, disc), Color.white);
            Ui.Icon(row.icon ?? Ui.IconFor(words), cx, y + 90f, 78f * (0.8f + 0.2f * pop), row.enabled ? Ui.Brass : Ui.Fade(Ui.Ivory, 0.5f));
            Ui.Text(new Rect(x + 18f, y + 166f, w - 36f, 62f), words, Face.Head, words.Length > 24 ? 22f : 27f, Ui.Ivory, TextAnchor.MiddleCenter, true);
            Ui.Ornament(cx, y + 238f, w * 0.8f, Ui.Fade(Ui.Brass, 0.8f));
            string about = story ? "This one moves your story on. " + row.detail : row.detail;
            Ui.Text(new Rect(x + 24f, y + 254f, w - 48f, 110f), about, Face.Body, 20f, Ui.Fade(Ui.Ivory, 0.92f), TextAnchor.UpperCenter, true);
            if (!row.enabled) return;
            if (PlayerInputReader.TouchMode)
                Ui.Text(new Rect(x, y + h - 38f, w, 26f), "Tap again to choose", Face.Bold, 16f, Ui.Fade(Ui.Ivory, 0.6f), TextAnchor.MiddleCenter);
            else
            {
                float k = Ui.KeyCap(cx - 48f, y + h - 40f, "E", 26f);
                Ui.Text(new Rect(cx - 40f + k, y + h - 40f, 100f, 26f), "Choose", Face.Bold, 18f, Ui.Fade(Ui.Ivory, 0.8f));
            }
        }
    }
}
