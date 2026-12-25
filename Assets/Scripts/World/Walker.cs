// T84: someone who walks up and down between two places and rests at each end.
using DuneGlider.Animation;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    public class Walker : MonoBehaviour
    {
        const float SeenWithin = 160f;    // m from Sora; further away nobody notices that they stand still

        public Vector3 from, to;
        public float speed = 1.4f;        // m/s
        public float rest = 6f;           // s at each end

        NpcAnimator body;
        Transform sora;
        float resting;
        bool back;

        void Start()
        {
            body = GetComponent<NpcAnimator>();
            var player = FindAnyObjectByType<Courier.CourierState>();
            if (player != null) sora = player.transform;
            resting = Random.Range(0f, rest);
        }

        void Update()
        {
            bool far = sora != null && (sora.position - transform.position).sqrMagnitude > SeenWithin * SeenWithin;
            resting -= Time.deltaTime;
            if (far || resting > 0f || DialogueBox.IsOpen) { Gait(PaceMath.Still); return; }
            if (Step(transform, back ? from : to, speed, Time.deltaTime) < 0.4f) { back = !back; resting = rest; }
            Gait(PaceMath.Walk);
        }

        void Gait(int gait) { if (body != null) body.Move(gait); }

        // Moves one step over the sand towards a place. Returns the metres that are left.
        public static float Step(Transform who, Vector3 place, float speed, float dt)
        {
            Vector3 way = place - who.position;
            way.y = 0f;
            float left = way.magnitude;
            if (left > 0.05f)
            {
                who.rotation = Quaternion.RotateTowards(who.rotation, Quaternion.LookRotation(way), 260f * dt);
                Vector3 p = who.position + way * (Mathf.Min(left, speed * dt) / left);
                var land = Terrain.activeTerrain;
                if (land != null) p.y = land.SampleHeight(p) + land.transform.position.y + 0.03f;
                who.position = p;
            }
            return left;
        }
    }
}
