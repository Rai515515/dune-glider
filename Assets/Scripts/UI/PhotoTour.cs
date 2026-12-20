// T40: photo tour that only runs with -phototour. Takes 13 fixed 1600x900 shots, writes a report, quits.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DuneGlider.CameraRig;
using DuneGlider.Creatures;
using DuneGlider.Player;
using DuneGlider.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuneGlider.UI
{
    public class PhotoTour : MonoBehaviour
    {
        public const int Width = 1600;
        public const int Height = 900;
        const float DayHour = 10f;
        const float NoonHour = 12f;

        Camera cam;
        Terrain terrain;
        DayNightCycle dayNight;
        string outDir;
        int index;
        readonly List<string> shots = new List<string>();
        readonly List<string> heights = new List<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            bool on = false;
            for (int i = 0; i < args.Length; i++) if (args[i] == "-phototour") on = true;
            if (!on) return;
            new GameObject("PhotoTour").AddComponent<PhotoTour>();
        }

        void Awake()
        {
            outDir = ResolveOutDir();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;
            foreach (var c in FindObjectsByType<PlayerInputReader>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var c in FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var c in FindObjectsByType<SlideController>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var c in FindObjectsByType<ThirdPersonCamera>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var c in FindObjectsByType<DebugHud>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var c in FindObjectsByType<TouchControls>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var c in FindObjectsByType<PlayerInteractor>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var c in FindObjectsByType<BoardPose>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var c in FindObjectsByType<SimpleWalkBob>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var c in FindObjectsByType<RespawnManager>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var c in FindObjectsByType<BurrowerAI>(FindObjectsSortMode.None))
            {
                c.enabled = false;
                Destroy(c.gameObject);
            }
            foreach (var c in FindObjectsByType<DialogueBox>(FindObjectsSortMode.None))
            {
                c.enabled = false;
                Destroy(c.gameObject);
            }
            foreach (var c in FindObjectsByType<ActCard>(FindObjectsSortMode.None))
            {
                c.enabled = false;
                Destroy(c.gameObject);
            }
        }

        static string ResolveOutDir()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-phototour-out") return Path.GetFullPath(args[i + 1]);
            var di = new DirectoryInfo(Application.dataPath);
            if (di.Name.EndsWith("_Data") && di.Parent != null && di.Parent.Parent != null)
                return Path.Combine(di.Parent.Parent.FullName, "phototour");
            return Path.Combine(Application.persistentDataPath, "phototour");
        }

        IEnumerator Start()
        {
            yield return null; // let scene Start() methods run
            cam = Camera.main;
            terrain = Terrain.activeTerrain;
            dayNight = FindAnyObjectByType<DayNightCycle>();
            if (cam == null)
            {
                Debug.LogError("[PhotoTour] FAIL: no Main Camera");
                Application.Quit(1);
                yield break;
            }
            Directory.CreateDirectory(outDir);
            MeasureCharacters();

            var player = FindAnyObjectByType<PlayerMotor>();

            // 01-04: Sora at spawn (front, side, back, 6 m).
            if (player != null)
            {
                Transform p = player.transform;
                Vector3 pos = p.position;
                Vector3 fwd = Vector3.forward, right = Vector3.right;
                Vector3 look = pos + Vector3.up * -0.05f;
                yield return Shot("sora_front", pos + fwd * 3.2f + Vector3.up * 0.1f, look, 40f, DayHour);
                yield return Shot("sora_side", pos + right * 3.2f + Vector3.up * 0.1f, look, 40f, DayHour);
                yield return Shot("sora_back", pos - fwd * 3.2f + Vector3.up * 0.1f, look, 40f, DayHour);
                yield return Shot("sora_6m", pos + fwd * 6f + Vector3.up * 0.4f, pos, 45f, DayHour);
                p.gameObject.SetActive(false);
            }

            // 05: home dome from the city side.
            Vector3 home = new Vector3(420f, Ground(420f, 260f), 260f);
            Vector3 toCity = new Vector3(300f - 420f, 0f, 300f - 260f).normalized;
            Vector3 homeCam = home + toCity * 10f;
            homeCam.y = Ground(homeCam.x, homeCam.z) + 3.0f;
            yield return Shot("home_dome", homeCam, home + Vector3.up * 2.0f, 55f, DayHour);

            // 06: city from the gate (gate sits on the 45 degree wall at r=58).
            float a = 45f * Mathf.Deg2Rad;
            float gateX = 300f + 58f * Mathf.Cos(a);
            float gateZ = 300f + 58f * Mathf.Sin(a);
            Vector3 gate = new Vector3(gateX, Ground(gateX, gateZ), gateZ);
            Vector3 outside = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Vector3 gateCam = gate + outside * 22f;
            gateCam.y = Ground(gateCam.x, gateCam.z) + 3.2f;
            yield return Shot("city_from_gate", gateCam, gate + Vector3.up * 3.0f, 55f, DayHour);

            // 07: city 120 m above.
            Vector3 cityGround = new Vector3(300f, Ground(300f, 300f), 300f);
            Vector3 aboveCam = new Vector3(355f, cityGround.y + 120f, 355f);
            yield return Shot("city_above_120m", aboveCam, cityGround, 50f, DayHour);

            // 08: market stalls + sellers.
            Vector3 marketCam = new Vector3(338.5f, Ground(338.5f, 336.5f) + 2.2f, 336.5f);
            Vector3 marketLook = new Vector3(328f, Ground(328f, 329f) + 1.2f, 329f);
            yield return Shot("market_stalls_sellers", marketCam, marketLook, 55f, DayHour);

            // 09: guild room + Guild Master (30 m under the hall).
            float floorY = Ground(290f, 292f) - 30f;
            yield return Shot("guild_room_master", new Vector3(290f, floorY + 2.6f, 283.5f),
                new Vector3(290f, floorY + 1.2f, 300f), 60f, DayHour);

            // 10: checkpoint tent A.
            Vector3 tentA = new Vector3(650f, Ground(650f, 650f), 650f);
            Vector3 tentCam = new Vector3(639f, Ground(639f, 639f) + 2.8f, 639f);
            yield return Shot("checkpoint_tent_a", tentCam, tentA + Vector3.up * 1.7f, 55f, DayHour);

            // 11: rebel camp + leader.
            Vector3 campCam = new Vector3(1235f, Ground(1235f, 1235f) + 3.2f, 1235f);
            Vector3 campLook = new Vector3(1250f, Ground(1250f, 1250f) + 1.4f, 1250f);
            yield return Shot("rebel_camp_leader", campCam, campLook, 55f, DayHour);

            // 12: oasis.
            Vector3 oasisCam = new Vector3(742f, Ground(742f, 742f) + 3.5f, 742f);
            Vector3 oasisLook = new Vector3(760f, Ground(760f, 760f) + 0.8f, 760f);
            yield return Shot("oasis", oasisCam, oasisLook, 55f, DayHour);

            // 13: wide dune at noon.
            Vector3 duneCam = new Vector3(690f, Ground(690f, 760f) + 38f, 760f);
            Vector3 duneLook = new Vector3(900f, Ground(900f, 520f) + 8f, 520f);
            yield return Shot("wide_dune_noon", duneCam, duneLook, 55f, NoonHour);

            WriteReport();
            Debug.Log("[PhotoTour] DONE " + outDir + " shots=" + shots.Count);
            yield return null;
            Application.Quit(0);
        }

        IEnumerator Shot(string name, Vector3 pos, Vector3 look, float fov, float hour)
        {
            index++;
            if (dayNight != null) dayNight.realSeconds = DayClock.RealSecondsUntilHour(0f, hour);
            cam.fieldOfView = fov;
            cam.transform.position = pos;
            cam.transform.LookAt(look);
            yield return null; // let DayNightCycle apply the new hour
            cam.transform.position = pos;
            cam.transform.LookAt(look);

            var rt = RenderTexture.GetTemporary(Width, Height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            cam.targetTexture = rt;
            yield return null;
            yield return new WaitForEndOfFrame();

            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            cam.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);

            string file = index.ToString("00") + "_" + name + ".png";
            File.WriteAllBytes(Path.Combine(outDir, file), tex.EncodeToPNG());
            Destroy(tex);

            string line = file + " camera=(" + F(pos) + ") look=(" + F(look) + ") hour=" + hour.ToString("0.0") + " fov=" + fov;
            shots.Add(line);
            Debug.Log("[PhotoTour] shot " + line);
        }

        static string F(Vector3 v) =>
            v.x.ToString("0.00") + ", " + v.y.ToString("0.00") + ", " + v.z.ToString("0.00");

        void MeasureCharacters()
        {
            var player = FindAnyObjectByType<PlayerMotor>();
            Transform sora = null;
            if (player != null)
            {
                sora = player.transform.Find("SoraVisual");
                if (sora == null)
                {
                    var anim = player.GetComponentInChildren<Animator>(true);
                    if (anim != null) sora = anim.transform;
                }
            }
            AddHeight("Sora", sora);

            string[] npcNames = { "GearSeller", "FoodSeller", "CityGuard_1", "CityGuard_2",
                "Villager_1", "Villager_2", "RebelLeader", "GuildMaster" };
            foreach (var n in npcNames) AddHeight(n, FindInScene(n));
        }

        void AddHeight(string name, Transform root)
        {
            if (root == null)
            {
                heights.Add(name + ": MISSING");
                Debug.Log("[PhotoTour] height " + name + ": MISSING");
                return;
            }
            Bounds b = MeasureBounds(root);
            var anim = root.GetComponentInChildren<Animator>(true);
            string human = anim == null ? "no-animator" : "humanoid=" + anim.isHuman + " avatar=" + (anim.avatar != null);
            string line = name + " pos=(" + F(root.position) + ") height=" + b.size.y.ToString("0.000") +
                "m size=(" + b.size.x.ToString("0.000") + ", " + b.size.y.ToString("0.000") + ", " +
                b.size.z.ToString("0.000") + ") " + human;
            heights.Add(line);
            Debug.Log("[PhotoTour] height " + line);
        }

        static Bounds MeasureBounds(Transform root)
        {
            Bounds total = new Bounds(root.position, Vector3.zero);
            bool any = false;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                Bounds lb = r.localBounds;
                if (lb.size.sqrMagnitude < 1e-9f)
                {
                    var mf = r.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null) lb = mf.sharedMesh.bounds;
                    else if (r is SkinnedMeshRenderer smr && smr.sharedMesh != null) lb = smr.sharedMesh.bounds;
                }
                Vector3 min = Vector3.one * float.MaxValue, max = Vector3.one * float.MinValue;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 sign = new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f);
                    Vector3 c = lb.center + Vector3.Scale(lb.extents, sign);
                    Vector3 w = r.transform.TransformPoint(c);
                    min = Vector3.Min(min, w);
                    max = Vector3.Max(max, w);
                }
                Bounds b = new Bounds((min + max) * 0.5f, max - min);
                if (b.size.sqrMagnitude < 1e-9f) continue;
                if (!any) { total = b; any = true; } else total.Encapsulate(b);
            }
            return total;
        }

        static Transform FindInScene(string name)
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name == name) return root.transform;
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == name) return t;
            }
            return null;
        }

        void WriteReport()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Dune Glider photo tour (T40)");
            sb.AppendLine("shots: " + shots.Count + " at " + Width + "x" + Height + " in " + outDir);
            sb.AppendLine();
            sb.AppendLine("Character heights (renderer-bounds, metres):");
            foreach (var h in heights) sb.AppendLine(h);
            sb.AppendLine();
            sb.AppendLine("Shots (camera position, look target, game hour, fov):");
            foreach (var s in shots) sb.AppendLine(s);
            File.WriteAllText(Path.Combine(outDir, "report.txt"), sb.ToString());
        }

        float Ground(float x, float z)
        {
            if (terrain == null) return 0f;
            return terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
        }
    }
}
