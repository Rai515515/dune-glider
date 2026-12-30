// Big message across the screen (reward, "ACT 1 COMPLETE") and story cards on black.
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public class ActCard : MonoBehaviour
    {
        static ActCard instance;

        string text;
        float endTime, startedAt, pageAt;
        string[] pages;          // T66: more cards after this one, on a black screen
        int page;
        float pageSeconds;
        FilmMark[] film;         // T84: a camera place per page; a page without one is black
        System.Action watched;   // T85: called only when the last story page has had its time

        // T48: text currently on the card (used by the playtest bot report).
        public static string CurrentText => instance != null ? instance.text : null;

        public static void Show(string message, float seconds)
        {
            if (instance == null)
                instance = new GameObject("ActCard").AddComponent<ActCard>();
            instance.useGUILayout = false;
            instance.pages = null;
            instance.watched = null;
            instance.text = message;
            instance.pageSeconds = Mathf.Max(0.1f, seconds);
            instance.startedAt = instance.pageAt = Time.time;
            instance.endTime = Time.time + instance.pageSeconds;
        }

        // T66: story cards one after the other on a black screen (the ending, "Day 3" after sleeping).
        public static void Story(string[] messages, float secondsEach, FilmMark[] film = null, System.Action watched = null)
        {
            if (messages == null || messages.Length == 0) return;
            Show(messages[0], secondsEach);
            instance.pages = messages;
            instance.page = 0;
            instance.film = film;
            instance.watched = watched;
        }

        public static bool BannerOpen => instance != null && instance.pages == null && !string.IsNullOrEmpty(instance.text);

        // Story cards hold the player still; a press goes on to the next one.
        public static bool StoryOpen => instance != null && instance.pages != null;

        public static bool Filming => instance != null && instance.Mark != null;

        FilmMark Mark => pages != null && film != null && page < film.Length ? film[page] : null;

        void Update()
        {
            var mark = Mark;
            if (mark != null) mark.Shoot(Time.time - pageAt);
            if (pages != null && Time.time - pageAt > 0.7f && endTime - Time.time > 0.5f && GameMenu.AnyPress()) endTime = Time.time + 0.45f;
            if (Time.time < endTime) return;
            if (pages != null && page + 1 < pages.Length)
            {
                text = pages[++page];
                pageAt = Time.time;
                endTime = Time.time + pageSeconds;
                return;
            }
            if (instance == this) instance = null;   // a new card may be shown before this one is gone
            Destroy(gameObject);
            var then = watched;
            watched = null;
            then?.Invoke();
        }

        void OnGUI()
        {
            if (string.IsNullOrEmpty(text) || !Ui.Painting) return;
            GUI.depth = -10;
            if (pages != null) StoryPage(); else Banner();
            Ui.Alpha = 1f;
            Ui.Shift = Vector2.zero;
        }

        void Banner()
        {
            if (GameMenu.IsOpen) return;
            float width = Ui.Width, t = Mathf.Clamp01((Time.time - startedAt) * 2.4f), ease = 1f - (1f - t) * (1f - t) * (1f - t);
            Ui.Alpha = Mathf.Clamp01((endTime - Time.time) * 2.5f) * Mathf.Clamp01(t * 2f);
            int cut = text.IndexOf('\n');
            int skip = 1;
            if (cut < 0) { cut = text.IndexOf(" \u2014 "); skip = 3; }
            string head = cut > 0 ? text.Substring(0, cut) : text, small = cut > 0 ? text.Substring(cut + skip) : "";
            if (small.Length > 0) small = char.ToUpperInvariant(small[0]) + small.Substring(1);
            bool coins = head.Contains("coins");
            float h = 156f * ease, top = 316f - h * 0.5f;
            Ui.Fill(new Rect(0f, top, width, h), Ui.Fade(Ui.Ink, 0.975f));
            Ui.Band(new Rect(0f, top - 9f, width, 24f));
            Ui.Band(new Rect(0f, top + h - 15f, width, 24f));
            float size = 52f, w = Ui.Measure(head, Face.Head, size);
            if (w > width - 200f) { size *= (width - 200f) / w; w = width - 200f; }
            float y = small.Length > 0 ? 268f : 284f;
            Ui.Alpha *= Mathf.Clamp01(t * 3f - 1f);
            Ui.Shift = new Vector2(0f, 12f * (1f - ease));
            if (coins) Ui.Icon("coin", width * 0.5f - w * 0.5f - 44f, y + 32f, 60f, Ui.Brass);
            Ui.Text(new Rect(0f, y, width, 64f), head, Face.Head, size, Ui.Brass, TextAnchor.MiddleCenter);
            Ui.Text(new Rect(0f, y + 60f, width, 34f), small, Face.Bold, 26f, Ui.Ivory, TextAnchor.MiddleCenter);
        }

        // The words under a picture; every cut goes through black.
        void FilmPage(float width, float since, float left)
        {
            float dark = Mathf.Max(1f - Mathf.Clamp01((since - 0.15f) * 1.3f), 1f - Mathf.Clamp01(left * 2.2f));
            Ui.Image("glow", new Rect(-width * 0.2f, 470f, width * 1.4f, 420f), Ui.Fade(Ui.Ink, 0.9f));
            Ui.Fill(new Rect(0f, 0f, width, 62f), Color.black);
            Ui.Fill(new Rect(0f, 658f, width, 62f), Color.black);
            Ui.Alpha = Mathf.Clamp01(since * 1.4f - 0.4f);
            Ui.Text(new Rect(width * 0.5f - 470f, 540f, 940f, 110f), text, Face.Head, 32f, Ui.Ivory, TextAnchor.MiddleCenter, true);
            Ui.Alpha = 1f;
            Ui.Fill(new Rect(0f, 0f, width, 720f), Ui.Fade(Color.black, dark));
        }

        void StoryPage()
        {
            float width = Ui.Width, since = Time.time - pageAt, left = endTime - Time.time;
            bool last = page + 1 >= pages.Length;
            if (Mark != null) { FilmPage(width, since, left); return; }
            // Only the very last page fades back to the game.
            Ui.Fill(new Rect(0f, 0f, width, 720f), Ui.Fade(Color.black, last ? Mathf.Clamp01(left * 1.6f) : 1f));
            float a = Mathf.Clamp01(since * 1.4f) * Mathf.Clamp01(left * 1.8f);
            Ui.Alpha = a;
            string words = text, end = null;
            int cut = words.IndexOf("\nTHE END");
            if (cut >= 0) { end = "The End"; words = words.Substring(0, cut); }
            bool day = words.StartsWith("Day ") && words.Length < 9;
            if (day)
            {
                Ui.Icon("sun", width * 0.5f, 268f, 92f, Ui.Brass);
                Ui.Text(new Rect(0f, 316f, width, 90f), words, Face.Head, 70f, Ui.Ivory, TextAnchor.MiddleCenter);
                Ui.Ornament(width * 0.5f, 424f, 420f, Ui.Brass);
                return;
            }
            Ui.Shift = new Vector2(0f, 10f * (1f - Mathf.Clamp01(since)));
            Ui.Text(new Rect(width * 0.5f - 400f, 230f, 800f, 170f), words, Face.Head, 40f, Ui.Ivory, TextAnchor.MiddleCenter, true);
            Ui.Ornament(width * 0.5f, 432f, 460f, Ui.Brass);
            if (end != null) Ui.Text(new Rect(0f, 456f, width, 80f), end, Face.Head, 60f, Ui.Brass, TextAnchor.MiddleCenter);
            Ui.Band(new Rect(0f, 0f, width, 26f), 0.9f);
            Ui.Band(new Rect(0f, 694f, width, 26f), 0.9f);
        }
    }
}
