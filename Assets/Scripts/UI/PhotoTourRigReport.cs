// T47: reports movement/camera feel settings and measures the board under Sora's feet in sequences.
using DuneGlider.Animation;
using DuneGlider.CameraRig;
using DuneGlider.Player;
using UnityEngine;

namespace DuneGlider.UI
{
    public static class PhotoTourRigReport
    {
        public const float MaxBoardGap = 0.05f;

        // Distance between expected board top (under the lower ankle) and the actual board top.
        public static float BoardGap(Animator animator, GameObject board, out bool active)
        {
            active = board != null && board.activeInHierarchy;
            if (animator == null || board == null) return 999f;
            Transform lf = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            Transform rf = animator.GetBoneTransform(HumanBodyBones.RightFoot);
            if (lf == null || rf == null) return 999f;
            Vector3 l = lf.position, r = rf.position;
            Vector3 expected = new Vector3((l.x + r.x) * 0.5f, Mathf.Min(l.y, r.y) - 0.10f, (l.z + r.z) * 0.5f);
            Vector3 actual = board.transform.position + board.transform.up * 0.04f;
            return Vector3.Distance(expected, actual);
        }

        public static void RigReport(PlayerMotor motor, ThirdPersonCamera camera, System.Collections.Generic.List<string> lines)
        {
            if (motor == null || camera == null) { lines.Add("T47 rig: MISSING"); return; }
            float walkScale = CharacterAnimMath.PlaybackScale(motor.walkSpeed, CharacterAnimMath.WalkClipSpeed);
            float mid = (motor.walkSpeed + motor.runSpeed) * 0.5f;
            float jogScale = CharacterAnimMath.PlaybackScale(mid, CharacterAnimMath.JogClipSpeed);
            float runScale = CharacterAnimMath.PlaybackScale(motor.runSpeed, CharacterAnimMath.SprintClipSpeed);
            lines.Add("T47 movement: accel=" + motor.acceleration.ToString("0.0") + "m/s2 decel=" +
                      motor.deceleration.ToString("0.0") + "m/s2 turn=" + motor.turnSpeed.ToString("0") +
                      "deg/s walk=" + motor.walkSpeed.ToString("0.0") + " run=" + motor.runSpeed.ToString("0.0") + "m/s");
            lines.Add("T47 anim match: walk clip " + CharacterAnimMath.WalkClipSpeed.ToString("0.00") + "m/s x" +
                      walkScale.ToString("0.00") + "; jog clip " + CharacterAnimMath.JogClipSpeed.ToString("0.00") +
                      "m/s x" + jogScale.ToString("0.00") + "; sprint clip " +
                      CharacterAnimMath.SprintClipSpeed.ToString("0.00") + "m/s x" + runScale.ToString("0.00"));
            lines.Add("T47 camera: followSmooth=" + camera.rideFollowSeconds.ToString("0.0") + " fov=" +
                      camera.baseFov.ToString("0.0") + "->" + camera.maxFov.ToString("0.0") + " fullSpeed=" +
                      camera.fovFullSpeed.ToString("0.0") + "m/s smooth=" + camera.lookHoldSeconds.ToString("0.0"));
        }
    }
}
