// Finds the nearest Interactable in range, shows its prompt and uses it on Interact.
using System.Collections.Generic;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuneGlider.Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        public float checkInterval = 0.2f;   // s between nearest-object checks

        PlayerInputReader input;
        readonly List<Interactable> interactables = new List<Interactable>();
        Interactable nearest;
        float nextCheck;

        void Awake() { input = GetComponent<PlayerInputReader>(); }

        void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
        void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

        void Start() { Refresh(); }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode) { Refresh(); }

        // Cache every interactable once rather than searching every frame.
        // T69: public, because a camp pitched during play adds a new one.
        public void Refresh()
        {
            interactables.Clear();
            interactables.AddRange(FindObjectsByType<Interactable>(FindObjectsSortMode.None));
            nearest = null;
        }

        void Update()
        {
            if (DialogueBox.IsOpen || DialogueBox.ClosedFrame == Time.frameCount) { nearest = null; return; }
            if (Time.time >= nextCheck)
            {
                nextCheck = Time.time + checkInterval;
                nearest = FindNearest();
            }
            if (nearest == null) return;

            DebugHud.ShowPrompt("[E] " + nearest.prompt);
            if (input != null && input.InteractPressed) nearest.Use(gameObject);
        }

        Interactable FindNearest()
        {
            Interactable best = null;
            float bestDistance = float.MaxValue;
            Vector3 here = transform.position;
            for (int i = 0; i < interactables.Count; i++)
            {
                var it = interactables[i];
                if (it == null) continue;
                float distance = Vector3.Distance(here, it.transform.position);
                if (distance <= it.range && distance < bestDistance)
                {
                    bestDistance = distance;
                    best = it;
                }
            }
            return best;
        }
    }
}
