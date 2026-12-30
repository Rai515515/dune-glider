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

        // Plays the story from the first trust job to the ending, the way StoryTeller does.
        [Test]
        public void StoryCanBeFinished()
        {
            var p = AfterAct1();
            int runs = 0, chapter = 2;
            while (!p.finished)
            {
                Assert.Less(++runs, 80);
                Assert.GreaterOrEqual(p.Chapter, chapter);     // the story never goes back
                chapter = p.Chapter;
                var step = StoryFlow.Next(p);
                if (step != null && step.lines != null) { p.done.Add(step.id); continue; }
                DeliveryJob next = step != null ? StoryFlow.JobFor(step.id) : null;
                for (int g = 0; next == null && g < Givers.Length; g++)
                {
                    var offers = JobBook.OffersFrom(p, Givers[g]);
                    if (offers.Count > 0) next = offers[0];
                }
                Assert.IsNotNull(next, "stuck in chapter " + p.Chapter);
                p.Take(next);
                Assert.Greater(p.Complete(false), 0);
            }
            Assert.AreEqual(Progress.FreeRoam, p.Chapter);
            Assert.AreEqual("welcome", StoryFlow.SceneWith(p, JobBook.Guild).id);
            p.done.Add("welcome");
            Assert.IsNull(StoryFlow.Next(p));
            Assert.AreEqual(3, JobBook.Board(p, 9).Count);
        }

        [Test]
        public void EveryStoryStepIsComplete()
        {
            var ids = new HashSet<string>();
            foreach (var s in StoryFlow.Steps)
            {
                Assert.IsTrue(ids.Add(s.id), s.id);
                if (s.lines != null)
                {
                    Assert.Greater(s.lines.Length, 0, s.id);
                    foreach (var line in s.lines) Assert.GreaterOrEqual(line.IndexOf('|'), 0, s.id + ": " + line);
                    if (s.who != null) Assert.IsNotEmpty(s.goal, s.id);
                    continue;
                }
                var job = StoryFlow.JobFor(s.id);
                Assert.IsNotNull(job, s.id);
                Assert.AreEqual(s.id, job.id);
                Assert.AreNotEqual("someone", job.targetName, s.id);
                Assert.Greater(job.doneLines.Length, 0, s.id);
            }
        }

        [Test]
        public void ScenesWaitForEmptyHandsAndTheRightPerson()
        {
            var p = AfterAct1();
            foreach (var j in JobBook.Story()) p.done.Add(j.id);
            Assert.AreEqual("palace", StoryFlow.Next(p).id);
            p.done.Add("palace");
            Assert.IsNull(StoryFlow.SceneWith(p, JobBook.Rebel));
            Assert.IsNotNull(StoryFlow.SceneWith(p, JobBook.Guild));
            p.Take(JobBook.Board(p, 1)[0]);
            Assert.IsNull(StoryFlow.SceneWith(p, JobBook.Guild));
        }

        [Test]
        public void ThingsComeAndGoWithTheStory()
        {
            var p = AfterAct1();
            Assert.IsFalse(StoryFlow.Between(p, "ultimatum", null));
            foreach (var j in JobBook.Story()) p.done.Add(j.id);
            foreach (var id in new[] { "palace", "truth", "council", "ultimatum" }) p.done.Add(id);
            Assert.AreEqual("prepare", StoryFlow.Next(p).id);
            Assert.IsTrue(StoryFlow.Between(p, "ultimatum", null));
            Assert.IsTrue(StoryFlow.Between(p, "prepare", JobBook.WelcomeId));
            Assert.IsFalse(StoryFlow.Between(p, JobBook.WelcomeId, null));
            p.finished = true;
            Assert.IsFalse(StoryFlow.Between(p, "prepare", JobBook.WelcomeId));
            Assert.IsTrue(StoryFlow.Between(p, JobBook.WelcomeId, null));
            p.done.Add(JobBook.WelcomeId);
            Assert.IsTrue(StoryFlow.Between(p, JobBook.WelcomeId, null));
        }

        [Test]
        public void PatrolsAndFamilies()
        {
            Assert.AreEqual(PaceMath.Still, PaceMath.Gait(30f, false, 0.6f));    // no light, no steps
            Assert.AreEqual(PaceMath.Run, PaceMath.Gait(30f, true, 0.6f));
            Assert.AreEqual(PaceMath.Still, PaceMath.Gait(0.3f, true, 0.6f));
            float alert = 0f;
            for (int i = 0; i < 100; i++) alert = PaceMath.Watch(alert, true, 0.02f, 1.7f);
            Assert.AreEqual(1f, alert, 0.001f);
            Assert.Less(PaceMath.Watch(alert, false, 0.5f, 1.7f), 1f);
            Assert.AreEqual(12, PaceMath.Fine(12, 30));
            Assert.AreEqual(30, PaceMath.Fine(500, 30));
        }

        [Test]
        public void LoadedFamiliesStandAtTheGate()
        {
            var home = new GameObject("families").AddComponent<Families>();
            var one = new GameObject("one");
            try
            {
                one.transform.position = new Vector3(0f, 0f, 60f);
                home.people = new[] { one.transform };
                home.gate = Vector3.zero;
                var p = AfterAct1();
                home.Settle(p);
                Assert.AreEqual(60f, one.transform.position.z, 0.001f);    // not brought through yet
                p.done.Add(StoryFlow.GuideId);
                home.Settle(p);
                Assert.Less(new Vector2(one.transform.position.x, one.transform.position.z).magnitude, home.safeWithin);
            }
            finally
            {
                Object.DestroyImmediate(one);
                Object.DestroyImmediate(home.gameObject);
            }
        }

        [Test]
        public void GamesFinishedBeforeTheWarStayFinished()
        {
            var p = AfterAct1();
            p.finished = true;
            Assert.AreEqual(Progress.FreeRoam, p.Chapter);
            Assert.AreEqual("welcome", StoryFlow.Next(p).id);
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
        public void BoardJobsDoNotReplaceTheTrustDeliveries()
        {
            var p = AfterAct1();
            p.trust = new[] { 5, 5, 5 };
            Assert.AreEqual(2, p.Chapter);
            foreach (var j in JobBook.Story()) p.done.Add(j.id);
            Assert.AreEqual(3, p.Chapter);
        }

        [Test]
        public void StoryJobsHaveWordsPlacesAndUniqueIds()
        {
            var ids = new HashSet<string>();
            var jobs = JobBook.Story();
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
