// T74: someone stuck on the road. A water flask from your bag earns coins, once a day.
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.Sound;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(Interactable))]
    public class Traveller : MonoBehaviour
    {
        public string speaker = "Traveller";
        public string[] lines = { "My cart lost its wheel, and my water is gone." };
        public string[] thanks = { "You are kinder than the desert." };
        public int reward = 30;    // coins

        int helpedDay = -1;

        void Start() { GetComponent<Interactable>().Used += OnUsed; }

        void OnUsed(GameObject who)
        {
            if (DialogueBox.IsOpen) return;
            var courier = who.GetComponent<CourierState>();
            var clock = FindAnyObjectByType<DayNightCycle>();
            int day = clock != null ? DayClock.DayNumber(clock.realSeconds) : 0;
            if (courier == null || helpedDay == day) { DialogueBox.Show(speaker, thanks, null, gameObject); return; }
            bool has = courier.Data.Has(ItemBook.Water);
            DialogueBox.Show(speaker, lines, () => ChoiceMenu.Show(speaker + " needs water", null, new List<ChoiceMenu.Row>
            {
                new ChoiceMenu.Row("Give a water flask", "+" + reward + " coins",
                    has ? "You carry " + courier.Data.Count(ItemBook.Water) + "." : "You have none. The food seller in the city sells them.",
                    has, () =>
                    {
                        if (!courier.UseUp(ItemBook.Water)) return;
                        helpedDay = day;
                        courier.Earn(reward);
                        Sfx.Play(Sfx.Good, 0.45f);
                        DialogueBox.Show(speaker, thanks, null, gameObject);
                    }),
                new ChoiceMenu.Row("Not now", null, "", true, null)
            }), gameObject);
        }
    }
}
