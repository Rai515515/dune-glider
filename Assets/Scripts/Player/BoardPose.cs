// Board pose: lean/crouch Sora on the visual root while sliding (on top of body animation),
// show the board only while sliding, keep it flat on the sand (tilted with slope and lean) and stand Sora on it.
using UnityEngine;

namespace DuneGlider.Player
{
    [DefaultExecutionOrder(20)]
    public class BoardPose : MonoBehaviour
    {
        public Transform visual;
        public Transform board;
        public float rideDrop = 0.14f;       // m the hips lower while riding (knees always a little bent)
        public float crouchDrop = 0.22f;     // m the hips lower more at full crouch
        public float stanceYaw = 70f;        // degrees the visual turns sideways on the board
        public float footToBoard = 0.10f;    // m from ankle bone to the sole / board top
        public float bodyLeanScale = 1f;     // how much of the lean tilts the body (less when riding clips already lean)
        public float boardThickness = 0.04f; // m from the board base (origin) to its top face

        // T60: standing clip + BoardStance (planted feet, bent knees, arms out). The old crouch had one foot in the air.
        public const string StanceClip = "Idle_Loop";
        public static readonly string[] StanceCandidates =
        {
            "Idle_Loop (UAL1) - CHOSEN: standing clip, BoardStance plants both feet on the board and bends the knees.",
            "Crouch_Idle_Loop (UAL1) - rejected: squat with one heel in the air, body floated above the board.",
            "Crouch_Fwd_Loop (UAL1) - rejected: crouch walking cycle, legs alternate as if stepping, not a board stance.",
            "NinjaJump_Idle_Loop (UAL2) - rejected: crouched action idle, less symmetric/balanced than Crouch_Idle_Loop."
        };

        // Photo-tour override: BoardPose is disabled in the tour, so the slide sequence enables it briefly.
        public bool manualOverride;
        public bool manualSliding;
        public float manualCrouch;
        public float manualLean;

        public float Crouch01 => manualOverride ? manualCrouch : (slide != null ? slide.Crouch01 : 0f);
        public float LeanDegrees => manualOverride ? manualLean : (slide != null ? slide.LeanDegrees : 0f);
        public bool IsSlidingNow => manualOverride ? manualSliding : (slide != null && slide.IsSliding);

        SlideController slide;
        Animator animator;
        BoardStance rig;
        Vector3 groundPoint;
        bool grounded;
        Vector3 basePosition;
        Quaternion baseRotation;
        float stance;
        readonly RaycastHit[] hits = new RaycastHit[8];

        void Awake()
        {
            slide = GetComponent<SlideController>();
            animator = GetComponentInChildren<Animator>(true);
        }

        void Start()
        {
            if (visual == null) return;
            basePosition = visual.localPosition;
            baseRotation = visual.localRotation;
            if (animator == null) animator = visual.GetComponentInChildren<Animator>(true);
        }

        void LateUpdate()
        {
            if (visual == null) return;
            bool sliding = IsSlidingNow;
            float crouch = Crouch01;
            float lean = LeanDegrees;

            float speed = manualOverride ? 100f : 6f;
            stance = Mathf.MoveTowards(stance, sliding ? 1f : 0f, speed * Time.deltaTime);
            // Riding clips from Duet (bodyLeanScale below 1) already bend the knees and hold the arms.
            bool ownStance = bodyLeanScale >= 0.99f;
            float drop = ownStance ? stance * (rideDrop + crouch * crouchDrop) : crouch * crouchDrop;
            visual.localPosition = basePosition + Vector3.down * drop;
            visual.localRotation = baseRotation
                * Quaternion.Euler(0f, stance * stanceYaw, 0f)
                * Quaternion.Euler(0f, 0f, -lean * bodyLeanScale);

            if (board != null)
            {
                if (board.gameObject.activeSelf != sliding) board.gameObject.SetActive(sliding);
                Quaternion roll = Quaternion.AngleAxis(-Flip, transform.right);   // T74: backflip around her middle
                if (Mathf.Abs(Flip) > 0.01f)
                {
                    visual.position = transform.position + roll * (visual.position - transform.position);
                    visual.rotation = roll * visual.rotation;
                }
                if (sliding && ownStance) StandOnBoard(lean, crouch, roll);
                else if (sliding) RideClip(lean, roll);
            }
        }

