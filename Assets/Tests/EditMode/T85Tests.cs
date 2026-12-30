// T85: the ending survives being closed, the first delivery, and the story jump the test bots use.
using DuneGlider.Courier;
using DuneGlider.World;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class T85Tests
    {
        static Progress Finished()
        {
            var p = new Progress { act1Done = true };
            p.Take(StoryFlow.JobFor(JobBook.FinalId));
            p.Complete(false);
            return p;
        }

        [Test]
        public void EndingStaysPendingThroughSaveAndLoad()
        {
            var p = JsonUtility.FromJson<Progress>(JsonUtility.ToJson(Finished()));
            p.Repair();
            Assert.IsTrue(p.finished);
            Assert.IsTrue(p.endingPending);
        }

        [Test]
        public void EndingDoesNotPayTwice()
        {
            var p = Finished();
            int money = p.money;
            Assert.AreEqual(0, p.Complete(false));
            Assert.AreEqual(money, p.money);
            Assert.AreEqual(1, p.done.FindAll(d => d == JobBook.FinalId).Count);
        }

        [Test]
        public void OldFinishedSaveDoesNotReplayTheEnding()
        {
            var p = JsonUtility.FromJson<Progress>("{\"act1Done\":true,\"finished\":true}");
            p.Repair();
            Assert.IsFalse(p.endingPending);
        }

        [Test]
        public void FirstDeliveryGoesToTheRebelLeaderAndPaysOnce()
        {
            var go = new GameObject("guild");
            var job = go.AddComponent<GuildJobGiver>().FirstJob();
            Object.DestroyImmediate(go);
            Assert.AreEqual(JobBook.Rebel, job.targetId);
            var p = new Progress();
            p.Take(job);
            p = JsonUtility.FromJson<Progress>(JsonUtility.ToJson(p));
            p.Repair();
            Assert.IsTrue(p.hasJob, "the cargo must survive loading");
            Assert.AreEqual(120, p.Complete(false));
            Assert.AreEqual(0, p.Complete(false));
            Assert.AreEqual(120, p.money);
            Assert.IsTrue(p.IsDone(JobBook.FirstId));
            Assert.AreEqual(0, p.trust[0] + p.trust[1] + p.trust[2]);
        }

        [Test]
        public void LateFirstDeliveryPaysHalf()
        {
            var go = new GameObject("guild");
            var p = new Progress();
            p.Take(go.AddComponent<GuildJobGiver>().FirstJob());
            Object.DestroyImmediate(go);
            Assert.AreEqual(60, p.Complete(true));
        }

        [Test]
        public void SkipToLeavesTheWantedStepNext()
        {
            foreach (var s in StoryFlow.Steps)
            {
                var p = new Progress();
                p.SkipTo(s.id);
                Assert.AreEqual(s.id, StoryFlow.Next(p).id);
            }
        }
    }
}
