// T42: drives an NPC's generated Animator: random idle start phase, talking gesture while its dialogue is open.
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.Animation
{
    public class NpcAnimator : MonoBehaviour
    {
        public Animator animator;
        public string speaker = "";
        public bool isGuard;

        static readonly int TalkingId = Animator.StringToHash("Talking");
        static readonly int IdleStateId = Animator.StringToHash("Idle");
        bool wasTalking;

        void Start()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
            if (animator == null)
            {
                Debug.LogWarning("[Anim] NPC " + name + ": no Animator found");
                return;
            }
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            string key = string.IsNullOrEmpty(speaker) ? name : speaker + "#" + name;
            float phase = CharacterAnimMath.RandomPhase(key);
            animator.SetBool(TalkingId, false);
            animator.Play(IdleStateId, 0, phase);
            bool ok = animator.runtimeAnimatorController != null && animator.avatar != null;
            Debug.Log("[Anim] NPC " + name + " controller=" +
                      (animator.runtimeAnimatorController != null ? animator.runtimeAnimatorController.name : "NONE") +
                      " avatar=" + (animator.avatar != null) + " human=" + animator.isHuman +
                      " guard=" + isGuard + " startPhase=" + phase.ToString("0.000") + " ok=" + ok);
        }

        void Update()
        {
            if (animator == null) return;
            bool talking = DialogueBox.IsOpen && DialogueBox.Owner == gameObject;
            if (talking != wasTalking)
            {
                wasTalking = talking;
                animator.SetBool(TalkingId, talking);
            }
        }
    }
}
