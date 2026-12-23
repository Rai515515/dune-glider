using DuneGlider.Animation;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class CharacterAnimMathTests
    {
        const float Walk = CharacterAnimMath.DefaultWalkSpeed;
        const float Run = CharacterAnimMath.DefaultRunSpeed;

        [Test]
        public void Speed01AtKeySpeeds()
        {
            Assert.AreEqual(0f, CharacterAnimMath.Speed01(0f, Walk, Run), 0.0001f);
            Assert.AreEqual(0.5f, CharacterAnimMath.Speed01(Walk, Walk, Run), 0.0001f);
            Assert.AreEqual(0.75f, CharacterAnimMath.Speed01((Walk + Run) * 0.5f, Walk, Run), 0.0001f);
            Assert.AreEqual(1f, CharacterAnimMath.Speed01(Run, Walk, Run), 0.0001f);
            Assert.AreEqual(1f, CharacterAnimMath.Speed01(Run + 10f, Walk, Run), 0.0001f);
        }

        [Test]
        public void Speed01IsMonotonic()
        {
            float prev = -1f;
            for (float s = 0f; s <= 10f; s += 0.25f)
            {
                float v = CharacterAnimMath.Speed01(s, Walk, Run);
                Assert.GreaterOrEqual(v, prev, "speed " + s);
                Assert.LessOrEqual(v, 1f);
                prev = v;
            }
        }

        [Test]
        public void Speed01HalfwayBetweenWalkAndRunIsJog()
        {
            Assert.AreEqual(CharacterAnimMath.JogThreshold,
                CharacterAnimMath.Speed01((Walk + Run) * 0.5f, Walk, Run), 0.0001f);
        }

        [Test]
        public void PlaybackScaleMatchesClipSpeed()
        {
            Assert.AreEqual(1f, CharacterAnimMath.PlaybackScale(3.2f, CharacterAnimMath.JogClipSpeed), 0.0001f);
            Assert.AreEqual(1.27f, CharacterAnimMath.PlaybackScale(7f, CharacterAnimMath.SprintClipSpeed), 0.01f);
        }

        [Test]
        public void PlaybackScaleClampsAndHandlesZero()
        {
            Assert.AreEqual(CharacterAnimMath.MaxPlaybackScale,
                CharacterAnimMath.PlaybackScale(100f, 1f), 0.0001f);
            Assert.AreEqual(CharacterAnimMath.MinPlaybackScale,
                CharacterAnimMath.PlaybackScale(0.001f, 10f), 0.0001f);
            Assert.AreEqual(1f, CharacterAnimMath.PlaybackScale(0f, 1.4f), 0.0001f);
            Assert.AreEqual(1f, CharacterAnimMath.PlaybackScale(4f, 0f), 0.0001f);
        }

        [Test]
        public void RandomPhaseIsStableAndInRange()
        {
            float a = CharacterAnimMath.RandomPhase("Villager_1");
            float b = CharacterAnimMath.RandomPhase("Villager_2");
            Assert.AreEqual(a, CharacterAnimMath.RandomPhase("Villager_1"), 0.00001f);
            Assert.GreaterOrEqual(a, 0f);
            Assert.Less(a, 1f);
            Assert.GreaterOrEqual(b, 0f);
            Assert.Less(b, 1f);
            Assert.AreNotEqual(a, b);
            Assert.AreEqual(0f, CharacterAnimMath.RandomPhase(""), 0.0001f);
        }
    }
}
