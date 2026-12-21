// T43 item 7: while the player (or photo-tour camera) is inside the underground guild room,
// turn scene fog off so the room and its lights read clearly; restore fog on exit.
using DuneGlider.Player;
using UnityEngine;

namespace DuneGlider.World
{
    public class GuildRoomAtmosphere : MonoBehaviour
    {
        public Vector3 centerLocal = new Vector3(0f, 2.5f, 0f);
        public Vector3 halfExtents = new Vector3(15f, 2.6f, 15f);

        Transform player;
        Camera cam;
        bool inside;

        void Start()
        {
            var motor = FindAnyObjectByType<PlayerMotor>();
            if (motor != null) player = motor.transform;
            cam = Camera.main;
        }

        void Update()
        {
            bool now = Inside(player != null ? player : null)
                       || Inside(cam != null ? cam.transform : null);
            if (now == inside) return;
            inside = now;
            RenderSettings.fog = !inside;
            Debug.Log("[GuildRoom] fog " + (inside ? "OFF" : "ON"));
        }

        bool Inside(Transform t)
        {
            if (t == null) return false;
            Vector3 p = transform.InverseTransformPoint(t.position) - centerLocal;
            return Mathf.Abs(p.x) < halfExtents.x
                   && Mathf.Abs(p.y) < halfExtents.y
                   && Mathf.Abs(p.z) < halfExtents.z;
        }
    }
}
