// Pure worm-territory rules: where the hidden worm drifts, how deep the player is in it,
// how fast alert rises or falls, and which warning level that alert means.
using UnityEngine;

namespace DuneGlider.Creatures
{
    public static class TerritoryMath
    {
        // Next centre after one step. The direction is flipped when a wall is hit.
        public static Vector2 Drift(Vector2 centre, Vector2 dir, float speed, float dt, Rect bounds, float radius)
        {
            Vector2 next = centre + dir.normalized * (speed * dt);
            next.x = Mathf.Clamp(next.x, bounds.xMin + radius, bounds.xMax - radius);
            next.y = Mathf.Clamp(next.y, bounds.yMin + radius, bounds.yMax - radius);
            return next;
        }

        // Same as above but also turns the drifting direction around at each wall.
        public static Vector2 Drift(Vector2 centre, ref Vector2 dir, float speed, float dt, Rect bounds, float radius)
        {
            float minX = bounds.xMin + radius;
            float maxX = bounds.xMax - radius;
            float minY = bounds.yMin + radius;
            float maxY = bounds.yMax - radius;
            Vector2 next = centre + dir.normalized * (speed * dt);

            if (next.x < minX) { next.x = minX; dir.x = Mathf.Abs(dir.x); }
            else if (next.x > maxX) { next.x = maxX; dir.x = -Mathf.Abs(dir.x); }
            if (next.y < minY) { next.y = minY; dir.y = Mathf.Abs(dir.y); }
            else if (next.y > maxY) { next.y = maxY; dir.y = -Mathf.Abs(dir.y); }

            return next;
        }

        // 0 outside the territory, 1 at its centre, straight-line falloff.
        public static float Depth01(Vector2 player, Vector2 centre, float radius)
        {
            if (radius <= 0f) return 0f;
            float distance = Vector2.Distance(player, centre);
            return Mathf.Clamp01(1f - distance / radius);
        }

        // T66: cargoPull 0 = ordinary cargo or none, 1 = Powder of Petals, more = a bigger load.
        public static float AlertStep(float alert, float noise, float cargoPull, float depth01, bool onRock, float dt)
        {
            float depth = Mathf.Clamp01(depth01);
            if (onRock)
                alert -= 0.3f * dt;
            else if (depth > 0f)
            {
                // T74: slower than before, so a fast ride can just make it from rock to rock.
                // Standing still with ordinary cargo calms the worm; with powder it only slows it.
                bool still = noise < 0.05f;
                float pull = Mathf.Max(0f, cargoPull) * (still ? 0.012f : 0.045f);
                alert += still && pull <= 0f ? -0.05f * dt : (noise * 0.035f + pull) * (0.5f + depth) * dt;
            }
            else
                alert -= 0.08f * dt;
            return Mathf.Clamp01(alert);
        }

        // Alert rises inside the territory (faster with noise and cargo) and drains outside or on rock.
        public static float AlertStep(float alert, float noise, bool carrying, float depth01, bool onRock, float dt)
        {
            return AlertStep(alert, noise, carrying ? 1f : 0f, depth01, onRock, dt);
        }

        // 0 quiet, 1 sand, 2 rumble, 3 birds, 4 spray.
        public static int WarningLevel(float alert)
        {
            if (alert >= 0.8f) return 4;
            if (alert >= 0.6f) return 3;
            if (alert >= 0.4f) return 2;
            if (alert >= 0.15f) return 1;
            return 0;
        }
    }
}
