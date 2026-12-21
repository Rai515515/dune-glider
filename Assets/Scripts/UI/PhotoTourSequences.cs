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
        // Reviewer fix: compare only inside the character's projected screen rectangle (crop), so a
        // frozen character fails even if the sky/sun drifts. T42's frozen full-frame score was ~0.0006.
        public const float T42FrozenFullFrameDiff = 0.0006f;
        public const float MinCropMotionDiff = 0.004f;      // crop mean RGB diff (0..1), >6x T42 frozen full-frame
        public const float MinCropChangedFraction = 0.015f; // share of crop pixels visibly changed (> ~2/255 per channel)
        public const int CropMarginPixels = 12;

        const float DayHour = 10f;
        static readonly int SpeedParam = Animator.StringToHash("Speed");
        static readonly int AirborneParam = Animator.StringToHash("Airborne");
        static readonly int VerticalParam = Animator.StringToHash("VerticalSpeed");
        static readonly int SlidingParam = Animator.StringToHash("Sliding");

        Animator soraAnimator;
        GameObject boardGo;
        float frozenCropMean, frozenCropChanged;
        bool frozenChecked;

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
            Transform sora = p.Find("SoraVisual");
            if (sora == null) sora = p;
            SetHour();

            SetSora(0f, false, 0f, false);
            yield return new WaitForSeconds(0.35f);
            yield return FrozenBaseline(sora, camPos, look, 40f);
            yield return Sequence("idle", 6, camPos, look, 40f, FrameInterval, null, sora);

            SetSora(CharacterAnimMath.Speed01(player.walkSpeed, player.walkSpeed, player.runSpeed),
                false, 0f, false);
            yield return new WaitForSeconds(0.35f);
            yield return Sequence("walk", 6, camPos, look, 40f, FrameInterval, null, sora);

            SetSora(CharacterAnimMath.Speed01(player.runSpeed, player.walkSpeed, player.runSpeed),
                false, 0f, false);
            yield return new WaitForSeconds(0.35f);
            yield return Sequence("run", 6, camPos, look, 40f, FrameInterval, null, sora);

            SetSora(0f, true, 1.6f, false);
            yield return new WaitForSeconds(0.12f);
            float[] vy = { 1.6f, 1.0f, 0.3f, -0.4f, -1.1f, -2.0f };
            yield return Sequence("jump", 6, camPos, look, 42f, FrameInterval,
                i => SetSora(0f, true, vy[i], false), sora);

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
                42f, FrameInterval, null, sora, boardGo);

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
            yield return Sequence("guild_talk", 6, camPos, look, 42f, FrameInterval, null, master);
            DialogueBox.ForceClose();
            yield return null;
        }

        // Live frozen baseline: stop Sora's Animator, capture the same crop twice FrameInterval apart.
        // This is the "frozen frames" case; the thresholds must reject it, and we report its numbers.
        IEnumerator FrozenBaseline(Transform character, Vector3 camPos, Vector3 look, float fov)
        {
            if (soraAnimator == null || character == null) yield break;
            soraAnimator.enabled = false;
            yield return null;
            Color32[] a = null, b = null;
            yield return CapturePng(null, camPos, look, fov, px => a = px, false);
            RectInt rect = ScreenRect(character, boardGo);
            yield return new WaitForSeconds(FrameInterval);
            yield return CapturePng(null, camPos, look, fov, px => b = px, false);
            rect = Union(rect, ScreenRect(character, boardGo));
            soraAnimator.enabled = true;
            yield return null;

            float cropDiff, cropChanged, fullDiff, fullChanged;
            MotionStatsCrop(a, b, rect, out cropDiff, out cropChanged);
            MotionStats(a, b, out fullDiff, out fullChanged);
            frozenCropMean = cropDiff;
            frozenCropChanged = cropChanged;
            frozenChecked = true;
            bool frozenPasses = cropDiff >= MinCropMotionDiff && cropChanged >= MinCropChangedFraction;
            if (frozenPasses) AllPassed = false;
            string line = "frozen reference (animator stopped) crop=(" + rect.x + "," + rect.y + "," +
                          rect.width + "x" + rect.height + ") cropMean=" + cropDiff.ToString("0.00000") +
                          " cropChanged=" + cropChanged.ToString("0.00000") +
                          " fullMean=" + fullDiff.ToString("0.00000") +
                          " fullChanged=" + fullChanged.ToString("0.00000") +
                          " T42FrozenFullFrame=" + T42FrozenFullFrameDiff.ToString("0.00000") +
                          " -> " + (frozenPasses ? "PASS (BAD: threshold too low) FAIL" : "FAIL as required");
            checks.Add(line);
            Debug.Log("[PhotoTour] " + line);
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
            float interval, System.Action<int> beforeFrame, Transform character = null, GameObject extra = null)
        {
            Color32[] frame1 = null, frame4 = null;
            RectInt rect = new RectInt();
            bool hasRect = false;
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
                if (capture == 0 || capture == 3)
                {
                    RectInt r = ScreenRect(character, extra);
                    if (r.width > 0 && r.height > 0)
                    {
                        rect = hasRect ? Union(rect, r) : r;
                        hasRect = true;
                    }
                }
                if (interval > 0f) yield return new WaitForSeconds(interval);
            }
            float diff, changed, fullDiff, fullChanged;
            if (!hasRect) rect = new RectInt(0, 0, PhotoTour.Width, PhotoTour.Height);
            MotionStatsCrop(frame1, frame4, rect, out diff, out changed);
            MotionStats(frame1, frame4, out fullDiff, out fullChanged);
            bool pass = diff >= MinCropMotionDiff && changed >= MinCropChangedFraction;
            if (!pass) AllPassed = false;
            string line = "sequence " + name + " crop=(" + rect.x + "," + rect.y + "," +
                          rect.width + "x" + rect.height + ") cropMean=" + diff.ToString("0.00000") +
                          " minCropMean=" + MinCropMotionDiff.ToString("0.00000") +
                          " cropChanged=" + changed.ToString("0.00000") +
                          " minCropChanged=" + MinCropChangedFraction.ToString("0.00000") +
                          " fullMean=" + fullDiff.ToString("0.00000") +
                          " fullChanged=" + fullChanged.ToString("0.00000") +
                          (frozenChecked ? " frozenCropMean=" + frozenCropMean.ToString("0.00000") +
                              " frozenCropChanged=" + frozenCropChanged.ToString("0.00000") : "") +
                          " " + (pass ? "PASS" : "FAIL");
            checks.Add(line);
            Debug.Log("[PhotoTour] " + line);
        }

        // Projected screen rectangle of the character's renderers (plus optional board), with margin.
        RectInt ScreenRect(Transform character, GameObject extra)
        {
            if (cam == null || character == null) return new RectInt();
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            bool any = false;
            var renderers = new List<Renderer>(character.GetComponentsInChildren<Renderer>(true));
            if (extra != null)
                renderers.AddRange(extra.GetComponentsInChildren<Renderer>(true));
            foreach (var r in renderers)
            {
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                Bounds b = r.bounds;
                for (int cx = -1; cx <= 1; cx += 2)
                    for (int cy = -1; cy <= 1; cy += 2)
                        for (int cz = -1; cz <= 1; cz += 2)
                        {
                            Vector3 corner = b.center + Vector3.Scale(b.extents, new Vector3(cx, cy, cz));
                            Vector3 vp = cam.WorldToViewportPoint(corner);
                            if (vp.z <= 0f) continue;
                            float px = vp.x * PhotoTour.Width, py = vp.y * PhotoTour.Height;
                            minX = Mathf.Min(minX, px); maxX = Mathf.Max(maxX, px);
                            minY = Mathf.Min(minY, py); maxY = Mathf.Max(maxY, py);
                            any = true;
                        }
            }
            if (!any) return new RectInt();
            int x0 = Mathf.Clamp(Mathf.FloorToInt(minX) - CropMarginPixels, 0, PhotoTour.Width - 1);
            int y0 = Mathf.Clamp(Mathf.FloorToInt(minY) - CropMarginPixels, 0, PhotoTour.Height - 1);
            int x1 = Mathf.Clamp(Mathf.CeilToInt(maxX) + CropMarginPixels, 0, PhotoTour.Width - 1);
            int y1 = Mathf.Clamp(Mathf.CeilToInt(maxY) + CropMarginPixels, 0, PhotoTour.Height - 1);
            return new RectInt(x0, y0, Mathf.Max(1, x1 - x0), Mathf.Max(1, y1 - y0));
        }

        static RectInt Union(RectInt a, RectInt b)
        {
            if (a.width <= 0 || a.height <= 0) return b;
            if (b.width <= 0 || b.height <= 0) return a;
            int x0 = Mathf.Min(a.xMin, b.xMin), y0 = Mathf.Min(a.yMin, b.yMin);
            int x1 = Mathf.Max(a.xMax, b.xMax), y1 = Mathf.Max(a.yMax, b.yMax);
            return new RectInt(x0, y0, x1 - x0, y1 - y0);
        }

        public static void MotionStats(Color32[] a, Color32[] b, out float meanAbs, out float changedFraction)
        {
            MotionStatsCrop(a, b, new RectInt(0, 0, PhotoTour.Width, PhotoTour.Height),
                out meanAbs, out changedFraction);
        }

        // Compare only pixels inside area (row-major bottom-up, matching Color32[] from GetPixels32).
        public static void MotionStatsCrop(Color32[] a, Color32[] b, RectInt area,
            out float meanAbs, out float changedFraction)
        {
            meanAbs = 0f;
            changedFraction = 0f;
            if (a == null || b == null || a.Length != b.Length || a.Length == 0) return;
            int w = PhotoTour.Width, h = PhotoTour.Height;
            if (w * h > a.Length) return;
            int x0 = Mathf.Clamp(area.x, 0, w - 1), y0 = Mathf.Clamp(area.y, 0, h - 1);
            int x1 = Mathf.Clamp(area.x + area.width, x0 + 1, w);
            int y1 = Mathf.Clamp(area.y + area.height, y0 + 1, h);
            long sum = 0, changed = 0, count = 0;
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                {
                    int i = y * w + x;
                    int dr = System.Math.Abs((int)a[i].r - b[i].r);
                    int dg = System.Math.Abs((int)a[i].g - b[i].g);
                    int db = System.Math.Abs((int)a[i].b - b[i].b);
                    sum += dr + dg + db;
                    if (dr + dg + db > 6) changed++;
                    count++;
                }
            if (count == 0) return;
            meanAbs = (float)(sum / (count * 3.0 * 255.0));
            changedFraction = (float)(changed / (double)count);
        }

        IEnumerator CapturePng(string file, Vector3 pos, Vector3 look, float fov,
            System.Action<Color32[]> onPixels = null, bool save = true)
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

            if (save && file != null)
            {
                File.WriteAllBytes(Path.Combine(outDir, file), tex.EncodeToPNG());
                files.Add(file);
                Debug.Log("[PhotoTour] sequence " + file);
            }
            Object.Destroy(tex);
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
