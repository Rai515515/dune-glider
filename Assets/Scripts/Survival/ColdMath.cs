// T70: how fast the night cold hurts. Pure numbers, tested in ProgressTests.
namespace DuneGlider.Survival
{
    public static class ColdMath
    {
        public const float DamagePerSecond = 0.45f;   // health per second: about 3.7 minutes from full to empty

        public static float Damage(bool night, bool sheltered, bool cloak)
        {
            return night && !sheltered && !cloak ? DamagePerSecond : 0f;
        }
    }
}
