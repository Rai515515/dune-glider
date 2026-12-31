// T70: at night the open desert freezes you unless you own the cloak or stand in a safe place (city, tents, camps).
using DuneGlider.Courier;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Survival
{
    public class NightCold : MonoBehaviour
    {
        Health health;
        SurvivalMeters meters;
        CourierState courier;
        DayNightCycle clock;
        float nextLook, damage;
        bool off;

        void Start()
        {
            health = GetComponent<Health>();
            meters = GetComponent<SurvivalMeters>();
            courier = GetComponent<CourierState>();
            clock = FindAnyObjectByType<DayNightCycle>();
            off = SaveKeeper.TestRun &&    // the real-speed run keeps the night cold
                  System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-accept") < 0;
        }

        void Update()
        {
            if (off || clock == null || health.IsDead) return;
            if (Time.time >= nextLook)
            {
                nextLook = Time.time + 0.5f;
                bool night = DayClock.IsNight(clock.Hour);
                bool sheltered = night && SafeZoneQuery.OnSafeRock(transform.position);
                damage = ColdMath.Damage(night, sheltered, courier.Data.Has(ItemBook.Cloak));
                meters.Freezing = damage > 0f;
            }
            if (damage > 0f) health.TakeDamage(damage * Time.deltaTime);
        }
    }
}
