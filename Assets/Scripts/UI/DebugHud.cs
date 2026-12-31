// What you see while playing: health, water and food, coins, the job, compass, sundial, speed, worm danger.
// T81: redrawn with the woven look (see Ui.cs). The old name stays because scenes and tests use it.
using DuneGlider.Courier;
using DuneGlider.Creatures;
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
        static float fps = 60f;

        public static float Fps => fps;
        public static bool PromptActive => Time.frameCount - promptFrame <= 1;
        public static string Prompt => prompt;

        SurvivalMeters meters;
        Health health;
        SlideController slide;
        DayNightCycle dayNight;
        CourierState courier;
        BurrowerAI worm;
        Camera view;

        float shownMoney = -1f, moneyPop = -10f, hurt, lastHealth = 100f, danger, ridePanel, shownAt = -1f;
        int moneyGain, moneyBefore;

        // Call every frame while the prompt applies; it vanishes by itself afterwards.
        public static void ShowPrompt(string text)
        {
            prompt = text.Replace("[E] ", "");
            promptFrame = Time.frameCount;
        }

        void Awake()
        {
            useGUILayout = false;
            meters = GetComponent<SurvivalMeters>();
            health = GetComponent<Health>();
            slide = GetComponent<SlideController>();
            dayNight = FindAnyObjectByType<DayNightCycle>();
            courier = GetComponent<CourierState>();
            worm = FindAnyObjectByType<BurrowerAI>();
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt > 0f) fps = Mathf.Lerp(fps, 1f / dt, 0.05f);
            if (health != null)
            {
                if (health.Current < lastHealth - 0.4f) hurt = 1f;
                lastHealth = health.Current;
            }
            hurt = Mathf.MoveTowards(hurt, 0f, dt * 1.2f);
            danger = Mathf.MoveTowards(danger, worm != null ? worm.Alert : 0f, dt * 1.5f);
            ridePanel = Mathf.MoveTowards(ridePanel, slide != null && slide.IsSliding ? 1f : 0f, dt * 4f);
            if (courier != null)
            {
                int now = courier.Money;
                if (shownMoney < 0f) { shownMoney = moneyBefore = now; }
                if (now != moneyBefore)
                {
                    moneyGain = Ui.Now - moneyPop < 1.5f ? moneyGain + now - moneyBefore : now - moneyBefore;
                    moneyBefore = now;
                    moneyPop = Ui.Now;
                }
                shownMoney = Mathf.MoveTowards(shownMoney, now, dt * Mathf.Max(30f, Mathf.Abs(now - shownMoney) * 4f));
            }
        }

        void OnGUI()
        {
            if (!Ui.Painting) return;
            if (DialogueBox.IsOpen || (health != null && health.IsDead)) { shownAt = -1f; return; }
            if (shownAt < 0f) shownAt = Ui.Now;
            GUI.depth = 15;
            float width = Ui.Width, enter = Ui.Ease(shownAt, 0.45f);
            Edges();
            GUI.depth = 10;
            Ui.Alpha = enter;
            Ui.Shift = new Vector2(-30f * (1f - enter), 0f);
            Gauges();
            Money();
            Job();
            Ui.Shift = new Vector2(30f * (1f - enter), 0f);
            Clock(width);
            Ui.Shift = new Vector2(0f, -30f * (1f - enter));
            if (!Underground) Compass(width * 0.5f);
            Danger(width * 0.5f);
            Ui.Shift = Vector2.zero;
            if (ridePanel > 0f) Ride(width * 0.5f);
            if (PromptActive && !ActCard.BannerOpen) PromptPill(width * 0.5f);
            if (!PlayerInputReader.TouchMode) Keys(width);
            if (GameSettings.ShowFps)
                Ui.Text(new Rect(20f, 690f, 120f, 22f), Mathf.RoundToInt(fps) + " FPS", Face.Bold, 15f, Ui.Fade(Ui.Ivory, 0.7f), TextAnchor.MiddleLeft, false, 0.8f);
            Ui.Alpha = 1f;
        }

        // The guild room lies below the desert.
        bool Underground
        {
            get
            {
                var land = Terrain.activeTerrain;
                return land != null && transform.position.y < land.SampleHeight(transform.position) + land.transform.position.y - 5f;
            }
        }

        // Red when the worm is near or you are hurt, pale blue when you freeze.
        void Edges()
        {
            float near = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.4f, 1f, danger));
            float red = Mathf.Max(near * (0.45f + 0.35f * Ui.Pulse(4f + 6f * near)), hurt * 0.6f);
            if (health != null && health.Current < 30f) red = Mathf.Max(red, 0.25f + 0.2f * Ui.Pulse(3f));
            if (red > 0.01f) Ui.Vignette(new Color(0.50f, 0.04f, 0.02f, Mathf.Min(1f, red * 1.6f)));
            if (meters != null && meters.Freezing) Ui.Vignette(new Color(0.72f, 0.88f, 1f, 0.55f + 0.15f * Ui.Pulse(1.5f)));
        }

        // ---- top left ----
        void Gauges()
        {
            if (meters == null || health == null) return;
            bool cold = meters.Freezing;
            Gauge(54f, "health", health.Current, cold ? Ui.Water : Ui.Blood, health.Current < 30f, cold ? "Freezing" : null);
            Gauge(128f, "water", meters.Water, Ui.Water, meters.IsWaterLow, "Thirsty");
            Gauge(202f, "food", meters.Food, Ui.Food, meters.IsFoodLow, "Hungry");
        }

        void Gauge(float x, string icon, float value, Color colour, bool low, string warning)
        {
            const float y = 52f, size = 66f;
            float beat = low ? Ui.Pulse(6f) : 0f;
            if (low) Ui.Image("glow", new Rect(x - 62f, y - 62f, 124f, 124f), Ui.Fade(Ui.Blood, 0.5f + 0.4f * beat));
            Ui.Image("ring_bg", new Rect(x - size * 0.5f, y - size * 0.5f, size, size), Color.white);
            Ui.Ring(x, y, size, value / 100f, colour);
            Ui.Icon(icon, x, y, 29f + beat * 4f, low ? Color.Lerp(Ui.Ivory, Ui.Blood, beat) : Ui.Ivory);
            if (warning != null && (low || icon == "health"))
            {
                Ui.Plate(new Rect(x - 36f, y + 31f, 72f, 20f), Ui.Madder, 5f);
                Ui.Text(new Rect(x - 36f, y + 31f, 72f, 20f), warning, Face.Bold, 14f, Ui.Ivory, TextAnchor.MiddleCenter);
            }
        }

        void Money()
        {
            if (courier == null) return;
            string text = Mathf.RoundToInt(shownMoney).ToString();
            float w = 52f + Ui.Measure(text, Face.Head, 24f);
            float pop = Mathf.Clamp01(1f - (Ui.Now - moneyPop) * 2.5f);
            Ui.Plate(new Rect(252f, 34f, w, 36f), Ui.Fade(Ui.Ink, 0.9f));
            Ui.Icon("coin", 272f, 52f, 26f + pop * 10f, Ui.Brass);
            Ui.Text(new Rect(292f, 34f, w, 36f), text, Face.Head, 24f, Ui.Ivory);
            float since = Ui.Now - moneyPop;
            if (since < 1.6f && moneyGain != 0)
                Ui.Text(new Rect(292f, 66f - since * 8f + 10f, 160f, 26f), (moneyGain > 0 ? "+" : "") + moneyGain, Face.Head, 22f,
                    Ui.Fade(moneyGain > 0 ? Ui.Brass : Ui.Blood, Mathf.Clamp01((1.6f - since) * 2f)), TextAnchor.MiddleLeft, false, 0.8f);
        }

        void Job()
        {
            if (courier == null) return;
            const float x = 22f, y = 108f;
            var data = courier.Data;
            if (courier.CurrentJob != null)
            {
                var job = courier.CurrentJob;
                string what = char.ToUpperInvariant(job.cargoName[0]) + job.cargoName.Substring(1);
                string where = "to " + job.targetName + ", by " + DayClock.Format(job.dueHour);
                bool urgent = job.kind == JobKinds.Express && dayNight != null;
                if (urgent) where = "to " + job.targetName + ", " + CourierMath.Clock(job.dueReal - dayNight.realSeconds) + " left";
                else if (job.knocks > 0) where += "  (cracked -" + JobKinds.KnockPercent * job.knocks + "%)";
                float w = 66f + Mathf.Max(Ui.Measure(what, Face.Head, 20f), Ui.Measure(where, Face.Bold, 17f));
                bool late = urgent ? dayNight.realSeconds >= job.dueReal
                    : dayNight != null && (dayNight.Hour >= job.dueHour || dayNight.Hour < 6f);
                Card(x, y, w, late ? Ui.Madder : Ui.Brass, job.wormPull > 0f ? "powder" : "parcel");
                Ui.Text(new Rect(x + 50f, y + 5f, w, 24f), what, Face.Head, 20f, Ui.Ivory);
                Ui.Text(new Rect(x + 50f, y + 28f, w, 22f), late ? where + "  (late)" : where, Face.Bold, 17f, Ui.Fade(Ui.Ivory, 0.8f));
                return;
            }
            if (data.Chapter == 2)
            {
                Card(x, y, 286f, Ui.Brass, "trust");
                for (int i = 0; i < Progress.GroupNames.Length; i++)
                {
                    float cx = x + 66f + i * 76f;
                    bool full = data.StoryRuns(i) >= Progress.TrustForChapter3;
                    Ui.Icon(Ui.GroupIcons[i], cx, y + 28f, 30f, full ? Ui.Brass : Ui.Ivory);
                    for (int k = 0; k < Progress.TrustForChapter3; k++)
                        Ui.Icon("diamond", cx + 26f + k * 13f, y + 28f, 15f, data.StoryRuns(i) > k ? Ui.Brass : Ui.Fade(Ui.Ivory, 0.3f));
                }
                return;
            }
            string goal = data.Goal();
            float wide = 66f + Ui.Measure(goal, Face.Bold, 18f);
            Card(x, y, wide, Ui.Brass, data.Chapter == Progress.FreeRoam ? "camel" : "story");
            Ui.Text(new Rect(x + 50f, y, wide, 56f), goal, Face.Bold, 18f, Ui.Ivory);
        }

        static void Card(float x, float y, float w, Color mark, string icon)
        {
            Ui.Plate(new Rect(x, y, w, 56f), Ui.Fade(Ui.Ink, 0.9f));
            Ui.Fill(new Rect(x, y + 9f, 4f, 38f), mark);
            Ui.Icon(icon, x + 27f, y + 28f, 32f, mark);
        }

        // ---- top right ----
        void Clock(float width)
        {
            if (dayNight == null) return;
            float hour = dayNight.Hour, x = width - 96f;
            bool night = DayClock.IsNight(hour);
            Ui.Image("dial", new Rect(x - 78f, 10f, 156f, 81f), Color.white);
            float way = night ? Mathf.Repeat(hour - 20f, 24f) / 10f : (hour - 6f) / 14f;
            float a = Mathf.PI * (1f - Mathf.Clamp01(way));
            float sx = x + Mathf.Cos(a) * 65f, sy = 86f - Mathf.Sin(a) * 65f;
            Ui.Image("glow", new Rect(sx - 26f, sy - 26f, 52f, 52f), Ui.Fade(night ? Ui.Water : Ui.Brass, 0.7f));
            Ui.Icon(night ? "moon" : "sun", sx, sy, 27f, night ? Ui.Ivory : new Color(1f, 0.84f, 0.45f));
            Ui.Text(new Rect(x - 50f, 38f, 100f, 20f), "Day " + DayClock.DayNumber(dayNight.realSeconds), Face.Bold, 15f, Ui.Fade(Ui.Ivory, 0.85f), TextAnchor.MiddleCenter);
            Ui.Text(new Rect(x - 60f, 55f, 120f, 30f), DayClock.Format(hour), Face.Head, 25f, Ui.Ivory, TextAnchor.MiddleCenter);
            string left;
            if (night) left = "Night";
            else
            {
                int s = Mathf.CeilToInt(DayClock.RealSecondsUntilHour(dayNight.realSeconds, 20f));
                left = (s / 60).ToString("00") + ":" + (s % 60).ToString("00") + " of light";
            }
            Ui.Plate(new Rect(x - 62f, 93f, 124f, 22f), night ? Ui.Madder : Ui.Fade(Ui.Ink, 0.9f), 6f);
            Ui.Text(new Rect(x - 62f, 93f, 124f, 22f), left, Face.Head, 14f, Ui.Ivory, TextAnchor.MiddleCenter);
        }

        // ---- top middle ----
        void Compass(float x)
        {
            if (view == null) view = Camera.main;
            if (view == null) return;
            const float half = 190f, perDegree = 2.6f, y = 12f;
            float heading = view.transform.eulerAngles.y;
            Ui.Plate(new Rect(x - half - 14f, y, half * 2f + 28f, 34f), Ui.Fade(Ui.Ink, 0.86f));
            // Nine slices, so the ends fade away.
            const int slices = 9;
            float w = half * 2f / slices, span = w / perDegree / 360f;
            for (int i = 0; i < slices; i++)
            {
                float mid = (i - (slices - 1) * 0.5f);
                float from = heading / 360f + (mid - 0.5f) * span;
                float a = Mathf.Clamp01(1.25f - Mathf.Abs(mid) / (slices * 0.5f));
                Ui.Part("tape", new Rect(x + (mid - 0.5f) * w, y + 1f, w, 32f), new Rect(from, 0f, span, 1f), new Color(1f, 1f, 1f, a));
            }
            foreach (var place in MapPlace.All)
            {
                if (place == null || !place.isActiveAndEnabled) continue;
                if (Bearing(place.transform.position, heading, half / perDegree, out float off))
                    Ui.Icon(Ui.PlaceIcon(place.label), x + off * perDegree, y + 46f, 22f, Ui.Fade(Ui.Ivory, 0.9f));
            }
            var goal = courier != null && courier.HasCargo ? MapPlace.TargetPosition(courier.CurrentJob.targetId) : null;
            if (goal.HasValue)
            {
                Bearing(goal.Value, heading, half / perDegree, out float off);
                float gx = x + Mathf.Clamp(off * perDegree, -half, half);
                Ui.Icon("diamond", gx, y + 17f, 26f, Ui.Madder);
                Ui.Icon("diamond", gx, y + 17f, 15f, Ui.Brass);
            }
            Ui.IconTurned("arrow", x, y - 1f, 15f, 180f, Ui.Brass);
        }

        bool Bearing(Vector3 to, float heading, float limit, out float off)
        {
            Vector3 d = to - transform.position;
            off = Mathf.DeltaAngle(heading, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
            return Mathf.Abs(off) < limit && d.x * d.x + d.z * d.z > 900f;
        }

        // Shown only when the worm has already begun to hear you: its ground itself stays a secret.
        void Danger(float x)
        {
            if (danger < 0.1f) return;
            float a = Mathf.InverseLerp(0.1f, 0.2f, danger), beat = Ui.Pulse(3f + danger * 9f);
            bool safe = SafeZoneQuery.OnSafeRock(transform.position), high = danger > 0.7f;
            Color c = safe ? Ui.Teal : Color.Lerp(Ui.Brass, Ui.Blood, Mathf.InverseLerp(0.25f, 0.75f, danger));
            float old = Ui.Alpha;
            Ui.Alpha *= a;
            Ui.Plate(new Rect(x - 150f, 74f, 300f, 52f), Ui.Fade(Ui.Ink, 0.92f));
            if (high && !safe) Ui.Edge(new Rect(x - 150f, 74f, 300f, 52f), Ui.Fade(Ui.Blood, beat));
            Ui.Icon("worm", x - 124f, 100f, 38f + (safe ? 0f : beat * 5f * danger), c);
            // A jaw of teeth that closes as it hears you.
            const float left = 46f, full = 238f;
            Ui.Part("teeth", new Rect(x - 150f + left, 102f, full, 15f), new Rect(0f, 0f, 9f, 1f), Ui.Fade(Ui.Ivory, 0.18f));
            float n = Mathf.Clamp01(danger);
            Ui.Part("teeth", new Rect(x - 150f + left, 102f, full * n, 15f), new Rect(0f, 0f, 9f * n, 1f), c);
            Ui.Text(new Rect(x - 150f + left, 77f, full, 24f), safe ? "Safe on rock" : high ? "It is coming. Get to rock!" : danger > 0.4f ? "The worm hears you" : "Something moves below",
                Face.Bold, 18f, Ui.Ivory);
            Ui.Alpha = old;
        }

        // ---- bottom ----
        void Ride(float x)
        {
            float a = Ui.Alpha;
            Ui.Alpha = a * ridePanel;
            Ui.Shift = new Vector2(0f, 20f * (1f - ridePanel));
            float kmh = slide.SlideSpeed * 3.6f, fuel = slide.Fuel;
            bool boost = slide.Boosting;
            Ui.Image("glow", new Rect(x - 190f, 560f, 380f, 190f), Ui.Fade(Ui.Ink, 0.62f));
            var bow = new Rect(x - 150f, 576f, 300f, 100f);
            Ui.Bow(bow, 1f, Ui.Fade(Ui.Ivory, 0.26f));
            Ui.Bow(bow, Mathf.Clamp01(kmh / 135f), boost ? new Color(1f, 0.55f, 0.2f) : Ui.Brass);
            Ui.Text(new Rect(x - 100f, 606f, 200f, 52f), Mathf.RoundToInt(kmh).ToString(), Face.Head, 46f, Ui.Ivory, TextAnchor.MiddleCenter, false, 0.85f);
            Ui.Text(new Rect(x - 100f, 648f, 200f, 20f), "km/h", Face.Bold, 16f, Ui.Fade(Ui.Ivory, 0.85f), TextAnchor.MiddleCenter, false, 0.8f);
            Ui.Plate(new Rect(x - 92f, 676f, 184f, 13f), Ui.Fade(Ui.Ink, 0.8f), 5f);
            if (fuel > 0.03f) Ui.Plate(new Rect(x - 90f, 678f, 180f * fuel, 9f), boost ? new Color(1f, 0.5f, 0.16f) : fuel > 0.98f ? Ui.Teal : Ui.Brass, 3.5f);
            Ui.Icon("boost", x - 110f, 682f, 25f, slide.InCity ? Ui.Fade(Ui.Ivory, 0.4f) : boost ? new Color(1f, 0.6f, 0.25f) : Ui.Ivory);
            if (slide.InCity) Ui.Text(new Rect(x - 100f, 690f, 200f, 20f), "No boost in the city", Face.Bold, 15f, Ui.Ivory, TextAnchor.MiddleCenter, false, 0.8f);
            Ui.Shift = Vector2.zero;
            Ui.Alpha = a;
        }

        static void PromptPill(float x)
        {
            float text = Ui.Measure(prompt, Face.Bold, 23f), w = text + 78f, y = 486f;
            Ui.Plate(new Rect(x - w * 0.5f, y, w, 46f), Ui.Fade(Ui.Ink, 0.94f), 11f);
            Ui.Edge(new Rect(x - w * 0.5f, y, w, 46f), Ui.Fade(Ui.Brass, 0.55f + 0.4f * Ui.Pulse(4f)), 11f);
            if (PlayerInputReader.TouchMode) Ui.Icon("use", x - w * 0.5f + 32f, y + 23f, 32f, Ui.Brass);
            else Ui.KeyCap(x - w * 0.5f + 16f, y + 8f, "E", 30f);
            Ui.Text(new Rect(x - w * 0.5f + 58f, y, text + 10f, 46f), prompt, Face.Bold, 23f, Ui.Ivory);
        }

        static readonly string[] keyNames = { "M", "Map", "B", "Bag", "Esc", "Menu" };

        static void Keys(float width)
        {
            float old = Ui.Alpha, x = width - 252f;
            Ui.Alpha = old * 0.8f;
            for (int i = 0; i < keyNames.Length; i += 2)
            {
                float w = Ui.KeyCap(x, 684f, keyNames[i], 22f);
                Ui.Text(new Rect(x + w + 6f, 684f, 60f, 22f), keyNames[i + 1], Face.Bold, 16f, Ui.Ivory, TextAnchor.MiddleLeft, false, 0.8f);
                x += w + 6f + Ui.Measure(keyNames[i + 1], Face.Bold, 16f) + 16f;
            }
            Ui.Alpha = old;
        }
    }
}