        // T74: Duet's riding clips move the body; the board lies on the sand and both feet are planted on it.
        void RideClip(float lean, Quaternion roll)
        {
            if (rig == null) rig = new BoardStance(animator);
            if (!rig.Ready) { PlaceBoardUnderFeet(lean); return; }
            Quaternion rot = BoardOnSand(lean, roll);
            rig.PlantOnly(board.position + rot * Vector3.up * boardThickness, rot, roll * transform.rotation, footToBoard, stance);
        }

        // Puts the board on the sand (or under the feet in the air) and returns how it is turned.
        Quaternion BoardOnSand(float lean, Quaternion roll)
        {
            Vector3 feet = transform.position + Vector3.down;       // capsule middle to feet
            Vector3 normal = GroundNormal();
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, normal);
            if (forward.sqrMagnitude < 0.0001f) forward = transform.forward;
            Quaternion rot = Quaternion.LookRotation(forward.normalized, normal) * Quaternion.Euler(0f, 0f, -lean);
            Vector3 spot = grounded && Mathf.Abs(groundPoint.y - feet.y) < 0.35f ? groundPoint : feet;
            spot = transform.position + roll * (spot + rot * Vector3.up * 0.02f - transform.position);
            rot = roll * rot;
            board.SetPositionAndRotation(spot, rot);
            return rot;
        }

        // T60: the board lies on the sand (or under the feet in the air) and the body is posed to stand on it.
        float Flip => !manualOverride && slide != null && slide.IsSliding ? slide.FlipDegrees : 0f;

        void StandOnBoard(float lean, float crouch, Quaternion roll)
        {
            Quaternion rot = BoardOnSand(lean, roll);
            if (rig == null) rig = new BoardStance(animator);
            Quaternion body = roll * transform.rotation * Quaternion.Euler(0f, stance * stanceYaw, 0f)
                                                 * Quaternion.Euler(0f, 0f, -lean * bodyLeanScale);
            rig.Apply(body, board.position + rot * Vector3.up * boardThickness, rot, transform.forward,
                footToBoard, stanceYaw, crouch, lean, stance);
        }

        // Follow Sora's actual foot bones so the board stays under the feet at any crouch/pose height.
        void PlaceBoardUnderFeet(float lean)
        {
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
            Vector3 topCenter;
            Transform lf = animator != null ? animator.GetBoneTransform(HumanBodyBones.LeftFoot) : null;
            Transform rf = animator != null ? animator.GetBoneTransform(HumanBodyBones.RightFoot) : null;
            if (lf != null && rf != null)
            {
                Vector3 l = lf.position, r = rf.position;
                topCenter = (l + r) * 0.5f;
                topCenter.y = Mathf.Min(l.y, r.y) - footToBoard;
            }
            else
            {
                Transform hips = animator != null ? animator.GetBoneTransform(HumanBodyBones.Hips) : null;
                if (hips != null) topCenter = new Vector3(hips.position.x, hips.position.y - 1.05f, hips.position.z);
                else topCenter = transform.position + Vector3.down * 1f; // capsule middle to feet
            }

            Vector3 normal = GroundNormal();
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, normal);
            if (forward.sqrMagnitude < 0.0001f) forward = transform.forward;
            forward.Normalize();
            Quaternion align = Quaternion.LookRotation(forward, normal);
            Quaternion rot = align * Quaternion.Euler(0f, 0f, -lean);
            Vector3 up = rot * Vector3.up;
            board.SetPositionAndRotation(topCenter - up * boardThickness, rot);
        }

        Vector3 GroundNormal()
        {
            Vector3 origin = transform.position + Vector3.up * 0.5f;
            int count = Physics.RaycastNonAlloc(origin, Vector3.down, hits, 4f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            Vector3 normal = Vector3.up;
            grounded = false;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].transform.root == transform.root) continue;
                if (hits[i].distance >= best) continue;
                best = hits[i].distance;
                normal = hits[i].normal;
                groundPoint = hits[i].point;
                grounded = true;
            }
            // T74: riding uses the smoothed sand, so the board does not twitch on every bump.
            return !manualOverride && slide != null && slide.IsSliding ? slide.GroundUp : normal;
        }

        public void ResetPose()
        {
            stance = 0f;
            if (visual != null)
            {
                visual.localPosition = basePosition;
                visual.localRotation = baseRotation;
            }
            if (board != null) board.gameObject.SetActive(false);
        }
    }
}
