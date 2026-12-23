// T66-T70: plays the whole story in code and checks jobs, trust, shops, saving and the night cold.
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.Creatures;
using DuneGlider.Survival;
using DuneGlider.World;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class ProgressTests
    {
        static Progress AfterAct1()
        {
            var p = new Progress { act1Done = true };
            p.money = 120;
            return p;
        }

        static readonly string[] Givers = { JobBook.Hessa, JobBook.Elder, JobBook.Rebel, JobBook.Guild };

        [Test]
        public void StoryCanBeFinished()
        {
            var p = AfterAct1();
            int runs = 0;
            while (p.Chapter < 4)
            {
                DeliveryJob next = null;
                foreach (var giver in Givers)
                {
                    var offers = JobBook.OffersFrom(p, giver);
                    if (offers.Count > 0) { next = offers[0]; break; }
                }
                Assert.IsNotNull(next, "stuck in chapter " + p.Chapter + " after " + runs + " runs");
                p.Take(next);
                Assert.Greater(p.Complete(false), 0);
                Assert.Less(++runs, 20);
            }
            Assert.IsTrue(p.finished);
            Assert.AreEqual(0, JobBook.OffersFrom(p, JobBook.Guild).Count);
        }

        [Test]
        public void NothingIsOfferedBeforeAct1()
        {
            var p = new Progress();
            foreach (var giver in Givers) Assert.AreEqual(0, JobBook.OffersFrom(p, giver).Count);
            Assert.AreEqual(0, JobBook.Board(p, 1).Count);
            Assert.AreEqual(1, p.Chapter);
        }

        [Test]
        public void LastShipmentWaitsForAllThreeGroups()
        {
            var p = AfterAct1();
            p.trust = new[] { 5, 5, 1 };
            Assert.AreEqual(2, p.Chapter);
            p.trust[2] = 2;
            Assert.AreEqual(3, p.Chapter);
            Assert.AreEqual(JobBook.FinalId, JobBook.OffersFrom(p, JobBook.Guild)[0].id);
        }

        [Test]
        public void StoryJobsHaveWordsPlacesAndUniqueIds()
        {
            var ids = new HashSet<string>();
            var jobs = JobBook.Story();
            jobs.Add(JobBook.Final());
            foreach (var job in jobs)
            {
                Assert.IsTrue(ids.Add(job.id), job.id);
                Assert.Greater(job.offerLines.Length, 0);
                Assert.Greater(job.doneLines.Length, 0);
                Assert.AreNotEqual("someone", job.targetName);
                Assert.AreNotEqual(job.giverId, job.targetId);
            }
        }

        [Test]
        public void BoardGivesThreeJobsADayAndEachOnlyOnce()
        {
            var p = AfterAct1();
            for (int day = 1; day < 40; day++)
            {
                var board = JobBook.Board(p, day);
                Assert.AreEqual(3, board.Count);
                p.Take(board[0]);
                p.Complete(false);
                Assert.AreEqual(2, JobBook.Board(p, day).Count);
            }
        }

        [Test]
        public void TrustRaisesPayUpToHalfMore()
        {
            Assert.AreEqual(100, CourierMath.WithTrust(100, 0));
            Assert.AreEqual(130, CourierMath.WithTrust(100, 3));
            Assert.AreEqual(150, CourierMath.WithTrust(100, 9));
        }

        [Test]
        public void DueTimeIsTheSameDayOrTheNextOne()
        {
            float morning = 107f;                              // 07:00 on day 1
            Assert.AreEqual(1500f, CourierMath.DueReal(morning, 20f), 0.5f);
            float night = 1600f;                               // after 20:00
            Assert.AreEqual(1860f + 1500f, CourierMath.DueReal(night, 20f), 0.5f);
            Assert.AreEqual(1500f + 1860f, CourierMath.DueReal(1500f, 20f), 0.5f);
        }

        [Test]
        public void ShopTakesMoneyAndRespectsLimits()
        {
            var p = AfterAct1();
            var wax = ItemBook.Find(ItemBook.Wax);
            Assert.IsTrue(p.Buy(wax));
            Assert.AreEqual(30, p.money);
            Assert.IsFalse(p.Buy(wax));                        // already owned
            Assert.IsFalse(p.Buy(ItemBook.Find(ItemBook.Rails))); // too expensive
            Assert.IsTrue(p.Buy(ItemBook.Find(ItemBook.Dates)));
            Assert.IsTrue(p.UseUp(ItemBook.Dates));
            Assert.IsFalse(p.UseUp(ItemBook.Dates));
            Assert.Less(ItemBook.RefillScale(p), 1f);
        }

        [Test]
        public void EnginesGetFaster()
        {
            var p = AfterAct1();
            float plain = ItemBook.EngineScale(p);
            p.items.Add(ItemBook.Engine2);
            float twin = ItemBook.EngineScale(p);
            p.items.Add(ItemBook.Engine3);
            Assert.Greater(twin, plain);
            Assert.Greater(ItemBook.EngineScale(p), twin);
        }

        [Test]
        public void BestTimesAreKept()
        {
            var p = AfterAct1();
            Assert.IsFalse(p.NewBest("a>b", 90f));   // the first time is no record yet
            Assert.IsFalse(p.NewBest("a>b", 95f));
            Assert.IsTrue(p.NewBest("a>b", 80f));
        }

        [Test]
        public void EveryItemIsSoldSomewhere()
        {
            int sold = 0;
            foreach (var shop in new[] { ItemBook.Gear, ItemBook.Straps, ItemBook.Drinks, ItemBook.Food })
                sold += ItemBook.SoldBy(shop).Count;
            Assert.AreEqual(ItemBook.All.Length, sold);
        }

        [Test]
        public void StoryPaysForMostOfTheGear()
        {
            int gear = 0, pay = 120;
            foreach (var item in ItemBook.All) if (item.max == 1) gear += item.price;
            foreach (var job in JobBook.Story()) pay += job.payout;
            Assert.Greater(pay, gear / 2);                     // never a long grind
            Assert.Less(pay, gear);                            // but still something to work for
        }

        [Test]
        public void DamagedSaveIsRepaired()
        {
            var p = new Progress { money = -5, trust = new[] { 3 }, done = null, items = null, hasJob = true, job = null };
            p.Repair();
            Assert.AreEqual(0, p.money);
            Assert.AreEqual(3, p.trust.Length);
            Assert.AreEqual(3, p.trust[0]);
            Assert.IsFalse(p.hasJob);
            Assert.IsFalse(p.Has(ItemBook.Wax));
            Assert.IsNotEmpty(p.Goal());
        }

        [Test]
        public void SaveTextKeepsEverything()
        {
            var p = AfterAct1();
            p.Buy(ItemBook.Find(ItemBook.Wax));
            p.trust[1] = 2;
            p.Take(JobBook.Story()[0]);
            var q = JsonUtility.FromJson<Progress>(JsonUtility.ToJson(p));
            q.Repair();
            Assert.AreEqual(p.money, q.money);
            Assert.AreEqual(2, q.trust[1]);
            Assert.IsTrue(q.Has(ItemBook.Wax));
            Assert.IsTrue(q.hasJob);
            Assert.AreEqual("out_1", q.job.id);
            Assert.AreEqual(JobBook.Elder, q.job.targetId);
        }

        [Test]
        public void OnlyPowderDrawsWormsAndTheCaseHelps()
        {
            float ordinary = TerritoryMath.AlertStep(0f, 0f, 0f, 0.5f, false, 1f);
            float powder = TerritoryMath.AlertStep(0f, 0f, 1f, 0.5f, false, 1f);
            float cased = TerritoryMath.AlertStep(0f, 0f, 0.5f, 0.5f, false, 1f);
            Assert.AreEqual(0f, ordinary, 1e-5f);
            Assert.AreEqual(powder * 0.5f, cased, 1e-5f);
            Assert.AreEqual(powder, TerritoryMath.AlertStep(0f, 0f, true, 0.5f, false, 1f), 1e-5f);
        }

        [Test]
        public void ColdOnlyHurtsOutsideAtNightWithoutTheCloak()
        {
            Assert.Greater(ColdMath.Damage(true, false, false), 0f);
            Assert.AreEqual(0f, ColdMath.Damage(false, false, false));
            Assert.AreEqual(0f, ColdMath.Damage(true, true, false));
            Assert.AreEqual(0f, ColdMath.Damage(true, false, true));
        }

        [Test]
        public void DayNumberCountsFromOne()
        {
            Assert.AreEqual(1, DayClock.DayNumber(0f));
            Assert.AreEqual(1, DayClock.DayNumber(1859f));
            Assert.AreEqual(2, DayClock.DayNumber(1861f));
        }
    }
}
