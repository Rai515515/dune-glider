// T60: the knee keeps the leg bones' lengths and bends to the asked side.
using DuneGlider.Player;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class LegMathTests
    {
        [Test]
        public void KneeKeepsBoneLengthsAndBendsForward()
        {
            Vector3 hip = new Vector3(0f, 0.8f, 0f), foot = new Vector3(0.1f, 0.1f, 0f);
            Vector3 knee = LegMath.Joint(hip, foot, 0.42f, 0.4f, Vector3.forward);
            Assert.AreEqual(0.42f, Vector3.Distance(hip, knee), 0.001f);
            Assert.AreEqual(0.4f, Vector3.Distance(knee, foot), 0.001f);
            Assert.Greater(knee.z, 0.05f);
        }

        [Test]
        public void TooFarAwayMakesAStraightLeg()
        {
            Vector3 end = LegMath.End(Vector3.zero, new Vector3(0f, -5f, 0f), 0.4f, 0.4f);
            Assert.AreEqual(-0.8f, end.y, 0.01f);
        }
    }
}
