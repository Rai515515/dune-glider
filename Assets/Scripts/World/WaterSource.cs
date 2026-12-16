// The oasis seep: stand near it and press Interact to drink.
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    public class WaterSource : MonoBehaviour
    {
        public float radius = 4f;       // m
        public float sipAmount = 40f;
        public float cooldown = 1f;     // s

        SurvivalMeters meters;
        PlayerInputReader input;
        float nextSip;

        void Start()
        {
            meters = FindAnyObjectByType<SurvivalMeters>();
            if (meters != null) input = meters.GetComponent<PlayerInputReader>();
        }

        void Update()
        {
            if (meters == null || input == null) return;
            if (Vector3.Distance(meters.transform.position, transform.position) > radius) return;
            DebugHud.ShowPrompt("Press E to drink");
            if (!input.InteractPressed || Time.time < nextSip) return;
            meters.Drink(sipAmount);
            nextSip = Time.time + cooldown;
        }
    }
}
