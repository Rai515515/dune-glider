// T50: tests for the Duet art name and grounding rules.
using DuneGlider.World;
using NUnit.Framework;

namespace DuneGlider.Tests
{
    public class ArtRulesTests
    {
        static readonly string[] Mats = { "M_CityWood", "M_CityPlasterA", "M_HouseSmall", "M_Sora_Cloth", "M_Sora" };

        [Test]
        public void SharedSetMeshGetsItsSetMaterial()
        {
            Assert.AreEqual("M_CityWood", ArtRules.PickMaterial(Mats, "HouseSmall", "CityWood_HouseSmall_LOD0"));
            Assert.AreEqual("M_CityPlasterA", ArtRules.PickMaterial(Mats, "HouseSmall", "CityPlasterA_HouseSmall_LOD2"));
        }

        [Test]
        public void MissingSharedMaterialIsNotReplacedByTheModelMaterial()
        {
            Assert.IsNull(ArtRules.PickMaterial(Mats, "HouseSmall", "CityCloth_HouseSmall_LOD0"));
        }

        [Test]
        public void OldMeshKeepsOldRule()
        {
            Assert.AreEqual("M_HouseSmall", ArtRules.PickMaterial(Mats, "HouseSmall", "HouseSmall_LOD0"));
            Assert.AreEqual("M_Sora_Cloth", ArtRules.PickMaterial(Mats, "Sora_full", "Sora_Cloth_LOD1"));
        }

        [Test]
        public void SharedPivotSitsOnGroundOldModelSitsOnLowestPoint()
        {
            Assert.AreEqual(10f, ArtRules.RootY(true, 10f, -0.5f, 0.02f), 0.0001f);
            Assert.AreEqual(10.52f, ArtRules.RootY(false, 10f, -0.5f, 0.02f), 0.0001f);
        }

        [Test]
        public void OnlyLoopingClipsLoop()
        {
            Assert.IsTrue(ArtRules.IsLoopClip("Worm_Idle_Loop"));
            Assert.IsTrue(ArtRules.IsLoopClip("Armature|Walk"));
            Assert.IsFalse(ArtRules.IsLoopClip("Armature|Strike"));
            Assert.IsFalse(ArtRules.IsLoopClip("RunAway"));
        }

        [Test]
        public void VariantsAreFixedAndAllUsed()
        {
            var seen = new System.Collections.Generic.HashSet<int>();
            for (int i = 0; i < 30; i++)
            {
                int v = ArtRules.VariantIndex(i, 3);
                Assert.That(v, Is.InRange(0, 2));
                Assert.AreEqual(v, ArtRules.VariantIndex(i, 3));
                seen.Add(v);
            }
            Assert.AreEqual(3, seen.Count);
            Assert.AreEqual(0, ArtRules.VariantIndex(7, 1));
        }

        [Test]
        public void ColliderAndCreaturePaths()
        {
            Assert.AreEqual("a/fbx/Rock_Collider.fbx", ArtRules.ColliderPath("a/fbx/Rock.fbx"));
            Assert.IsTrue(ArtRules.IsCreatureOrFx("Assets/Art/ArtV3/creature_worm/fbx/Sandworm.fbx"));
            Assert.IsFalse(ArtRules.IsCreatureOrFx("Assets/Art/ArtV3/env_city/fbx/HouseSmall.fbx"));
        }
    }
}
