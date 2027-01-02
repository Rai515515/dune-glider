// What the Courier is carrying right now, and the saved progress (money, trust, items, story).
using System;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Courier
{
    public class CourierState : MonoBehaviour
    {
        // T66: everything that is saved lives here; the rules are in Progress and JobBook.
        public Progress Data { get; private set; } = new Progress();
        public DeliveryJob CurrentJob => Data.hasJob ? Data.job : null;
        public int Money => Data.money;
        public bool HasCargo => Data.hasJob;

        public bool Act1Done
        {
            get => Data.act1Done;
            set { Data.act1Done = value; Changed?.Invoke(); }
        }

        // Fires whenever cargo, money, items or story change so the HUD, gear and save can refresh.
        public event Action Changed;

        DayNightCycle clock;

        DayNightCycle Clock
        {
            get
            {
                if (clock == null) clock = FindAnyObjectByType<DayNightCycle>();
                return clock;
            }
        }

        public void TakeJob(DeliveryJob job)
        {
            if (job == null || HasCargo) return;
            if (Clock != null)
            {
                job.dueReal = CourierMath.DueReal(Clock.realSeconds, job.dueHour);
                job.takenReal = Clock.realSeconds;
                var goal = MapPlace.TargetPosition(job.targetId);
                if (goal.HasValue)
                {
                    Vector3 way = goal.Value - transform.position;
                    float metres = new Vector2(way.x, way.z).magnitude;
                    job.parSeconds = CourierMath.Par(metres);
                    if (job.kind == JobKinds.Express)
                    {
                        job.dueReal = Clock.realSeconds + JobKinds.ExpressSeconds(metres);
                        job.parSeconds = 0f;    // the extra pay is already in the price
                    }
                }
            }
            Data.Take(job);
            ClearHandoverReport();
            Changed?.Invoke();
        }

        // P4: the board hit something or landed badly. Only a fragile load minds.
        public void Knock()
        {
            var job = CurrentJob;
            if (job == null || job.kind != JobKinds.Fragile) return;
            if (100 - JobKinds.KnockPercent * job.knocks <= JobKinds.LowestPercent) return;
            job.knocks++;
            UI.Toast.Show("Something cracked in the load: pay -" + JobKinds.KnockPercent * job.knocks + "%", 3f);
            Changed?.Invoke();
        }

        // Hands in the current job and returns the money earned (0 if there was no job).
        // What the last hand-in paid, apart from coins found or fined on the road. Cleared when taking/loading work.
        public int LastPaid { get; private set; }
        public float? LastHandoverReal { get; private set; }    // s on the game clock when the receiver was reached

        void ClearHandoverReport()
        {
            LastPaid = 0;
            LastHandoverReal = null;
        }

        // Spoken lines can take as long as the player needs. Judge the ride at handover, not after reading them.
        public int CompleteJob(float hourNow, float? handoverReal = null)
        {
            if (CurrentJob == null) return 0;
            var job = CurrentJob;
            float? arrived = handoverReal ?? (Clock != null ? Clock.realSeconds : (float?)null);
            bool late = job.dueReal > 0f && arrived.HasValue
                ? arrived.Value >= job.dueReal
                : CourierMath.IsLate(hourNow, job.dueHour);
            int earned = Data.Complete(late);
            float seconds = arrived.HasValue && job.takenReal > 0f ? arrived.Value - job.takenReal : 0f;
            int bonus = late ? 0 : CourierMath.FastBonus(earned, seconds, job.parSeconds);
            Data.money += bonus;
            string time = CourierMath.Clock(seconds);
            if (bonus > 0) UI.Toast.Show("Fast delivery " + time + ": +" + bonus + " coins", 5f);
            else if (job.parSeconds > 0f && seconds > 0f)
                UI.Toast.Show("Time " + time + ". Under " + CourierMath.Clock(job.parSeconds) + " pays extra", 5f);
            if (seconds > 0f && Data.NewBest(job.giverId + ">" + job.targetId, seconds))
                UI.Toast.Show("Best time on this road: " + time, 5f);
            earned += bonus;
            LastPaid = earned;
            LastHandoverReal = arrived;
            Changed?.Invoke();
            return earned;
        }

        public bool Buy(Item item)
        {
            if (!Data.Buy(item)) return false;
            Changed?.Invoke();
            return true;
        }

        public bool UseUp(string itemId)
        {
            if (!Data.UseUp(itemId)) return false;
            Changed?.Invoke();
            return true;
        }

        public void Earn(int coins)
        {
            Data.money += coins;
            Changed?.Invoke();
        }

        // T85: the ending film ran to its end.
        public void EndingShown()
        {
            Data.endingPending = false;
            Changed?.Invoke();
        }

        // T68: puts a saved game back.
        public void Restore(Progress saved)
        {
            Data = saved ?? new Progress();
            Data.Repair();
            ClearHandoverReport();
            Changed?.Invoke();
        }
    }
}
