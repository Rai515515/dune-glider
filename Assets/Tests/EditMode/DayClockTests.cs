// Tests for DayClock: day 25 min (1500 s), night 6 min (360 s), full cycle 1860 s.
using DuneGlider.World;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class DayClockTests
    {
        [Test] public void ZeroIsSix() { Assert.AreEqual(6f, DayClock.HourAt(0f), 0.001f); }
        [Test] public void DayEndIsTwenty() { Assert.AreEqual(20f, DayClock.HourAt(1500f), 0.001f); }
        [Test] public void FullCycleIsSix() { Assert.AreEqual(6f, DayClock.HourAt(1860f), 0.001f); }
        [Test] public void HalfDayIsThirteen() { Assert.AreEqual(13f, DayClock.HourAt(750f), 0.001f); }
        [Test] public void NightHalfIsOne() { Assert.AreEqual(1f, DayClock.HourAt(1680f), 0.001f); }
        [Test] public void NightIsNight() { Assert.IsTrue(DayClock.IsNight(21f)); }
        [Test] public void NoonIsNotNight() { Assert.IsFalse(DayClock.IsNight(12f)); }
        [Test] public void FormatsHoursAndMinutes() { Assert.AreEqual("07:05", DayClock.Format(7.0833f)); }
        [Test] public void UntilEightPm() { Assert.AreEqual(1500f, DayClock.RealSecondsUntilHour(0f, 20f), 0.001f); }
    }
}
