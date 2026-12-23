// T74: teaches the board with a few short lines, each shown once ever on this device.
using DuneGlider.Player;
using UnityEngine;

namespace DuneGlider.UI
{
    public class Tips : MonoBehaviour
    {
        SlideController slide;
        float ride, idle;

        void Start() { slide = GetComponent<SlideController>(); }

        static string Key(string touch, string keys) { return PlayerInputReader.TouchMode ? touch : keys; }

        // True when it was shown now.
        static bool Once(string id, string text)
        {
            if (PlayerPrefs.GetInt("tip_" + id, 0) == 1) return false;
            PlayerPrefs.SetInt("tip_" + id, 1);
            Toast.Show(text, 6f);
            return true;
        }

        void Update()
        {
            if (DialogueBox.IsOpen) return;
            float dt = Time.deltaTime;
            if (!slide.IsSliding)
            {
                ride = 0f;
                idle += dt;
                if (idle > 4f) Once("board", Key("Tap BOARD", "Press C") + " to ride your engine board");
                return;
            }
            ride += dt;
            if (slide.InAir && Once("flip", Key("Tap FLIP", "Press SPACE") + " in the air for a backflip")) return;
            if (ride > 1f && Once("steer", Key("Steer with your left thumb. Pull it down to brake", "Steer with A and D. S brakes"))) return;
            if (ride > 9f && !slide.InCity) Once("boost", Key("Hold BOOST", "Hold SHIFT") + " to go much faster");
        }
    }
}
