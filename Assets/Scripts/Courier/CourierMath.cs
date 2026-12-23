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

        // T66: clock time (real s) of the next dueHour. A job taken exactly at the due hour is due the next day.
        public static float DueReal(float nowReal, float dueHour)
        {
            float wait = DayClock.RealSecondsUntilHour(nowReal, dueHour);
            return nowReal + (wait < 1f ? DayClock.CycleSeconds : wait);
        }

        public const float ParSpeed = 13f;        // m/s along a straight line
        public const float ParExtra = 25f;        // s to get out of the city and find the person

        // T74: seconds a good courier needs for this distance.
        public static float Par(float metres) { return metres <= 0f ? 0f : ParExtra + metres / ParSpeed; }

        // T74: 30% extra for a fast delivery.
        public static int FastBonus(int earned, float seconds, float par)
        {
            return par > 0f && seconds > 0f && seconds <= par ? (int)(earned * 0.3f) : 0;
        }

        public static string Clock(float seconds)
        {
            int s = seconds < 0f ? 0 : (int)seconds;
            return s / 60 + ":" + (s % 60).ToString("00");
        }

        // T66: people who trust the Courier pay 10% more per trust level (level 5 at most).
        public static int WithTrust(int money, int trust)
        {
            int level = trust < 0 ? 0 : trust > 5 ? 5 : trust;
            return money + money * level / 10;
        }
    }
}
