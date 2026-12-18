// Pure courier rules: when a delivery is late and what it pays.
using DuneGlider.World;

namespace DuneGlider.Courier
{
    public static class CourierMath
    {
        // Late once the due hour is reached, or at night.
        public static bool IsLate(float hourNow, float dueHour)
        {
            return DayClock.IsNight(hourNow) || hourNow >= dueHour;
        }

        // Late pays half the base money (rounded down).
        public static int Payout(int baseMoney, bool late)
        {
            if (baseMoney <= 0) return 0;
            return late ? baseMoney / 2 : baseMoney;
        }
    }
}
