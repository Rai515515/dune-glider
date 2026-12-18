// Small walk/run bob and simple arm/leg swing using humanoid bones when the model has them.
using UnityEngine;

namespace DuneGlider.Player
{
    [DefaultExecutionOrder(10)]
    public class SimpleWalkBob : MonoBehaviour
    {
        public Transform visual;
        public float bobHeight = 0.06f;       // m up/down while walking
        public float walkBobSpeed = 7f;       // radians per second
        public float runBobSpeed = 11f;       // radians per second
        public float swingDegrees = 25f;      // arm/leg swing at full stride

        PlayerMotor motor;
        SlideController slide;
        Animator animator;
        Transform leftArm, rightArm, leftLeg, rightLeg;
        Quaternion leftArmBase, rightArmBase, leftLegBase, rightLegBase;
        float phase;

        // BoardPose reads this and moves the visual child; this script only computes it.
        public float BobOffset { get; private set; }

        void Start()
        {
            motor = GetComponent<PlayerMotor>();
            slide = GetComponent<SlideController>();
            if (visual == null) return;

            animator = visual.GetComponentInChildren<Animator>();
            if (animator != null && animator.isHuman)
            {
                leftArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
                rightArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
                leftLeg = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
                rightLeg = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
                if (leftArm != null) leftArmBase = leftArm.localRotation;
                if (rightArm != null) rightArmBase = rightArm.localRotation;
                if (leftLeg != null) leftLegBase = leftLeg.localRotation;
                if (rightLeg != null) rightLegBase = rightLeg.localRotation;
            }
        }

        void LateUpdate()
        {
            if (visual == null || motor == null || slide == null) return;

            bool walking = !slide.IsSliding && motor.IsGrounded && motor.CurrentSpeed > 0.2f;
            if (walking)
            {
                float t = Mathf.InverseLerp(motor.walkSpeed, motor.runSpeed, motor.CurrentSpeed);
                phase += Time.deltaTime * Mathf.Lerp(walkBobSpeed, runBobSpeed, t);
                BobOffset = Mathf.Sin(phase) * bobHeight;
            }
            else
            {
                BobOffset = Mathf.MoveTowards(BobOffset, 0f, bobHeight * 8f * Time.deltaTime);
            }

            Swing(leftArm, leftArmBase, -1f, walking);
            Swing(rightArm, rightArmBase, 1f, walking);
            Swing(leftLeg, leftLegBase, 1f, walking);
            Swing(rightLeg, rightLegBase, -1f, walking);
        }

        void Swing(Transform bone, Quaternion baseRotation, float sign, bool walking)
        {
            if (bone == null) return;
            float angle = walking ? Mathf.Sin(phase) * swingDegrees * sign : 0f;
            bone.localRotation = baseRotation * Quaternion.Euler(angle, 0f, 0f);
        }
    }
}
