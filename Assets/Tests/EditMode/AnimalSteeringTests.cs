using DuneGlider.Animals;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class AnimalSteeringTests
    {
        [Test]
        public void FleesAwayAndStaysFlat()
        {
            var d = AnimalSteering.FleeDirection(new Vector3(5f, 3f, 0f), Vector3.zero);
            Assert.Less(Vector3.Distance(d, Vector3.right), 0.001f);
        }

        [Test]
        public void SameSpotStillGivesADirection()
        {
            Assert.AreEqual(1f, AnimalSteering.FleeDirection(Vector3.one, Vector3.one).magnitude, 0.001f);
        }
    }
}
