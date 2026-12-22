// T47 split: Guild Master talking sequence, frozen baseline, and animation parameter helpers.
using System.Collections;
using System.Collections.Generic;
using DuneGlider.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuneGlider.UI
{
    public partial class PhotoTourSequences
    {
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
            RectInt rect = PhotoTourMotion.ScreenRect(cam, character, boardGo);
            yield return new WaitForSeconds(FrameInterval);
            yield return CapturePng(null, camPos, look, fov, px => b = px, false);
            rect = PhotoTourMotion.Union(rect, PhotoTourMotion.ScreenRect(cam, character, boardGo));
            soraAnimator.enabled = true;
            yield return null;

            float cropDiff, cropChanged, fullDiff, fullChanged;
            PhotoTourMotion.Crop(a, b, rect, out cropDiff, out cropChanged);
            PhotoTourMotion.Full(a, b, out fullDiff, out fullChanged);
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
    }
}
