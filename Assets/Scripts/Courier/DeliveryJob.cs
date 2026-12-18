// One delivery job the Courier carries: what it is, where it goes, when it is due and what it pays.
using System;

namespace DuneGlider.Courier
{
    [Serializable]
    public class DeliveryJob
    {
        public string id;
        public string client;
        public string cargoName;
        public string targetName;
        public int payout;          // coins for an on-time delivery
        public float dueHour;       // game hour (0-24), e.g. 20 = 20:00
    }
}
