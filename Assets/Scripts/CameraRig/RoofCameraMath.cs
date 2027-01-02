// Pure geometry and timing for the compact under-roof camera.
using UnityEngine;

namespace DuneGlider.CameraRig
{
    public static class RoofCameraMath
    {
        public static float Blend(float current, bool sheltered, float seconds)
        {
            // Get inside promptly and return to the outdoor view more gently.
            return Mathf.MoveTowards(current, sheltered ? 1f : 0f, Mathf.Max(0f, seconds) * (sheltered ? 8f : 2.5f));
        }

        public static float VerticalClearance(float radius, float roofNormalY)
        {
            // Clearance has to be measured perpendicular to sloping cloth, not just vertically.
            return (radius + 0.05f) / Mathf.Max(0.3f, Mathf.Abs(roofNormalY));
        }

        public static float SafePivot(float wantedHeight, float roofHeight, float radius, float roofNormalY = 1f)
        {
            return Mathf.Min(wantedHeight, roofHeight - VerticalClearance(radius, roofNormalY));
        }

        public static float SafePitch(float wantedPitch, float distance, float headroom)
        {
            // Positive pitch lifts the camera. Even when smoothing, don't lift it through the roof.
            float limit = Mathf.Asin(Mathf.Clamp01(headroom / Mathf.Max(distance, 0.01f))) * Mathf.Rad2Deg;
            return Mathf.Min(wantedPitch, limit);
        }

        public static float SafeReach(float requested, float hitDistance, float margin)
        {
            // Never force a minimum distance that puts the camera beyond an obstruction.
            return Mathf.Clamp(hitDistance - margin, 0f, requested);
        }
    }
}
