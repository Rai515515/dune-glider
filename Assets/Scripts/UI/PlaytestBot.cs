// T48: -playtest runs a bot through the real game flow (walk, talk, worm death, respawn, delivery).
// It drives the same public input fields TouchControls uses, so movement, camera, dialogue and
// the worm see normal player input. Writes PASS/FAIL steps, timings, screenshots and report.txt.
// T85: then plays the whole story (.Story, .Talk). -savetest runs the save and reload checks (.Saves).
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
    public partial class PlaytestBot : MonoBehaviour
    {
        const int ShotW = 1280, ShotH = 720;

        struct StepInfo
        {
            public string name, detail;
            public bool pass;
            public float at, dur;
        }

        readonly List<StepInfo> steps = new List<StepInfo>();
        PlayerMotor player;
        PlayerInputReader reader;
        Health health;
        CourierState courier;
        BurrowerAI worm;
        Camera cam;
        Terrain terrain;
        string outDir;
        float startTime;
        Vector2 move;
        bool sprint;
        Vector2 look;
        int shotCount;
        bool failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-playtest") < 0 && !Accept && !Clip && !SaveKeeper.SaveTest) return;
            if (SaveKeeper.SaveTest && RestartStage <= 1) PlayerPrefs.DeleteKey(SaveKeeper.Key);    // before SaveKeeper.Start loads it
            var go = new GameObject("PlaytestBot");
            DontDestroyOnLoad(go);
            go.AddComponent<PlaytestBot>();
        }

        static string ResolveOutDir()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-playtest-out") return Path.GetFullPath(args[i + 1]);
            var di = new DirectoryInfo(Application.dataPath);
            if (di.Name.EndsWith("_Data") && di.Parent != null && di.Parent.Parent != null)
                return Path.Combine(di.Parent.Parent.FullName, "playtest");
            return Path.Combine(Application.persistentDataPath, "playtest");
        }

        void Awake()
        {
            Application.runInBackground = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Application.logMessageReceived += Heard;
            Bind();
            outDir = ResolveOutDir();
        }

        // Finds the game's objects (again after a reload).
        void Bind()
        {
            player = FindAnyObjectByType<PlayerMotor>();
            if (player != null)
            {
                reader = player.GetComponent<PlayerInputReader>();
                health = player.GetComponent<Health>();
                courier = player.GetComponent<CourierState>();
            }
            worm = FindAnyObjectByType<BurrowerAI>();
            cam = Camera.main;
            terrain = Terrain.activeTerrain;
        }

        // Runs before PlayerMotor (0) and after TouchControls (-100) so the fields are not cleared.
        void Update()
        {
            if (Time.realtimeSinceStartup > (accept ? 2.2f : 1f) * MaxRealSeconds && !quitting)
            {
                Step("watchdog", false, Time.time, "the run took too long");
                WriteReportAndQuit();
            }
            if (reader == null) return;
            reader.touchMove = move;
            reader.touchSprint = sprint;
            reader.touchLook = look;
        }

        IEnumerator Start()
        {
            startTime = Time.time;
            accept = Accept;
            float loaded = Time.realtimeSinceStartup;
            if (player == null || reader == null || cam == null)
            {
                Debug.LogError("[Playtest] FAIL: player/reader/camera missing");
                Application.Quit(1);
                yield break;
            }
            Directory.CreateDirectory(outDir);
            yield return null; yield return null;
            if (Clip) yield return ClipSteps();
            else if (RestartStage > 0) yield return RestartSteps();
            else if (SaveKeeper.SaveTest) yield return SaveSteps();
            else
            {
                Step("load", true, Time.time, "seconds from program start to playable=" + loaded.ToString("0.0"));
                if (!accept) yield return CostProbe("home");
                else yield return Settle();
                yield return Steps();
                yield return StorySteps();
                SceneChecks();
                if (!accept)
                {
                    yield return CostProbe("end");
                    yield return CameraProbe();
                    yield return CornerProbe();
                }
            }
            NoExceptions();
            WriteReportAndQuit();
        }

        void Halt()
        {
            move = Vector2.zero;
            sprint = false;
            look = Vector2.zero;
        }

        // Point the camera yaw toward flat direction d and translate to stick input for that world direction.
        void Aim(Vector3 d, bool run, bool face)
        {
            float yaw = cam.transform.eulerAngles.y;
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 fwd = rot * Vector3.forward, right = rot * Vector3.right;
            move = Vector2.ClampMagnitude(new Vector2(Vector3.Dot(d, right), Vector3.Dot(d, fwd)), 1f);
            sprint = run;
            look = Vector2.zero;
            if (face && d.sqrMagnitude > 0.0001f)
            {
                float want = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                float step = 240f * Time.deltaTime;
                look = new Vector2(Mathf.Clamp(Mathf.DeltaAngle(yaw, want), -step, step), 0f);
            }
        }

        IEnumerator GoTo(Vector3 target, float tolerance, float timeout, bool run = true)
        {
            float begin = Time.time;
            Vector3 last = player.transform.position;
            float progressAt = Time.time;
            int stuck = 0;
            float sideUntil = 0f, sideSign = 1f;
            while (true)
            {
                Vector3 p = player.transform.position;
                Vector3 d = new Vector3(target.x - p.x, 0f, target.z - p.z);
                float dist = d.magnitude;
                if (dist <= tolerance || Time.time - begin > timeout) break;
                d /= dist;
                if (Time.time - progressAt > 2.2f)
                {
                    stuck++;
                    reader.touchJumpFrame = Time.frameCount + 1;
                    sideSign = (stuck % 2 == 1) ? 1f : -1f;
                    sideUntil = Time.time + Mathf.Min(1.4f + 0.6f * (stuck - 1), 5f);
                    progressAt = Time.time;
                }
                if (Time.time < sideUntil) d = Quaternion.Euler(0f, sideSign * (stuck > 2 ? 90f : 50f), 0f) * d;
                Aim(d, run && dist > 5f, true);
                if (Vector3.Distance(p, last) > 1.5f) { last = p; progressAt = Time.time; }
                yield return null;
            }
            Halt();
            yield return null;
        }

        IEnumerator TapInteract()
        {
            reader.touchInteractFrame = Time.frameCount + 1;
            yield return null;
            yield return null;
        }

        IEnumerator AdvanceDialogue()
        {
            yield return ReadAll();    // T85: the scripts are longer than a fixed number of taps
        }

        IEnumerator Screenshot(string name)
        {
            var rt = RenderTexture.GetTemporary(ShotW, ShotH, 24, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.sRGB);
            cam.targetTexture = rt;
            yield return null;
            yield return new WaitForEndOfFrame();
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(ShotW, ShotH, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, ShotW, ShotH), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            cam.targetTexture = null;
            File.WriteAllBytes(Path.Combine(outDir, name + ".png"), tex.EncodeToPNG());
            RenderTexture.ReleaseTemporary(rt);
            Destroy(tex);
            shotCount++;
            yield return null;
        }

        void Step(string name, bool pass, float stepStart, string detail)
        {
            if (!pass) failed = true;
            var info = new StepInfo
            {
                name = name, detail = detail, pass = pass,
                at = stepStart - startTime, dur = Time.time - stepStart
            };
            steps.Add(info);
            string line = (pass ? "PASS " : "FAIL ") + name + " t=" + info.at.ToString("0.0") +
                          "s dur=" + info.dur.ToString("0.0") + "s " + detail;
            Debug.Log("[Playtest] " + line);
            // Written as it goes, so a crash or a time-out still leaves the results so far.
            File.AppendAllText(Path.Combine(outDir, "progress.txt"), line + "\n");
        }

        void WriteReportAndQuit()
        {
            quitting = true;
            int passed = 0;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Dune Glider playtest bot (-playtest)");
            sb.AppendLine("steps: " + steps.Count + " screenshots: " + shotCount + " out: " + outDir);
            foreach (var s in steps)
            {
                if (s.pass) passed++;
                sb.AppendLine((s.pass ? "PASS " : "FAIL ") + s.name + " t=" + s.at.ToString("0.0") +
                              "s dur=" + s.dur.ToString("0.0") + "s " + s.detail);
            }
            bool ok = !failed && steps.Count > 0;
            string summary = "PLAYTEST RESULT: " + (ok ? "PASS" : "FAIL") + " (" + passed + "/" + steps.Count + ")";
            sb.AppendLine(StorySummary() + AcceptSummary() + FaceSummary());
            sb.AppendLine(summary);
            File.WriteAllText(Path.Combine(outDir, "report.txt"), sb.ToString());
            Debug.Log("[Playtest] " + summary);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            PlayerPrefs.Save();
            if (killAtEnd) System.Diagnostics.Process.GetCurrentProcess().Kill();
            Application.Quit(ok ? 0 : 1);
#endif
        }

        static Vector3 Flat(Vector3 v) { return new Vector3(v.x, 0f, v.z); }
        static float FlatDist(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x, dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
        static string P(Vector3 v) =>
            "(" + v.x.ToString("0.0") + "," + v.y.ToString("0.0") + "," + v.z.ToString("0.0") + ")";

        Transform FindTransform(string name)
        {
            foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name == name) return root.transform;
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == name) return t;
            }
            return null;
        }

        static Vector2 DirDeg(float a)
        {
            float r = a * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(r), Mathf.Sin(r));
        }
    }
}
