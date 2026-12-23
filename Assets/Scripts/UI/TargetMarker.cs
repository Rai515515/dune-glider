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
        GUIStyle style;

        void Start()
        {
            courier = GetComponent<CourierState>();
            cam = Camera.main;
            health = GetComponent<Survival.Health>();
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || cam == null || courier == null || !courier.HasCargo) return;
            if (DialogueBox.IsOpen || (health != null && health.IsDead)) return;
            var goal = MapPlace.TargetPosition(courier.CurrentJob.targetId);
            if (!goal.HasValue) return;
            Vector3 to = goal.Value - transform.position;
            if (to.y > 15f) return;      // below ground in the guild room
            float metres = new Vector2(to.x, to.z).magnitude;
            if (metres < hideWithin) return;

            float scale = Mathf.Max(1f, Screen.height) / 720f;
            float width = Screen.width / scale;
            Vector3 s = cam.WorldToScreenPoint(goal.Value + Vector3.up * 2.6f);
            float x = s.x / scale, y = 720f - s.y / scale;
            if (s.z < 0f) { x = width - x; y = 600f; x = x < width * 0.5f ? 0f : width; }
            x = Mathf.Clamp(x, 40f, width - 40f);
            y = Mathf.Clamp(y, 150f, 470f);

            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            if (style == null) style = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.UpperCenter };
            GUI.color = new Color(0f, 0f, 0f, 0.8f);
            GUI.DrawTexture(new Rect(x - 6f, y - 6f, 12f, 12f), Texture2D.whiteTexture);
            GUI.Label(new Rect(x - 58.5f, y + 6.5f, 120f, 26f), Mathf.RoundToInt(metres) + " m", style);
            GUI.color = new Color(1f, 0.8f, 0.45f, 1f);
            GUI.DrawTexture(new Rect(x - 4f, y - 4f, 8f, 8f), Texture2D.whiteTexture);
            GUI.Label(new Rect(x - 60f, y + 5f, 120f, 26f), Mathf.RoundToInt(metres) + " m", style);
            GUI.color = Color.white;
        }
    }
}
