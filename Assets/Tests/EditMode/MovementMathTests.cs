using DuneGlider.Player;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class MovementMathTests
    {
        static void Near(Vector3 expected, Vector3 actual)
        {
            Assert.Less(Vector3.Distance(expected, actual), 0.001f, "got " + actual);
        }

        [Test] public void ForwardAtYawZero() { Near(Vector3.forward, MovementMath.CameraRelative(Vector2.up, 0f)); }
        [Test] public void ForwardAtYawNinety() { Near(Vector3.right, MovementMath.CameraRelative(Vector2.up, 90f)); }
        [Test] public void NoInputNoMove() { Near(Vector3.zero, MovementMath.CameraRelative(Vector2.zero, 45f)); }

        [Test]
        public void DiagonalIsNotFaster()
        {
            Assert.LessOrEqual(MovementMath.CameraRelative(Vector2.one, 30f).magnitude, 1.001f);
        }

        [Test]
        public void JumpVelocityMatchesHeight()
        {
            Assert.AreEqual(6.93f, MovementMath.JumpVelocity(1.2f, -20f), 0.01f);
        }
    }
}
