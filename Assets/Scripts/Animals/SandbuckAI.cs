// The Sandbuck: grazes near home, runs from the player, can be hunted.
using DuneGlider.Player;
using DuneGlider.Survival;
using UnityEngine;

namespace DuneGlider.Animals
{
    [RequireComponent(typeof(Health))]
    public class SandbuckAI : MonoBehaviour
    {
        public float walkSpeed = 2f;       // m/s
        public float fleeSpeed = 9f;       // m/s
        public float homeRadius = 60f;     // m
        public float standHeight = 0.6f;   // m, body centre above the sand
        public Material meatMaterial;

        Health health;
        Transform player;
        SlideController slide;
        PlayerInputReader input;
        Vector3 home, goal;
        float pause, fleeTime;

        void Start()
        {
            health = GetComponent<Health>();
            health.Died += OnDied;
            var found = FindAnyObjectByType<PlayerInputReader>();
            if (found != null)
            {
                input = found;
                player = found.transform;
                slide = found.GetComponent<SlideController>();
            }
            home = transform.position;
            goal = home;
        }

        void Update()
        {
            if (health.IsDead) return;
            float dt = Time.deltaTime;

            if (player != null)
            {
                bool loud = (slide != null && slide.IsSliding) || (input.SprintHeld && input.Move.sqrMagnitude > 0.1f);
                if (Vector3.Distance(player.position, transform.position) < (loud ? 15f : 8f)) fleeTime = 6f;
            }

            if (fleeTime > 0f)
            {
                fleeTime -= dt;
                Step(AnimalSteering.FleeDirection(transform.position, player.position), fleeSpeed, dt);
                goal = transform.position;
                return;
            }

            if (pause > 0f)
            {
                pause -= dt;
                Step(Vector3.zero, 0f, dt);
                return;
            }

            Vector3 to = goal - transform.position;
            to.y = 0f;
            if (to.magnitude < 1f)
            {
                pause = Random.Range(2f, 5f);
                Vector2 spot = Random.insideUnitCircle * homeRadius;
                goal = home + new Vector3(spot.x, 0f, spot.y);
                return;
            }
            Step(to.normalized, walkSpeed, dt);
        }

        void Step(Vector3 direction, float speed, float dt)
        {
            Vector3 position = transform.position + direction * (speed * dt);
            var terrain = Terrain.activeTerrain;
            if (terrain != null)
                position.y = terrain.SampleHeight(position) + terrain.transform.position.y + standHeight;
            transform.position = position;
            if (direction != Vector3.zero) transform.rotation = Quaternion.LookRotation(direction);
        }

        void OnDied()
        {
            transform.Rotate(0f, 0f, 90f, Space.Self);
            transform.position += Vector3.down * 0.3f;

            var meat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            meat.name = "Meat";
            meat.transform.localScale = Vector3.one * 0.3f;
            meat.transform.position = transform.position + Vector3.right * 0.9f;
            Destroy(meat.GetComponent<Collider>());
            if (meatMaterial != null) meat.GetComponent<MeshRenderer>().sharedMaterial = meatMaterial;
            meat.AddComponent<MeatPickup>();
        }
    }
}
