// T42: 6-frame motion sequences for the photo tour: Sora idle/walk/run/jump/slide and Guild Master talking.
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
        public readonly List<string> files = new List<string>();

        const float DayHour = 10f;
        static readonly int SpeedParam = Animator.StringToHash("Speed");
        static readonly int AirborneParam = Animator.StringToHash("Airborne");
        static readonly int VerticalParam = Animator.StringToHash("VerticalSpeed");
        static readonly int SlidingParam = Animator.StringToHash("Sliding");

        Animator soraAnimator;
        GameObject boardGo;

        public IEnumerator Run()
        {
            var player = Object.FindAnyObjectByType<PlayerMotor>();
            if (player != null) yield return Sora(player);
            yield return GuildMaster();
        }

        IEnumerator Sora(PlayerMotor player)
        {
            player.gameObject.SetActive(true);
            Transform p = player.transform;
            soraAnimator = p.GetComponentInChildren<Animator>(true);
            boardGo = p.Find("Board") != null ? p.Find("Board").gameObject : null;
            if (soraAnimator == null) yield break;

            Vector3 pos = p.position;
            Vector3 fwd = Vector3.forward, right = Vector3.right;
            Vector3 camPos = pos + right * 3.4f + fwd * 0.9f + Vector3.up * 0.15f;
            Vector3 look = pos + Vector3.up * 0.02f;
            SetHour();

            SetSora(0f, false, 0f, false);
            yield return new WaitForSeconds(0.35f);
            yield return Sequence("idle", 6, camPos, look, 40f, 0.11f, null);

            SetSora(CharacterAnimMath.Speed01(player.walkSpeed, player.walkSpeed, player.runSpeed),
                false, 0f, false);
            yield return new WaitForSeconds(0.35f);
            yield return Sequence("walk", 6, camPos, look, 40f, 0.11f, null);

            SetSora(CharacterAnimMath.Speed01(player.runSpeed, player.walkSpeed, player.runSpeed),
                false, 0f, false);
            yield return new WaitForSeconds(0.35f);
            yield return Sequence("run", 6, camPos, look, 40f, 0.11f, null);

            SetSora(0f, true, 1.6f, false);
            yield return new WaitForSeconds(0.12f);
            float[] vy = { 1.6f, 1.0f, 0.3f, -0.4f, -1.1f, -2.0f };
            yield return Sequence("jump", 6, camPos, look, 42f, 0.11f,
                i => SetSora(0f, true, vy[i], false));

            SetSora(CharacterAnimMath.Speed01(player.walkSpeed, player.walkSpeed, player.runSpeed),
                false, 0f, true);
            if (boardGo != null) boardGo.SetActive(true);
            yield return new WaitForSeconds(0.25f);
            yield return Sequence("slide", 6, camPos + right * 0.4f, look + Vector3.down * 0.1f,
                42f, 0.11f, null);

            SetSora(0f, false, 0f, false);
            if (boardGo != null) boardGo.SetActive(false);
        }

        IEnumerator GuildMaster()
        {
            Transform master = FindInScene("GuildMaster");
            if (master == null) yield break;
            float floorY = ground != null ? ground(290f, 292f) - 30f : master.position.y;
            Vector3 mpos = master.position;
            Vector3 camPos = new Vector3(mpos.x + 1.3f, floorY + 1.65f, mpos.z - 3.2f);
            Vector3 look = new Vector3(mpos.x, floorY + 1.25f, mpos.z);
            SetHour();
            yield return null;
            DialogueBox.Show("Guild Master",
                new[] { "An urgent parcel: Powder of Petals.", "Have it in his hands by 20:00." },
                null, master.gameObject);
            yield return new WaitForSeconds(0.4f);
            yield return Sequence("guild_talk", 6, camPos, look, 42f, 0.12f, null);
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
            for (int i = 0; i < frames; i++)
            {
                if (beforeFrame != null) beforeFrame(i);
                string file = "seq_" + name + "_" + (i + 1) + ".png";
                yield return CapturePng(file, camPos, look, fov);
                if (interval > 0f) yield return new WaitForSeconds(interval);
            }
        }

        IEnumerator CapturePng(string file, Vector3 pos, Vector3 look, float fov)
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
