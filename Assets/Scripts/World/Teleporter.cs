// An Interactable stair or door that moves the player to another spot (e.g. guild room).
using DuneGlider.CameraRig;
using DuneGlider.Player;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(Interactable))]
    public class Teleporter : MonoBehaviour
    {
        public Transform target;
        public float cooldown = 1f;     // s so one press does not bounce back

        float nextUse;

        void Start()
        {
            var interact = GetComponent<Interactable>();
            if (interact != null) interact.Used += OnUsed;
        }

        void OnUsed(GameObject who)
        {
            if (target == null || who == null || Time.time < nextUse) return;
            nextUse = Time.time + cooldown;

            var slide = who.GetComponent<SlideController>();
            if (slide != null) slide.Stop();

            var cc = who.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            who.transform.position = target.position;
            // T63: arrive looking the way the target points, camera included.
            float yaw = target.eulerAngles.y;
            who.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var view = Camera.main != null ? Camera.main.GetComponent<ThirdPersonCamera>() : null;
            if (view != null) view.Face(yaw);
            if (cc != null) cc.enabled = true;

            var motor = who.GetComponent<PlayerMotor>();
            if (motor != null) motor.SetVelocity(Vector3.zero);
        }
    }
}
