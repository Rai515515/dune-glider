// T76: a small desert animal. It idles, wanders a little and runs away from Sora, faster from the board.
// It also bolts when the worm is close: one more warning.
using UnityEngine;

namespace DuneGlider.Creatures
{
    public class Critter : MonoBehaviour
    {
        public Animator animator;
        public string idle = "Idle", walk = "Trot", run = "Run";   // clip names
        public float walkSpeed = 1.2f, runSpeed = 9f;              // m/s
        public float fearRadius = 24f;                             // m
        public float homeRadius = 28f;                             // m it wanders from its home

        static Transform player;
        static BurrowerAI worm;
        Vector3 home, way;
        float timer, speed;
        string playing;
        bool fleeing;

        void Start()
        {
            if (player == null)
            {
                var p = FindAnyObjectByType<Player.PlayerMotor>();
                if (p != null) player = p.transform;
            }
            if (worm == null) worm = FindAnyObjectByType<BurrowerAI>();
            home = transform.position;
            way = transform.forward;
            timer = Random.Range(1f, 6f);
            Play(idle);
        }

        void Play(string clip)
        {
            if (animator == null || playing == clip || string.IsNullOrEmpty(clip)) return;
            playing = clip;
            animator.CrossFadeInFixedTime(clip, 0.15f, 0, Random.value * 0.5f);
        }

        void Update()
        {
            if (player == null) return;
            float dt = Time.deltaTime;
            Vector3 off = transform.position - player.position;
            off.y = 0f;
            float far = off.magnitude;
            bool near = far < 130f;
            if (animator != null && animator.enabled != near) animator.enabled = near;
            if (!near) { fleeing = false; return; }

            timer -= dt;
            bool scared = far < fearRadius || (worm != null && worm.Alert > 0.55f && far < 60f);
            if (scared && !fleeing)
            {
                fleeing = true;
                timer = Random.Range(2.5f, 4.5f);
                way = Quaternion.Euler(0f, Random.Range(-35f, 35f), 0f) * (far > 0.1f ? off / far : transform.forward);
                Play(run);
            }
            if (fleeing)
            {
                speed = Mathf.MoveTowards(speed, runSpeed, 25f * dt);
                if (timer <= 0f && !scared) { fleeing = false; home = transform.position; Rest(); }
            }
            else if (timer <= 0f)
            {
                if (speed > 0f || Random.value < 0.45f) Rest();
                else
                {
                    Vector3 back = home - transform.position;
                    way = Quaternion.Euler(0f, Random.value * 360f, 0f) * Vector3.forward;
                    if (back.magnitude > homeRadius) way = new Vector3(back.x, 0f, back.z).normalized;
                    speed = walkSpeed;
                    timer = Random.Range(2f, 4f);
                    Play(walk);
                }
            }
            if (speed > 0f) Move(dt);
        }

        void Rest()
        {
            speed = 0f;
            timer = Random.Range(3f, 8f);
            Play(idle);
        }

        void Move(float dt)
        {
            var land = Terrain.activeTerrain;
            if (land == null) return;
            Vector3 p = transform.position + way * (speed * dt), at = land.transform.position, size = land.terrainData.size;
            if (p.x < at.x + 40f || p.z < at.z + 40f || p.x > at.x + size.x - 40f || p.z > at.z + size.z - 40f) way = -way;
            p.y = land.SampleHeight(p) + at.y;
            Vector3 up = land.terrainData.GetInterpolatedNormal((p.x - at.x) / size.x, (p.z - at.z) / size.z);
            var turn = Quaternion.LookRotation(Vector3.ProjectOnPlane(way, up), up);
            transform.SetPositionAndRotation(p, Quaternion.Slerp(transform.rotation, turn, 10f * dt));
        }
    }
}
