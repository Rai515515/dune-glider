// T88: tests for what Sora visibly carries.
using DuneGlider.Courier;
using DuneGlider.World;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class CargoLookTests
    {
        static DeliveryJob Job(string id, string cargo) { return new DeliveryJob { id = id, cargoName = cargo }; }

        [Test]
        public void GoodsAreOnHisBack()
        {
            Assert.IsTrue(CargoLook.ShowParcel(Job(JobBook.FirstId, JobBook.Powder)));
            Assert.IsTrue(CargoLook.ShowParcel(Job("out_1", "seed jars")));
        }

        [Test]
        public void PaperAndPeopleAreNot()
        {
            Assert.IsFalse(CargoLook.ShowParcel(null));
            foreach (var id in new[] { "war_message", "war_quarry", "war_return", StoryFlow.LanternId, StoryFlow.GuideId })
                Assert.IsFalse(CargoLook.ShowParcel(StoryFlow.JobFor(id)), id);
        }

        [Test]
        public void GuideLanternNeedsNoShopping()
        {
            var p = new Progress();
            Assert.IsFalse(CargoLook.ShowLantern(p));
            p.Take(StoryFlow.JobFor(StoryFlow.GuideId));
            Assert.IsTrue(CargoLook.ShowLantern(p));
        }

        [Test]
        public void HandItemsUseTheirSharedSet()
        {
            Assert.AreEqual("ItemsB", ArtRules.SharedSetOf("ItemsB_HomeInterior_LOD0"));
        }
    }
}
