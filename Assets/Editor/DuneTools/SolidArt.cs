// T57: makes placed buildings and rocks solid, so Sora and the camera can no longer pass through them.
// Uses the lighter LOD1 shape; cloth and leaves stay soft.
using UnityEngine;

namespace DuneTools
{
    public static class SolidArt
    {
        public static GameObject AddSolid(this GameObject go)
        {
            Add(go);
            return go;
        }

        // Adds a MeshCollider per solid part. Returns how many were added.
        public static int Add(GameObject go)
        {
            if (go == null || go.GetComponentInChildren<Collider>(true) != null) return 0;
            int added = AddLevel(go, "_LOD1");
            if (added == 0) added = AddLevel(go, "_LOD0");
            if (added == 0) Debug.LogWarning("[SolidArt] nothing solid on " + go.name);
            return added;
        }

        static int AddLevel(GameObject go, string level)
        {
            int added = 0;
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = mf.sharedMesh;
                if (mesh == null || !(mesh.name.EndsWith(level) || mf.name.EndsWith(level))) continue;
                if (mesh.name.Contains("Cloth") || mesh.name.Contains("Hair")) continue;
                mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
                added++;
            }
            return added;
        }
    }
}
