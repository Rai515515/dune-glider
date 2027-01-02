// P5: blocked close-ups use the other shoulder; narration stops the old speaker.
using System.Reflection;
using DuneGlider.UI;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class DialogueShotTests
    {
        readonly Vector3 head = new Vector3(1000f, 1000f, 1000f);
        readonly RaycastHit[] hits = new RaycastHit[16];
        readonly Collider[] overlaps = new Collider[16];

        [Test]
        public void ClearShotKeepsOriginalFraming()
        {
            Assert.IsTrue(DialogueShot.TryFind(head, Vector3.forward, null, hits, overlaps, out var place, out _));
            Assert.AreEqual(DialogueBox.ShotFrom(head, Vector3.forward, out _), place);
        }

        [Test]
        public void BlockedShoulderUsesOtherSide()
        {
            var wall = new GameObject("wall");
            try
            {
                wall.transform.position = DialogueBox.ShotFrom(head, Vector3.forward, out _);
                wall.AddComponent<BoxCollider>().size = Vector3.one * 0.2f;
                Physics.SyncTransforms();
                Assert.IsTrue(DialogueShot.TryFind(head, Vector3.forward, null, hits, overlaps, out var place, out _));
                Assert.Less(place.x, head.x);
            }
            finally { Object.DestroyImmediate(wall); }
        }

        [Test]
        public void OtherObjectsUnderActorsParentStillObstructTheShot()
        {
            var group = new GameObject("group");
            try
            {
                var actor = new GameObject("actor");
                actor.transform.SetParent(group.transform);
                actor.transform.position = head;
                actor.AddComponent<BoxCollider>(); // ignored speaker body
                var wall = new GameObject("wall");
                wall.transform.SetParent(group.transform);
                wall.transform.position = head + Vector3.forward * 0.6f;
                wall.AddComponent<BoxCollider>().size = new Vector3(4f, 4f, 0.2f);
                Physics.SyncTransforms();
                Assert.IsFalse(DialogueShot.TryFind(head, Vector3.forward, actor.transform, hits, overlaps, out _, out _));
            }
            finally { Object.DestroyImmediate(group); }
        }

        [Test]
        public void WallAcrossAllCandidatesDoesNotForceACloseUp()
        {
            var wall = new GameObject("wall");
            try
            {
                wall.transform.position = head + Vector3.forward * 0.6f;
                wall.AddComponent<BoxCollider>().size = new Vector3(4f, 4f, 0.2f);
                Physics.SyncTransforms();
                Assert.IsFalse(DialogueShot.TryFind(head, Vector3.forward, null, hits, overlaps, out _, out _));
            }
            finally { Object.DestroyImmediate(wall); }
        }

        [Test]
        public void NarrationClearsPreviousActorAndHead()
        {
            var go = new GameObject("narration test");
            try
            {
                var box = go.AddComponent<DialogueBox>();
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
                var type = typeof(DialogueBox);
                type.GetField("lines", flags).SetValue(box, new[] { "|The wind rises." });
                type.GetField("focus", flags).SetValue(box, go);
                type.GetField("head", flags).SetValue(box, go.transform);
                type.GetMethod("Speak", flags).Invoke(box, null);
                Assert.IsNull(type.GetField("focus", flags).GetValue(box));
                Assert.IsNull(type.GetField("head", flags).GetValue(box));
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
