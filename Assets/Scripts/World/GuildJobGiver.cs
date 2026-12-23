// The Guild Master: hands out the Act 1 job once, then opens the job board every time after that (T66).
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(NpcTalk))]
    public class GuildJobGiver : MonoBehaviour
    {
        public string jobId = JobBook.FirstId;
        public string client = "Guild Master";
        public string cargoName = JobBook.Powder;
        public string targetName = "the Rebel Leader";
        public int payout = 120;
        public float dueHour = 20f;
        public string[] busyLines = { "You already carry a parcel.", "Deliver it first. Then we talk." };
        public string[] boardLines = { "Back in one piece. Good.", "Here is what the board has today." };
        public string[] lastLines = { "Sit down, Courier. This one is different." };

        NpcTalk talk;
        CourierState courier;
        DayNightCycle clock;
        string[] firstLines;

        void Start()
        {
            talk = GetComponent<NpcTalk>();
            courier = FindAnyObjectByType<CourierState>();
            clock = FindAnyObjectByType<DayNightCycle>();
            firstLines = talk.lines;
            talk.onDone = OnTalkDone;
            if (courier != null) courier.Changed += PickLines;
            PickLines();
        }

        void OnDestroy()
        {
            if (courier != null) courier.Changed -= PickLines;
        }

        void PickLines()
        {
            if (talk == null || courier == null) return;
            talk.lines = courier.HasCargo ? busyLines
                : !courier.Act1Done ? firstLines
                : courier.Data.Chapter == 3 ? lastLines : boardLines;
        }

        void OnTalkDone()
        {
            if (courier == null || courier.HasCargo) return;
            if (courier.Act1Done) { OpenBoard(); return; }
            courier.TakeJob(new DeliveryJob
            {
                id = jobId,
                client = client,
                cargoName = cargoName,
                targetName = targetName,
                payout = payout,
                dueHour = dueHour
            });
        }

        void OpenBoard()
        {
            int day = clock != null ? DayClock.DayNumber(clock.realSeconds) : 1;
            var jobs = JobBook.OffersFrom(courier.Data, JobBook.Guild);
            int story = jobs.Count;
            jobs.AddRange(JobBook.Board(courier.Data, day));
            var rows = new List<ChoiceMenu.Row>();
            for (int i = 0; i < jobs.Count; i++)
            {
                var job = jobs[i];
                rows.Add(new ChoiceMenu.Row((i < story ? "* " : "") + job.cargoName + " to " + job.targetName,
                    courier.Data.PayFor(job) + " coins", ClientTalk.Terms(courier, job), true,
                    () => ClientTalk.Offer(courier, talk.speaker, job, gameObject)));
            }
            rows.Add(new ChoiceMenu.Row("Leave", null, "", true, null));
            ChoiceMenu.Show("Guild board, day " + day,
                courier.Data.Goal() + (story > 0 ? "\n* = moves the story on" : ""), rows);
        }
    }
}
