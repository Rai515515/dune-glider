// P4: job kinds, the road warning and the new board feel.
using DuneGlider.Courier;
using DuneGlider.Player;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class P4Tests
    {
        [Test]
        public void FragileLoadsLoseWithEveryKnockButNotEverything()
        {
            Assert.AreEqual(100, JobKinds.Pay(100, JobKinds.Fragile, 0, false));
            Assert.AreEqual(70, JobKinds.Pay(100, JobKinds.Fragile, 2, false));
            Assert.AreEqual(40, JobKinds.Pay(100, JobKinds.Fragile, 9, false));
        }

        [Test]
        public void UrgentLoadsPayMoreInTimeAndHalfAfter()
        {
            Assert.AreEqual(150, JobKinds.Pay(100, JobKinds.Express, 0, false));
            Assert.AreEqual(50, JobKinds.Pay(100, JobKinds.Express, 0, true));
            Assert.AreEqual(100, JobKinds.Pay(100, JobKinds.Plain, 3, false));
        }

        [Test]
        public void TheRoadWarningKnowsWhenTheStraightLineCrosses()
        {
            Assert.IsTrue(JobKinds.Crosses(Vector2.zero, new Vector2(100f, 0f), new Vector2(50f, 10f), 20f));
            Assert.IsFalse(JobKinds.Crosses(Vector2.zero, new Vector2(100f, 0f), new Vector2(150f, 0f), 20f));
        }

        [Test]
        public void TheBoardShowsDifferentKindsOfWork()
        {
            var p = new Progress { act1Done = true };
            var kinds = new System.Collections.Generic.HashSet<string>();
            foreach (var j in JobBook.Board(p, 2)) kinds.Add(j.wormPull > 0f ? "powder" : j.kind.ToString());
            Assert.AreEqual(3, kinds.Count);
        }

        [Test]
        public void GlancingHitsCostLessAndLongCarvesKick()
        {
            Assert.Greater(SlideMath.BumpKeep(0f), SlideMath.BumpKeep(1f));
            Assert.AreEqual(0f, SlideMath.CarveKick(0.3f));
            Assert.Greater(SlideMath.CarveKick(2f), SlideMath.CarveKick(1f));
        }
    }
}
