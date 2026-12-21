// T44: checks the city layout data: gate faces home, wall ring closes, dense houses, gaps, route.
using System.Collections.Generic;
using DuneGlider.World;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class CityLayoutTests
    {
        [Test]
        public void GateFacesHome()
        {
            Vector2 toHome = (new Vector2(CityLayout.HomeX, CityLayout.HomeZ) - CityLayout.Center).normalized;
            Assert.Greater(Vector2.Dot(CityLayout.Outward, toHome), 0.9999f);
            Vector2 gateFront = new Vector2(Mathf.Sin(CityLayout.GateYaw * Mathf.Deg2Rad),
                Mathf.Cos(CityLayout.GateYaw * Mathf.Deg2Rad));
            Assert.Greater(Vector2.Dot(gateFront, toHome), 0.9999f);
            Assert.AreEqual(85f, CityLayout.WallRadius, 0.001f);
        }

        [Test]
        public void WallRingClosesWithGate()
        {
            Assert.GreaterOrEqual(CityLayout.WallSegments, 24);
            float wallSpan = CityLayout.WallScaleX * CityLayout.WallModelWidth;
            float gateSpan = CityLayout.GateScaleX * CityLayout.GateModelWidth;
            Assert.AreEqual(CityLayout.WallChord, wallSpan, 0.02f);
            Assert.AreEqual(CityLayout.WallChord, gateSpan, 0.02f);
            Assert.Less(CityLayout.WallChord, 20f);
        }

        [Test]
        public void HouseCountBetween40And60AndMixed()
        {
            List<CityLayout.HouseSlot> houses = CityLayout.BuildHouseSlots();
            Assert.GreaterOrEqual(houses.Count, 40);
            Assert.LessOrEqual(houses.Count, 60);
            int tall = 0, small = 0;
            foreach (var h in houses) { if (h.Tall) tall++; else small++; }
            Assert.Greater(tall, 0);
            Assert.Greater(small, 0);
        }

        [Test]
        public void HousesClearStreetsWith2To4mGaps()
        {
            List<CityLayout.HouseSlot> houses = CityLayout.BuildHouseSlots();
            foreach (var h in houses)
            {
                Assert.GreaterOrEqual(h.GapAfter, 2f);
                Assert.LessOrEqual(h.GapAfter, 4f);
                var st = CityLayout.Streets[h.StreetIndex];
                float front = h.Tall ? CityLayout.TallFront : CityLayout.SmallFront;
                Assert.GreaterOrEqual(h.Offset - front, st.Width * 0.5f + 0.4f, "House blocks street " + st.Name);
                Vector2 p = new Vector2(h.X, h.Z);
                Assert.Less(Vector2.Distance(p, CityLayout.Center), CityLayout.WallRadius - 4f, "House outside wall");
            }
        }

        [Test]
        public void MainStreetAndThreeAlleysAndStallsAndGuild()
        {
            Assert.AreEqual(4, CityLayout.Streets.Length);
            Assert.AreEqual("MainStreet", CityLayout.Streets[0].Name);
            Assert.AreEqual(0f, CityLayout.Streets[0].AngleOffset, 0.001f);
            Assert.AreEqual(3, CityLayout.Streets.Length - 1);
            Assert.AreEqual(4, CityLayout.StallAngles.Length);
            Vector2 g = CityLayout.GuildPosition;
            Assert.Greater(Vector2.Distance(g, CityLayout.Center), CityLayout.SquareRadius);
            Vector2 door = CityLayout.GuildDoorPosition;
            Assert.Greater(Vector2.Distance(door, CityLayout.Center), CityLayout.SquareRadius);
            for (int i = 0; i < CityLayout.StallAngles.Length; i++)
            {
                Vector2 s = CityLayout.StallPosition(i);
                Assert.Less(Vector2.Distance(s, CityLayout.Center), CityLayout.SquareRadius);
                Assert.Greater(Vector2.Distance(s, door), 3f);
            }
        }

        [Test]
        public void WalkRouteGateToSquareToGuildIsClear()
        {
            Assert.IsTrue(CityLayout.IsRouteClear(0.25f), "Walking route blocked by a building");
        }
    }
}
