// T84: royal soldiers on the road during the war. Ride around them; stay too long near them and it costs coins.
// The cargo is never taken, so the story cannot get stuck.
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Sound;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    public class Patrol : MonoBehaviour
    {
        public float radius = 26f;           // m
        public float stopSeconds = 2f;       // s near them until they stop you (boosting past just works)
        public int fine = 30;                // coins
        public float quietSeconds = 120f;    // s until they stop you again

        CourierState courier;
        SlideController board;
        float alert, quietUntil = -1f;
        bool warned;

        void Start()
        {
            courier = FindAnyObjectByType<CourierState>();
            if (courier != null) board = courier.GetComponent<SlideController>();
        }

        void Update()
        {
            if (courier == null || DialogueBox.IsOpen) return;
            GameObject guard = null;
            float near = radius;
            foreach (Transform child in transform)
            {
                float d = Vector3.Distance(child.position, courier.transform.position);
                if (d >= near) continue;
                near = d;
                guard = child.gameObject;
            }
            bool seen = guard != null && courier.HasCargo && Time.time > quietUntil;
            alert = PaceMath.Watch(alert, seen, Time.deltaTime, stopSeconds);
            if (alert <= 0f) warned = false;
            if (seen && !warned)
            {
                warned = true;
                Toast.Show("Royal patrol! Turn away", 2.5f);
                Sfx.Play(Sfx.Tick, 0.5f);
            }
            if (alert < 1f || guard == null) return;
            alert = 0f;
            quietUntil = Time.time + quietSeconds;
            if (board != null && board.IsSliding) board.Stop();
            int cost = PaceMath.Fine(courier.Money, fine);
            string end = cost > 0 ? "Not on this road. That will cost you " + cost + " coins." : "Not on this road. Turn around.";
            DialogueBox.Show("Royal Guard", new[] { "State your cargo.", "Sora|Ordinary supplies.", end },
                () => { if (cost > 0) { courier.Earn(-cost); Toast.Show("-" + cost + " coins", 3f); } }, guard);
        }
    }
}
