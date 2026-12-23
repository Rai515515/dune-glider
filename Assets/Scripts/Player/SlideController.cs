// T74: the engine board. The engine drives by itself, the stick steers and brakes, hills only help or slow a
// little. The sand is read over 2 m and smoothed, so small bumps never shake the ride. Crests throw you into the air.
using System;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Player
{
    [RequireComponent(typeof(CharacterController), typeof(PlayerMotor), typeof(PlayerInputReader))]
    public class SlideController : MonoBehaviour
    {
        public float cruiseSpeed = 20f;       // m/s, engine alone (GearEffects raises it)
        public float boostSpeed = 30f;        // m/s, BOOST held
        public float maxSpeed = 38f;          // m/s, never faster
        public float thrust = 8f;             // m/s gained per second
        public float boostThrust = 17f;       // m/s gained per second
        public float brakeRate = 17f;         // m/s lost per second
        public float steerScale = 1f;         // 1 = normal turning
        public float boostSeconds = 3.2f;     // s until the boost is empty
        public float refillSeconds = 8f;      // s until it is full again
        public float airGravity = 14f;        // m/s2
        public float hopSpeed = 7f;           // m/s upward
        public float maxLeanDeg = 28f;        // degrees
        public float citySpeed = 9f;          // m/s inside the walls

        const float Step = 0.02f;             // s: the ride is worked out in small equal steps on every phone
        const float Stand = 1.08f;            // m from the sand to the middle of the capsule

        CharacterController body;
        PlayerMotor motor;
        PlayerInputReader input;
        readonly RaycastHit[] hits = new RaycastHit[12];
        Vector3 heading, travel, smoothUp = Vector3.up;
        float steer, climb, vertical, airTime, sinceLanding, flip, flipLeft, bonusSpeed, bonusTime, bumpWait;
        bool parked, empty;

        public bool IsSliding { get; private set; }
        public float SlideSpeed { get; private set; }
        public float LeanDegrees { get; private set; }
        public bool InAir { get; private set; }
        public float Crouch01 { get; private set; }
        public bool Boosting { get; private set; }
        public bool EngineOff => parked;
        public float Fuel { get; private set; } = 1f;
        public float FlipDegrees => flip;
        public Vector3 GroundUp => smoothUp;
        public float Steer => steer;
        public bool InCity { get; private set; }

        // Seconds in the air, whole flips, landed on the board (not on her back).
        public event Action<float, int, bool> Landed;

        // How loud the ride is for the worm: 0 silent, 1 engine, more with boost.
        public float Noise => parked ? (SlideSpeed > 1f ? 0.25f : 0f) : Boosting ? 1.5f : InAir ? 0.6f : 1f;

        void Awake()
        {
            body = GetComponent<CharacterController>();
            motor = GetComponent<PlayerMotor>();
            input = GetComponent<PlayerInputReader>();
        }

        void Update()
        {
            // Talking pauses riding too, so the player never drifts away from an NPC.
            if (DialogueBox.IsOpen)
            {
                if (IsSliding) Stop();
                return;
            }
            if (input.BoardPressed)
            {
                if (IsSliding) Stop();
                else TryStart();
            }
            if (IsSliding) { Ride(Time.deltaTime); return; }
            LeanDegrees = Mathf.MoveTowards(LeanDegrees, 0f, 180f * Time.deltaTime);
            Crouch01 = Mathf.MoveTowards(Crouch01, 0f, 4f * Time.deltaTime);
            Fuel = SlideMath.FuelStep(Fuel, false, boostSeconds, refillSeconds, Time.deltaTime);
        }

        void TryStart()
        {
            var land = Terrain.activeTerrain;
            float ground = land != null ? land.SampleHeight(transform.position) + land.transform.position.y : -9999f;
            if (transform.position.y < ground - 5f)
            {
                Toast.Show("No room for the board down here", 2f);
                return;
            }
            Vector3 flat = new Vector3(motor.Velocity.x, 0f, motor.Velocity.z);
            heading = flat.magnitude > 1f ? flat.normalized : Flat(transform.forward);
            travel = heading;
            SlideSpeed = Mathf.Max(flat.magnitude, 4f);
            steer = climb = flip = flipLeft = bonusTime = 0f;
            vertical = Mathf.Max(0f, motor.Velocity.y);
            InAir = !motor.IsGrounded;
            airTime = 0f;
            sinceLanding = 1f;
            smoothUp = Vector3.up;
            parked = false;
            IsSliding = true;
            motor.externalControl = true;
        }

        // A tail wind, a dust devil or a clean flip: extra speed for a while.
        public void Push(float metresPerSecond, float seconds)
        {
            bonusSpeed = metresPerSecond;
            bonusTime = Mathf.Max(bonusTime, seconds);
            SlideSpeed = Mathf.Min(maxSpeed, SlideSpeed + metresPerSecond * 0.7f);
        }

        public void Refuel(float amount) { Fuel = Mathf.Clamp01(Fuel + amount); empty = false; }

        // Thrown upward, for example by a dust devil.
        public void Lift(float metresPerSecond)
        {
            if (!IsSliding) return;
            InAir = true;
            airTime = 0f;
            vertical = Mathf.Max(vertical, metresPerSecond);
        }

        void Ride(float time)
        {
            Vector2 stick = input.Move;
            float wanted = SlideMath.SteerCurve(stick.x);
            bool brake = stick.y < -0.45f && Mathf.Abs(stick.y) > Mathf.Abs(stick.x) * 0.8f;
            if (stick.y > 0.3f || input.BoostHeld) parked = false;
            InCity = Vector2.Distance(new Vector2(transform.position.x, transform.position.z), CityLayout.Center) <
                     CityLayout.WallRadius + 5f;
            if (Fuel <= 0.01f) empty = true;
            else if (Fuel > 0.25f) empty = false;
            Boosting = input.BoostHeld && !empty && !brake && !InCity;

            if (input.JumpPressed)
            {
                if (!InAir) Leave(Mathf.Max(climb, 0f) * 0.6f + hopSpeed);
                else if (flipLeft <= 0f) flipLeft = 360f;
            }

            int steps = Mathf.Clamp(Mathf.CeilToInt(time / Step), 1, 20);
            for (int i = 0; i < steps && IsSliding; i++) OneStep(time / steps, wanted, brake);

            LeanDegrees = SlideMath.Lean(steer, SlideSpeed, maxLeanDeg);
            Crouch01 = Mathf.MoveTowards(Crouch01, InAir ? 0.7f : sinceLanding < 0.25f ? 1f : Boosting ? 0.85f :
                Mathf.InverseLerp(14f, 32f, SlideSpeed) * 0.6f, 4.5f * time);
            transform.rotation = Quaternion.LookRotation(heading);
        }

        void OneStep(float dt, float wanted, bool brake)
        {
            steer = Mathf.MoveTowards(steer, wanted, dt / 0.15f);
            float turn = steer * SlideMath.TurnRate(SlideSpeed) * steerScale * (InAir ? 0.45f : 1f) * dt;
            heading = Quaternion.Euler(0f, turn, 0f) * heading;
            StayInDesert(dt);
            // The board points where you steer and slides after it: a short drift, less when slow.
            float grip = Mathf.Lerp(12f, 5f, Mathf.InverseLerp(8f, 30f, SlideSpeed));
            travel = Flat(Vector3.Slerp(travel, heading, 1f - Mathf.Exp(-(InAir ? 2f : grip) * dt)));
            Fuel = SlideMath.FuelStep(Fuel, Boosting, boostSeconds, refillSeconds, dt);
            bonusTime = Mathf.Max(0f, bonusTime - dt);
            bumpWait -= dt;

            Vector3 here = transform.position;
            if (InAir) { Fly(dt, here); return; }

            sinceLanding += dt;
            float ground = HeightAt(here, here.y - Stand);
            float front = HeightAt(here + travel, ground), back = HeightAt(here - travel, ground);
            Vector3 side = new Vector3(travel.z, 0f, -travel.x) * 0.7f;
            float right = HeightAt(here + side, ground), left = HeightAt(here - side, ground);
            Vector3 up = Vector3.Cross(new Vector3(0f, front - back, 0f) + travel * 2f,
                new Vector3(0f, right - left, 0f) + side * 2f);
            if (up.y < 0f) up = -up;
            smoothUp = Vector3.Slerp(smoothUp, up.normalized, 1f - Mathf.Exp(-10f * dt));

            float slope = -Mathf.Atan2(front - back, 2f) * Mathf.Rad2Deg;   // plus = downhill
            float engine = InCity ? citySpeed : (Boosting ? boostSpeed : cruiseSpeed) + (bonusTime > 0f ? bonusSpeed : 0f);
            if (brake) SlideSpeed = SlideMath.Brake(SlideSpeed, brakeRate, dt);
            else if (parked) SlideSpeed = SlideMath.Brake(SlideSpeed, 3f, dt);
            else SlideSpeed = SlideMath.StepSpeed(SlideSpeed, SlideMath.TargetSpeed(engine, InCity ? 0f : slope, maxSpeed),
                Boosting ? boostThrust : thrust, dt);
            if (brake && SlideSpeed < 0.5f) parked = true;

            float rad = slope * Mathf.Deg2Rad;
            climb = Mathf.Lerp(climb, -Mathf.Sin(rad) * SlideSpeed, 1f - Mathf.Exp(-10f * dt));
            const float ahead = 0.28f;
            if (sinceLanding > 0.8f && SlideMath.LeavesGround(SlideSpeed, climb,
                    SandAt(here + travel * (SlideSpeed * ahead)) - SandAt(here), ahead, airGravity))
            {
                Leave(SlideMath.LaunchSpeed(SlideSpeed, climb));
                return;
            }

            Vector3 flat = travel * (SlideSpeed * Mathf.Cos(rad) * dt);
            float goal = HeightAt(here + flat, ground) + Stand;
            if (goal - ground - Stand > 0.65f) goal = ground + Stand;   // a wall or a crate, not a slope
            float y = Mathf.Lerp(here.y + climb * dt, goal, 1f - Mathf.Exp(-28f * dt));
            Move(flat + Vector3.up * (Mathf.Max(y, goal - 0.05f) - here.y), flat);
        }

        void Leave(float up)
        {
            InAir = true;
            airTime = 0f;
            vertical = up;
            flip = flipLeft = 0f;
        }

        void Fly(float dt, Vector3 here)
        {
            airTime += dt;
            vertical -= airGravity * dt;
            if (flipLeft > 0f)
            {
                float d = Mathf.Min(flipLeft, SlideMath.FlipSpeed * dt);
                flip += d;
                flipLeft -= d;
            }
            smoothUp = Vector3.Slerp(smoothUp, Vector3.up, 1f - Mathf.Exp(-2f * dt));
            Vector3 flat = travel * (SlideSpeed * dt);
            Move(flat + Vector3.up * (vertical * dt), flat);
            float ground = HeightAt(transform.position, transform.position.y - Stand);
            if (vertical > 0f || transform.position.y - Stand > ground + 0.12f) return;

            InAir = false;
            sinceLanding = 0f;
            climb = 0f;
            int flips = SlideMath.Flips(flip);
            bool clean = SlideMath.CleanLanding(flip);
            if (!clean) { SlideSpeed *= 0.6f; flips = 0; }
            else if (flips > 0) { Push(6f, 2f); Refuel(0.3f * flips); }
            flip = flipLeft = 0f;
            Landed?.Invoke(airTime, flips, clean);
        }

        void Move(Vector3 delta, Vector3 flat)
        {
            Vector3 before = transform.position;
            body.Move(delta);
            Vector3 went = transform.position - before;
            went.y = 0f;
            float wanted = flat.magnitude;
            if (wanted < 0.01f || went.magnitude > wanted * 0.55f) return;
            // Ran into something solid: slide along it and lose speed.
            if (went.magnitude > wanted * 0.15f)
            {
                travel = went.normalized;
                heading = Flat(Vector3.Slerp(heading, travel, 0.3f));
            }
            if (bumpWait > 0f) return;
            bumpWait = 0.4f;
            if (SlideSpeed > 14f) CameraRig.ThirdPersonCamera.Shake = Mathf.Max(CameraRig.ThirdPersonCamera.Shake, 0.6f);
            SlideSpeed *= 0.4f;
        }

        // Near the edge of the world the board turns back by itself.
        void StayInDesert(float dt)
        {
            var land = Terrain.activeTerrain;
            if (land == null) return;
            Vector3 p = transform.position - land.transform.position, size = land.terrainData.size;
            const float edge = 45f;
            if (p.x > edge && p.z > edge && p.x < size.x - edge && p.z < size.z - edge) return;
            Vector3 middle = Flat(land.transform.position + size * 0.5f - transform.position);
            heading = Flat(Vector3.RotateTowards(heading, middle, 200f * Mathf.Deg2Rad * dt, 0f));
        }

        // Height of the highest solid thing under this point, looking from a little above the board.
        float HeightAt(Vector3 at, float fallback)
        {
            var from = new Vector3(at.x, transform.position.y + 0.9f, at.z);
            int count = Physics.RaycastNonAlloc(from, Vector3.down, hits, 40f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MinValue;
            for (int i = 0; i < count; i++)
                if (hits[i].transform.root != transform.root && hits[i].point.y > best) best = hits[i].point.y;
            return best > float.MinValue ? best : fallback;
        }

        static float SandAt(Vector3 at)
        {
            var land = Terrain.activeTerrain;
            return land != null ? land.SampleHeight(at) : 0f;
        }

        static Vector3 Flat(Vector3 v)
        {
            v.y = 0f;
            return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward;
        }

        // Give control back to the walking script (also used on respawn).
        public void Stop()
        {
            if (!IsSliding) return;
            IsSliding = InAir = Boosting = false;
            motor.SetVelocity(travel * Mathf.Min(SlideSpeed, 11f) + Vector3.up * Mathf.Min(vertical, 6f));
            motor.externalControl = false;
            SlideSpeed = LeanDegrees = Crouch01 = 0f;
            flip = flipLeft = climb = vertical = 0f;
        }
    }
}
