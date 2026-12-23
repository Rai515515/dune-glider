// The Rebel Leader in Act 1: takes the first powder, pays out, and ends the act. After that ClientTalk takes over (T66).
using DuneGlider.Courier;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(Interactable))]
    public class RebelLeaderTalk : MonoBehaviour
    {
        public string speaker = "Rebel Leader";
        public string[] cargoLines;
        public string[] emptyLines;
        public string cardText = "ACT 1 COMPLETE \u2014 the desert is yours";
        public float cardSeconds = 6f;

        CourierState courier;
        DayNightCycle dayNight;
        bool busy;

        void Start()
        {
            courier = FindAnyObjectByType<CourierState>();
            dayNight = FindAnyObjectByType<DayNightCycle>();
            var interact = GetComponent<Interactable>();
            if (interact != null) interact.Used += OnUsed;
        }

        void OnUsed(GameObject who)
        {
            if (DialogueBox.IsOpen || busy) return;
            if (courier != null && courier.Act1Done) return;
            if (courier != null && courier.HasCargo)
            {
                busy = true;
                DialogueBox.Show(speaker, cargoLines, OnCargoTalkDone, gameObject);
            }
            else
            {
                DialogueBox.Show(speaker, emptyLines, null, gameObject);
            }
        }

        void OnCargoTalkDone()
        {
            busy = false;
            if (courier == null) return;
            float hour = dayNight != null ? dayNight.Hour : 12f;
            courier.CompleteJob(hour);
            courier.Act1Done = true;
            ActCard.Show(cardText, cardSeconds);
        }
    }
}
