using DuneGlider.World;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class SunMathTests
    {
        [Test] public void NoonIsHigh() { Assert.Greater(SunMath.SunPitch(0.5f), 60f); }
        [Test] public void MidnightIsLow() { Assert.Less(SunMath.SunPitch(0f), -60f); }
        [Test] public void MidnightIsDark() { Assert.AreEqual(0f, SunMath.DayFactor(0f), 0.001f); }
        [Test] public void NoonIsBright() { Assert.AreEqual(1f, SunMath.DayFactor(0.5f), 0.001f); }
    }
}
