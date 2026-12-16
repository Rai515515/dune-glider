// Tests for SurvivalMath. Run with: tools/ai.sh test
using DuneGlider.Survival;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class SurvivalMathTests
    {
        [Test]
        public void Drain_FullWaterIn45Minutes_IsEmpty()
        {
            float rate = SurvivalMath.RateForMinutes(45f);
            float value = SurvivalMath.Drain(100f, rate, 45f * 60f);
            Assert.That(value, Is.EqualTo(0f).Within(0.01f));
        }

        [Test]
        public void Drain_NeverBelowZero()
        {
            Assert.That(SurvivalMath.Drain(5f, 100f, 600f), Is.EqualTo(0f));
        }

        [Test]
        public void Refill_NeverAbove100()
        {
            Assert.That(SurvivalMath.Refill(90f, 40f), Is.EqualTo(100f));
        }

        [Test]
        public void NoDamage_DuringGracePeriod()
        {
            Assert.That(SurvivalMath.StarvationDamagePerSecond(0f, 60f, 120f, 0.5f), Is.EqualTo(0f));
        }

        [Test]
        public void Damage_AfterGracePeriod()
        {
            Assert.That(SurvivalMath.StarvationDamagePerSecond(0f, 121f, 120f, 0.5f), Is.EqualTo(0.5f));
        }

        [Test]
        public void NoDamage_WhenMeterNotEmpty()
        {
            Assert.That(SurvivalMath.StarvationDamagePerSecond(10f, 999f, 120f, 0.5f), Is.EqualTo(0f));
        }

        [Test]
        public void IsLow_Below25()
        {
            Assert.IsTrue(SurvivalMath.IsLow(20f));
            Assert.IsFalse(SurvivalMath.IsLow(30f));
        }
    }
}
