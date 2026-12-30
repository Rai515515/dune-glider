// T40: photo tour that only runs with -phototour. Takes 13 fixed 1600x900 shots, writes a report, quits.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DuneGlider.Animation;
using DuneGlider.CameraRig;
using DuneGlider.Creatures;
using DuneGlider.Player;
using DuneGlider.World;
using UnityEngine;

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
        readonly List<string> seqFiles = new List<string>();
        readonly List<string> notes = new List<string>();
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
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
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
            foreach (var c in FindObjectsByType<PlayerAnimation>(FindObjectsSortMode.None)) c.enabled = false;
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
            PhotoTourFps.Reset();
            PhotoTourReport.MeasureCharacters(heights);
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
                yield return SoraFace(p);
                p.gameObject.SetActive(false);
            }
            // T43 item 1: material diagnosis shots tex_A..tex_E (Sora front + a city wall, same camera).
            if (player != null)
                yield return PhotoTourMaterials.Run(terrain, player, Shot, notes);

            // 05: home dome from the city side.
            yield return ShotGround("home_dome", 410.51f, 263.16f, 3f, 420f, 260f, 2f, 55f, DayHour);

            // 06: city from outside the gate (gate faces the desert toward home).
            Vector2 gateXZ = CityLayout.GatePoint;
            Vector2 outward = CityLayout.Outward;
            Vector3 gate = new Vector3(gateXZ.x, Ground(gateXZ.x, gateXZ.y), gateXZ.y);
            Vector3 gateCam = gate + new Vector3(outward.x, 0f, outward.y) * 22f;
            gateCam.y = Ground(gateCam.x, gateCam.z) + 3.2f;
            yield return Shot("city_from_gate", gateCam, gate + Vector3.up * 3.0f, 55f, DayHour);

            // 07: city 120 m above.
            Vector3 cityGround = new Vector3(CityLayout.CenterX, Ground(CityLayout.CenterX, CityLayout.CenterZ), CityLayout.CenterZ);
            Vector3 aboveCam = cityGround + (Vector3.right + Vector3.forward).normalized * 55f + Vector3.up * 120f;
            yield return Shot("city_above_120m", aboveCam, cityGround, 50f, DayHour);

            // 08: market stalls + sellers around the central square (T44: camera inside the square,
            // clear of the stalls, framing the stall + seller with the guild hall behind).
            Vector3 marketCam = CityPoint(-45f, 8f, 2.6f);
            Vector3 marketLook = CityPoint(25f, 15.5f, 1.3f);
            yield return Shot("market_stalls_sellers", marketCam, marketLook, 55f, DayHour);

            // 09: guild room + Guild Master (30 m under the hall).
            Vector2 guild = CityLayout.GuildPosition;
            float floorY = Ground(guild.x, guild.y) - 30f;
            yield return Shot("guild_room_master", new Vector3(guild.x - 3.4f, floorY + 1.9f, guild.y + 11.6f),
                new Vector3(guild.x, floorY + 1.12f, guild.y + 8f), 52f, DayHour);

            // 10-11: Tent A and rebel camp (T46: dressed with extra camp props).
            yield return ShotGround("checkpoint_tent_a", 639f, 639f, 2.8f, 650f, 650f, 1.7f, 55f, DayHour);
            yield return ShotGround("rebel_camp_leader", 1230f, 1232f, 4.2f, 1250f, 1252f, 1.4f, 60f, DayHour);

            // 12: oasis (T46: bank, pool, 3 palms, reeds, grass and well) + close pool/well view.
            yield return ShotGround("oasis", 733f, 738f, 5.5f, 760f, 760f, 1.8f, 58f, DayHour);
            yield return ShotGround("oasis_pool_well", 748f, 742f, 3.2f, 760f, 760f, 0.6f, 55f, DayHour);

            // T46: home side view with the sand drift; rock clusters and the edge safe rock.
            yield return ShotGround("home_yard_dressed", 422.5f, 274f, 5f, 420f, 260f, 1.8f, 55f, DayHour);
            yield return ShotGround("rock_arch_cluster", 503f, 108f, 4.5f, 520f, 132f, 1.5f, 55f, DayHour);
            yield return ShotGround("rock_cliff_cluster", 910f, 452f, 5f, 930f, 432f, 2f, 55f, DayHour);
            yield return ShotGround("safe_rock_edge", 668f, 704f, 4f, 686f, 684f, 1.2f, 55f, DayHour);

            // 13: wide dune at noon.
            yield return ShotGround("wide_dune_noon", 690f, 760f, 38f, 900f, 520f, 8f, 55f, NoonHour);

            // T44: proof shots of the rebuilt city: gate street, main street, square/guild, three alleys.
            Vector3 gateStreetCam = CityPoint(0f, 79.5f, 3.1f);
            yield return Shot("city_gate_street", gateStreetCam, CityPoint(0f, 8f, 2.6f), 55f, DayHour);
            Vector3 mainCam = CityPoint(0f, 55f, 2.7f);
            yield return Shot("city_main_street", mainCam, CityPoint(0f, 6f, 2.0f), 55f, DayHour);
            Vector3 squareCam = CityPoint(180f, 14.5f, 2.8f);
            yield return Shot("city_square_guild", squareCam, CityPoint(45f, 21f, 3.2f), 55f, DayHour);
            yield return Shot("city_alley_north", CityPoint(90f, 73f, 2.5f),
                CityPoint(90f, 25f, 1.8f), 55f, DayHour);
            yield return Shot("city_alley_west", CityPoint(180f, 73f, 2.5f),
                CityPoint(180f, 25f, 1.8f), 55f, DayHour);
            yield return Shot("city_alley_south", CityPoint(-90f, 73f, 2.5f),
                CityPoint(-90f, 25f, 1.8f), 55f, DayHour);
            // T45: same gate view at 07:00, 12:00, 18:30 and 21:00 to judge light and atmosphere.
            Vector3 lightLook = gate + Vector3.up * 3.0f;
            yield return Shot("light_0700_gate", gateCam, lightLook, 55f, 7f);
            yield return Shot("light_1200_gate", gateCam, lightLook, 55f, 12f);
            yield return Shot("light_1830_gate", gateCam, lightLook, 55f, 18.5f);
            yield return Shot("light_2100_gate", gateCam, lightLook, 55f, 21f);
            // Art test: close views of the new animals.
            foreach (var n in new[] { "DesertRat_1", "DesertScorpion_1", "SpinyLizard_1", "PackCamel" })
                yield return AnimalShots(n);
            // T42: 6-frame motion sequences (Sora idle/walk/run/jump/slide + Guild Master talking).
            var seq = new PhotoTourSequences { cam = cam, ground = Ground, dayNight = dayNight, outDir = outDir, player = player };
            if (player != null) seq.pose = player.GetComponent<BoardPose>();
            yield return seq.Run();
            seqFiles.AddRange(seq.files);

            WriteReport(seq);
            bool passed = seq.AllPassed && !PhotoTourFps.Failed;
            Debug.Log("[PhotoTour] DONE " + outDir + " shots=" + shots.Count +
                      " sequencesPass=" + seq.AllPassed + " fpsPass=" + !PhotoTourFps.Failed);
            yield return null;
            if (!passed)
            {
                Debug.LogError("[PhotoTour] FAIL: sequence motion or FPS check below threshold");
                Application.Quit(1);
                yield break;
            }
            Application.Quit(0);
        }

        // Art test: Sora's face from the front and at three quarters.
        IEnumerator SoraFace(Transform p)
        {
            var anim = p.GetComponentInChildren<Animator>();
            Transform head = anim != null && anim.isHuman ? anim.GetBoneTransform(HumanBodyBones.Head) : null;
            if (head == null) { notes.Add("sora_face: no head bone"); yield break; }
            float near = cam.nearClipPlane;
            cam.nearClipPlane = 0.02f;
            Vector3 f = anim.transform.forward, r = anim.transform.right, c = head.position + Vector3.up * 0.06f;
            yield return Shot("sora_face_front", c + f * 0.75f, c, 32f, DayHour);
            yield return Shot("sora_face_34", c + (f + r * 0.8f).normalized * 0.75f, c, 32f, DayHour);
            cam.nearClipPlane = near;
        }

        // Art test: one animal held in place with its idle playing, close up and as the player sees it.
        IEnumerator AnimalShots(string objectName)
        {
            var go = GameObject.Find(objectName);
            if (go == null) { notes.Add("animal missing: " + objectName); Debug.LogError("[PhotoTour] animal missing " + objectName); yield break; }
            var critter = go.GetComponent<Critter>();
            if (critter != null) critter.enabled = false;
            var anim = go.GetComponentInChildren<Animator>(true);
            if (anim != null) { anim.enabled = true; anim.cullingMode = AnimatorCullingMode.AlwaysAnimate; }
            yield return null;
            var rends = go.GetComponentsInChildren<Renderer>(false);
            if (rends.Length == 0) { notes.Add("animal has no renderer: " + objectName); yield break; }
            Bounds b = rends[0].bounds;
            foreach (var x in rends) b.Encapsulate(x.bounds);
            float size = Mathf.Max(b.size.x, b.size.y, b.size.z);
            float near = cam.nearClipPlane;
            cam.nearClipPlane = 0.02f;
            Transform t = go.transform;
            Vector3 dir = (t.forward + t.right * 1.1f + Vector3.up * 0.55f).normalized;
            yield return Shot(objectName.ToLower() + "_close", b.center + dir * size * 1.9f, b.center, 40f, DayHour);
            yield return Shot(objectName.ToLower() + "_game", b.center - t.forward * 5f + Vector3.up * 2.2f, b.center, 55f, DayHour);
            cam.nearClipPlane = near;
        }

        IEnumerator ShotGround(string name, float cx, float cz, float camAbove, float lx, float lz,
            float lookAbove, float fov, float hour) =>
            Shot(name, new Vector3(cx, Ground(cx, cz) + camAbove, cz),
                new Vector3(lx, Ground(lx, lz) + lookAbove, lz), fov, hour);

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
            yield return PhotoTourFps.Measure(name);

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

        void WriteReport(PhotoTourSequences seq)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Dune Glider photo tour (T44-T46: " + shots.Count +
                          " fixed shots incl. city, light times, surroundings; " + seqFiles.Count + " animation frames)");
            sb.AppendLine("shots: " + shots.Count + " at " + Width + "x" + Height + " in " + outDir);
            sb.AppendLine("sequences: " + seqFiles.Count + " frames (" + string.Join(", ", seqFiles) + ")");
            sb.AppendLine("T43 material experiment (tex_A..tex_E):");
            foreach (var n in notes) sb.AppendLine(n);
            sb.AppendLine("Sequence motion check (crop to character screen rect; frame 1 vs frame 4; " +
                          "cropMean>=" + PhotoTourSequences.MinCropMotionDiff.ToString("0.00000") +
                          " cropChanged>=" + PhotoTourSequences.MinCropChangedFraction.ToString("0.00000") +
                          "; T42 frozen full-frame reference=" +
                          PhotoTourSequences.T42FrozenFullFrameDiff.ToString("0.00000") + "):");
            foreach (var c in seq.checks) sb.AppendLine(c);
            sb.AppendLine("Sequence motion check result: " + (seq.AllPassed ? "PASS" : "FAIL"));
            sb.AppendLine("T43 board stance clip: " + BoardPose.StanceClip + " (candidates below)");
            foreach (var c in BoardPose.StanceCandidates) sb.AppendLine(c);
            var rig = new List<string>();
            PhotoTourRigReport.RigReport(FindAnyObjectByType<PlayerMotor>(), FindAnyObjectByType<ThirdPersonCamera>(), rig);
            sb.AppendLine("Movement, camera and animation match (T47):");
            foreach (var r in rig) sb.AppendLine(r);
            sb.AppendLine("Character heights (renderer-bounds, metres):");
            foreach (var h in heights) sb.AppendLine(h);
            sb.AppendLine();
            var grounding = new List<string>();
            PhotoTourReport.GroundingReport(terrain, grounding);
            sb.AppendLine("Placed pieces grounding and up direction:");
            foreach (var g in grounding) sb.AppendLine(g);
            var city = new List<string>();
            PhotoTourReport.CityLayoutReport(terrain, city);
            sb.AppendLine("City layout (T44):");
            foreach (var c in city) sb.AppendLine(c);
            var light = new List<string>(); PhotoTourReport.LightingReport(terrain, light);
            sb.AppendLine("\nLight and atmosphere (T45):");
            foreach (var l in light) sb.AppendLine(l);
            var sur = new List<string>(); SurroundingsReport.Lines(sur);
            sb.AppendLine("Surroundings (T46):");
            foreach (var q in sur) sb.AppendLine(q);
            sb.AppendLine("Shots (camera position, look target, game hour, fov):");
            foreach (var s in shots) sb.AppendLine(s);
            PhotoTourFps.AppendReport(sb);
            PhotoTourPerfReport.AppendReport(sb);
            File.WriteAllText(Path.Combine(outDir, "report.txt"), sb.ToString());
        }
        Vector3 CityPoint(float angleOffset, float radius, float above)
        {
            Vector2 p = CityLayout.Point(angleOffset, radius);
            return new Vector3(p.x, Ground(p.x, p.y) + above, p.y);
        }
        float Ground(float x, float z)
        {
            if (terrain == null) return 0f;
            return terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
        }
    }
}
