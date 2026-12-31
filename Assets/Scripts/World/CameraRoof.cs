// P3: cloth roofs stop the camera but nothing else: the player passes through them as before.
using UnityEngine;

namespace DuneGlider.World
{
    public class CameraRoof : MonoBehaviour
    {
        public const int Layer = 5;    // the built-in UI layer: nothing physical uses it

        void Awake()
        {
            for (int i = 0; i < 32; i++) Physics.IgnoreLayerCollision(Layer, i, true);
        }
    }
}
