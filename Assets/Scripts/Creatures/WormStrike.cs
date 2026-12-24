// T53: plays the real worm model at the strike point (Breach, then Dive), with the optional thrown-sand
// model and the travelling sand ridge. BurrowerAI calls it; every model is optional.
using UnityEngine;

namespace DuneGlider.Creatures
{
    public class WormStrike : MonoBehaviour
    {
        public Animator worm;             // the worm model, hidden until it strikes
        public Transform burst;           // thrown sand, scaled up from the ground
        public Transform ridge;           // bulge of sand while the worm circles
        public float breachSeconds = 2.4f; // s, clip length (set by the builder)
        public float diveSeconds = 1.8f;   // s, clip length (set by the builder)

        // T58: the first Breach frames are already in the air, and Dive starts with the head up again.
        // Skipping to these points joins the two clips where their poses match.
        // T76: Duet's new worm starts below the sand and Dive follows Breach exactly, so nothing is skipped.
        const float BreachStart = 0f;      // s into Breach
        const float DiveStart = 0f;        // part of Dive (0..1) that matches the end of Breach

        float time = -1f;
        Vector3 place;
        bool diving;
        float ridgeIdle = 99f;
        Vector3 ridgeTarget;

        public bool HasWorm => worm != null;
        float BreachTime => Mathf.Max(0.2f, breachSeconds - BreachStart);
        public bool Busy => time >= 0f;
        public float TotalSeconds => BreachTime + diveSeconds * (1f - DiveStart);

        void Awake()
        {
            Show(worm != null ? worm.transform : null, false);
            Show(burst, false);
            Show(ridge, false);
        }

        static void Show(Transform t, bool on)
        {
            if (t != null && t.gameObject.activeSelf != on) t.gameObject.SetActive(on);
        }

        // Returns false when there is no worm model, so the caller can use its old effect.
        public bool Strike(Vector3 point, float yaw)
        {
            if (worm == null) return false;
            time = 0f;
            diving = false;
            var turn = Quaternion.Euler(0f, yaw, 0f);
            place = point;
            worm.transform.SetPositionAndRotation(point, turn);
            swimming = false;
            Show(worm.transform, true);
            worm.Play("Breach", 0, BreachStart);
            worm.Update(0f);
            if (burst != null) burst.SetPositionAndRotation(point, turn);
            Show(ridge, false);
            ridgeIdle = 99f;
            return true;
        }

        // Called often while the worm circles the player under the sand.
        public void Travel(Vector3 point)
        {
            if (ridge == null || time >= 0f) return;
            if (ridgeIdle > 1f || (ridge.position - point).sqrMagnitude > 3600f) ridge.position = point;
            ridgeTarget = point;
            ridgeIdle = 0f;
            Show(ridge, true);
        }

        // T76: the back of the worm shows behind the ridge while it hunts close by.
        public bool canSwim;
        const float NoseLength = 17f;      // m from the worm's middle to its nose
        bool swimming;

        void UpdateSwim(bool wanted)
        {
            if (!canSwim || worm == null) return;
            if (!wanted)
            {
                if (swimming && time < 0f) Show(worm.transform, false);
                swimming = false;
                return;
            }
            if (!swimming)
            {
                swimming = true;
                Show(worm.transform, true);
                worm.Play("Swim_Loop", 0, 0f);
            }
            Vector3 way = ridge.forward;
            way.y = 0f;
            way = way.sqrMagnitude > 0.01f ? way.normalized : Vector3.forward;
            Vector3 middle = ridge.position - way * (NoseLength - 5f);
            float front = Sand(middle + way * 12f), back = Sand(middle - way * 12f);
            middle.y = Mathf.Min(Sand(middle), (front + back) * 0.5f) - 0.35f;
            worm.transform.SetPositionAndRotation(middle,
                Quaternion.LookRotation(way * 24f + Vector3.up * (front - back), Vector3.up));
        }

        static float Sand(Vector3 p)
        {
            var land = Terrain.activeTerrain;
            return land != null ? land.SampleHeight(p) + land.transform.position.y : p.y;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            UpdateRidge(dt);
            if (time < 0f) { UpdateSwim(ridge != null && ridge.gameObject.activeSelf); return; }
            time += dt;
            worm.transform.position = place + Vector3.down * WormStrikeMath.SinkDepth(time, TotalSeconds);
            if (burst != null)
            {
                float h = WormStrikeMath.Burst01(time);
                Show(burst, h > 0.01f);
                burst.localScale = new Vector3(0.6f + 0.4f * h, Mathf.Max(0.01f, h), 0.6f + 0.4f * h);
            }
            if (!diving && time >= BreachTime - 0.15f)
            {
                diving = true;
                worm.CrossFadeInFixedTime("Dive", 0.15f, 0, diveSeconds * DiveStart);
            }
            if (time < TotalSeconds) return;
            time = -1f;
            Show(worm.transform, false);
            Show(burst, false);
        }

        void UpdateRidge(float dt)
        {
            if (ridge == null || !ridge.gameObject.activeSelf) return;
            ridgeIdle += dt;
            if (ridgeIdle > 1f) { Show(ridge, false); return; }
            Vector3 before = ridge.position;
            ridge.position = Vector3.MoveTowards(before, ridgeTarget, 70f * dt);
            Vector3 move = ridge.position - before;
            if (move.sqrMagnitude > 0.0001f)
                ridge.rotation = Quaternion.Slerp(ridge.rotation, Quaternion.LookRotation(move, Vector3.up), 8f * dt);
        }
    }
}
