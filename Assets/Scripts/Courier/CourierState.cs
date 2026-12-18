// What the Courier is carrying right now, how much money they have, and story flags.
using System;
using UnityEngine;

namespace DuneGlider.Courier
{
    public class CourierState : MonoBehaviour
    {
        public DeliveryJob CurrentJob { get; private set; }
        public int Money { get; private set; }
        public bool Act1Done { get; set; }
        public bool HasCargo => CurrentJob != null;

        // Fires whenever cargo or money changes so the HUD can refresh.
        public event Action Changed;

        public void TakeJob(DeliveryJob job)
        {
            if (job == null || HasCargo) return;
            CurrentJob = job;
            Changed?.Invoke();
        }

        // Hands in the current job and returns the money earned (0 if there was no job).
        public int CompleteJob(float hourNow)
        {
            if (CurrentJob == null) return 0;
            var job = CurrentJob;
            bool late = CourierMath.IsLate(hourNow, job.dueHour);
            int earned = CourierMath.Payout(job.payout, late);
            Money += earned;
            CurrentJob = null;
            Changed?.Invoke();
            return earned;
        }
    }
}
