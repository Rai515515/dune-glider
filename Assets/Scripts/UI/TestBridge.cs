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
    public class TestBridge : MonoBehaviour
    {
        float fps = 1f;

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
                      " hour=" + clock.Hour.ToString("0.00") + " day=" + DayClock.DayNumber(clock.realSeconds) +
                      " chapter=" + d.Chapter + " money=" + d.money + " trust=" + d.trust[0] + d.trust[1] + d.trust[2] +
                      " job=" + (d.hasJob ? d.job.id : "-") + " items=" + string.Join(",", d.items.ToArray()) +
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
