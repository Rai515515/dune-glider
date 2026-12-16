using DuneGlider.World;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class DuneNoiseTests
    {
        [Test]
        public void StaysBetweenZeroAndOne()
        {
            for (int i = 0; i < 1000; i++)
                Assert.That(DuneNoise.Height01(i * 1.7f, i * 3.1f % 1536f, 7), Is.InRange(0f, 1f));
        }

        [Test]
        public void SameInputSameOutput()
        {
            Assert.AreEqual(DuneNoise.Height01(100f, 200f, 7), DuneNoise.Height01(100f, 200f, 7));
        }

        [Test]
        public void SeedChangesShape()
        {
            float difference = 0f;
            for (int i = 0; i < 50; i++)
                difference += UnityEngine.Mathf.Abs(DuneNoise.Height01(i * 31f, i * 17f, 7)
                                                    - DuneNoise.Height01(i * 31f, i * 17f, 8));
            Assert.Greater(difference, 0.1f);
        }
    }
}
