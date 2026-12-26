// T67: turns owned gear into real effects: board speed, thirst, night light and the bag menu (B).
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.Survival;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Player
{
    public class GearEffects : MonoBehaviour
    {
        public float lanternRange = 16f;       // m
        public float lanternBrightness = 5f;

        CourierState courier;
        SlideController slide;
        SurvivalMeters meters;
        PlayerInputReader input;
        CampKit camp;
        DayNightCycle clock;
        Light lantern;
        float baseCruise, baseBoost, baseRefill, baseWater;

        void Start()
        {
            courier = GetComponent<CourierState>();
            slide = GetComponent<SlideController>();
            meters = GetComponent<SurvivalMeters>();
            input = GetComponent<PlayerInputReader>();
            camp = GetComponent<CampKit>();
            clock = FindAnyObjectByType<DayNightCycle>();
            baseCruise = slide.cruiseSpeed;
            baseBoost = slide.boostSpeed;
            baseRefill = slide.refillSeconds;
            baseWater = meters.waterMinutes;
            courier.Changed += Apply;
            Apply();
        }

        void OnDestroy()
        {
            if (courier != null) courier.Changed -= Apply;
        }

        void Apply()
        {
            var p = courier.Data;
            slide.cruiseSpeed = baseCruise * ItemBook.EngineScale(p);
            slide.boostSpeed = baseBoost * ItemBook.BoostScale(p);
            slide.refillSeconds = baseRefill * ItemBook.RefillScale(p);
            slide.steerScale = ItemBook.SteerScale(p);
            meters.waterMinutes = baseWater * ItemBook.WaterTimeScale(p);
        }

        void Update()
        {
            if (input.BagPressed && !DialogueBox.IsOpen) OpenBag();
            UpdateLantern();
        }

        void UpdateLantern()
        {
            bool on = clock != null && CargoLook.ShowLantern(courier.Data) &&
                      (DayClock.IsNight(clock.Hour) || CargoLook.IsGuideLight(courier.CurrentJob));   // T88: the families follow it
            if (on && lantern == null)
            {
                var go = new GameObject("Lantern");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = new Vector3(0.6f, 0.9f, -0.7f);
                lantern = go.AddComponent<Light>();
                lantern.type = LightType.Point;
                lantern.color = new Color(1f, 0.72f, 0.42f);
                lantern.range = lanternRange;
                lantern.intensity = lanternBrightness;
                lantern.shadows = LightShadows.None;
            }
            if (lantern != null && lantern.enabled != on) lantern.enabled = on;
        }

        void OpenBag()
        {
            var p = courier.Data;
            var rows = new List<ChoiceMenu.Row>();
            int water = p.Count(ItemBook.Water), dates = p.Count(ItemBook.Dates);
            rows.Add(new ChoiceMenu.Row("Drink a water flask", "x" + water, "Fills 40 water.", water > 0,
                () => { if (courier.UseUp(ItemBook.Water)) meters.Drink(ItemBook.WaterPerFlask); OpenBag(); }));
            rows.Add(new ChoiceMenu.Row("Eat dates", "x" + dates, "Fills 35 food.", dates > 0,
                () => { if (courier.UseUp(ItemBook.Dates)) meters.Eat(ItemBook.FoodPerDates); OpenBag(); }));
            if (p.Has(ItemBook.CampKit) && camp != null)
                rows.Add(new ChoiceMenu.Row("Pitch your tent here", null,
                    "Needs quiet, fairly flat sand. Your old camp is packed up first.", true, camp.TryPitch));
            rows.Add(new ChoiceMenu.Row("Close", null, "", true, null));

            var gear = new List<string>();
            foreach (var item in ItemBook.All)
                if (item.max == 1 && p.Has(item.id)) gear.Add(item.name);
            ChoiceMenu.Show("Your bag", gear.Count > 0 ? "Gear: " + string.Join(", ", gear.ToArray()) : "No gear yet. The sellers in the square have plenty.", rows);
        }
    }
}
