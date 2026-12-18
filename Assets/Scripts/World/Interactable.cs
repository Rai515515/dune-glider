// Something the player can use with the Interact key (talk, drink, stairs...).
using UnityEngine;

namespace DuneGlider.World
{
    public class Interactable : MonoBehaviour
    {
        public string prompt = "Talk";
        public float range = 3f;
        public event System.Action<GameObject> Used;

        public void Use(GameObject who)
        {
            Used?.Invoke(who);
        }
    }
}
