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

        // T61: Sora climbs up to 50 degrees; the big ridges must stay clearly below that before settling.
        [Test]
        public void DunesAreAlmostEverywhereClimbable()
        {
            const float metres = 140f * 0.6f, step = 3f;
            int steep = 0, all = 0;
            for (float z = 60f; z < 1480f; z += 23f)
                for (float x = 60f; x < 1480f; x += 7f)
                {
                    float h = DuneNoise.Height01(x, z, 7);
                    float dx = (DuneNoise.Height01(x + step, z, 7) - h) * metres / step;
                    float dz = (DuneNoise.Height01(x, z + step, 7) - h) * metres / step;
                    all++;
                    if (UnityEngine.Mathf.Atan(UnityEngine.Mathf.Sqrt(dx * dx + dz * dz)) * UnityEngine.Mathf.Rad2Deg > 45f) steep++;
                }
            Assert.Less(steep / (float)all, 0.01f);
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
