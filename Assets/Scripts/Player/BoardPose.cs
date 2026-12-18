// Board pose: lean and crouch Sora while sliding, show the board only while sliding,
// and bend knees/hips when the model has a humanoid rig. All checks are null-safe.
using UnityEngine;

namespace DuneGlider.Player
{
    [DefaultExecutionOrder(20)]
    public class BoardPose : MonoBehaviour
    {
        public Transform visual;
        public Transform board;
        public float crouchDrop = 0.25f;   // m the visual lowers at full crouch
        public float hipBendDeg = 20f;     // thigh rotation at full crouch
        public float kneeBendDeg = 40f;    // shin rotation at full crouch

        SlideController slide;
        SimpleWalkBob bob;
        Animator animator;
        Vector3 basePosition;
        Quaternion baseRotation;
        Transform leftUpperLeg, rightUpperLeg, leftLowerLeg, rightLowerLeg;
        Quaternion leftUpperBase, rightUpperBase, leftLowerBase, rightLowerBase;
        bool bonesBent;

        void Start()
        {
            slide = GetComponent<SlideController>();
            bob = GetComponent<SimpleWalkBob>();
            if (visual == null) return;

            basePosition = visual.localPosition;
            baseRotation = visual.localRotation;
            animator = visual.GetComponentInChildren<Animator>();
            if (animator != null && animator.isHuman)
            {
                leftUpperLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
                rightUpperLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
                leftLowerLeg = animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
                rightLowerLeg = animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
                if (leftUpperLeg != null) leftUpperBase = leftUpperLeg.localRotation;
                if (rightUpperLeg != null) rightUpperBase = rightUpperLeg.localRotation;
                if (leftLowerLeg != null) leftLowerBase = leftLowerLeg.localRotation;
                if (rightLowerLeg != null) rightLowerBase = rightLowerLeg.localRotation;
            }
        }

        void LateUpdate()
        {
            if (slide == null || visual == null) return;

            float crouch = slide.Crouch01;
            float bobY = bob != null ? bob.BobOffset : 0f;
            visual.localPosition = basePosition + new Vector3(0f, bobY - crouch * crouchDrop, 0f);
            visual.localRotation = baseRotation * Quaternion.Euler(0f, 0f, -slide.LeanDegrees);

            if (board != null)
            {
                bool show = slide.IsSliding;
                if (board.gameObject.activeSelf != show) board.gameObject.SetActive(show);
            }

            Bend(crouch);
        }

        void Bend(float crouch)
        {
            if (leftUpperLeg == null && rightUpperLeg == null &&
                leftLowerLeg == null && rightLowerLeg == null) return;

            if (crouch > 0.001f)
            {
                bonesBent = true;
                if (leftUpperLeg != null)
                    leftUpperLeg.localRotation = leftUpperBase * Quaternion.Euler(-hipBendDeg * crouch, 0f, 0f);
                if (rightUpperLeg != null)
                    rightUpperLeg.localRotation = rightUpperBase * Quaternion.Euler(-hipBendDeg * crouch, 0f, 0f);
                if (leftLowerLeg != null)
                    leftLowerLeg.localRotation = leftLowerBase * Quaternion.Euler(kneeBendDeg * crouch, 0f, 0f);
                if (rightLowerLeg != null)
                    rightLowerLeg.localRotation = rightLowerBase * Quaternion.Euler(kneeBendDeg * crouch, 0f, 0f);
            }
            else if (bonesBent)
            {
                bonesBent = false;
                if (leftUpperLeg != null) leftUpperLeg.localRotation = leftUpperBase;
                if (rightUpperLeg != null) rightUpperLeg.localRotation = rightUpperBase;
                if (leftLowerLeg != null) leftLowerLeg.localRotation = leftLowerBase;
                if (rightLowerLeg != null) rightLowerLeg.localRotation = rightLowerBase;
            }
        }
    }
}
