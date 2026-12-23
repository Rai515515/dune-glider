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
        public void FullPushJogsAndSprintRuns()
        {
            Assert.AreEqual(5f, MovementMath.FootSpeed(1f, false, 2f, 5f, 7.5f), 0.001f);
            Assert.AreEqual(7.5f, MovementMath.FootSpeed(1f, true, 2f, 5f, 7.5f), 0.001f);
            Assert.AreEqual(1f, MovementMath.FootSpeed(0.275f, false, 2f, 5f, 7.5f), 0.001f);
            Assert.AreEqual(0f, MovementMath.FootSpeed(0f, true, 2f, 5f, 7.5f), 0.001f);
        }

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

        [Test]
        public void ApproachEasesTowardTargetWithoutOvershoot()
        {
            Vector3 target = new Vector3(4f, 0f, 0f);
            Vector3 v = MovementMath.Approach(Vector3.zero, target, 2f);
            Near(new Vector3(2f, 0f, 0f), v);
            v = MovementMath.Approach(v, target, 2f);
            Near(target, v);
            v = MovementMath.Approach(v, target, 2f);
            Near(target, v);
        }

        [Test]
        public void ApproachStopsAtZero()
        {
            Vector3 v = MovementMath.Approach(new Vector3(1f, 0f, 0f), Vector3.zero, 2f);
            Near(Vector3.zero, v);
        }
    }
}
