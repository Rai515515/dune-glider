// P3: cloth roofs stop the camera but nothing else: the player passes through them as before.
// P4: cloth that would press the camera against Sora is not drawn for that moment (a cutaway).
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.World
{
    public class CameraRoof : MonoBehaviour
    {
        public const int Layer = 5;    // the built-in UI layer: nothing physical uses it

        readonly List<Renderer> cloth = new List<Renderer>();
        float until;

        public bool Cut { get; private set; }

        void Awake()
        {
            for (int i = 0; i < 32; i++) Physics.IgnoreLayerCollision(Layer, i, true);
            // Every detail level of the same cloth: they sit beside the mesh this collider was made from.
            var mesh = transform.parent;
            var tent = mesh != null && mesh.parent != null ? mesh.parent : mesh;
            if (tent == null) return;
            foreach (var r in tent.GetComponentsInChildren<Renderer>(true))
                if (r.name.Contains("Cloth")) cloth.Add(r);
        }

        public void CutAway()
        {
            until = Time.time + 0.35f;    // stays away a moment, so it never flickers
            Show(false);
        }

        void Update()
        {
            if (Cut && Time.time > until) Show(true);
        }

        void Show(bool on)
        {
            Cut = !on;
            foreach (var r in cloth) if (r != null) r.forceRenderingOff = !on;
        }
    }
}
