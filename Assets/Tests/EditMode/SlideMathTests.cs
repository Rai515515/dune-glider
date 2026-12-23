using DuneGlider.Player;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class SlideMathTests
    {
        [Test]
        public void HillsNeverStopTheEngine()
        {
            Assert.Greater(SlideMath.TargetSpeed(20f, 20f, 38f), 20f);
            Assert.Greater(SlideMath.TargetSpeed(20f, -33f, 38f), 14f);     // the steepest sand in the game
            Assert.AreEqual(38f, SlideMath.TargetSpeed(36f, 30f, 38f), 0.001f);
        }

        [Test]
        public void SpeedReachesItsTargetAndCoastsDown()
        {
            float v = 0f;
            for (int i = 0; i < 150; i++) v = SlideMath.StepSpeed(v, 20f, 8f, 0.02f);
            Assert.AreEqual(20f, v, 0.01f);                                 // 0 to cruise in 3 s
            Assert.AreEqual(25f, SlideMath.StepSpeed(30f, 20f, 8f, 1f), 0.001f);
            Assert.AreEqual(0f, SlideMath.Brake(5f, 17f, 1f), 0.001f);
        }

        [Test]
        public void TurnsAreWiderWhenFast()
        {
            Assert.Greater(SlideMath.TurnRate(5f), SlideMath.TurnRate(20f));
            Assert.Greater(SlideMath.TurnRate(20f), SlideMath.TurnRate(29f));
            Assert.Greater(SlideMath.TurnRate(100f), 50f);
        }

        [Test]
        public void SteerCurveIsGentleButReachesFull()
        {
            Assert.AreEqual(0f, SlideMath.SteerCurve(0.05f), 0.001f);
            Assert.AreEqual(1f, SlideMath.SteerCurve(1f), 0.001f);
            Assert.AreEqual(-1f, SlideMath.SteerCurve(-1f), 0.001f);
            Assert.Less(SlideMath.SteerCurve(0.5f), 0.5f);
        }

        [Test]
        public void BoostEmptiesAndFills()
        {
            Assert.AreEqual(0f, SlideMath.FuelStep(1f, true, 3f, 8f, 3f), 0.001f);
            Assert.AreEqual(0.5f, SlideMath.FuelStep(0f, false, 3f, 8f, 4f), 0.001f);
        }

        [Test]
        public void OnlyRealCrestsThrowYouUp()
        {
            Assert.IsTrue(SlideMath.LeavesGround(22f, 5f, -1.5f, 0.28f, 14f));   // sharp crest, sand falls away
            Assert.IsFalse(SlideMath.LeavesGround(22f, 5f, 1.4f, 0.28f, 14f));   // still climbing
            Assert.IsFalse(SlideMath.LeavesGround(22f, 0f, -1f, 0.28f, 14f));    // rolling downhill
            Assert.IsFalse(SlideMath.LeavesGround(6f, 3f, -2f, 0.28f, 14f));     // too slow
        }

        [Test]
        public void FlipsAreCountedAndForgiven()
        {
            Assert.AreEqual(0, SlideMath.Flips(120f));
            Assert.AreEqual(1, SlideMath.Flips(300f));
            Assert.AreEqual(2, SlideMath.Flips(720f));
            Assert.IsTrue(SlideMath.CleanLanding(360f));
            Assert.IsTrue(SlideMath.CleanLanding(300f));
            Assert.IsFalse(SlideMath.CleanLanding(180f));
        }

        [Test]
        public void LeanGrowsWithSpeedAndSteer()
        {
            Assert.AreEqual(0f, SlideMath.Lean(1f, 0f, 30f), 0.001f);
            Assert.AreEqual(15f, SlideMath.Lean(1f, 10f, 30f), 0.001f);
            Assert.AreEqual(-30f, SlideMath.Lean(-1f, 28f, 30f), 0.001f);
        }
    }
}
