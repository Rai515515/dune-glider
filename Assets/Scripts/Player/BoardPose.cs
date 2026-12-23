// Board pose: lean/crouch Sora on the visual root while sliding (on top of body animation),
// show the board only while sliding, and keep the board under Sora's feet, tilted with the slope and lean.
using UnityEngine;

namespace DuneGlider.Player
{
    [DefaultExecutionOrder(20)]
    public class BoardPose : MonoBehaviour
    {
        public Transform visual;
        public Transform board;
        public float crouchDrop = 0.25f;     // m the visual lowers at full crouch
        public float stanceYaw = 70f;        // degrees the visual turns sideways on the board
        public float footToBoard = 0.10f;    // m from ankle bone to the sole / board top
        public float bodyLeanScale = 1f;     // how much of the lean tilts the body (less when riding clips already lean)
        public float boardThickness = 0.04f; // m from the board base (origin) to its top face

        // T43 item 5: chosen stance clip + the 3 candidates listed in the photo-tour report.
        public const string StanceClip = "Crouch_Idle_Loop";
        public static readonly string[] StanceCandidates =
        {
            "Crouch_Idle_Loop (UAL1) - CHOSEN: low balanced crouch, feet apart and knees bent; turned ~70 deg sideways on the board.",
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
            visual.localPosition = basePosition + Vector3.down * (crouch * crouchDrop);
            visual.localRotation = baseRotation
                * Quaternion.Euler(0f, stance * stanceYaw, 0f)
                * Quaternion.Euler(0f, 0f, -lean * bodyLeanScale);

            if (board != null)
            {
                if (board.gameObject.activeSelf != sliding) board.gameObject.SetActive(sliding);
                if (sliding) PlaceBoardUnderFeet(lean);
            }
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
            for (int i = 0; i < count; i++)
            {
                if (hits[i].transform.root == transform.root) continue;
                if (hits[i].distance >= best) continue;
                best = hits[i].distance;
                normal = hits[i].normal;
            }
            return normal;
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
