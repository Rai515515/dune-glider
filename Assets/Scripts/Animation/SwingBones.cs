// T52: gives every bone named "Swing_*" (cloth hems, scarves, braids, bags) soft spring motion.
// Runs after the body animation. Does nothing on models without such bones.
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.Animation
{
    [DefaultExecutionOrder(50)]
    public class SwingBones : MonoBehaviour
    {
        public float gravity = 0f;        // m/s2; the clothes are already modelled hanging, extra pull sank them into the body (T73)
        public float damping = 3.5f;      // 1/s, how fast the swinging calms down
        public float stiffness = 60f;     // 1/s2, pull back to the modelled shape
        public float maxAngle = 35f;      // degrees away from the modelled shape
        public float maxDistance = 20f;   // m from the camera; further away it rests

        class Bone
        {
            public Transform t;
            public Quaternion rest;       // local
            public Vector3 localTip;
            public Vector3 tip, velocity; // world
        }

        readonly List<Bone> bones = new List<Bone>();
        Camera cam;
        bool resting = true;
        Vector3 lastRoot;

        public int Count => bones.Count;

        void Awake()
        {
            Collect(transform);
            if (bones.Count > 0) Debug.Log("[Art2] using swing bones on " + name + ": " + bones.Count);
            else enabled = false;
        }

        // Parents are added before children, so a chain is solved from its root to its end.
        void Collect(Transform t)
        {
            if (IsSwing(t))
                bones.Add(new Bone { t = t, rest = t.localRotation, localTip = FindTip(t) });
            for (int i = 0; i < t.childCount; i++) Collect(t.GetChild(i));
        }

        static bool IsSwing(Transform t)
        {
            return t.name.StartsWith("Swing_", System.StringComparison.Ordinal);
        }

        static Vector3 FindTip(Transform t)
        {
            for (int i = 0; i < t.childCount; i++)
                if (t.GetChild(i).localPosition.sqrMagnitude > 1e-10f) return t.GetChild(i).localPosition;
            // Last bone of a chain: continue in the direction it came from; single bone: hang down 15 cm.
            Vector3 offset = Vector3.down * 0.15f;
            if (t.parent != null && IsSwing(t.parent) && (t.position - t.parent.position).sqrMagnitude > 1e-8f)
                offset = t.position - t.parent.position;
            return t.InverseTransformPoint(t.position + offset);
        }

        // T73: cloth may swing away from the body but never into it.
        Vector3 KeepOut(Vector3 rest, Vector3 dir, Vector3 restTip)
        {
            Vector3 outward = restTip - transform.position;
            outward.y = 0f;
            if (outward.sqrMagnitude < 1e-4f) return dir;
            outward.Normalize();
            float inward = Vector3.Dot(dir - rest, outward);
            return inward < 0f ? (dir - outward * inward).normalized : dir;
        }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 1f / 30f);
            if (dt <= 0f) return;
            if (cam == null) cam = Camera.main;
            bool far = cam != null &&
                (cam.transform.position - transform.position).sqrMagnitude > maxDistance * maxDistance;
            if (far)
            {
                if (!resting) foreach (var b in bones) b.t.localRotation = b.rest;
                resting = true;
                return;
            }
            // Start fresh after resting or after a teleport.
            bool reset = resting || (transform.position - lastRoot).sqrMagnitude > 4f;
            resting = false;
            lastRoot = transform.position;

            foreach (var b in bones)
            {
                b.t.localRotation = b.rest;
                Vector3 pivot = b.t.position;
                Vector3 restTip = b.t.TransformPoint(b.localTip);
                Vector3 restDir = restTip - pivot;
                float length = restDir.magnitude;
                if (length < 1e-5f) continue;
                if (reset) { b.tip = restTip; b.velocity = Vector3.zero; }

                Vector3 before = b.tip;
                b.velocity += ((restTip - b.tip) * stiffness + Vector3.down * gravity) * dt;
                b.velocity *= Mathf.Exp(-damping * dt);
                Vector3 dir = LifeMath.LimitSwing(restDir, b.tip + b.velocity * dt - pivot, maxAngle);
                dir = KeepOut(restDir / length, dir, restTip);
                b.tip = pivot + dir * length;
                b.velocity = Vector3.ClampMagnitude((b.tip - before) / dt, 12f);
                b.t.rotation = Quaternion.FromToRotation(restDir, dir) * b.t.rotation;
            }
        }
    }
}
