using DuneGlider.Courier;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class CourierMathTests
    {
        [Test]
        public void FastDeliveriesPayExtra()
        {
            float par = CourierMath.Par(1259f);
            Assert.AreEqual(122f, par, 1f);
            Assert.AreEqual(36, CourierMath.FastBonus(120, par - 5f, par));
            Assert.AreEqual(0, CourierMath.FastBonus(120, par + 5f, par));
            Assert.AreEqual(0, CourierMath.FastBonus(120, 10f, 0f));
        }

        [Test]
        public void LateWhenDueHourReached()
        {
            Assert.IsFalse(CourierMath.IsLate(19.99f, 20f));
            Assert.IsTrue(CourierMath.IsLate(20f, 20f));
            Assert.IsTrue(CourierMath.IsLate(20.5f, 20f));
        }

        [Test]
        public void LateAtNightEvenBeforeDueHour()
        {
            Assert.IsTrue(CourierMath.IsLate(21f, 23f));
            Assert.IsTrue(CourierMath.IsLate(2f, 23f));
        }

        [Test]
        public void PayoutHalvesWhenLate()
        {
            Assert.AreEqual(120, CourierMath.Payout(120, false));
            Assert.AreEqual(60, CourierMath.Payout(120, true));
            Assert.AreEqual(0, CourierMath.Payout(0, false));
            Assert.AreEqual(0, CourierMath.Payout(-5, true));
        }

        [Test]
        public void TakeJobThenCompleteOnTime()
        {
            var go = new GameObject("CourierTest");
            var state = go.AddComponent<CourierState>();
            int changes = 0;
            state.Changed += () => changes++;

            state.TakeJob(new DeliveryJob { id = "j1", cargoName = "Powder of Petals", targetName = "Rebel Leader", payout = 120, dueHour = 20f });
            Assert.IsTrue(state.HasCargo);
            Assert.AreEqual(120, state.CurrentJob.payout);

            int earned = state.CompleteJob(15f);
            Assert.AreEqual(120, earned);
            Assert.AreEqual(120, state.Money);
            Assert.IsFalse(state.HasCargo);
            Assert.AreEqual(2, changes);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void CompleteLatePaysHalf()
        {
            var go = new GameObject("CourierTestLate");
            var state = go.AddComponent<CourierState>();
            state.TakeJob(new DeliveryJob { payout = 120, dueHour = 20f });
            int earned = state.CompleteJob(21f);
            Assert.AreEqual(60, earned);
            Assert.AreEqual(60, state.Money);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void CannotTakeSecondJobWhileCarrying()
        {
            var go = new GameObject("CourierTestOne");
            var state = go.AddComponent<CourierState>();
            state.TakeJob(new DeliveryJob { id = "a", payout = 100 });
            state.TakeJob(new DeliveryJob { id = "b", payout = 200 });
            Assert.AreEqual("a", state.CurrentJob.id);
            Object.DestroyImmediate(go);
        }
    }
}
