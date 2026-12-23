// Water and food meters with Rahul's gentle rule (see GAME_PLAN.md).
using DuneGlider.Player;
using UnityEngine;

namespace DuneGlider.Survival
{
    [RequireComponent(typeof(Health))]
    public class SurvivalMeters : MonoBehaviour
    {
        public float waterMinutes = 45f;
        public float foodMinutes = 75f;
        public float graceSeconds = 120f;
        public float starveDamagePerSecond = 0.5f;
        public float healPerSecond = 1f;

        Health health;
        SlideController slide;
        PlayerInputReader input;
        float waterZeroSeconds, foodZeroSeconds;

        public float Water { get; private set; } = SurvivalMath.Max;
        public float Food { get; private set; } = SurvivalMath.Max;
        public bool Freezing { get; set; }       // T70: set by NightCold; the cold stops healing
        public bool IsWaterLow => SurvivalMath.IsLow(Water);
        public bool IsFoodLow => SurvivalMath.IsLow(Food);

        void Awake()
        {
            health = GetComponent<Health>();
            slide = GetComponent<SlideController>();
            input = GetComponent<PlayerInputReader>();
        }

        public void Drink(float amount) { Water = SurvivalMath.Refill(Water, amount); }
        public void Eat(float amount) { Food = SurvivalMath.Refill(Food, amount); }

        public void SetMeters(float water, float food)
        {
            Water = water;
            Food = food;
            waterZeroSeconds = foodZeroSeconds = 0f;
        }

        void Update()
        {
            if (health.IsDead) return;
            float dt = Time.deltaTime;
            bool exerting = (slide != null && slide.IsSliding) || (input != null && input.SprintHeld);
            Water = SurvivalMath.Drain(Water,
                SurvivalMath.RateForMinutes(waterMinutes) * (exerting ? 1.5f : 1f), dt);
            Food = SurvivalMath.Drain(Food, SurvivalMath.RateForMinutes(foodMinutes), dt);

            waterZeroSeconds = Water > 0f ? 0f : waterZeroSeconds + dt;
            foodZeroSeconds = Food > 0f ? 0f : foodZeroSeconds + dt;
            float damage = Mathf.Max(
                SurvivalMath.StarvationDamagePerSecond(Water, waterZeroSeconds, graceSeconds, starveDamagePerSecond),
                SurvivalMath.StarvationDamagePerSecond(Food, foodZeroSeconds, graceSeconds, starveDamagePerSecond));
            if (damage > 0f) health.TakeDamage(damage * dt);
            else if (!IsWaterLow && !IsFoodLow && !Freezing) health.Heal(healPerSecond * dt);
        }
    }
}
