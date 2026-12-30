// T84: the last families at the quarry. They run towards the gate while Sora's light is close, and stop when it is not.
using DuneGlider.Animation;
using DuneGlider.CameraRig;
using DuneGlider.Courier;
using DuneGlider.Creatures;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    public class Families : MonoBehaviour
    {
        public Transform[] people;
        public Vector3 gate;                 // where they are safe
        public float runSpeed = 4.4f;        // m/s
        public float seesLight = 20f;        // m
        public float safeWithin = 9f;        // m from the gate

        static Families instance;
        CourierState courier;
        NpcAnimator[] bodies;
        BurrowerAI worm;
        float lost, rumble = 3f;
        bool told;

        void Awake() { instance = this; }

        void Start()
        {
            courier = FindAnyObjectByType<CourierState>();
            worm = FindAnyObjectByType<BurrowerAI>();
            bodies = new NpcAnimator[people.Length];
            for (int i = 0; i < people.Length; i++) bodies[i] = people[i].GetComponent<NpcAnimator>();
        }

        // Everybody has reached the gate (also true when there are no families in this scene).
        public static bool Safe
        {
            get
            {
                if (instance == null || instance.people == null) return true;
                foreach (var p in instance.people) if (Flat(p.position, instance.gate) > instance.safeWithin) return false;
                return true;
            }
        }

        static float Flat(Vector3 a, Vector3 b) { a.y = b.y; return Vector3.Distance(a, b); }

        Vector3 Slot(int i) { return gate + new Vector3(-2.2f + i * 2.2f, 0f, -1.5f * (i % 2)); }

        // Positions are not saved: after loading, families already brought through stand at the gate again.
        public void Settle(Progress progress)
        {
            if (!progress.IsDone(StoryFlow.GuideId)) return;
            var land = Terrain.activeTerrain;
            for (int i = 0; i < people.Length; i++)
            {
                if (Flat(people[i].position, gate) <= safeWithin) continue;
                Vector3 p = Slot(i);
                if (land != null) p.y = land.SampleHeight(p) + land.transform.position.y + 0.03f;
                people[i].position = p;
            }
        }

        void Update()
        {
            if (courier == null || bodies == null) return;
            Settle(courier.Data);
            bool now = courier.HasCargo && courier.CurrentJob.id == StoryFlow.GuideId && !DialogueBox.IsOpen;
            float dt = Time.deltaTime;
            bool someoneLost = false;
            for (int i = 0; i < people.Length; i++)
            {
                Vector3 slot = Slot(i);
                bool led = now && Flat(people[i].position, courier.transform.position) < seesLight;
                float left = Flat(people[i].position, slot);
                int gait = PaceMath.Gait(left, led, 0.6f);
                if (gait != PaceMath.Still) Walker.Step(people[i], slot, runSpeed * (1f - 0.07f * i), dt);
                else if (now && left > safeWithin) someoneLost = true;
                if (bodies[i] != null) bodies[i].Move(gait);
            }
            if (!now) return;
            if (!told) { told = true; Toast.Show("Stay close to them. They follow your light", 6f); }
            lost = someoneLost ? lost + dt : 0f;
            if (lost > 5f) { lost = -6f; Toast.Show("They cannot see your light. Go back to them", 4f); }

            rumble -= dt;
            if (rumble > 0f || Safe) return;
            rumble = Random.Range(3.5f, 6f);
            ThirdPersonCamera.Shake = Mathf.Max(ThirdPersonCamera.Shake, 0.7f);
            if (worm != null) worm.Spray(people[people.Length - 1].position + new Vector3(Random.Range(-14f, 14f), 0f, Random.Range(8f, 16f)), 40);
        }
    }
}
