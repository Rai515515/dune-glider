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

        float time = -1f;
        bool diving;
        float ridgeIdle = 99f;
        Vector3 ridgeTarget;

        public bool HasWorm => worm != null;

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
            worm.transform.SetPositionAndRotation(point, turn);
            Show(worm.transform, true);
            worm.Play("Breach", 0, 0f);
            if (burst != null) burst.SetPositionAndRotation(point, turn);
            Show(ridge, false);
            ridgeIdle = 99f;
            return true;
        }

        // Called often while the worm circles the player under the sand.
        public void Travel(Vector3 point)
        {
            if (ridge == null || time >= 0f) return;
            if (ridgeIdle > 1f) ridge.position = point;
            ridgeTarget = point;
            ridgeIdle = 0f;
            Show(ridge, true);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            UpdateRidge(dt);
            if (time < 0f) return;
            time += dt;
            if (burst != null)
            {
                float h = WormStrikeMath.Burst01(time);
                Show(burst, h > 0.01f);
                burst.localScale = new Vector3(0.6f + 0.4f * h, Mathf.Max(0.01f, h), 0.6f + 0.4f * h);
            }
            if (!diving && time >= breachSeconds - 0.15f)
            {
                diving = true;
                worm.CrossFadeInFixedTime("Dive", 0.15f, 0);
            }
            if (time < breachSeconds + diveSeconds) return;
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
            ridge.position = Vector3.MoveTowards(before, ridgeTarget, 45f * dt);
            Vector3 move = ridge.position - before;
            if (move.sqrMagnitude > 0.0001f)
                ridge.rotation = Quaternion.Slerp(ridge.rotation, Quaternion.LookRotation(move, Vector3.up), 8f * dt);
        }
    }
}
