// T52: living faces: random blinks, a moving mouth while this NPC talks, and NPC heads that
// turn gently toward Sora. Every face shape is optional; missing ones are skipped.
using DuneGlider.Player;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.Animation
{
    [DefaultExecutionOrder(40)]
    public class FaceLife : MonoBehaviour
    {
        public Animator animator;
        public bool lookAtPlayer;
        public float lookRange = 4f;      // m
        public float maxHeadYaw = 50f;    // degrees
        public float headTurnSpeed = 90f; // degrees per second

        SkinnedMeshRenderer face;
        int blinkL = -1, blinkR = -1, mouth = -1;
        float nextBlink, blinkTime = -1f, talkTime, yaw, phase;
        Transform head, player;

        void Start()
        {
            phase = CharacterAnimMath.RandomPhase(name);
            nextBlink = LifeMath.NextBlinkDelay(phase);
            foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                int found = Find(r.sharedMesh, "Blink_L");
                if (found < 0) continue;
                face = r;
                blinkL = found;
                blinkR = Find(r.sharedMesh, "Blink_R");
                mouth = Find(r.sharedMesh, "MouthOpen");
                break;
            }
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
            if (animator != null && animator.isHuman) head = animator.GetBoneTransform(HumanBodyBones.Head);
            var reader = FindAnyObjectByType<PlayerInputReader>();
            if (reader != null) player = reader.transform;
            Debug.Log("[Art2] face " + name + ": blink=" + (blinkL >= 0) +
                      (mouth >= 0 ? " using" : " missing") + " MouthOpen, head=" + (head != null));
        }

        // Blend shapes may be imported as "Blink_L" or "Something.Blink_L".
        static int Find(Mesh mesh, string shape)
        {
            if (mesh == null) return -1;
            for (int i = 0; i < mesh.blendShapeCount; i++)
            {
                string n = mesh.GetBlendShapeName(i);
                if (n == shape || n.EndsWith("." + shape, System.StringComparison.Ordinal)) return i;
            }
            return -1;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            if (face != null)
            {
                Blink(dt);
                Talk(dt);
            }
            if (lookAtPlayer && head != null && player != null) TurnHead(dt);
        }

        void Blink(float dt)
        {
            if (blinkTime < 0f)
            {
                nextBlink -= dt;
                if (nextBlink > 0f) return;
                blinkTime = 0f;
            }
            blinkTime += dt;
            float w = LifeMath.Blink01(blinkTime) * 100f;
            face.SetBlendShapeWeight(blinkL, w);
            if (blinkR >= 0) face.SetBlendShapeWeight(blinkR, w);
            if (blinkTime < LifeMath.BlinkSeconds) return;
            blinkTime = -1f;
            nextBlink = LifeMath.NextBlinkDelay(Random.value);
        }

        void Talk(float dt)
        {
            if (mouth < 0) return;
            bool talking = DialogueBox.IsOpen && DialogueBox.Owner == gameObject;
            talkTime = talking ? talkTime + dt : 0f;
            float target = talking ? LifeMath.Mouth01(talkTime, phase) * 70f : 0f;
            float now = face.GetBlendShapeWeight(mouth);
            face.SetBlendShapeWeight(mouth, Mathf.MoveTowards(now, target, 700f * dt));
        }

        // The animator resets the head every frame, so the turn is added on top of the body animation.
        void TurnHead(float dt)
        {
            float target = LifeMath.HeadYaw(transform.forward, player.position - transform.position,
                lookRange, maxHeadYaw);
            yaw = Mathf.MoveTowards(yaw, target, headTurnSpeed * dt);
            if (Mathf.Abs(yaw) > 0.1f) head.rotation = Quaternion.AngleAxis(yaw, Vector3.up) * head.rotation;
        }
    }
}
