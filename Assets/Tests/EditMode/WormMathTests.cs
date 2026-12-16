using DuneGlider.Creatures;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class WormMathTests
    {
        static float Step(float alert, float noise, bool rock, float distance)
        {
            return WormMath.AlertStep(alert, noise, rock, distance, 1f);
        }

        [Test]
        public void SlidingIsLouderThanWalking()
        {
            float slide = WormMath.PlayerNoise(true, false, 10f);
            float walk = WormMath.PlayerNoise(false, false, 4f);
            Assert.Greater(Step(0.2f, slide, false, 100f), Step(0.2f, walk, false, 100f));
        }

        [Test] public void RockCalms() { Assert.Less(Step(0.5f, 1f, true, 10f), 0.5f); }
        [Test] public void FarAwayCalms() { Assert.Less(Step(0.5f, 1f, false, 400f), 0.5f); }

        [Test]
        public void StaysInRange()
        {
            Assert.AreEqual(1f, Step(0.99f, 1f, false, 0f), 0.001f);
            Assert.AreEqual(0f, Step(0.01f, 0f, false, 10f), 0.001f);
        }
    }
}
