// P4: what makes one delivery play differently from another: fragile loads, urgent loads and the road ahead.
using UnityEngine;

namespace DuneGlider.Courier
{
    public static class JobKinds
    {
        public const int Plain = 0, Fragile = 1, Express = 2;
        public const int KnockPercent = 15, LowestPercent = 40;

        public static int Pay(int money, int kind, int knocks, bool late)
        {
            int earned = CourierMath.Payout(money, late);
            if (kind == Express && !late) return earned + earned / 2;
            if (kind == Fragile) return earned * Mathf.Max(LowestPercent, 100 - KnockPercent * knocks) / 100;
            return earned;
        }

        // Real seconds an urgent load may take over this straight distance: riding well makes it.
        public static float ExpressSeconds(float metres) { return CourierMath.Par(metres) * 1.25f + 45f; }

        // True when the straight road from a to b passes through the circle.
        public static bool Crosses(Vector2 a, Vector2 b, Vector2 centre, float radius)
        {
            Vector2 way = b - a;
            float t = way.sqrMagnitude < 0.01f ? 0f : Mathf.Clamp01(Vector2.Dot(centre - a, way) / way.sqrMagnitude);
            return Vector2.Distance(a + way * t, centre) < radius;
        }
    }
}
