// An NPC that speaks its lines through the dialogue box when Interacted with.
using DuneGlider.Courier;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(Interactable))]
    public class NpcTalk : MonoBehaviour
    {
        public string speaker = "Villager";
        public string[] lines;
        public string[] afterEnding;    // T84: said once the war is over (empty = the same lines)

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
            var courier = who != null ? who.GetComponent<CourierState>() : null;
            bool peace = courier != null && courier.Data.finished && afterEnding != null && afterEnding.Length > 0;
            DialogueBox.Show(speaker, peace ? afterEnding : lines, () => { if (onDone != null) onDone(); }, gameObject);
        }
    }
}
