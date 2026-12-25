// An NPC that speaks its lines through the dialogue box when Interacted with.
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(Interactable))]
    public class NpcTalk : MonoBehaviour
    {
        public string speaker = "Villager";
        public string[] lines;

        // Optional runtime hook (set in Start by a neighbour script), called when the last line closes.
        [System.NonSerialized] public System.Action onDone;

        // T82: asked first; true = a story scene plays instead of the usual lines.
        [System.NonSerialized] public System.Func<bool> instead;

        void Start()
        {
            var interact = GetComponent<Interactable>();
            if (interact != null) interact.Used += OnUsed;
        }

        void OnUsed(GameObject who)
        {
            if (DialogueBox.IsOpen) return;
            if (instead != null && instead()) return;
            DialogueBox.Show(speaker, lines, () => { if (onDone != null) onDone(); }, gameObject);
        }
    }
}
