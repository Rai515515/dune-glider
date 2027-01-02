// P5: changing rooms changes the camera, never whether the cloth exists.
using DuneGlider.CameraRig;
using NUnit.Framework;
using UnityEngine;

namespace DuneGlider.Tests
{
    public class RoofCameraMathTests
    {
        [Test]
        public void LowRoofLowersThePivotButHighRoofDoesNotRaiseIt()
        {
            Assert.AreEqual(1.65f, RoofCameraMath.SafePivot(2f, 2f, 0.30f), 0.0001f);
            Assert.AreEqual(2f, RoofCameraMath.SafePivot(2f, 5f, 0.30f));
            Assert.AreEqual(1.30f, RoofCameraMath.SafePivot(2f, 2f, 0.30f, -0.5f), 0.0001f);
        }

        [Test]
        public void PitchCannotLiftCameraAboveRoofClearance()
        {
            float pitch = RoofCameraMath.SafePitch(70f, 2.8f, 0.12f);
            Assert.LessOrEqual(Mathf.Sin(pitch * Mathf.Deg2Rad) * 2.8f, 0.1201f);
            Assert.AreEqual(0f, RoofCameraMath.SafePitch(45f, 2.8f, -0.1f));
            Assert.AreEqual(-8f, RoofCameraMath.SafePitch(-8f, 2.8f, 0.1f));
        }

        [Test]
        public void VeryCloseClothNeverForcesCameraPastTheHit()
        {
            Assert.AreEqual(0f, RoofCameraMath.SafeReach(2.8f, 0.1f, 0.3f));
            Assert.AreEqual(0.1f, RoofCameraMath.SafeReach(2.8f, 0.4f, 0.3f), 0.0001f);
            Assert.AreEqual(2.8f, RoofCameraMath.SafeReach(2.8f, 8f, 0.3f));
        }

        [Test]
        public void CameraEntersCompactViewQuicklyButWidensGradually()
        {
            Assert.AreEqual(1f, RoofCameraMath.Blend(0f, true, 0.125f));
            Assert.AreEqual(0.75f, RoofCameraMath.Blend(1f, false, 0.1f));
            Assert.AreEqual(0f, RoofCameraMath.Blend(1f, false, 0.4f));
        }
    }
}
