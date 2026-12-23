// T53: the thrown sand shoots up, hangs and is gone at the end.
using DuneGlider.Creatures;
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
    }
}
