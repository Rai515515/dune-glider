// T42/T43: 6-frame motion sequences for the photo tour: Sora idle/walk/run/jump/slide and Guild Master talking.
// T43: real game time between frames, AlwaysAnimate, automatic frame-1-vs-frame-4 pixel difference check.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DuneGlider.Animation;
using DuneGlider.Player;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuneGlider.UI
{
    public class PhotoTourSequences
    {
        public Camera cam;
        public System.Func<float, float, float> ground;
        public DayNightCycle dayNight;
        public string outDir;
        public PlayerMotor player;
        public BoardPose pose;
        public readonly List<string> files = new List<string>();
        public readonly List<string> checks = new List<string>();
        public bool AllPassed { get; private set; } = true;

        public const float FrameInterval = 0.12f;   // seconds of real game time between frames
        public const float MinMotionDiff = 0.0003f;       // mean RGB difference (0..1) between frame 1 and frame 4
        public const float MinChangedFraction = 0.0002f;  // share of pixels visibly changed (> ~2/255 per channel)

        const float DayHour = 10f;
        static readonly int SpeedParam = Animator.StringToHash("Speed");
        static readonly int AirborneParam = Animator.StringToHash("Airborne");
        static readonly int VerticalParam = Animator.StringToHash("VerticalSpeed");
        static readonly int SlidingParam = Animator.StringToHash("Sliding");

        Animator soraAnimator;
        GameObject boardGo;

        public IEnumerator Run()
        {
            Time.timeScale = 1f;
            if (player != null) yield return Sora(player);
            yield return GuildMaster();
        }

        IEnumerator Sora(PlayerMotor player)
        {
            player.gameObject.SetActive(true);
            Transform p = player.transform;
            soraAnimator = p.GetComponentInChildren<Animator>(true);
            boardGo = p.Find("Board") != null ? p.Find("Board").gameObject : null;
            if (soraAnimator == null)
            {
                AllPassed = false;
                checks.Add("Sora animator MISSING -> FAIL");
                yield break;
            }
            soraAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            Vector3 pos = p.position;
            Vector3 fwd = Vector3.forward, right = Vector3.right;
            Vector3 camPos = pos + right * 3.4f + fwd * 0.9f + Vector3.up * 0.15f;
            Vector3 look = pos + Vector3.up * 0.02f;
            SetHour();

            SetSora(0f, false, 0f, false);
            yield return new WaitForSeconds(0.35f);
            yield return Sequence("idle", 6, camPos, look, 40f, FrameInterval, null);

            SetSora(CharacterAnimMath.Speed01(player.walkSpeed, player.walkSpeed, player.runSpeed),
                false, 0f, false);
            yield return new WaitForSeconds(0.35f);
            yield return Sequence("walk", 6, camPos, look, 40f, FrameInterval, null);

            SetSora(CharacterAnimMath.Speed01(player.runSpeed, player.walkSpeed, player.runSpeed),
                false, 0f, false);
            yield return new WaitForSeconds(0.35f);
            yield return Sequence("run", 6, camPos, look, 40f, FrameInterval, null);

            SetSora(0f, true, 1.6f, false);
            yield return new WaitForSeconds(0.12f);
            float[] vy = { 1.6f, 1.0f, 0.3f, -0.4f, -1.1f, -2.0f };
            yield return Sequence("jump", 6, camPos, look, 42f, FrameInterval,
                i => SetSora(0f, true, vy[i], false));

            SetSora(CharacterAnimMath.Speed01(player.walkSpeed, player.walkSpeed, player.runSpeed),
                false, 0f, true);
            if (boardGo != null) boardGo.SetActive(true);
            if (pose != null)
            {
                pose.enabled = true;
                pose.manualOverride = true;
                pose.manualSliding = true;
                pose.manualCrouch = 1f;
                pose.manualLean = 0f;
            }
            yield return new WaitForSeconds(0.25f);
            yield return Sequence("slide", 6, camPos + right * 0.4f, look + Vector3.down * 0.1f,
                42f, FrameInterval, null);

            SetSora(0f, false, 0f, false);
            if (boardGo != null) boardGo.SetActive(false);
            if (pose != null)
            {
                pose.ResetPose();
                pose.manualOverride = false;
                pose.manualSliding = false;
                pose.manualCrouch = 0f;
                pose.enabled = false;
            }
        }

        IEnumerator GuildMaster()
        {
            Transform master = FindInScene("GuildMaster");
            if (master == null)
            {
                AllPassed = false;
                checks.Add("GuildMaster MISSING -> guild_talk FAIL");
                yield break;
            }
            var anim = master.GetComponentInChildren<Animator>(true);
            if (anim != null) anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            float floorY = ground != null ? ground(CityLayout.GuildPosition.x, CityLayout.GuildPosition.y) - 30f : master.position.y;
            Vector3 mpos = master.position;
            // T43 item 7: look at the Guild Master's front, close enough to read the talking gesture.
            Vector3 camPos = new Vector3(mpos.x - 2.6f, floorY + 1.65f, mpos.z + 3.0f);
            Vector3 look = new Vector3(mpos.x, floorY + 1.15f, mpos.z);
            SetHour();
            yield return null;
            DialogueBox.Show("Guild Master",
                new[] { "An urgent parcel: Powder of Petals.", "Have it in his hands by 20:00." },
                null, master.gameObject);
            bool ownerOk = DialogueBox.IsOpen && DialogueBox.Owner == master.gameObject;
            checks.Add("guild_talk dialogue open=" + DialogueBox.IsOpen + " ownerOk=" + ownerOk +
                       " animator=" + (anim != null));
            yield return new WaitForSeconds(0.4f);
            yield return Sequence("guild_talk", 6, camPos, look, 42f, FrameInterval, null);
            DialogueBox.ForceClose();
            yield return null;
        }

        void SetHour()
        {
            if (dayNight != null) dayNight.realSeconds = DayClock.RealSecondsUntilHour(0f, DayHour);
        }

        void SetSora(float speed, bool airborne, float vertical, bool sliding)
        {
            if (soraAnimator == null) return;
            soraAnimator.SetFloat(SpeedParam, speed);
            soraAnimator.SetBool(AirborneParam, airborne);
            soraAnimator.SetFloat(VerticalParam, vertical);
            soraAnimator.SetBool(SlidingParam, sliding);
        }

        IEnumerator Sequence(string name, int frames, Vector3 camPos, Vector3 look, float fov,
            float interval, System.Action<int> beforeFrame)
        {
            Color32[] frame1 = null, frame4 = null;
            for (int i = 0; i < frames; i++)
            {
                if (beforeFrame != null) beforeFrame(i);
                string file = "seq_" + name + "_" + (i + 1) + ".png";
                int capture = i;
                yield return CapturePng(file, camPos, look, fov, px =>
                {
                    if (capture == 0) frame1 = px;
                    else if (capture == 3) frame4 = px;
                });
                if (interval > 0f) yield return new WaitForSeconds(interval);
            }
            float diff, changed;
            MotionStats(frame1, frame4, out diff, out changed);
            bool pass = diff >= MinMotionDiff && changed >= MinChangedFraction;
            if (!pass) AllPassed = false;
            string line = "sequence " + name + " diff(1,4)=" + diff.ToString("0.00000") +
                          " min=" + MinMotionDiff.ToString("0.00000") +
                          " changed=" + changed.ToString("0.00000") +
                          " minChanged=" + MinChangedFraction.ToString("0.00000") +
                          " " + (pass ? "PASS" : "FAIL");
            checks.Add(line);
            Debug.Log("[PhotoTour] " + line);
        }

        public static void MotionStats(Color32[] a, Color32[] b, out float meanAbs, out float changedFraction)
        {
            meanAbs = 0f;
            changedFraction = 0f;
            if (a == null || b == null || a.Length != b.Length || a.Length == 0) return;
            long sum = 0, changed = 0;
            for (int i = 0; i < a.Length; i++)
            {
                int dr = System.Math.Abs((int)a[i].r - b[i].r);
                int dg = System.Math.Abs((int)a[i].g - b[i].g);
                int db = System.Math.Abs((int)a[i].b - b[i].b);
                sum += dr + dg + db;
                if (dr + dg + db > 6) changed++;
            }
            meanAbs = (float)(sum / (a.Length * 3.0 * 255.0));
            changedFraction = (float)(changed / (double)a.Length);
        }

        IEnumerator CapturePng(string file, Vector3 pos, Vector3 look, float fov,
            System.Action<Color32[]> onPixels = null)
        {
            cam.fieldOfView = fov;
            cam.transform.position = pos;
            cam.transform.LookAt(look);
            yield return null;

            var rt = RenderTexture.GetTemporary(PhotoTour.Width, PhotoTour.Height, 24,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            cam.targetTexture = rt;
            yield return null;
            yield return new WaitForEndOfFrame();

            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(PhotoTour.Width, PhotoTour.Height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, PhotoTour.Width, PhotoTour.Height), 0, 0);
            onPixels?.Invoke(tex.GetPixels32());
            tex.Apply();
            RenderTexture.active = prev;
            cam.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);

            File.WriteAllBytes(Path.Combine(outDir, file), tex.EncodeToPNG());
            Object.Destroy(tex);
            files.Add(file);
            Debug.Log("[PhotoTour] sequence " + file);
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
    }
}
