// P4: films one representative stretch (the powder across the worm's ground, rock to rock) twice in the same
// build: first with the new feel switched off, then with it on. This is a staged filming run, not a test of
// the story: Sora is put at the start and handed the load.
using System.Collections;
using System.IO;
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        static bool Clip => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-clip") >= 0;

        const int ClipRate = 15;    // pictures per game second
        static readonly Vector2 ClipStart = new Vector2(728f, 792f);
        static readonly Vector2[] ClipRocks = { new Vector2(790f, 880f), new Vector2(850f, 900f), new Vector2(930f, 965f) };

        IEnumerator ClipSteps()
        {
            courier.Data.act1Done = true;
            var job = JobBook.Story()[1];    // the Powder of Petals: the load that draws the worm
            foreach (bool plain in new[] { true, false })
            {
                GameFeel.Plain = plain;
                Place(new Vector3(ClipStart.x, Ground(ClipStart.x, ClipStart.y) + 1.1f, ClipStart.y));
                worm.Calm();
                courier.Data.hasJob = false;
                courier.TakeJob(job);
                player.transform.rotation = Quaternion.LookRotation(Flat(At2(ClipRocks[0]) - player.transform.position));
                cam.GetComponent<CameraRig.ThirdPersonCamera>().Face(player.transform.eulerAngles.y);
                yield return new WaitForSeconds(1.5f);
                string name = plain ? "before" : "after";
                string dir = Path.Combine(outDir, "frames_" + name);
                Directory.CreateDirectory(dir);
                Time.captureFramerate = ClipRate;
                var film = StartCoroutine(Record(dir));
                float began = Time.time;
                int reached = 0;
                yield return RideRocks(n => reached = n);
                yield return new WaitForSeconds(2f);
                StopCoroutine(film);
                Time.captureFramerate = 0;
                Step("clip_" + name, !health.IsDead, began, "rocks reached=" + reached + "/" + ClipRocks.Length);
                if (health.IsDead) yield return Until(() => !health.IsDead, 30f);
            }
            GameFeel.Plain = false;
        }

        Vector3 At2(Vector2 p) => new Vector3(p.x, Ground(p.x, p.y), p.y);

        IEnumerator RideRocks(System.Action<int> reached)
        {
            var board = player.GetComponent<SlideController>();
            reader.touchBoardFrame = Time.frameCount + 1;
            yield return null;
            yield return null;
            for (int i = 0; i < ClipRocks.Length && !health.IsDead; i++)
            {
                float give = Time.time + 16f;
                Vector3 to = At2(ClipRocks[i]);
                while (FlatDist(player.transform.position, to) > 9f && Time.time < give && !health.IsDead)
                {
                    Vector3 d = Flat(to - player.transform.position);
                    float angle = Vector3.SignedAngle(Flat(player.transform.forward), d, Vector3.up);
                    move = new Vector2(Mathf.Clamp(angle / 35f, -1f, 1f), board.IsSliding ? 0.6f : 0f);
                    if (!board.IsSliding) Aim(d.normalized, true, true);
                    yield return null;
                }
                if (FlatDist(player.transform.position, to) <= 9f) reached(i + 1);
                move = new Vector2(0f, -1f);    // brake and let the ground settle
                yield return new WaitForSeconds(2.5f);
                move = Vector2.zero;
            }
            Halt();
        }

        IEnumerator Record(string dir)
        {
            for (int n = 0; n < ClipRate * 70; n++)
            {
                yield return new WaitForEndOfFrame();
                var tex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
                tex.Apply();
                File.WriteAllBytes(Path.Combine(dir, n.ToString("0000") + ".jpg"), tex.EncodeToJPG(80));
                Destroy(tex);
            }
        }
    }
}
