using DuneGlider.Player;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class SlideMathTests
    {
        static float Step(float speed, float slope) { return SlideMath.StepSpeed(speed, slope, 1f, 0.12f, 28f); }

        [Test] public void DownhillSpeedsUp() { Assert.Greater(Step(10f, 20f), 10f); }
        [Test] public void FlatSlowsDown() { Assert.Less(Step(10f, 0f), 10f); }
        [Test] public void UphillSlowsMoreThanFlat() { Assert.Less(Step(10f, -10f), Step(10f, 0f)); }
        [Test] public void NeverAboveMax() { Assert.AreEqual(28f, Step(27.9f, 45f), 0.001f); }
        [Test] public void NeverBelowZero() { Assert.AreEqual(0f, Step(0.1f, -30f), 0.001f); }

        [Test]
        public void StartRules()
        {
            Assert.IsTrue(SlideMath.CanStartSlide(10f, 0f));
            Assert.IsFalse(SlideMath.CanStartSlide(3f, 2f));
            Assert.IsTrue(SlideMath.ShouldStopSlide(1f));
        }

        [Test]
        public void LeanGrowsWithSpeedAndSteer()
        {
            Assert.AreEqual(0f, SlideMath.Lean(1f, 0f, 30f), 0.001f);
            Assert.AreEqual(15f, SlideMath.Lean(1f, 10f, 30f), 0.001f);
            Assert.AreEqual(30f, SlideMath.Lean(1f, 20f, 30f), 0.001f);
            Assert.AreEqual(30f, SlideMath.Lean(1f, 28f, 30f), 0.001f);
            Assert.AreEqual(-15f, SlideMath.Lean(-1f, 10f, 30f), 0.001f);
        }

        [Test]
        public void CarveBleedsSpeedWithSteer()
        {
            Assert.AreEqual(20f, SlideMath.Carve(20f, 0f, 0.04f, 1f), 0.001f);
            Assert.AreEqual(19.2f, SlideMath.Carve(20f, 1f, 0.04f, 1f), 0.001f);
            Assert.AreEqual(19.2f, SlideMath.Carve(20f, -1f, 0.04f, 1f), 0.001f);
        }
    }
}
