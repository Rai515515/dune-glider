// P3: gives every tent cloth a camera-only collider, two-sided so it stops the camera from below too.
using DuneGlider.World;
using UnityEngine;

namespace DuneTools
{
    public static class CameraRoofs
    {
        public static void Add()
        {
            int added = 0;
            foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                if (!mf.name.Contains("Cloth") || !mf.name.Contains("Tent") || !mf.name.EndsWith("_LOD1")) continue;
                var source = mf.sharedMesh;
                if (source == null) continue;
                var one = source.triangles;
                var both = new int[one.Length * 2];
                one.CopyTo(both, 0);
                for (int i = 0; i < one.Length; i += 3)
                {
                    both[one.Length + i] = one[i];
                    both[one.Length + i + 1] = one[i + 2];
                    both[one.Length + i + 2] = one[i + 1];
                }
                var mesh = new Mesh { name = "CameraRoof", indexFormat = source.indexFormat };
                mesh.vertices = source.vertices;
                mesh.triangles = both;
                var go = new GameObject("CameraRoof") { layer = CameraRoof.Layer };
                go.transform.SetParent(mf.transform, false);
                go.AddComponent<MeshCollider>().sharedMesh = mesh;
                go.AddComponent<CameraRoof>();
                added++;
            }
            Debug.Log("[DuneTools] CAMERA ROOFS " + added);
        }
    }
}
