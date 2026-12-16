// Pure steering math for animals.
using UnityEngine;

namespace DuneGlider.Animals
{
    public static class AnimalSteering
    {
        // Flat direction pointing away from the threat.
        public static Vector3 FleeDirection(Vector3 self, Vector3 threat)
        {
            Vector3 away = self - threat;
            away.y = 0f;
            return away.sqrMagnitude < 0.0001f ? Vector3.forward : away.normalized;
        }
    }
}
