// The oasis seep: use the Interactable to drink water and refill the water meter.
using DuneGlider.Survival;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(Interactable))]
    public class WaterSource : MonoBehaviour
    {
        public float sipAmount = 40f;
        public float cooldown = 1f;     // s

        SurvivalMeters meters;
        float nextSip;

        void Start()
        {
            meters = FindAnyObjectByType<SurvivalMeters>();
            var interact = GetComponent<Interactable>();
            if (interact != null)
            {
                interact.prompt = "Drink water";
                interact.Used += OnUsed;
            }
        }

        void OnUsed(GameObject who)
        {
            if (meters == null || Time.time < nextSip) return;
            meters.Drink(sipAmount);
            nextSip = Time.time + cooldown;
        }
    }
}
