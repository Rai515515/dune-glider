// T66: a person who hands out and receives deliveries after Act 1 (Rebel Leader, Oasis Elder, Hessa).
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(Interactable))]
    public class ClientTalk : MonoBehaviour
    {
        public string id = JobBook.Hessa;
        public string speaker = "Hessa";
        public string[] strangerLines;    // before Act 1 is done (empty = another script talks then)
        public string[] idleLines;        // nothing to hand over

        CourierState courier;
        DayNightCycle dayNight;

        void Start()
        {
            courier = FindAnyObjectByType<CourierState>();
            dayNight = FindAnyObjectByType<DayNightCycle>();
            GetComponent<Interactable>().Used += OnUsed;
        }

        void OnUsed(GameObject who)
        {
            if (DialogueBox.IsOpen || courier == null) return;
            if (!courier.Act1Done)
            {
                if (strangerLines != null && strangerLines.Length > 0)
                    DialogueBox.Show(speaker, strangerLines, null, gameObject);
                return;
            }
            if (courier.HasCargo && courier.CurrentJob.targetId == id) { Receive(); return; }
            if (StoryTeller.TryPlay(courier, id, gameObject)) return;
            var offers = JobBook.OffersFrom(courier.Data, id);
            if (offers.Count > 0 && !courier.HasCargo) { Offer(courier, speaker, offers[0], gameObject); return; }
            DialogueBox.Show(speaker, idleLines, null, gameObject);
        }

        void Receive()
        {
            var job = courier.CurrentJob;
            if (job.id == StoryFlow.GuideId && !Families.Safe)
            {
                DialogueBox.Show(speaker, new[] { "Where are the families?", "Sora|Behind me. I'll bring them." }, null, gameObject);
                return;
            }
            bool ending = job.id == JobBook.FinalId;
            float hour = dayNight != null ? dayNight.Hour : 12f;
            float? handover = dayNight != null ? dayNight.realSeconds : (float?)null;
            DialogueBox.Show(speaker, job.doneLines, () =>
            {
                int before = courier.Data.Chapter;
                int earned = courier.CompleteJob(hour, handover);
                if (ending) { StoryTeller.TheEnd(); return; }
                string text = "+" + earned + " coins";
                if (job.trustGroup >= 0) text += "\n" + Progress.GroupNames[job.trustGroup] + " trust you more";
                if (before == 2 && courier.Data.Chapter == 3) text = "ALL THREE COMMUNITIES TRUST YOU\nBut the royal government has noticed";
                ActCard.Show(text, 5f);
            }, gameObject);
        }

        // Lines first, then a clear yes or no. Also used by the guild board.
        public static void Offer(CourierState courier, string speaker, DeliveryJob job, GameObject owner)
        {
            DialogueBox.Show(speaker, job.offerLines, () => ChoiceMenu.Show(
                JobBook.Title(job), Terms(courier, job), new List<ChoiceMenu.Row>
                {
                    new ChoiceMenu.Row("Take it", null, "Late work pays half.", true, () => courier.TakeJob(job)),
                    new ChoiceMenu.Row("Not now", null, "The offer stays open.", true, null)
                }), owner);
        }

        public static string Terms(CourierState courier, DeliveryJob job)
        {
            int pay = courier.Data.PayFor(job);
            var from = courier.transform.position;
            var goal = MapPlace.TargetPosition(job.targetId);
            var worm = FindAnyObjectByType<Creatures.BurrowerAI>();
            string due = "Pays " + pay + " coins. Due " + DayClock.Format(job.dueHour) + ". ";
            if (job.kind == JobKinds.Express && goal.HasValue)
                due = "Urgent: " + JobKinds.Pay(pay, job.kind, 0, false) + " coins within " + CourierMath.Clock(
                    JobKinds.ExpressSeconds(Vector2.Distance(Flat(from), Flat(goal.Value)))) + ", " + pay / 2 + " after. ";
            else if (job.kind == JobKinds.Fragile)
                due += "Fragile: each hard hit takes " + JobKinds.KnockPercent + "%. ";
            string road = goal.HasValue && worm != null &&
                JobKinds.Crosses(Flat(from), Flat(goal.Value), worm.TerritoryCenter, worm.territoryRadius)
                ? " The straight road crosses worm ground." : "";
            return due + (job.wormPull > 1f ? "Worms smell this from far away." :
                job.wormPull > 0f ? "Worms smell this cargo." : "Worms only hear you.") + road;
        }

        static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);
    }
}
