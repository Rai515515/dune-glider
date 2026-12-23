// T53: a small flock of real bird models that bursts into the air as a worm warning.
// The first child is the bird model; copies are made at start.
using UnityEngine;

namespace DuneGlider.Creatures
{
    public class BirdFlock : MonoBehaviour
    {
        public int count = 12;            // birds per flock
        public float flySeconds = 6f;     // s until they are hidden again

        Transform[] birds;
        Vector3[] velocity;
        float time = -1f;

        void Start()
        {
            if (transform.childCount == 0) { enabled = false; return; }
            var model = transform.GetChild(0);
            birds = new Transform[count];
            velocity = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                birds[i] = i == 0 ? model : Instantiate(model, transform);
                birds[i].gameObject.SetActive(false);
            }
        }

        // Starts the flock unless one is still flying.
        public void Launch(Vector3 ground)
        {
            if (birds == null || time >= 0f) return;
            time = 0f;
            float heading = Random.value * 360f;
            for (int i = 0; i < count; i++)
            {
                var turn = Quaternion.Euler(0f, heading + Random.Range(-35f, 35f), 0f);
                velocity[i] = turn * new Vector3(0f, Random.Range(3f, 5.5f), Random.Range(6f, 10f));
                birds[i].SetPositionAndRotation(
                    ground + new Vector3(Random.Range(-3f, 3f), 0.1f, Random.Range(-3f, 3f)), turn);
                birds[i].gameObject.SetActive(true);
                var animator = birds[i].GetComponentInChildren<Animator>();
                if (animator != null && animator.runtimeAnimatorController != null)
                    animator.Play("TakeOff", 0, Random.value * 0.3f);
            }
        }

        void Update()
        {
            if (time < 0f) return;
            time += Time.deltaTime;
            for (int i = 0; i < count; i++)
            {
                if (time < i * 0.05f) continue; // they do not all leave at once
                birds[i].position += velocity[i] * Time.deltaTime;
            }
            if (time < flySeconds) return;
            time = -1f;
            foreach (var b in birds) b.gameObject.SetActive(false);
        }
    }
}
