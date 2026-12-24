// T66: a small mark on the screen towards the person waiting for the cargo, with the distance.
using DuneGlider.Courier;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public class TargetMarker : MonoBehaviour
    {
        public float hideWithin = 6f;    // m

        CourierState courier;
        Camera cam;
        Survival.Health health;

        void Start()
        {
            useGUILayout = false;
            courier = GetComponent<CourierState>();
            cam = Camera.main;
            health = GetComponent<Survival.Health>();
        }

        void OnGUI()
        {
            if (!Ui.Painting || cam == null || courier == null || !courier.HasCargo) return;
            if (DialogueBox.IsOpen || (health != null && health.IsDead)) return;
            var goal = MapPlace.TargetPosition(courier.CurrentJob.targetId);
            if (!goal.HasValue) return;
            Vector3 to = goal.Value - transform.position;
            if (to.y > 15f) return;      // below ground in the guild room
            float metres = new Vector2(to.x, to.z).magnitude;
            if (metres < hideWithin) return;

            GUI.depth = 12;
            float width = Ui.Width;
            Vector3 s = cam.WorldToScreenPoint(goal.Value + Vector3.up * 2.6f);
            float x = s.x / Ui.Scale, y = 720f - s.y / Ui.Scale;
            if (s.z < 0f) { x = width - x; y = 600f; x = x < width * 0.5f ? 0f : width; }
            float side = x < 44f ? -1f : x > width - 44f ? 1f : 0f;
            x = Mathf.Clamp(x, 44f, width - 44f);
            y = Mathf.Clamp(y, 178f, 430f);

            float beat = Ui.Pulse(3f);
            Ui.Icon("diamond", x, y, 40f + beat * 4f, Ui.Fade(Ui.Ink, 0.85f));
            Ui.Icon("diamond", x, y, 30f + beat * 3f, Ui.Madder);
            Ui.Icon("diamond", x, y, 14f, Ui.Ivory);
            if (side != 0f) Ui.IconTurned("arrow", x + side * 29f, y, 22f, side * 90f, Ui.Brass);
            string text = metres < 1000f ? Mathf.RoundToInt(metres) + " m" : (metres / 1000f).ToString("0.0") + " km";
            Ui.Text(new Rect(x - 60f, y + 20f, 120f, 24f), text, Face.Head, 18f, Ui.Ivory, TextAnchor.MiddleCenter, false, 0.9f);
        }
    }
}
