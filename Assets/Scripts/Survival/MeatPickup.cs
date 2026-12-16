// Meat from a hunted animal: walk up and press Interact to eat.
using DuneGlider.Player;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.Survival
{
    public class MeatPickup : MonoBehaviour
    {
        public float radius = 2f;   // m
        public float food = 35f;

        SurvivalMeters meters;
        PlayerInputReader input;

        void Start()
        {
            meters = FindAnyObjectByType<SurvivalMeters>();
            if (meters != null) input = meters.GetComponent<PlayerInputReader>();
        }

        void Update()
        {
            if (meters == null || Vector3.Distance(meters.transform.position, transform.position) > radius) return;
            DebugHud.ShowPrompt("Press E to eat");
            if (!input.InteractPressed) return;
            meters.Eat(food);
            Destroy(gameObject);
        }
    }
}
