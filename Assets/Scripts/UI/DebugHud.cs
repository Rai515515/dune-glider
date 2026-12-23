// Simple temporary on-screen meters, prompt text, FPS and slide speed.
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public class DebugHud : MonoBehaviour
    {
        static string prompt;
        static int promptFrame = -10;

        SurvivalMeters meters;
        Health health;
        SlideController slide;
        DayNightCycle dayNight;
        CourierState courier;
        float fps = 60f;
        GUIStyle label, centre, right;

        // Call every frame while the prompt applies; it vanishes by itself afterwards.
        public static void ShowPrompt(string text)
        {
            prompt = PlayerInputReader.TouchMode ? text.Replace("Press E", "Tap USE") : text;
            promptFrame = Time.frameCount;
        }

        void Awake()
        {
            meters = GetComponent<SurvivalMeters>();
            health = GetComponent<Health>();
            slide = GetComponent<SlideController>();
            dayNight = FindAnyObjectByType<DayNightCycle>();
            courier = GetComponent<CourierState>();
        }

        void Update()
        {
            if (Time.unscaledDeltaTime > 0f) fps = Mathf.Lerp(fps, 1f / Time.unscaledDeltaTime, 0.05f);
        }

        void OnGUI()
        {
            // Draw on a 720-pixel-high virtual screen so it is readable on phones too.
            float scale = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 18 };
                centre = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, fontSize = 24 };
                right = new GUIStyle(label) { alignment = TextAnchor.UpperRight };
            }

            string top = "FPS " + Mathf.RoundToInt(fps);
            if (slide != null && slide.IsSliding) top += "    " + Mathf.RoundToInt(slide.SlideSpeed * 3.6f) + " km/h";
            GUI.Label(new Rect(16f, 8f, 320f, 30f), top, label);

            if (meters != null && health != null)
            {
                // Top left so the touch stick below stays clear.
                Bar(40f, "Water", meters.Water, new Color(0.25f, 0.55f, 0.95f));
                Bar(62f, "Food", meters.Food, new Color(0.95f, 0.6f, 0.2f));
                Bar(84f, "Health", health.Current, new Color(0.85f, 0.2f, 0.2f));
                string warning = meters.Freezing ? "Freezing: find a tent, camp or city" : meters.IsWaterLow ? "Thirsty" : meters.IsFoodLow ? "Hungry" : null;
                if (warning != null) GUI.Label(new Rect(16f, 108f, 420f, 30f), warning, label);
            }

            if (courier != null)
            {
                GUI.Label(new Rect(16f, 128f, 260f, 28f), "Money: " + courier.Money, label);
                if (courier.CurrentJob != null)
                {
                    var job = courier.CurrentJob;
                    string cargo = "Cargo: " + job.cargoName + " \u2192 " + job.targetName +
                        ", due " + DayClock.Format(job.dueHour);
                    GUI.Label(new Rect(16f, 152f, 640f, 28f), cargo, label);
                }
                else GUI.Label(new Rect(16f, 152f, 640f, 28f), courier.Data.Goal(), label);
                if (!PlayerInputReader.TouchMode)
                    GUI.Label(new Rect(16f, 176f, 300f, 28f), "[M] map   [B] bag", label);
            }

            if (Time.frameCount - promptFrame <= 1)
                GUI.Label(new Rect(width / 2f - 320f, 470f, 640f, 40f), prompt, centre);

            if (dayNight != null)
            {
                float hour = dayNight.Hour;
                bool night = DayClock.IsNight(hour);
                string line2;
                if (night) line2 = "NIGHT";
                else
                {
                    int secs = Mathf.CeilToInt(DayClock.RealSecondsUntilHour(dayNight.realSeconds, 20f));
                    line2 = "Day ends in " + (secs / 60).ToString("00") + ":" + (secs % 60).ToString("00");
                }
                GUI.color = new Color(0f, 0f, 0f, 0.45f);
                GUI.DrawTexture(new Rect(width - 236f, 10f, 222f, 56f), Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(new Rect(width - 226f, 12f, 202f, 26f), "Day " + DayClock.DayNumber(dayNight.realSeconds) + "   " + DayClock.Format(hour), right);
                if (night) GUI.color = new Color(1f, 0.3f, 0.25f);
                GUI.Label(new Rect(width - 226f, 36f, 202f, 26f), line2, right);
                GUI.color = Color.white;
            }
        }

        void Bar(float y, string name, float value, Color colour)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.5f);
            GUI.DrawTexture(new Rect(16f, y, 200f, 14f), Texture2D.whiteTexture);
            GUI.color = colour;
            GUI.DrawTexture(new Rect(16f, y, 2f * value, 14f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(224f, y - 7f, 160f, 28f), name + " " + Mathf.CeilToInt(value), label);
        }
    }
}
