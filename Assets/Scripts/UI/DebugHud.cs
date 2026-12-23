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
        GUIStyle label, centre, right, small;

        // Call every frame while the prompt applies; it vanishes by itself afterwards.
        public static void ShowPrompt(string text)
        {
            prompt = PlayerInputReader.TouchMode ? text.Replace("[E]", "USE:") : text;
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
            if (ChoiceMenu.IsOpen || MapScreen.IsOpen) return;   // T73: never on top of a menu
            // Draw on a 720-pixel-high virtual screen so it is readable on phones too.
            float scale = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 18 };
                centre = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, fontSize = 24 };
                small = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, fontSize = 14 };
                right = new GUIStyle(label) { alignment = TextAnchor.UpperRight };
            }

            string top = "FPS " + Mathf.RoundToInt(fps);
            Text(new Rect(16f, 8f, 320f, 30f), top, label);

            if (meters != null && health != null)
            {
                // Top left so the touch stick below stays clear.
                Bar(40f, "Water", meters.Water, new Color(0.25f, 0.55f, 0.95f));
                Bar(62f, "Food", meters.Food, new Color(0.95f, 0.6f, 0.2f));
                Bar(84f, "Health", health.Current, new Color(0.85f, 0.2f, 0.2f));
                string warning = meters.Freezing ? "Freezing: find a tent, camp or city" : meters.IsWaterLow ? "Thirsty" : meters.IsFoodLow ? "Hungry" : null;
                if (warning != null) Text(new Rect(16f, 108f, 420f, 30f), warning, label);
            }

            if (courier != null)
            {
                Text(new Rect(16f, 128f, 260f, 28f), "Money: " + courier.Money, label);
                if (courier.CurrentJob != null)
                {
                    var job = courier.CurrentJob;
                    string cargo = "Cargo: " + job.cargoName + " to " + job.targetName +
                        ", due " + DayClock.Format(job.dueHour);
                    Text(new Rect(16f, 152f, 640f, 28f), cargo, label);
                }
                else Text(new Rect(16f, 152f, 640f, 28f), courier.Data.Goal(), label);
                if (!PlayerInputReader.TouchMode)
                    Text(new Rect(16f, 176f, 300f, 28f), "[M] map   [B] bag", label);
            }

            if (slide != null && slide.IsSliding) RideMeter(width * 0.5f);

            if (Time.frameCount - promptFrame <= 1)
                Text(new Rect(width / 2f - 320f, 470f, 640f, 40f), prompt, centre);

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
                Text(new Rect(width - 226f, 12f, 202f, 26f), "Day " + DayClock.DayNumber(dayNight.realSeconds) + "   " + DayClock.Format(hour), right);
                if (night) GUI.color = new Color(1f, 0.3f, 0.25f);
                Text(new Rect(width - 226f, 36f, 202f, 26f), line2, right);
                GUI.color = Color.white;
            }
        }

        // T74: speed and boost, low in the middle where no thumb is.
        void RideMeter(float x)
        {
            Text(new Rect(x - 100f, 628f, 200f, 34f), Mathf.RoundToInt(slide.SlideSpeed * 3.6f) + " km/h", centre);
            GUI.color = new Color(0f, 0f, 0f, 0.5f);
            GUI.DrawTexture(new Rect(x - 92f, 664f, 184f, 14f), Texture2D.whiteTexture);
            GUI.color = slide.Boosting ? new Color(1f, 0.55f, 0.15f) : new Color(0.95f, 0.78f, 0.4f);
            GUI.DrawTexture(new Rect(x - 90f, 666f, 180f * slide.Fuel, 10f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            Text(new Rect(x - 100f, 678f, 200f, 26f), slide.InCity ? "no boost in the city" : "BOOST", small);
        }

        // T73: a dark copy behind the letters keeps them readable over bright sand.
        static void Text(Rect r, string text, GUIStyle style)
        {
            Color c = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.8f * c.a);
            GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), text, style);
            GUI.color = c;
            GUI.Label(r, text, style);
        }

        void Bar(float y, string name, float value, Color colour)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.5f);
            GUI.DrawTexture(new Rect(16f, y, 200f, 14f), Texture2D.whiteTexture);
            GUI.color = colour;
            GUI.DrawTexture(new Rect(16f, y, 2f * value, 14f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            Text(new Rect(224f, y - 7f, 160f, 28f), name + " " + Mathf.CeilToInt(value), label);
        }
    }
}
