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

        // Every mesh that has the shape: hair can carry an empty copy, so "the first one" may not be the face.
        struct Shape { public SkinnedMeshRenderer mesh; public int index; }
        readonly System.Collections.Generic.List<Shape> blinks = new System.Collections.Generic.List<Shape>();
        readonly System.Collections.Generic.List<Shape> mouths = new System.Collections.Generic.List<Shape>();
        float nextBlink, blinkTime = -1f, talkTime, yaw, phase;
        Transform head, player;

        public int BlinkShapes => blinks.Count;    // for the test

        void Start()
        {
            phase = CharacterAnimMath.RandomPhase(name);
            nextBlink = LifeMath.NextBlinkDelay(phase);
            foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                Add(blinks, r, "Blink_L");
                Add(blinks, r, "Blink_R");
                Add(mouths, r, "MouthOpen");
            }
            if (animator == null) animator = GetComponentInChildren<Animator>(true);
            if (animator != null && animator.isHuman) head = animator.GetBoneTransform(HumanBodyBones.Head);
            var reader = FindAnyObjectByType<PlayerInputReader>();
            if (reader != null) player = reader.transform;
            Debug.Log("[Art2] face " + name + ": blink=" + (blinks.Count > 0) +
                      (mouths.Count > 0 ? " using" : " missing") + " MouthOpen, head=" + (head != null));
        }

        static void Add(System.Collections.Generic.List<Shape> list, SkinnedMeshRenderer r, string shape)
        {
            int found = Find(r.sharedMesh, shape);
            if (found >= 0) list.Add(new Shape { mesh = r, index = found });
        }

        static void Set(System.Collections.Generic.List<Shape> list, float weight)
        {
            foreach (var s in list) s.mesh.SetBlendShapeWeight(s.index, weight);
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
            if (blinks.Count > 0) Blink(dt);
            if (mouths.Count > 0) Talk(dt);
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
            Set(blinks, w);
            if (blinkTime < LifeMath.BlinkSeconds) return;
            blinkTime = -1f;
            nextBlink = LifeMath.NextBlinkDelay(Random.value);
        }

        void Talk(float dt)
        {
            bool talking = DialogueBox.IsOpen && DialogueBox.Owner == gameObject;
            talkTime = talking ? talkTime + dt : 0f;
            float target = talking ? LifeMath.Mouth01(talkTime, phase) * 70f : 0f;
            float now = mouths[0].mesh.GetBlendShapeWeight(mouths[0].index);
            Set(mouths, Mathf.MoveTowards(now, target, 700f * dt));
        }

        // The animator resets the head every frame, so the turn is added on top of the body animation.
        void TurnHead(float dt)
        {
            // While somebody else is speaking nearby, listeners turn to them instead of to Sora.
            var speaker = DialogueBox.Owner;
            bool listening = speaker != null && !transform.IsChildOf(speaker.transform) && !speaker.transform.IsChildOf(transform) &&
                             Vector3.Distance(speaker.transform.position, transform.position) < 12f;
            float target = LifeMath.HeadYaw(transform.forward,
                (listening ? speaker.transform.position : player.position) - transform.position,
                listening ? 12f : lookRange, maxHeadYaw);
            yaw = Mathf.MoveTowards(yaw, target, headTurnSpeed * dt);
            if (Mathf.Abs(yaw) > 0.1f) head.rotation = Quaternion.AngleAxis(yaw, Vector3.up) * head.rotation;
        }
    }
}
