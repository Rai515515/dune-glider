// T59: the back rows fill the city without blocking streets, the walking route or each other.
using DuneGlider.World;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class CityFillTests
    {
        [Test]
        public void EnoughHousesButNotTooManyForAPhone()
        {
            int houses = 0;
            foreach (var i in CityFill.BackRows()) if (i.House) houses++;
            Debug.Log("[CityFill] back-row houses=" + houses + " all=" + CityFill.BackRows().Count);
            Assert.GreaterOrEqual(houses, 15);
            Assert.LessOrEqual(houses, 50);
        }

        [Test]
        public void NothingStandsOnTheWalkingRoute()
        {
            var all = CityFill.BackRows();
            all.AddRange(CityFill.SquareDressing());
            Vector2[] route = { CityLayout.GatePoint, CityLayout.Center, CityLayout.GuildDoorPosition };
            for (int s = 0; s + 1 < route.Length; s++)
                for (int k = 0; k <= 100; k++)
                {
                    Vector2 p = Vector2.Lerp(route[s], route[s + 1], k / 100f);
                    foreach (var i in all)
                        Assert.Greater(Vector2.Distance(p, new Vector2(i.X, i.Z)), 2.6f, "blocked near " + p);
                }
        }

        [Test]
        public void LampsKeepTheStreetFreeAndAwningsHaveWalls()
        {
            Assert.Greater(CityFill.StreetLamps().Count, 10);
            Assert.Greater(CityFill.Awnings().Count, 1);
            foreach (var i in CityFill.StreetLamps())
            {
                foreach (var h in CityLayout.BuildHouseSlots())
                    Assert.IsFalse(CityLayout.HouseContains(h, i.X, i.Z, 0.2f));
                Vector2 near = CityLayout.Center + CityLayout.Dir(0f) * Vector2.Dot(new Vector2(i.X, i.Z) - CityLayout.Center, CityLayout.Dir(0f));
                Assert.Greater(Vector2.Distance(near, new Vector2(i.X, i.Z)), 2.5f);
            }
        }

        [Test]
        public void PiecesStayInsideTheWallAndApart()
        {
            var all = CityFill.BackRows();
            for (int a = 0; a < all.Count; a++)
            {
                var p = new Vector2(all[a].X, all[a].Z);
                Assert.Less(Vector2.Distance(p, CityLayout.Center), CityLayout.WallRadius - 5f);
                for (int b = a + 1; b < all.Count; b++)
                    Assert.Greater(Vector2.Distance(p, new Vector2(all[b].X, all[b].Z)),
                        CityFill.Reach(all[a]) + CityFill.Reach(all[b]));
            }
        }

        [Test]
        public void StreetsAreTroddenAndDesertIsNot()
        {
            Assert.Greater(CityFill.Trodden(CityLayout.CenterX, CityLayout.CenterZ), 0.95f);
            Vector2 street = CityLayout.Point(0f, 50f);
            Assert.Greater(CityFill.Trodden(street.x, street.y), 0.95f);
            Assert.AreEqual(0f, CityFill.Trodden(800f, 800f), 0.001f);
        }
    }
}
