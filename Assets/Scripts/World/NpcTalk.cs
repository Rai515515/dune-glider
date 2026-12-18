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

        void Start()
        {
            var interact = GetComponent<Interactable>();
            if (interact != null) interact.Used += OnUsed;
        }

        void OnUsed(GameObject who)
        {
            if (DialogueBox.IsOpen) return;
            DialogueBox.Show(speaker, lines, null);
        }
    }
}
