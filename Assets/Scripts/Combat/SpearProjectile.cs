// A thrown spear: damages what it hits, sticks there, and can be picked up again.
using DuneGlider.Survival;
using UnityEngine;

namespace DuneGlider.Combat
{
    public class SpearProjectile : MonoBehaviour
    {
        public float damage = 35f;

        Rigidbody body;
        Transform owner;
        bool stuck;

        public bool Stuck => stuck;

        public void Launch(Transform thrower, Vector3 velocity)
        {
            owner = thrower;
            body = GetComponent<Rigidbody>();
            body.linearVelocity = velocity;
        }

        void FixedUpdate()
        {
            if (stuck || body == null) return;
            Vector3 v = body.linearVelocity;
            // The cylinder's long axis is Y, so point Y along the flight.
            if (v.sqrMagnitude > 1f) body.rotation = Quaternion.FromToRotation(Vector3.up, v);

            // Look ahead so a fast spear cannot pass through a small animal.
            float step = v.magnitude * Time.fixedDeltaTime + 1f;
            foreach (var hit in Physics.RaycastAll(body.position, v.normalized, step, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform == transform || (owner != null && hit.transform.root == owner.root)) continue;
                var health = hit.collider.GetComponentInParent<Health>();
                if (health != null) health.TakeDamage(damage);
                Stick(hit.point - v.normalized * 0.8f);
                return;
            }
        }

        void Stick(Vector3 where)
        {
            stuck = true;
            body.linearVelocity = Vector3.zero;
            body.isKinematic = true;
            transform.position = where;
        }

        void Update()
        {
            // Fell off the world: rest it on the sand so it is never lost.
            var terrain = Terrain.activeTerrain;
            if (stuck || terrain == null) return;
            float ground = terrain.SampleHeight(transform.position) + terrain.transform.position.y;
            if (transform.position.y < ground - 0.2f)
                Stick(new Vector3(transform.position.x, ground + 0.3f, transform.position.z));
        }
    }
}
