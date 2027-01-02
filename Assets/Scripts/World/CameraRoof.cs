// Tent roofs are solid to camera queries only. The cloth always remains visible.
using UnityEngine;

namespace DuneGlider.World
{
    public class CameraRoof : MonoBehaviour
    {
        public const int Layer = 5;    // camera-only cloth layer, no physical collisions

        void Awake()
        {
            for (int i = 0; i < 32; i++) Physics.IgnoreLayerCollision(Layer, i, true);
        }
    }
}
