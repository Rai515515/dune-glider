// Dying fades to black and wakes you at camp. Nothing important is lost.
using DuneGlider.Combat;
using DuneGlider.Creatures;
using DuneGlider.Survival;
using UnityEngine;

namespace DuneGlider.Player
{
    [RequireComponent(typeof(Health))]
    public class RespawnManager : MonoBehaviour
    {
        public Transform camp;
        public float fadeSeconds = 2f;

        Health health;
        float deadTime = -1f;
        float fade;

        void Awake()
        {
            health = GetComponent<Health>();
            health.Died += () => deadTime = 0f;
        }

        void Update()
        {
            if (deadTime >= 0f)
            {
                deadTime += Time.deltaTime;
                fade = Mathf.Clamp01(deadTime / (fadeSeconds * 0.5f));
                if (deadTime >= fadeSeconds) Respawn();
            }
            else fade = Mathf.MoveTowards(fade, 0f, Time.deltaTime);
        }

        void Respawn()
        {
            deadTime = -1f;
            var slide = GetComponent<SlideController>();
            if (slide != null) slide.Stop();
            var motor = GetComponent<PlayerMotor>();
            if (motor != null) motor.SetVelocity(Vector3.zero);

            var controller = GetComponent<CharacterController>();
            controller.enabled = false;
            if (camp != null) transform.position = camp.position;
            controller.enabled = true;

            health.Revive();
            var meters = GetComponent<SurvivalMeters>();
            if (meters != null) meters.SetMeters(60f, 60f);
            var spear = GetComponent<SpearWeapon>();
            if (spear != null) spear.Return();
            var worm = FindAnyObjectByType<BurrowerAI>();
            if (worm != null) worm.Calm();
        }

        void OnGUI()
        {
            if (fade <= 0f) return;
            GUI.color = new Color(0f, 0f, 0f, fade);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
