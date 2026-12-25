// T72: lets an automatic test drive the web build. It exists only when the page address contains "dunetest".
// The page calls SendMessage("TestBridge", "Run", "<command>"); answers are printed to the browser console as [Test].
using System.Globalization;
using DuneGlider.CameraRig;
using DuneGlider.Courier;
using DuneGlider.Creatures;
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    [DefaultExecutionOrder(-90)]
    public class TestBridge : MonoBehaviour
    {
        float fps = 1f;
        Vector2 stick;      // T74: held until changed
        bool boost, steerHome;
        Vector2 goal;
        PlayerInputReader reader;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            string url = Application.absoluteURL;
            if (string.IsNullOrEmpty(url) || !url.Contains("dunetest")) return;
            var go = new GameObject("TestBridge");
            DontDestroyOnLoad(go);
            go.AddComponent<TestBridge>();
            Debug.Log("[Test] ready");
        }

        void Update()
        {
            if (reader == null) reader = FindAnyObjectByType<PlayerInputReader>();
            if (reader != null && (stick.sqrMagnitude > 0f || boost || steerHome))
            {
                Vector2 s = stick;
                if (steerHome)
                {
                    Vector3 p = reader.transform.position;
                    float want = Mathf.Atan2(goal.x - p.x, goal.y - p.z) * Mathf.Rad2Deg;
                    s = new Vector2(Mathf.Clamp(Mathf.DeltaAngle(reader.transform.eulerAngles.y, want) / 20f, -1f, 1f), 0f);
                    if (Vector2.Distance(goal, new Vector2(p.x, p.z)) < 14f) { steerHome = boost = false; s = Vector2.zero; Debug.Log("[Test] arrived t=" + Time.time.ToString("0.0")); }
                }
                reader.touchMove = s;
                reader.touchBoost = boost;
            }
            if (Time.unscaledDeltaTime > 0f) fps = Mathf.Lerp(fps, 1f / Time.unscaledDeltaTime, 0.1f);
        }

        // near <object> [metres] | tp <x> <z> | face <yaw> | hour <h> | money <n> | speed <n> | state
        public void Run(string command)
        {
            string[] c = command.Split(' ');
            var player = FindAnyObjectByType<PlayerMotor>();
            var clock = FindAnyObjectByType<DayNightCycle>();
            if (player == null || clock == null || c.Length == 0) { Debug.Log("[Test] no player"); return; }
            var courier = player.GetComponent<CourierState>();
            switch (c[0])
            {
                case "near":
                {
                    var goal = GameObject.Find(c[1]);
                    if (goal == null) { Debug.Log("[Test] not found " + c[1]); return; }
                    Vector3 p = goal.transform.position + goal.transform.forward * (c.Length > 2 ? Num(c[2]) : 1.8f);
                    bool cellar = p.y < Ground(p) - 5f;
                    p.y = cellar ? goal.transform.position.y + 1.1f : Ground(p) + 1.1f;
                    Move(player, p);
                    Face(player, goal.transform.eulerAngles.y + 180f);
                    break;
                }
                case "tp":
                {
                    var p = new Vector3(Num(c[1]), 0f, Num(c[2]));
                    p.y = Ground(p) + 1.1f;
                    Move(player, p);
                    break;
                }
                case "face": Face(player, Num(c[1])); break;
                case "hour": clock.SkipRealSeconds(DayClock.RealSecondsUntilHour(clock.realSeconds, Num(c[1]))); break;
                case "money": courier.Data.money += Mathf.RoundToInt(Num(c[1])); break;
                case "stick": steerHome = false; stick = new Vector2(Num(c[1]), Num(c[2])); break;
                case "boost": boost = c[1] == "1"; break;
                case "ride": steerHome = true; goal = new Vector2(Num(c[1]), Num(c[2])); break;
                case "board": reader.touchBoardFrame = Time.frameCount + 1; break;
                case "hop": reader.touchJumpFrame = Time.frameCount + 1; break;
                case "step":        // T82: everything before this story step counts as done
                    courier.Data.act1Done = true;
                    foreach (var j in JobBook.Story()) if (!courier.Data.IsDone(j.id)) courier.Data.done.Add(j.id);
                    foreach (var s in StoryFlow.Steps)
                    {
                        if (s.id == c[1]) break;
                        if (!courier.Data.IsDone(s.id)) courier.Data.done.Add(s.id);
                    }
                    courier.Data.hasJob = false;
                    courier.Earn(0);
                    break;
                case "film": StoryTeller.TheEnd(); break;
                case "trip": FindAnyObjectByType<TripEvents>().ForceNext(c[1]); break;
                case "sight": FindAnyObjectByType<WormSightings>().ShowNow(); break;
                case "pause": GameMenu.Pause(); break;
                case "hurt": player.GetComponent<Health>().TakeDamage(Num(c[1])); break;
                case "speed": Time.timeScale = Num(c[1]); break;
            }
            Report(player, clock, courier);
        }

        void Report(PlayerMotor player, DayNightCycle clock, CourierState courier)
        {
            var worm = FindAnyObjectByType<BurrowerAI>();
            var meters = player.GetComponent<SurvivalMeters>();
            var health = player.GetComponent<Health>();
            Vector3 p = player.transform.position;
            var d = courier.Data;
            Debug.Log("[Test] fps=" + fps.ToString("0.0") + " pos=" + p.ToString("0.0") + " above=" +
                      (p.y - 1f - Ground(p)).ToString("0.00") + " grounded=" + player.IsGrounded +
                      " kmh=" + (player.GetComponent<SlideController>().SlideSpeed * 3.6f).ToString("0") + " air=" + player.GetComponent<SlideController>().InAir +
                      " t=" + Time.time.ToString("0.0") + " yaw=" + player.transform.eulerAngles.y.ToString("0") + " hour=" + clock.Hour.ToString("0.00") + " day=" + DayClock.DayNumber(clock.realSeconds) +
                      " chapter=" + d.Chapter + " money=" + d.money + " trust=" + d.trust[0] + d.trust[1] + d.trust[2] +
                      " job=" + (d.hasJob ? d.job.id : "-") + " step=" + (StoryFlow.Next(d) != null ? StoryFlow.Next(d).id : "-") +
                      " items=" + string.Join(",", d.items.ToArray()) +
                      " health=" + health.Current.ToString("0") + " water=" + meters.Water.ToString("0") +
                      " cold=" + meters.Freezing + " alert=" + (worm != null ? worm.Alert.ToString("0.00") : "?") +
                      " worm=" + (worm != null ? worm.TerritoryCenter.ToString("0") : "?") +
                      " safe=" + SafeZoneQuery.OnSafeRock(p) + " open=" + DialogueBox.IsOpen + " menu=" + ChoiceMenu.IsOpen +
                      " map=" + MapScreen.IsOpen + " card=" + (ActCard.CurrentText ?? "-").Replace("\n", " / "));
        }

        static float Num(string s) { return float.Parse(s, CultureInfo.InvariantCulture); }

        static float Ground(Vector3 p)
        {
            var t = Terrain.activeTerrain;
            return t == null ? 0f : t.SampleHeight(p) + t.transform.position.y;
        }

        static void Move(PlayerMotor player, Vector3 to)
        {
            var slide = player.GetComponent<SlideController>();
            if (slide != null) slide.Stop();
            var body = player.GetComponent<CharacterController>();
            body.enabled = false;
            player.transform.position = to;
            body.enabled = true;
            player.SetVelocity(Vector3.zero);
        }

        static void Face(PlayerMotor player, float yaw)
        {
            player.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var view = Camera.main != null ? Camera.main.GetComponent<ThirdPersonCamera>() : null;
            if (view != null) view.Face(yaw);
        }
    }
}
