// Big centred message card (e.g. "ACT 1 COMPLETE") shown for a few seconds.
using UnityEngine;

namespace DuneGlider.UI
{
    public class ActCard : MonoBehaviour
    {
        static ActCard instance;

        string text;
        float endTime;
        GUIStyle style;

        // T48: text currently on the card (used by the playtest bot report).
        public static string CurrentText => instance != null ? instance.text : null;

        public static void Show(string message, float seconds)
        {
            if (instance == null)
                instance = new GameObject("ActCard").AddComponent<ActCard>();
            instance.text = message;
            instance.endTime = Time.time + Mathf.Max(0.1f, seconds);
        }

        void Update()
        {
            if (Time.time >= endTime) Destroy(gameObject);
        }

        void OnGUI()
        {
            if (string.IsNullOrEmpty(text)) return;
            float scale = Screen.height / 720f;
            if (scale <= 0f) return;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;

            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 44,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true
                };
                style.normal.textColor = Color.white;
            }

            GUI.color = new Color(0.04f, 0.03f, 0.02f, 0.78f);
            GUI.DrawTexture(new Rect(0f, 270f, width, 180f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(width * 0.1f, 290f, width * 0.8f, 140f), text, style);
        }
    }
}
