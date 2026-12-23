// T53: the thrown sand shoots up, hangs and is gone at the end.
using DuneGlider.Creatures;
using DuneGlider.Player;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class WormStrikeMathTests
    {
        [Test]
        public void BurstRisesHoldsAndSinks()
        {
            Assert.AreEqual(0f, WormStrikeMath.Burst01(0f), 0.001f);
            Assert.Greater(WormStrikeMath.Burst01(0.15f), 0.6f);
            Assert.AreEqual(1f, WormStrikeMath.Burst01(0.7f), 0.001f);
            Assert.Less(WormStrikeMath.Burst01(2f), 0.5f);
            Assert.AreEqual(0f, WormStrikeMath.Burst01(WormStrikeMath.EndSeconds), 0.001f);
        }

        [Test]
        public void WormStartsAndEndsUnderTheSand()
        {
            const float total = 4.2f;
            Assert.AreEqual(WormStrikeMath.HiddenDepth, WormStrikeMath.Depth(0f, total), 0.001f);
            Assert.AreEqual(0f, WormStrikeMath.Depth(2f, total), 0.001f);
            Assert.AreEqual(WormStrikeMath.HiddenDepth, WormStrikeMath.Depth(total, total), 0.001f);
        }

        [Test]
        public void ScreenStaysClearWhileTheWormLeaps()
        {
            Assert.AreEqual(0f, RespawnManager.Fade01(3f, 3.4f, 2f), 0.001f);
            Assert.AreEqual(1f, RespawnManager.Fade01(4.4f, 3.4f, 2f), 0.001f);
            Assert.AreEqual(1f, RespawnManager.Fade01(1f, 0f, 2f), 0.001f); // other deaths as before
        }
    }
}
