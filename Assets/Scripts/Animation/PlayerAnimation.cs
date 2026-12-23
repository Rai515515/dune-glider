// T42: drives Sora's generated Animator from real move speed, jump/fall, slide state and dialogue.
using DuneGlider.Player;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.Animation
{
    [DefaultExecutionOrder(5)]
    public class PlayerAnimation : MonoBehaviour
    {
        public Animator animator;
        public PlayerMotor motor;
        public SlideController slide;

        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int AirborneId = Animator.StringToHash("Airborne");
        static readonly int VerticalId = Animator.StringToHash("VerticalSpeed");
        static readonly int SlidingId = Animator.StringToHash("Sliding");
        static readonly int LeanId = Animator.StringToHash("Lean");
        static readonly int BoardSpeedId = Animator.StringToHash("BoardSpeed");
        static readonly int BoardAirId = Animator.StringToHash("BoardAir");

        void Awake()
        {
            if (motor == null) motor = GetComponent<PlayerMotor>();
            if (slide == null) slide = GetComponent<SlideController>();
        }

        void Start()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
            if (animator == null)
            {
                Debug.LogWarning("[Anim] Sora: no Animator found");
                return;
            }
            // T52: cloth and face life on Sora's body.
            var body = animator.gameObject;
            if (body.GetComponent<SwingBones>() == null) body.AddComponent<SwingBones>();
            if (body.GetComponent<FaceLife>() == null) body.AddComponent<FaceLife>().animator = animator;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            bool ok = animator.runtimeAnimatorController != null && animator.avatar != null;
            Debug.Log("[Anim] Sora controller=" +
                      (animator.runtimeAnimatorController != null ? animator.runtimeAnimatorController.name : "NONE") +
                      " avatar=" + (animator.avatar != null) + " human=" + animator.isHuman + " ok=" + ok);
        }

        void Update()
        {
            if (animator == null || motor == null || slide == null) return;
            bool dialogue = DialogueBox.IsOpen;
            bool sliding = !dialogue && slide.IsSliding;
            bool airborne = !dialogue && !sliding && !motor.IsGrounded;
            float speed = dialogue ? 0f : motor.CurrentSpeed;
            if (sliding) speed = slide.SlideSpeed;
            animator.SetFloat(SpeedId, CharacterAnimMath.Speed01(speed, motor.walkSpeed, motor.runSpeed));
            animator.SetBool(SlidingId, sliding);
            // T55: used by the riding clips (no effect with the old crouch).
            float lean = sliding ? Mathf.Clamp(slide.LeanDegrees / 25f, -1f, 1f) : 0f;
            animator.SetFloat(LeanId, lean, 0.12f, Time.deltaTime);
            animator.SetFloat(BoardSpeedId, sliding ? Mathf.Clamp01(slide.SlideSpeed / slide.maxSpeed) : 0f, 0.2f, Time.deltaTime);
            animator.SetBool(BoardAirId, sliding && slide.InAir);
            animator.SetBool(AirborneId, airborne);
            animator.SetFloat(VerticalId, dialogue ? 0f : motor.Velocity.y);
        }
    }
}
