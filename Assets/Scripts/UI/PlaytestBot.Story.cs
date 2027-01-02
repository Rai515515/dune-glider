// T85: the whole story after the walked first delivery: trust runs, every StoryFlow step, ending, free roam.
// Sora is moved straight to each person; talking, choosing and handing over are the real game.
using System.Collections;
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        const float StoryScale = 3f;    // game speed for the story part
        readonly Dictionary<string, bool> story = new Dictionary<string, bool>();
        bool delivered, patrolled;
        string why = "";

        void Result(string id, bool pass, float start, string detail)
        {
            story[id] = pass;
            Step("story_" + id, pass, start, detail);
        }

        string StorySummary()
        {
            if (SaveKeeper.SaveTest) return "SAVE AND RELOAD TESTS";
            int total = 1 + JobBook.Story().Count + StoryFlow.Steps.Length, pass = 0;
            foreach (var r in story.Values) if (r) pass++;
            return "STORY STEPS: " + pass + " passed, " + (story.Count - pass) + " failed, " + (total - story.Count) +
                   " not reached, of " + total + "\nSpeakers heard but not on stage: " +
                   (unseen.Count == 0 ? "none" : string.Join(", ", unseen.ToArray()));
        }

        IEnumerator StorySteps()
        {
            Halt();
            float start = Time.time;
            bool walked = Passed("04_guild_job") && Passed("10_act1_complete");
            Time.timeScale = Scale;
            if (!courier.Act1Done)    // the walk failed somewhere: still test everything behind it
            {
                var guild = FindAnyObjectByType<GuildJobGiver>();
                if (!courier.HasCargo && guild != null) courier.TakeJob(guild.FirstJob());
                yield return Idle();
                Rest();
                yield return Deliver(JobBook.FirstId);
            }
            Result("act1_petals", walked, start, walked ? "walked start to finish" : "see steps 01-10 " + why);
            foreach (var job in JobBook.Story()) yield return TrustRun(job);
            foreach (var step in StoryFlow.Steps) yield return StoryRun(step);
            yield return FreeRoam();
            Time.timeScale = 1f;
        }

        IEnumerator TrustRun(DeliveryJob job)
        {
            float start = Time.time;
            yield return Idle();
            Rest();
            var giver = Target(job.giverId);
            yield return Press(giver);
            if (job.giverId == JobBook.Guild)
            {
                yield return ReadAll();
                Choose(JobBook.Title(job));
                yield return null;
            }
            yield return ReadAll("offer_" + job.id);
            bool offered = Same(job.offerLines);
            Choose("Take it");
            yield return null;
            bool took = courier.HasCargo && courier.CurrentJob.id == job.id;
            if (!took)
            {
                yield return Idle();
                if (!courier.HasCargo) courier.TakeJob(job);    // carry on, the failure stays recorded
            }
            yield return Deliver(job.id);
            Result(job.id, offered && took && delivered, start,
                "giver=" + (giver != null) + " offer=" + offered + " took=" + took + " " + why);
            if (courier.HasCargo) { courier.Data.Complete(false); courier.Earn(0); }    // one failure, not a chain of them
        }

        // Hands in the current job. Sets "delivered" and "why".
        IEnumerator Deliver(string id)
        {
            delivered = false;
            var job = courier.CurrentJob;
            if (job == null || job.id != id) { why = "not carrying " + id; yield break; }
            var expected = job.doneLines;
            var leader = FindAnyObjectByType<RebelLeaderTalk>();
            if (id == JobBook.FirstId && leader != null) expected = leader.cargoLines;
            bool marker = MapPlace.TargetPosition(job.targetId).HasValue;
            var target = Target(job.targetId);
            int pay = courier.Data.PayFor(job);
            float handoverEarliest = sky.realSeconds;
            yield return Press(target);
            float handoverObserved = sky.realSeconds;
            yield return ReadAll("deliver_" + id);
            bool lines = Same(expected), handed = !courier.HasCargo;
            float arrived = handed ? (courier.LastHandoverReal ?? handoverObserved) : handoverObserved;
            bool arrivalRecorded = courier.LastHandoverReal.HasValue && arrived >= handoverEarliest && arrived <= handoverObserved;
            bool late = job.dueReal > 0f ? arrived >= job.dueReal : CourierMath.IsLate(DayClock.HourAt(arrived), job.dueHour);
            int plain = JobKinds.Pay(pay, job.kind, job.knocks, late), got = handed ? courier.LastPaid : 0;
            float rideSeconds = job.takenReal > 0f ? arrived - job.takenReal : 0f;
            int bonus = late ? 0 : CourierMath.FastBonus(plain, rideSeconds, job.parSeconds);
            bool paid = arrivalRecorded && got == plain + bonus;
            bool once = handed && courier.CompleteJob(sky.Hour) == 0 && courier.Data.done.FindAll(d => d == id).Count == 1;
            delivered = handed && marker && lines && paid && once;
            why = "target=" + (target != null) + " marker=" + marker + " lines=" + lines + " paid=" + got +
                  " (expected " + (plain + bonus) + ") arrival=" + arrivalRecorded + " once=" + once;
            if (!delivered)    // say what was on screen, so the fault can be found without the pictures
                why += " heard=" + heard.Count + " first='" + (heard.Count > 0 ? heard[0] : "") + "' away=" +
                    (target == null ? -1f : Vector3.Distance(player.transform.position, target.position)).ToString("0.0") +
                    " menu=" + ChoiceMenu.IsOpen + " talking=" + DialogueBox.Talking + " at=" + P(player.transform.position);
        }

        IEnumerator StoryRun(StoryStep s)
        {
            float start = Time.time;
            Rest();
            if (s.lines != null)
            {
                bool goal = true;
                if (s.who == null) yield return Until(() => DialogueBox.Talking, 45f);
                else
                {
                    yield return Idle();
                    goal = courier.Data.Goal() == s.goal;
                    yield return Press(Target(s.who));
                }
                bool started = DialogueBox.Talking;
                yield return ReadAll("scene_" + s.id);
                bool lines = Same(s.lines), done = courier.Data.IsDone(s.id);
                Result(s.id, started && goal && lines && done, start,
                    "started=" + started + " goal=" + goal + " lines=" + lines + " done=" + done);
                if (!done) { courier.Data.done.Add(s.id); courier.Earn(0); }    // keep going after a failure
                yield break;
            }
            yield return Until(() => courier.HasCargo, 45f);
            bool auto = courier.HasCargo && courier.CurrentJob.id == s.id;
            if (!auto)
            {
                yield return Idle();
                if (!courier.HasCargo) courier.TakeJob(StoryFlow.JobFor(s.id));
            }
            if (!accept && !patrolled && FindAnyObjectByType<Patrol>() != null) yield return PatrolCheck(s.id);
            if (!accept && s.id == "war_medic") yield return DeathKeepsCargo();
            if (s.id == StoryFlow.GuideId) yield return Escort();
            Rest();
            yield return Deliver(s.id);
            Result(s.id, auto && delivered, start, "auto=" + auto + " " + why);
            if (s.id == JobBook.FinalId) yield return Ending();
            if (courier.HasCargo) { courier.Data.Complete(false); courier.Earn(0); }    // keep going after a failure
        }

        IEnumerator FreeRoam()
        {
            float start = Time.time;
            yield return Idle();
            Rest();
            bool state = courier.Data.Chapter == Progress.FreeRoam && StoryFlow.Next(courier.Data) == null &&
                         courier.Data.Goal() == "The desert is yours";
            yield return Press(Target(JobBook.Guild));
            yield return ReadAll();
            var rows = ChoiceMenu.Rows;
            bool board = rows != null && rows.Count > 1;
            if (board) ChoiceMenu.Choose(0);
            yield return null;
            yield return ReadAll();
            Choose("Take it");
            yield return null;
            bool took = courier.HasCargo;
            if (took) yield return Deliver(courier.CurrentJob.id);
            yield return Shot("free_roam");
            Step("free_roam_board_job", state && board && took && delivered, start,
                "state=" + state + " board=" + board + " took=" + took + " " + why);
        }
    }
}
