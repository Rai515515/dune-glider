using DuneGlider.Creatures;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class TerritoryMathTests
    {
        static readonly Rect Bounds = new Rect(0f, 0f, 200f, 200f);
        static readonly Vector2 Centre = new Vector2(100f, 100f);

        [Test]
        public void DepthIsOneAtCentreAndZeroOutside()
        {
            Assert.AreEqual(1f, TerritoryMath.Depth01(Centre, Centre, 220f), 0.001f);
            Assert.AreEqual(0f, TerritoryMath.Depth01(new Vector2(400f, 100f), Centre, 220f), 0.001f);
            Assert.AreEqual(0.5f, TerritoryMath.Depth01(new Vector2(210f, 100f), Centre, 220f), 0.001f);
        }

        [Test]
        public void CarryingFillsAlertFaster()
        {
            float notCarrying = TerritoryMath.AlertStep(0f, 1f, false, 1f, false, 1f);
            float carrying = TerritoryMath.AlertStep(0f, 1f, true, 1f, false, 1f);
            Assert.Greater(carrying, notCarrying);
            Assert.AreEqual(0.0525f, notCarrying, 0.001f);
            Assert.AreEqual(0.12f, carrying, 0.001f);
        }

        [Test]
        public void StandingStillCalmsItUnlessYouCarryPowder()
        {
            Assert.Less(TerritoryMath.AlertStep(0.5f, 0f, 0f, 1f, false, 1f), 0.5f);
            float still = TerritoryMath.AlertStep(0.5f, 0f, 1f, 1f, false, 1f);
            Assert.Greater(still, 0.5f);
            Assert.Less(still, TerritoryMath.AlertStep(0.5f, 1f, 1f, 1f, false, 1f));
        }

        [Test]
        public void RockDrainsAlert()
        {
            Assert.Less(TerritoryMath.AlertStep(0.5f, 1f, true, 1f, true, 1f), 0.5f);
        }

        [Test]
        public void OutsideDrainsAlert()
        {
            Assert.Less(TerritoryMath.AlertStep(0.5f, 1f, true, 0f, false, 1f), 0.5f);
        }

        [Test]
        public void AlertStaysInRange()
        {
            Assert.AreEqual(1f, TerritoryMath.AlertStep(1f, 1f, true, 1f, false, 10f), 0.001f);
            Assert.AreEqual(0f, TerritoryMath.AlertStep(0f, 0f, false, 0f, false, 10f), 0.001f);
        }

        [Test]
        public void WarningLevelsFollowThresholds()
        {
            Assert.AreEqual(0, TerritoryMath.WarningLevel(0.1f));
            Assert.AreEqual(1, TerritoryMath.WarningLevel(0.15f));
            Assert.AreEqual(2, TerritoryMath.WarningLevel(0.4f));
            Assert.AreEqual(3, TerritoryMath.WarningLevel(0.6f));
            Assert.AreEqual(4, TerritoryMath.WarningLevel(0.8f));
        }

        [Test]
        public void DriftStaysInBoundsAfterManySteps()
        {
            Vector2 centre = Centre;
            Vector2 dir = new Vector2(1f, 0.35f);
            for (int i = 0; i < 10000; i++)
                centre = TerritoryMath.Drift(centre, ref dir, 0.5f, 0.02f, Bounds, 5f);

            Assert.GreaterOrEqual(centre.x, Bounds.xMin + 5f - 0.001f);
            Assert.LessOrEqual(centre.x, Bounds.xMax - 5f + 0.001f);
            Assert.GreaterOrEqual(centre.y, Bounds.yMin + 5f - 0.001f);
            Assert.LessOrEqual(centre.y, Bounds.yMax - 5f + 0.001f);
        }
    }
}
