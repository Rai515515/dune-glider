using DuneGlider.Sound;
using DuneGlider.World;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class TripMathTests
    {
        [Test]
        public void NeverTheSameThingTwiceAndStormsOnlyWhenAllowed()
        {
            for (int k = 0; k < 5; k++)
                for (float r = 0f; r <= 1f; r += 0.05f)
                {
                    var last = (TripMath.Kind)k;
                    Assert.AreNotEqual(last, TripMath.Pick(r, last, true));
                    Assert.AreNotEqual(TripMath.Kind.Storm, TripMath.Pick(r, last, false));
                }
        }

        [Test]
        public void ParcelsPayMoreAtNight()
        {
            Assert.AreEqual(10, TripMath.Parcel(0f, false));
            Assert.AreEqual(25, TripMath.Parcel(1f, false));
            Assert.AreEqual(20, TripMath.Parcel(0f, true));
        }

        [Test]
        public void StormStartsAndEndsAtZero()
        {
            Assert.AreEqual(0f, TripMath.Storm01(0f, 38f), 0.001f);
            Assert.AreEqual(1f, TripMath.Storm01(20f, 38f), 0.001f);
            Assert.AreEqual(0f, TripMath.Storm01(38f, 38f), 0.001f);
        }

        [Test]
        public void SoundsAreAudibleAndNotTooLoud()
        {
            foreach (var name in new[] { Sfx.Coin, Sfx.Hop, Sfx.Land, Sfx.Boost, Sfx.Bad, Sfx.Good, Sfx.Roar,
                         Sfx.Engine, Sfx.Wind, Sfx.Sand, Sfx.Step, Sfx.Town, Sfx.Crickets, Sfx.Water })
            {
                float peak = 0f;
                foreach (float s in Sfx.Wave(name, 6000)) peak = System.Math.Max(peak, System.Math.Abs(s));
                Assert.Greater(peak, 0.05f, name);
                Assert.LessOrEqual(peak, 1f, name);
            }
        }
    }
}
