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
        static readonly int GaitId = Animator.StringToHash("Gait");
        bool wasTalking;
        int gait;

        void Start()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
            if (animator == null)
            {
                Debug.LogWarning("[Anim] NPC " + name + ": no Animator found");
                return;
            }
            // T52: cloth and face life (both do nothing when the model has no such bones or shapes).
            if (GetComponent<SwingBones>() == null) gameObject.AddComponent<SwingBones>();
            if (GetComponent<FaceLife>() == null)
            {
                var life = gameObject.AddComponent<FaceLife>();
                life.animator = animator;
                life.lookAtPlayer = true;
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

        // T84: 0 = stands, 1 = walks, 2 = runs (PaceMath).
        public void Move(int newGait)
        {
            if (animator == null || newGait == gait) return;
            gait = newGait;
            animator.SetInteger(GaitId, gait);
        }

        // A person who was hidden starts again from the beginning.
        void OnDisable() { gait = 0; wasTalking = false; }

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
