// The spear: stab up close, or hold Aim and release to throw it.
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.Combat
{
    [RequireComponent(typeof(PlayerInputReader))]
    public class SpearWeapon : MonoBehaviour
    {
        public float stabDamage = 25f;
        public float stabRange = 2.5f;      // m
        public float stabCooldown = 0.6f;   // s
        public float throwSpeed = 30f;      // m/s
        public GameObject heldSpear;        // shown while carrying
        public Material spearMaterial;

        PlayerInputReader input;
        Health own;
        SpearProjectile thrown;
        float nextStab;
        bool aiming;

        public bool HasSpear => thrown == null;

        void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            own = GetComponent<Health>();
        }

        void Update()
        {
            if (own != null && own.IsDead) return;
            if (thrown != null) { TryPickUp(); return; }

            if (input.AimHeld) aiming = true;
            if (aiming && input.AimReleased) { aiming = false; Throw(); return; }
            if (aiming) DebugHud.ShowPrompt("Release to throw");
            else if (input.AttackPressed && Time.time >= nextStab) Stab();
        }

        void Stab()
        {
            nextStab = Time.time + stabCooldown;
            Vector3 chest = transform.position + Vector3.up * 0.2f;
            // Also hit an animal that is already touching us (a sphere cast misses those).
            foreach (var near in Physics.OverlapSphere(chest + transform.forward, 1.1f))
                if (Damage(near)) return;
            foreach (var hit in Physics.SphereCastAll(chest, 0.5f, transform.forward, stabRange))
                if (Damage(hit.collider)) return;
        }

        bool Damage(Collider target)
        {
            var health = target.GetComponentInParent<Health>();
            if (health == null || health == own || health.IsDead) return false;
            health.TakeDamage(stabDamage);
            return true;
        }

        void Throw()
        {
            var cam = Camera.main;
            Vector3 forward = cam != null ? cam.transform.forward : transform.forward;
            var spear = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spear.name = "ThrownSpear";
            spear.transform.localScale = new Vector3(0.06f, 1f, 0.06f);
            spear.transform.position = transform.position + Vector3.up * 0.7f + forward * 1.2f;
            if (spearMaterial != null) spear.GetComponent<MeshRenderer>().sharedMaterial = spearMaterial;
            spear.AddComponent<Rigidbody>();
            thrown = spear.AddComponent<SpearProjectile>();
            thrown.Launch(transform, forward * throwSpeed + Vector3.up * 2f);
            if (heldSpear != null) heldSpear.SetActive(false);
        }

        void TryPickUp()
        {
            if (!thrown.Stuck || Vector3.Distance(transform.position, thrown.transform.position) > 2.5f) return;
            DebugHud.ShowPrompt("Press E to pick up spear");
            if (!input.InteractPressed) return;
            Return();
        }

        public void Return()
        {
            if (thrown != null) Destroy(thrown.gameObject);
            thrown = null;
            aiming = false;
            if (heldSpear != null) heldSpear.SetActive(true);
        }
    }
}
