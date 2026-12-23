// T52: tests for blink, mouth, head turn and swing limits.
using DuneGlider.Animation;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class LifeMathTests
    {
        [Test]
        public void BlinksComeEveryTwoToSixSeconds()
        {
            Assert.AreEqual(2f, LifeMath.NextBlinkDelay(0f), 0.001f);
            Assert.AreEqual(6f, LifeMath.NextBlinkDelay(1f), 0.001f);
        }

        [Test]
        public void BlinkOpensClosesAndOpens()
        {
            Assert.AreEqual(0f, LifeMath.Blink01(0f), 0.001f);
            Assert.AreEqual(1f, LifeMath.Blink01(LifeMath.BlinkSeconds * 0.5f), 0.001f);
            Assert.AreEqual(0f, LifeMath.Blink01(LifeMath.BlinkSeconds), 0.001f);
        }

        [Test]
        public void MouthStaysInRangeAndMoves()
        {
            float min = 1f, max = 0f;
            for (float t = 0f; t < 5f; t += 0.02f)
            {
                float m = LifeMath.Mouth01(t, 0.3f);
                Assert.GreaterOrEqual(m, 0f);
                Assert.LessOrEqual(m, 1f);
                min = Mathf.Min(min, m);
                max = Mathf.Max(max, m);
            }
            Assert.Greater(max - min, 0.5f);
        }

        [Test]
        public void HeadTurnsOnlyWhenNearAndInFront()
        {
            Assert.AreEqual(45f, LifeMath.HeadYaw(Vector3.forward, new Vector3(2f, 0f, 2f), 4f, 50f), 0.1f);
            Assert.AreEqual(50f, LifeMath.HeadYaw(Vector3.forward, new Vector3(2f, 1f, 0f), 4f, 50f), 0.1f);
            Assert.AreEqual(0f, LifeMath.HeadYaw(Vector3.forward, new Vector3(0f, 0f, -2f), 4f, 50f), 0.1f);
            Assert.AreEqual(0f, LifeMath.HeadYaw(Vector3.forward, new Vector3(5f, 0f, 5f), 4f, 50f), 0.1f);
        }

        [Test]
        public void SwingIsLimited()
        {
            Vector3 d = LifeMath.LimitSwing(Vector3.down, Vector3.right, 50f);
            Assert.AreEqual(50f, Vector3.Angle(Vector3.down, d), 0.1f);
            d = LifeMath.LimitSwing(Vector3.down, new Vector3(0.1f, -1f, 0f), 50f);
            Assert.AreEqual(Vector3.Angle(Vector3.down, new Vector3(0.1f, -1f, 0f)), Vector3.Angle(Vector3.down, d), 0.1f);
        }
    }
}
