// Health for the player and animals.
using UnityEngine;

namespace DuneGlider.Survival
{
    public class Health : MonoBehaviour
    {
        public float maxHealth = 100f;

        public float Current { get; private set; }
        public bool IsDead { get; private set; }
        public event System.Action Died;

        void Awake() { Current = maxHealth; }

        public void TakeDamage(float amount)
        {
            if (IsDead) return;
            Current = Mathf.Max(0f, Current - amount);
            if (Current <= 0f) Die();
        }

        public void Heal(float amount)
        {
            if (!IsDead) Current = Mathf.Min(maxHealth, Current + amount);
        }

        public void Kill()
        {
            if (IsDead) return;
            Current = 0f;
            Die();
        }

        public void Revive()
        {
            IsDead = false;
            Current = maxHealth;
        }

        void Die()
        {
            IsDead = true;
            Died?.Invoke();
        }
    }
}
