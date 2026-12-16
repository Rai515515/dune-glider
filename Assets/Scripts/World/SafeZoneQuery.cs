// Is a position standing on (or just above) safe rock?
using UnityEngine;

namespace DuneGlider.World
{
    public static class SafeZoneQuery
    {
        public static bool OnSafeRock(Vector3 position)
        {
            foreach (var hit in Physics.RaycastAll(position + Vector3.up, Vector3.down, 20f, ~0,
                         QueryTriggerInteraction.Ignore))
                if (hit.collider.GetComponent<SafeZone>() != null) return true;
            return false;
        }
    }
}
