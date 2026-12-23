// T42: pure math for character animation: real move speed -> Animator parameter, playback scale and start phase.
namespace DuneGlider.Animation
{
    public static class CharacterAnimMath
    {
        // Player defaults (m/s) must match PlayerMotor defaults.
        public const float DefaultWalkSpeed = 2f;
        public const float DefaultRunSpeed = 7.5f;

        // Approximate ground speed of each Quaternius clip at playback speed 1 (m/s).
        public const float WalkClipSpeed = 1.4f;
        public const float JogClipSpeed = 3.2f;
        public const float SprintClipSpeed = 5.5f;

        // Blend tree thresholds for the normalized Speed parameter (0 = idle, 1 = run/sprint).
        public const float IdleThreshold = 0f;
        public const float WalkThreshold = 0.5f;
        public const float JogThreshold = 0.75f;
        public const float SprintThreshold = 1f;

        public const float MinPlaybackScale = 0.4f;
        public const float MaxPlaybackScale = 3f;

        // Maps real move speed (m/s) to the 0..1 Speed blend parameter:
        // 0 = still, 0.5 = walkSpeed, 0.75 = halfway to runSpeed, 1 = runSpeed or faster.
        public static float Speed01(float speed, float walkSpeed, float runSpeed)
        {
            if (speed <= 0f) return IdleThreshold;
            if (walkSpeed <= 0f) return SprintThreshold;
            if (runSpeed <= walkSpeed) return speed >= runSpeed ? SprintThreshold : IdleThreshold;
            if (speed <= walkSpeed) return speed / walkSpeed * WalkThreshold;
            if (speed >= runSpeed) return SprintThreshold;
            float mid = (walkSpeed + runSpeed) * 0.5f;
            if (speed <= mid)
                return Lerp(WalkThreshold, JogThreshold, (speed - walkSpeed) / (mid - walkSpeed));
            return Lerp(JogThreshold, SprintThreshold, (speed - mid) / (runSpeed - mid));
        }

        // Playback multiplier so a clip covers actualSpeed m/s with little foot sliding.
        public static float PlaybackScale(float actualSpeed, float clipBaseSpeed)
        {
            if (actualSpeed <= 0f || clipBaseSpeed <= 0f) return 1f;
            float scale = actualSpeed / clipBaseSpeed;
            if (scale < MinPlaybackScale) return MinPlaybackScale;
            if (scale > MaxPlaybackScale) return MaxPlaybackScale;
            return scale;
        }

        // Deterministic 0..<1 start phase from an NPC name so idles are not in sync.
        public static float RandomPhase(string key)
        {
            if (string.IsNullOrEmpty(key)) return 0f;
            uint h = 2166136261u;
            for (int i = 0; i < key.Length; i++)
            {
                h ^= key[i];
                h *= 16777619u;
            }
            return (h % 10000u) / 10000f;
        }

        static float Lerp(float a, float b, float t)
        {
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            return a + (b - a) * t;
        }
    }
}
