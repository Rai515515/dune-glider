// T74: engine, wind and sand noise that follow the ride, plus boost, landing and footstep sounds.
using DuneGlider.Player;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Sound
{
    public class RideSound : MonoBehaviour
    {
        public float engineVolume = 0.32f;
        public float windVolume = 0.35f;
        public float sandVolume = 0.16f;

        SlideController slide;
        PlayerMotor motor;
        AudioSource engine, wind, sand;
        bool wasBoosting, wasRiding, wasInAir;
        float stride;

        void Start()
        {
            slide = GetComponent<SlideController>();
            motor = GetComponent<PlayerMotor>();
            engine = Sfx.Loop(gameObject, Sfx.Engine);
            wind = Sfx.Loop(gameObject, Sfx.Wind);
            sand = Sfx.Loop(gameObject, Sfx.Sand);
            slide.Landed += OnLanded;
        }

        void OnLanded(float air, int flips, bool clean)
        {
            if (air > 0.25f) Sfx.Play(clean ? Sfx.Land : Sfx.Bad, Mathf.Clamp01(0.25f + air * 0.35f));
        }

        void Update()
        {
            float dt = Time.deltaTime;
            bool riding = slide.IsSliding;
            float speed = riding ? slide.SlideSpeed : motor.CurrentSpeed;
            float fast = Mathf.InverseLerp(4f, 34f, speed);

            float want = !riding || slide.EngineOff ? 0f : engineVolume * (slide.Boosting ? 1.25f : 0.8f);
            engine.volume = Mathf.MoveTowards(engine.volume, want, dt * 1.6f);
            engine.pitch = Mathf.Lerp(engine.pitch, 0.7f + fast * 0.95f + (slide.Boosting ? 0.3f : 0f) +
                (slide.InAir && riding ? 0.2f : 0f), 1f - Mathf.Exp(-6f * dt));

            bool cellar = transform.position.y < Ground() - 5f;
            wind.volume = Mathf.MoveTowards(wind.volume,
                cellar ? 0f : windVolume * (0.16f + (riding ? fast * 0.84f : 0f) + DayNightCycle.Storm), dt);
            wind.pitch = 0.8f + fast * 0.7f;
            sand.volume = Mathf.MoveTowards(sand.volume, riding && !slide.InAir
                ? sandVolume * fast * (0.35f + 0.65f * Mathf.Abs(slide.Steer)) : 0f, dt * 1.5f);

            if (slide.Boosting && !wasBoosting) Sfx.Play(Sfx.Boost, 0.5f);
            if (riding && !wasRiding) Sfx.Play(Sfx.Boost, 0.25f, 0.8f);
            if (riding && slide.InAir && !wasInAir) Sfx.Play(Sfx.Hop, 0.22f);
            wasBoosting = slide.Boosting;
            wasRiding = riding;
            wasInAir = slide.InAir;

            if (riding || !motor.IsGrounded || speed < 0.6f) { stride = 0f; return; }
            stride += speed * dt;
            float length = Mathf.Lerp(0.75f, 1.7f, speed / 7.5f);
            if (stride < length) return;
            stride -= length;
            Sfx.Play(Sfx.Step, 0.1f + speed * 0.015f, Random.Range(0.85f, 1.15f));
        }

        float Ground()
        {
            var land = Terrain.activeTerrain;
            return land == null ? -9999f : land.SampleHeight(transform.position) + land.transform.position.y;
        }
    }
}
