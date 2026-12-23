// Pure game-clock math: day (06:00-20:00) lasts 1500 s real, night (20:00-06:00) lasts 360 s real.
using UnityEngine;

namespace DuneGlider.World
{
    public static class DayClock
    {
        public const float DaySeconds = 1500f;
        public const float NightSeconds = 360f;
        public const float CycleSeconds = DaySeconds + NightSeconds; // 1860

        // Real seconds since 06:00 -> game hour 0..24 (0 s = 06:00).
        public static float HourAt(float realSecondsSinceMidnightStart)
        {
            float r = Mathf.Repeat(realSecondsSinceMidnightStart, CycleSeconds);
            if (r < DaySeconds)
                return 6f + 14f * (r / DaySeconds);
            float n = r - DaySeconds;
            return Mathf.Repeat(20f + 10f * (n / NightSeconds), 24f);
        }

        // Real offset inside the 1860 s cycle where targetHour starts.
        static float RealOffsetOfHour(float targetHour)
        {
            float h = Mathf.Repeat(targetHour, 24f);
            if (h >= 6f && h < 20f)
                return (h - 6f) / 14f * DaySeconds;
            float nightHour = Mathf.Repeat(h - 20f, 24f); // 0 at 20:00 ... 10 at 06:00
            return DaySeconds + nightHour / 10f * NightSeconds;
        }

        // Real seconds until the next time the game clock reads targetHour.
        public static float RealSecondsUntilHour(float nowReal, float targetHour)
        {
            float now = Mathf.Repeat(nowReal, CycleSeconds);
            float target = RealOffsetOfHour(targetHour);
            return Mathf.Repeat(target - now, CycleSeconds);
        }

        // T66: 1 on the first day. A day starts at 06:00.
        public static int DayNumber(float realSeconds)
        {
            return Mathf.FloorToInt(Mathf.Max(0f, realSeconds) / CycleSeconds) + 1;
        }

        public static bool IsNight(float hour)
        {
            float h = Mathf.Repeat(hour, 24f);
            return h >= 20f || h < 6f;
        }

        public static string Format(float hour)
        {
            int total = Mathf.RoundToInt(Mathf.Repeat(hour, 24f) * 60f) % 1440;
            int h = total / 60;
            int m = total % 60;
            return h.ToString("00") + ":" + m.ToString("00");
        }
    }
}
