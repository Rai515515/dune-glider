// P2: hair can carry its own Blink_L; the face behind it must still blink.
using System.Reflection;
using DuneGlider.Animation;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class FaceLifeTests
    {
        static void Part(Transform parent, string name)
        {
            var mesh = new Mesh { vertices = new[] { Vector3.zero, Vector3.right, Vector3.up }, triangles = new[] { 0, 1, 2 } };
            var delta = new Vector3[3];
            mesh.AddBlendShapeFrame("Blink_L", 100f, delta, null, null);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<SkinnedMeshRenderer>().sharedMesh = mesh;
        }

        [Test]
        public void EveryMeshWithTheShapeIsDriven()
        {
            var root = new GameObject("Person");
            Part(root.transform, "Person_Hair_LOD0");
            Part(root.transform, "Person_Skin_LOD0");
            var life = root.AddComponent<FaceLife>();
            typeof(FaceLife).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(life, null);
            Assert.AreEqual(2, life.BlinkShapes);
            Object.DestroyImmediate(root);
        }
    }
}
