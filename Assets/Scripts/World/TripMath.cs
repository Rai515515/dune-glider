// T74: what a trip offers next. Pure rules, covered by TripMathTests.
namespace DuneGlider.World
{
    public static class TripMath
    {
        public enum Kind { Coins, Crate, Wind, Devil, Storm }

        static readonly float[] Weights = { 34f, 24f, 18f, 17f, 7f };   // same order as Kind

        // roll 0..1; never the same thing twice in a row, and a storm only when allowed.
        public static Kind Pick(float roll, Kind last, bool stormAllowed)
        {
            float sum = 0f;
            for (int i = 0; i < Weights.Length; i++) if (Allowed((Kind)i, last, stormAllowed)) sum += Weights[i];
            float left = roll * sum;
            Kind best = last == Kind.Coins ? Kind.Crate : Kind.Coins;
            for (int i = 0; i < Weights.Length; i++)
            {
                if (!Allowed((Kind)i, last, stormAllowed)) continue;
                best = (Kind)i;
                left -= Weights[i];
                if (left <= 0f) break;
            }
            return best;
        }

        static bool Allowed(Kind k, Kind last, bool storm) { return k != last && (k != Kind.Storm || storm); }

        // Coins in a lost parcel: 10 to 25, double at night.
        public static int Parcel(float roll, bool night)
        {
            int coins = 10 + (int)(roll * 15.99f);
            return night ? coins * 2 : coins;
        }

        // 0..1 strength of a storm that lasts "total" seconds, with a slow start and end.
        public static float Storm01(float time, float total)
        {
            if (time <= 0f || time >= total) return 0f;
            float up = time / 5f, down = (total - time) / 6f;
            float k = up < down ? up : down;
            return k > 1f ? 1f : k;
        }
    }
}
