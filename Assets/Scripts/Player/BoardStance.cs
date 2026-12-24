// T60: puts Sora in a real riding stance on top of a plain standing clip: both feet planted on the
// board, knees bent, chest slightly forward, arms out for balance, eyes toward where she is going.
using UnityEngine;

namespace DuneGlider.Player
{
    public class BoardStance
    {
        public float footSpacing = 0.29f;   // m from the board middle to each foot
        public float toeOut = 12f;          // degrees each foot turns outward

        readonly Animator animator;
        readonly Transform hips, spine, chest, neck, head;
        readonly Transform[] thigh = new Transform[2], shin = new Transform[2], foot = new Transform[2];
        readonly Transform[] arm = new Transform[2], fore = new Transform[2], hand = new Transform[2];

        public bool Ready { get; }

        public BoardStance(Animator source)
        {
            animator = source;
            if (animator == null || !animator.isHuman) return;
            hips = Bone(HumanBodyBones.Hips);
            spine = Bone(HumanBodyBones.Spine);
            chest = Bone(HumanBodyBones.Chest);
            neck = Bone(HumanBodyBones.Neck);
            head = Bone(HumanBodyBones.Head);
            thigh[0] = Bone(HumanBodyBones.LeftUpperLeg); thigh[1] = Bone(HumanBodyBones.RightUpperLeg);
            shin[0] = Bone(HumanBodyBones.LeftLowerLeg); shin[1] = Bone(HumanBodyBones.RightLowerLeg);
            foot[0] = Bone(HumanBodyBones.LeftFoot); foot[1] = Bone(HumanBodyBones.RightFoot);
            arm[0] = Bone(HumanBodyBones.LeftUpperArm); arm[1] = Bone(HumanBodyBones.RightUpperArm);
            fore[0] = Bone(HumanBodyBones.LeftLowerArm); fore[1] = Bone(HumanBodyBones.RightLowerArm);
            hand[0] = Bone(HumanBodyBones.LeftHand); hand[1] = Bone(HumanBodyBones.RightHand);
            Ready = hips != null && spine != null && head != null && thigh[0] != null && thigh[1] != null &&
                    shin[0] != null && shin[1] != null && foot[0] != null && foot[1] != null &&
                    arm[0] != null && arm[1] != null && fore[0] != null && fore[1] != null &&
                    hand[0] != null && hand[1] != null;
        }

        Transform Bone(HumanBodyBones bone)
        {
            return animator.GetBoneTransform(bone);
        }

        // body = the way the body faces (sideways on the board); boardTop = middle of the board's upper side.
        // weight 0..1 fades the stance in, crouch 0..1 bends more, lean is in degrees (right is plus).
        public void Apply(Quaternion body, Vector3 boardTop, Quaternion board, Vector3 travel, float ankle,
            float stanceYaw, float crouch, float lean, float weight)
        {
            if (!Ready || weight <= 0.001f) return;
            Vector3 right = body * Vector3.right, forward = body * Vector3.forward, up = body * Vector3.up;

            Bend(spine, Quaternion.AngleAxis((10f + 16f * crouch) * weight, right));
            if (chest != null) Bend(chest, Quaternion.AngleAxis((4f + 8f * crouch) * weight, right));

            // Look along the ride: undo the forward bend, then turn the neck and head toward the travel direction.
            Vector3 flatFacing = Vector3.ProjectOnPlane(forward, Vector3.up);
            float turn = Mathf.Clamp(Vector3.SignedAngle(flatFacing, Vector3.ProjectOnPlane(travel, Vector3.up), Vector3.up), -65f, 65f);
            Quaternion look = Quaternion.AngleAxis(turn * 0.5f * weight, Vector3.up) *
                              Quaternion.AngleAxis(-(6f + 11f * crouch) * weight, right);
            if (neck != null) Bend(neck, look);
            Bend(head, look);

            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;                       // left foot rides in front
                float tilt = lean * 0.012f * side;                    // arms tip against the lean like a tightrope walker
                Aim(arm[i], fore[i], right * (side * 0.85f) + up * (-0.62f + tilt) + forward * 0.18f, 0.9f * weight);
                Aim(fore[i], hand[i], right * (side * 0.8f) + up * (-0.12f + tilt) + forward * 0.5f, 0.85f * weight);

                Quaternion animated = foot[i].rotation;
                Quaternion flat = board * Quaternion.Euler(0f, stanceYaw + toeOut * side, 0f);
                Quaternion planted = flat * Quaternion.Inverse(body) * animated;
                Vector3 spot = boardTop + board * new Vector3(0f, ankle, -side * footSpacing);
                Plant(i, Vector3.Lerp(foot[i].position, spot, weight), forward + right * (side * 0.45f));
                foot[i].rotation = Quaternion.Slerp(animated, planted, weight);
            }
        }

        // T74: keeps the clip's body, but puts both feet on the (tilted) board. upright = Sora's own turn.
        public void PlantOnly(Vector3 boardTop, Quaternion board, Quaternion upright, float ankle, float weight)
        {
            if (!Ready || weight <= 0.001f) return;
            Quaternion tilt = board * Quaternion.Inverse(upright);
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;                       // left foot rides in front
                Quaternion animated = foot[i].rotation;
                Vector3 spot = boardTop + board * new Vector3(0f, ankle, -side * 0.25f);
                Vector3 pole = shin[i].position - (thigh[i].position + foot[i].position) * 0.5f;
                Plant(i, Vector3.Lerp(foot[i].position, spot, weight), pole);
                foot[i].rotation = Quaternion.Slerp(animated, tilt * animated, weight);
            }
        }

        void Plant(int i, Vector3 target, Vector3 pole)
        {
            float upper = Vector3.Distance(thigh[i].position, shin[i].position);
            float lower = Vector3.Distance(shin[i].position, foot[i].position);
            Vector3 root = thigh[i].position;
            Vector3 end = LegMath.End(root, target, upper, lower);
            Vector3 knee = LegMath.Joint(root, target, upper, lower, pole);
            Bend(thigh[i], Quaternion.FromToRotation(shin[i].position - root, knee - root));
            Bend(shin[i], Quaternion.FromToRotation(foot[i].position - shin[i].position, end - shin[i].position));
        }

        static void Aim(Transform bone, Transform child, Vector3 direction, float amount)
        {
            Quaternion full = Quaternion.FromToRotation(child.position - bone.position, direction);
            Bend(bone, Quaternion.Slerp(Quaternion.identity, full, amount));
        }

        static void Bend(Transform bone, Quaternion worldTurn)
        {
            bone.rotation = worldTurn * bone.rotation;
        }
    }
}
