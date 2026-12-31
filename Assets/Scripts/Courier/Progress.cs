// T66: the whole saved progress of the Courier and its rules. Plain data, no scene objects (see ProgressTests).
using System;
using System.Collections.Generic;

namespace DuneGlider.Courier
{
    [Serializable]
    public class Progress
    {
        public const int Groups = 3;             // 0 outskirts, 1 oasis, 2 rebels
        public const int TrustForChapter3 = 2;   // deliveries each group wants before the last shipment
        public static readonly string[] GroupNames = { "Outskirts", "Oasis", "Rebels" };

        public int money;
        public bool act1Done;
        public bool finished;                    // the last shipment has arrived
        public bool endingPending;               // T85: the ending film has not been watched to the end yet
        public int[] trust = new int[Groups];
        public List<string> done = new List<string>();
        public List<string> items = new List<string>();   // one entry per piece, food and water included
        public bool hasJob;
        public DeliveryJob job;

        public List<string> roads = new List<string>();   // T74: best time on each road
        public List<float> bestTimes = new List<float>();

        // Keeps the best time; true when an older time was beaten.
        public bool NewBest(string road, float seconds)
        {
            int i = roads.IndexOf(road);
            if (i < 0) { roads.Add(road); bestTimes.Add(seconds); return false; }
            if (seconds >= bestTimes[i]) return false;
            bestTimes[i] = seconds;
            return true;
        }

        public const int FreeRoam = 6;

        // Story deliveries done for one group (the guild board does not count).
        public int StoryRuns(int group)
        {
            int n = 0;
            foreach (var id in JobBook.TrustRuns[group]) if (IsDone(id)) n++;
            return n;
        }

        // 1 = first run, 2 = earn trust, 3 = the truth, 4 = the war, 5 = the last shipment, 6 = free roam.
        public int Chapter
        {
            get
            {
                if (!act1Done) return 1;
                if (finished) return FreeRoam;
                var next = StoryFlow.Next(this);
                return next != null ? next.chapter : 2;
            }
        }

        public bool IsDone(string id) { return done.Contains(id); }
        public int Count(string itemId)
        {
            int n = 0;
            foreach (var i in items) if (i == itemId) n++;
            return n;
        }
        public bool Has(string itemId) { return items.Contains(itemId); }

        public int TrustOf(int group) { return group >= 0 && group < Groups ? trust[group] : 0; }

        public int PayFor(DeliveryJob j) { return CourierMath.WithTrust(j.payout, TrustOf(j.trustGroup)); }

        public void Take(DeliveryJob j)
        {
            if (j == null || hasJob) return;
            job = j;
            hasJob = true;
        }

        public int Complete(bool late)
        {
            if (!hasJob) return 0;
            int earned = JobKinds.Pay(PayFor(job), job.kind, job.knocks, late);
            money += earned;
            if (!string.IsNullOrEmpty(job.id) && !done.Contains(job.id)) done.Add(job.id);
            if (job.trustGroup >= 0 && job.trustGroup < Groups) trust[job.trustGroup]++;
            if (job.id == JobBook.FinalId) finished = endingPending = true;
            hasJob = false;
            job = null;
            return earned;
        }

        public bool CanBuy(Item item)
        {
            return item != null && money >= item.price && Count(item.id) < item.max;
        }

        public bool Buy(Item item)
        {
            if (!CanBuy(item)) return false;
            money -= item.price;
            items.Add(item.id);
            return true;
        }

        public bool UseUp(string itemId) { return items.Remove(itemId); }

        // One line for the screen: what to do next.
        public string Goal()
        {
            if (hasJob) return "Take the " + job.cargoName + " to " + job.targetName;
            switch (Chapter)
            {
                case 1: return "Find Ruggerd, the Guild Master, below the domed hall in the city";
                case 2:
                    var parts = new List<string>();
                    for (int i = 0; i < Groups; i++)
                        parts.Add(GroupNames[i] + " " + StoryRuns(i) + "/" + TrustForChapter3);
                    return "Earn trust: " + string.Join(", ", parts.ToArray());
                default:
                    var next = StoryFlow.Next(this);
                    return next != null && next.goal != null ? next.goal : "The desert is yours";
            }
        }

        // For tests: everything before this story step counts as done.
        public void SkipTo(string stepId)
        {
            act1Done = true;
            if (!IsDone(JobBook.FirstId)) done.Add(JobBook.FirstId);
            foreach (var j in JobBook.Story()) if (!IsDone(j.id)) done.Add(j.id);
            foreach (var s in StoryFlow.Steps)
            {
                if (s.id == stepId) break;
                if (!IsDone(s.id)) done.Add(s.id);
            }
            finished = IsDone(JobBook.FinalId);
            hasJob = false;
            job = null;
        }

        // An old or damaged save must never break the game.
        public void Repair()
        {
            if (money < 0) money = 0;
            if (!finished) endingPending = false;
            if (trust == null || trust.Length != Groups)
            {
                var fixedTrust = new int[Groups];
                for (int i = 0; trust != null && i < Groups && i < trust.Length; i++) fixedTrust[i] = trust[i];
                trust = fixedTrust;
            }
            if (done == null) done = new List<string>();
            if (items == null) items = new List<string>();
            if (roads == null || bestTimes == null || roads.Count != bestTimes.Count)
            {
                roads = new List<string>();
                bestTimes = new List<float>();
            }
            if (hasJob && (job == null || string.IsNullOrEmpty(job.targetId))) hasJob = false;
            if (!hasJob) job = null;
        }
    }
}
