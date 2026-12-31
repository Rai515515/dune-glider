// P4: when the ground wakes, the player hears a heart beat faster and sees where the nearest rock is.
using DuneGlider.Creatures;
using DuneGlider.Sound;
using DuneGlider.Survival;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public class ThreatSense : MonoBehaviour
    {
        public BurrowerAI worm;

        Transform sora;
        Health health;
        Camera cam;
        SafeZone[] rocks;
        Vector3 rock;
        float nextBeat, nextLook, metres;
        bool show, hunted;

        void Start()
        {
            useGUILayout = false;
            var courier = FindAnyObjectByType<Courier.CourierState>();
            if (courier != null) { sora = courier.transform; health = courier.GetComponent<Health>(); }
            cam = Camera.main;
            rocks = FindObjectsByType<SafeZone>(FindObjectsSortMode.None);
        }

        void Update()
        {
            show = false;
            if (GameFeel.Plain || sora == null || worm == null || (health != null && health.IsDead)) { hunted = false; return; }
            bool onRock = SafeZoneQuery.OnSafeRock(sora.position);
            if (onRock)
            {
                if (hunted) { Toast.Show("On rock. The sand goes quiet", 2.5f); Sfx.Play(Sfx.Good, 0.35f); }
                hunted = false;
                return;
            }
            float alert = worm.Alert;
            if (alert >= 0.8f) hunted = true;
            if (alert < 0.4f) { hunted = false; return; }
            if (Time.time >= nextBeat)
            {
                nextBeat = Time.time + Mathf.Lerp(1.2f, 0.35f, Mathf.InverseLerp(0.4f, 1f, alert));
                Sfx.Play(Sfx.Land, 0.25f + 0.35f * alert, 0.55f);
            }
            if (Time.time >= nextLook) { nextLook = Time.time + 0.5f; Nearest(); }
            show = metres < 600f;
        }

        void Nearest()
        {
            metres = float.MaxValue;
            foreach (var zone in rocks)
            {
                if (zone == null || !zone.TryGetComponent<Collider>(out var box)) continue;
                Vector3 at = box.bounds.center;
                float d = Vector2.Distance(new Vector2(at.x, at.z), new Vector2(sora.position.x, sora.position.z));
                if (d < metres) { metres = d; rock = at; }
            }
        }

        void OnGUI()
        {
            if (!show || !Ui.Painting || cam == null || DialogueBox.IsOpen) return;
            GUI.depth = 11;
            float width = Ui.Width;
            Vector3 s = cam.WorldToScreenPoint(rock + Vector3.up * 3f);
            float x = s.x / Ui.Scale, y = 720f - s.y / Ui.Scale;
            if (s.z < 0f) { x = x < width * 0.5f ? width : 0f; y = 560f; }
            float side = x < 60f ? -1f : x > width - 60f ? 1f : 0f;
            x = Mathf.Clamp(x, 60f, width - 60f);
            y = Mathf.Clamp(y, 190f, 560f);
            if (side != 0f) Ui.IconTurned("arrow", x + side * 34f, y, 26f, side * 90f, Ui.Ivory);
            Ui.Text(new Rect(x - 90f, y - 14f, 180f, 30f), "ROCK " + Mathf.RoundToInt(metres) + " m", Face.Head, 24f,
                Ui.Ivory, TextAnchor.MiddleCenter, false, 1f);
        }
    }
}
