// Hands out the Act 1 delivery job when the Guild Master finishes talking. Only once.
using DuneGlider.Courier;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(NpcTalk))]
    public class GuildJobGiver : MonoBehaviour
    {
        public string jobId = "act1_petals";
        public string client = "Guild Master";
        public string cargoName = "Powder of Petals";
        public string targetName = "Rebel Leader";
        public int payout = 120;
        public float dueHour = 20f;

        NpcTalk talk;
        CourierState courier;
        bool offered;

        void Start()
        {
            talk = GetComponent<NpcTalk>();
            courier = FindAnyObjectByType<CourierState>();
            if (talk != null) talk.onDone = OnTalkDone;
        }

        void OnTalkDone()
        {
            if (offered || courier == null) return;
            offered = true;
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
    }
}
