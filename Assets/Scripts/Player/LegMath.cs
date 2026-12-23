// T60: where the knee (or elbow) goes so that a two-part limb reaches a point.
using UnityEngine;

namespace DuneGlider.Player
{
    public static class LegMath
    {
        // "pole" is the side the joint should bend toward. The target may be out of reach: the limb then points at it.
        public static Vector3 Joint(Vector3 root, Vector3 target, float upper, float lower, Vector3 pole)
        {
            Vector3 line = target - root;
            float reach = Mathf.Clamp(line.magnitude, Mathf.Abs(upper - lower) + 0.001f, (upper + lower) * 0.999f);
            Vector3 dir = line.sqrMagnitude > 1e-8f ? line.normalized : Vector3.down;
            float along = (upper * upper - lower * lower + reach * reach) / (2f * reach);
            float side = Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along));
            Vector3 bend = Vector3.ProjectOnPlane(pole, dir);
            if (bend.sqrMagnitude < 1e-6f) bend = Vector3.ProjectOnPlane(Vector3.forward + Vector3.right * 0.1f, dir);
            return root + dir * along + bend.normalized * side;
        }

        // The end point really reached (the same as target unless it is too far away or too close).
        public static Vector3 End(Vector3 root, Vector3 target, float upper, float lower)
        {
            Vector3 line = target - root;
            float reach = Mathf.Clamp(line.magnitude, Mathf.Abs(upper - lower) + 0.001f, (upper + lower) * 0.999f);
            return root + (line.sqrMagnitude > 1e-8f ? line.normalized : Vector3.down) * reach;
        }
    }
}
