// Is a position standing on (or just above) safe rock?
using UnityEngine;

namespace DuneGlider.World
{
    public static class SafeZoneQuery
    {
        static readonly Collider[] overlaps = new Collider[16];

        // True when standing on rock or inside a SafeZone trigger area (city, home, tents, camp).
        public static bool OnSafeRock(Vector3 position)
        {
            foreach (var hit in Physics.RaycastAll(position + Vector3.up, Vector3.down, 20f, ~0,
                         QueryTriggerInteraction.Ignore))
                if (hit.collider.GetComponent<SafeZone>() != null) return true;

            int count = Physics.OverlapSphereNonAlloc(position, 1.2f, overlaps, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
                if (overlaps[i] != null && overlaps[i].GetComponent<SafeZone>() != null) return true;
            return false;
        }
    }
}
