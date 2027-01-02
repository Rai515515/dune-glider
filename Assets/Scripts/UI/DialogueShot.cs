// P5: use a clear close-up from either shoulder, or leave the camera in normal play framing.
using UnityEngine;

namespace DuneGlider.UI
{
    public static class DialogueShot
    {
        const float Radius = 0.12f; // m: avoid placing the lens inside scenery

        public static bool TryFind(Vector3 head, Vector3 forward, Transform speaker,
            RaycastHit[] hits, Collider[] overlaps, out Vector3 place, out Vector3 face)
        {
            face = head + Vector3.up * 0.06f;
            place = face;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.01f) return false;
            forward.Normalize();
            var right = Vector3.Cross(Vector3.up, forward);

            // Keep the established portrait composition when there is space. In narrow rooms,
            // try the other shoulder, then a slightly closer, centred view.
            Vector3 preferred = DialogueBox.ShotFrom(head, forward, out face);
            if (Clear(face, preferred, speaker, hits, overlaps)) { place = preferred; return true; }
            Vector3 opposite = preferred - right * 0.84f;
            if (Clear(face, opposite, speaker, hits, overlaps)) { place = opposite; return true; }
            Vector3 centred = face + forward * 0.95f + Vector3.up * 0.03f;
            if (Clear(face, centred, speaker, hits, overlaps)) { place = centred; return true; }
            return false;
        }

        static bool Clear(Vector3 face, Vector3 place, Transform speaker, RaycastHit[] hits, Collider[] overlaps)
        {
            // A spherecast does not report objects already overlapping its start, so check both ends.
            if (!Empty(face, speaker, overlaps) || !Empty(place, speaker, overlaps)) return false;
            Vector3 ray = place - face;
            int count = Physics.SphereCastNonAlloc(face, Radius, ray.normalized, hits, ray.magnitude,
                ~0, QueryTriggerInteraction.Ignore);
            if (count >= hits.Length) return false; // cannot prove clear when the buffer overflows
            for (int i = 0; i < count; i++)
                if (hits[i].collider != null && !BelongsTo(hits[i].collider.transform, speaker)) return false;
            return true;
        }

        static bool BelongsTo(Transform part, Transform speaker)
        {
            return speaker != null && (part == speaker || part.IsChildOf(speaker));
        }

        static bool Empty(Vector3 place, Transform speaker, Collider[] overlaps)
        {
            int count = Physics.OverlapSphereNonAlloc(place, Radius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            if (count >= overlaps.Length) return false;
            for (int i = 0; i < count; i++)
                if (overlaps[i] != null && !BelongsTo(overlaps[i].transform, speaker)) return false;
            return true;
        }
    }
}
