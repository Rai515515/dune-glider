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
        public float dueReal;       // T66: real seconds on the game clock when it becomes late (0 = use dueHour)
        public string giverId = "guild";        // T66: who hands it out (see JobBook)
        public string targetId = "rebel_leader"; // T66: who takes it
        public int trustGroup = -1;              // T66: 0 outskirts, 1 oasis, 2 rebels, -1 nobody
        public float wormPull = 1f;              // T66: 0 = ordinary cargo, 1 = Powder of Petals, more = worse
        public float takenReal;                  // T74: game clock when it was taken
        public float parSeconds;                 // T74: beat this time for the speed bonus (0 = no bonus)
        public string after;                     // T66: id of the story job that must be done first
        public string[] offerLines;              // T66: said when the job is offered
        public string[] doneLines;               // T66: said by the receiver
        public int kind;                         // P4: see JobKinds (plain, fragile, urgent)
        public int knocks;                       // P4: hard hits a fragile load has taken
    }
}
