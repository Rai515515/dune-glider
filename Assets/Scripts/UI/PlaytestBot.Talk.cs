// T85: the bot's tools for the story: standing next to someone, pressing, reading every line and choosing.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        const float MaxRealSeconds = 2700f;    // real s: the whole run gives up after this
        bool quitting;
        int exceptions;
        string firstException = "";
        readonly List<string> heard = new List<string>();    // every line of the boxes just read
        readonly List<string> unseen = new List<string>();   // speakers who talked but were not on the stage
        DayNightCycle sky;

        void Heard(string text, string trace, LogType type)
        {
            if (type != LogType.Exception) return;
            if (exceptions++ == 0) firstException = text;
        }

        void NoExceptions()
        {
            Step("no_exceptions", exceptions == 0, Time.time, "count=" + exceptions + " " + firstException);
        }

        bool Passed(string name)
        {
            foreach (var s in steps) if (s.name == name) return s.pass;
            return false;
        }

        static IEnumerator Until(System.Func<bool> done, float realSeconds)
        {
            float end = Time.realtimeSinceStartup + realSeconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        // Full meters and morning, so a long test run does not die of thirst or cold.
        void Rest()
        {
            if (accept) { if (sky == null) sky = FindAnyObjectByType<DayNightCycle>(); Sip(); return; }
            if (sky == null) sky = FindAnyObjectByType<DayNightCycle>();
            var meters = player.GetComponent<SurvivalMeters>();
            if (meters != null) meters.SetMeters(100f, 100f);
            health.Heal(100f);
            if (!courier.HasCargo && sky.Hour > 13f) sky.SkipRealSeconds(DayClock.RealSecondsUntilHour(sky.realSeconds, 7f));
        }

        void Place(Vector3 to)
        {
            player.GetComponent<SlideController>().Stop();
            var body = player.GetComponent<CharacterController>();
            body.enabled = false;
            player.transform.position = to;
            body.enabled = true;
            player.SetVelocity(Vector3.zero);
        }

        Vector3 Beside(Vector3 at, Vector3 offset)
        {
            Vector3 p = at + offset;
            p.y = at.y < Ground(at.x, at.z) - 5f ? at.y + 1.1f : Ground(p.x, p.z) + 1.1f;    // the guild cellar
            return p;
        }

        // The person who answers to this JobBook id and is on the stage now.
        Transform Target(string id)
        {
            if (id == JobBook.Guild)
            {
                var guild = FindAnyObjectByType<GuildJobGiver>();
                return guild != null ? guild.transform : null;
            }
            foreach (var talk in FindObjectsByType<ClientTalk>(FindObjectsSortMode.None))
                if (talk.id == id) return talk.transform;
            return null;
        }

        IEnumerator Press(Transform who)
        {
            Halt();
            if (who == null) yield break;
            for (int i = 0; i < 2 && !DialogueBox.Talking && !ChoiceMenu.IsOpen; i++)
            {
                yield return Reach(Beside(who.position, who.forward * (1.6f - 0.6f * i)));
                if (i > 0 && accept) yield return GoTo(who.position, 1.3f, 8f);    // a step closer, as a player would
                yield return new WaitForSecondsRealtime(0.5f);
                yield return TapInteract();
                yield return Until(() => DialogueBox.Talking || ChoiceMenu.IsOpen, 2f);
            }
        }

        // Taps through the box that is open now, and only that one: on a slow machine the next scene can
        // start between two taps, and it has to be read as its own step. "shot" takes one picture.
        IEnumerator ReadAll(string shot = null)
        {
            heard.Clear();
            var lines = DialogueBox.Lines;
            if (lines == null) yield break;
            heard.AddRange(lines);
            if (shot != null)
            {
                yield return new WaitForSecondsRealtime(0.5f);
                yield return Shot(shot);
                if (!accept) yield return FaceMeter();
            }
            float end = Time.realtimeSinceStartup + 180f;
            while (DialogueBox.Lines == lines && Time.realtimeSinceStartup < end)
            {
                string who = DialogueBox.Unseen;
                if (who != null && !unseen.Contains(who))
                {
                    unseen.Add(who);
                    unseenLines.Add(who + ": " + DialogueBox.Words);
                }
                yield return TapInteract();
            }
        }

        bool Same(string[] lines)
        {
            if (lines == null || heard.Count != lines.Length) return false;
            for (int i = 0; i < lines.Length; i++) if (heard[i] != lines[i]) return false;
            return true;
        }

        static bool Choose(string labelEnd)
        {
            var rows = ChoiceMenu.Rows;
            if (rows == null) return false;
            for (int i = 0; i < rows.Count; i++)
                if (rows[i].enabled && rows[i].label.EndsWith(labelEnd)) { ChoiceMenu.Choose(i); return true; }
            return false;
        }

        // Nothing open and no banner in the way.
        IEnumerator Idle()
        {
            for (int i = 0; i < 5 && DialogueBox.Talking; i++) yield return ReadAll();
            if (ChoiceMenu.IsOpen) ChoiceMenu.Choose(ChoiceMenu.Rows.Count - 1);
            yield return Until(() => !DialogueBox.IsOpen && !ActCard.BannerOpen, 40f);
        }

        // The screen itself (with the words on it), not only the camera.
        IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(outDir, name + ".png"), tex.EncodeToPNG());
            Destroy(tex);
            shotCount++;
        }
    }
}
