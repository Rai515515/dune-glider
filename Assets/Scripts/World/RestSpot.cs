// T69: a bed or tent. Sleep until morning (hungrier, but healed). At home you can also start the game over.
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.Survival;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(Interactable))]
    public class RestSpot : MonoBehaviour
    {
        public string title = "Tent";
        public bool isHome;
        public float wakeHour = 6.5f;     // game hour
        public float waterCost = 20f;     // meter points
        public float foodCost = 15f;

        void Start()
        {
            GetComponent<Interactable>().Used += who => { if (!DialogueBox.IsOpen) Open(who); };
        }

        void Open(GameObject who)
        {
            var courier = who.GetComponent<CourierState>();
            string note = courier != null && courier.HasCargo
                ? "You carry cargo. If you sleep now it will probably be late." : "The desert is quiet from here.";
            var rows = new List<ChoiceMenu.Row>
            {
                new ChoiceMenu.Row("Sleep until morning", DayClock.Format(wakeHour),
                    "Heals you. You wake a little hungry and thirsty.", true, () => Sleep(who))
            };
            if (isHome)
                rows.Add(new ChoiceMenu.Row("Start the game over", null, "Deletes your saved game.", true, ConfirmReset));
            rows.Add(new ChoiceMenu.Row("Leave", null, "", true, null));
            ChoiceMenu.Show(title, note, rows);
        }

        void Sleep(GameObject who)
        {
            var clock = FindAnyObjectByType<DayNightCycle>();
            if (clock == null) return;
            clock.SkipRealSeconds(DayClock.RealSecondsUntilHour(clock.realSeconds, wakeHour));
            var meters = who.GetComponent<SurvivalMeters>();
            if (meters != null)
                meters.SetMeters(Mathf.Max(30f, meters.Water - waterCost), Mathf.Max(30f, meters.Food - foodCost));
            var health = who.GetComponent<Health>();
            if (health != null) health.Heal(health.maxHealth);
            ActCard.Story(new[] { "Day " + DayClock.DayNumber(clock.realSeconds) }, 2f);
            var save = who.GetComponent<SaveKeeper>();
            if (save != null) save.SaveNow();
        }

        static void ConfirmReset()
        {
            ChoiceMenu.Show("Start over?", "Money, items and story will be gone.", new List<ChoiceMenu.Row>
            {
                new ChoiceMenu.Row("No, keep my game", null, "", true, null),
                new ChoiceMenu.Row("Yes, delete it", null, "This cannot be undone.", true, SaveKeeper.StartOver),
                new ChoiceMenu.Row("Leave", null, "", true, null)
            });
        }
    }
}
