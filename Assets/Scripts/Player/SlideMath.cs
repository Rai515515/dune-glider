// T74: pure rules of the engine board: speed, steering, boost, crests and flips. Positive slope = downhill.
using UnityEngine;

namespace DuneGlider.Player
{
    public static class SlideMath
    {
        public const float CoastRate = 5f;      // m/s lost per second above the wanted speed
        public const float FlipSpeed = 430f;    // degrees per second

        // The speed the board settles at: hills change it a little, they never stop it.
        public static float TargetSpeed(float engineSpeed, float slopeDegrees, float cap)
        {
            float hill = slopeDegrees > 0f ? slopeDegrees * 0.35f : slopeDegrees * 0.14f;
            return Mathf.Clamp(engineSpeed + hill, 0f, cap);
        }

        public static float StepSpeed(float speed, float target, float thrust, float dt)
        {
            return speed < target ? Mathf.Min(target, speed + thrust * dt) : Mathf.Max(target, speed - CoastRate * dt);
        }

        public static float Brake(float speed, float rate, float dt) { return Mathf.Max(0f, speed - rate * dt); }

        // P4: the speed kept after running into something: a glancing touch costs little, head on costs a lot.
        public static float BumpKeep(float headOn) { return Mathf.Lerp(0.85f, 0.4f, Mathf.Clamp01(headOn)); }

        // P4: a long hard carve stores up a kick, paid out on release. 0 = not held long enough.
        public static float CarveKick(float heldSeconds)
        {
            return heldSeconds < 0.9f ? 0f : Mathf.Lerp(3f, 6f, Mathf.InverseLerp(0.9f, 2f, heldSeconds));
        }

        // Degrees per second at full steer: sharp when slow, wide when fast.
        public static float TurnRate(float speed)
        {
            return Mathf.Lerp(125f, 62f, Mathf.InverseLerp(6f, 30f, speed));
        }

        // Boost fuel 0..1.
        public static float FuelStep(float fuel, bool boosting, float burnSeconds, float fillSeconds, float dt)
        {
            return Mathf.Clamp01(boosting ? fuel - dt / burnSeconds : fuel + dt / fillSeconds);
        }

        // Signed lean angle (degrees): 0 at rest, full maxLeanDeg at full steer and 20 m/s or more.
        public static float Lean(float steerInput, float speed, float maxLeanDeg)
        {
            return Mathf.Clamp(steerInput, -1f, 1f) * Mathf.Clamp01(speed / 20f) * maxLeanDeg;
        }

        // A thumb is never exact: small tilts steer gently, full tilt steers fully.
        public static float SteerCurve(float x)
        {
            float a = Mathf.Clamp01((Mathf.Abs(x) - 0.08f) / 0.92f);
            return Mathf.Sign(x) * Mathf.Pow(a, 1.3f);
        }

        // True when the sand ahead falls away faster than the board would fall. climb in m/s, drop in m.
        public static bool LeavesGround(float speed, float climb, float groundAheadMinusHere, float seconds, float gravity)
        {
            if (speed < 11f || climb < 1.2f) return false;
            float flying = climb * seconds - 0.5f * gravity * seconds * seconds;
            return flying - groundAheadMinusHere > 0.7f;
        }

        public static float LaunchSpeed(float speed, float climb)
        {
            return Mathf.Clamp(Mathf.Max(climb, 0.25f * speed), 3f, 7.5f);
        }

        // Whole flips turned, forgiving the last 70 degrees.
        public static int Flips(float degrees) { return Mathf.FloorToInt((Mathf.Abs(degrees) + 70f) / 360f); }

        public static bool CleanLanding(float degrees)
        {
            return Mathf.Abs(Mathf.DeltaAngle(degrees, 0f)) <= 70f;
        }
    }
}
