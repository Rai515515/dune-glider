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

        [TestCase(JobKinds.Express, 0, 149f, 150)]
        [TestCase(JobKinds.Express, 0, 150f, 50)]
        [TestCase(JobKinds.Fragile, 2, 149f, 91)]
        [TestCase(JobKinds.Fragile, 2, 150f, 35)]
        [TestCase(JobKinds.Plain, 0, 149f, 130)]
        public void HandoverTimeNotDialogueEndDeterminesPay(int kind, int knocks, float arrival, int expected)
        {
            var go = new GameObject("HandoverTest");
            var clock = new GameObject("HandoverClock").AddComponent<DuneGlider.World.DayNightCycle>();
            var state = go.AddComponent<CourierState>();
            var existingToast = Object.FindAnyObjectByType<DuneGlider.UI.Toast>();
            try
            {
                state.Data.Take(new DeliveryJob
                {
                    id = "handover_test", payout = 100, kind = kind, knocks = knocks,
                    takenReal = 100f, dueReal = 150f, parSeconds = kind == JobKinds.Express ? 0f : 50f
                });
                clock.realSeconds = 200f;    // the dialogue ends well after the deadline
                int earned = state.CompleteJob(DuneGlider.World.DayClock.HourAt(arrival), arrival);
                Assert.AreEqual(expected, earned);
                Assert.AreEqual(expected, state.Money);
                Assert.AreEqual(arrival, state.LastHandoverReal.Value);
                Assert.IsFalse(state.HasCargo);
                Assert.AreEqual(0, state.CompleteJob(clock.Hour));
                Assert.AreEqual(expected, state.Money);
                Assert.AreEqual(1, state.Data.done.FindAll(id => id == "handover_test").Count);
            }
            finally
            {
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(clock.gameObject);
                var toast = Object.FindAnyObjectByType<DuneGlider.UI.Toast>();
                if (toast != null && toast != existingToast) Object.DestroyImmediate(toast.gameObject);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void HandoverReportIsClearedForNewJobOrRestore(bool restore)
        {
            var go = new GameObject("HandoverReportTest");
            var state = go.AddComponent<CourierState>();
            try
            {
                state.Data.Take(new DeliveryJob { id = "first", payout = 100, dueHour = 20f });
                Assert.AreEqual(100, state.CompleteJob(10f, 100f));
                Assert.IsTrue(state.LastHandoverReal.HasValue);
                if (restore) state.Restore(new Progress());
                else state.TakeJob(new DeliveryJob { id = "second", payout = 100 });
                Assert.IsFalse(state.LastHandoverReal.HasValue);
                Assert.AreEqual(0, state.LastPaid);
            }
            finally { Object.DestroyImmediate(go); }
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
