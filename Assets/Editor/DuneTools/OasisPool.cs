// T73: sinks the oasis pool into the sand. The bank model has its rim at zero height and its floor 0.9 m
// below, so it stands on its zero height and the sand under it is dug away (it used to float in the air).
using UnityEngine;

namespace DuneTools
{
    public static class OasisPool
    {
        const float Rim = 0.04f;        // m the rim stands above the sand
        const float HoleDepth = 1.8f;   // m; deeper than the pool floor so no sand shows inside
        const float DeepInside = 1.9f;  // m inside the rim where the deep hole starts (more than one terrain cell)
        const float ShallowInside = 0.9f; // m inside the rim where the sand only dips a little
        const float Dip = 0.3f;         // m

        static bool Within(Vector3 p, float a, float b)
        {
            float x = p.x / Mathf.Max(0.5f, a), z = p.z / Mathf.Max(0.5f, b);
            return x * x + z * z <= 1f;
        }

        public static void Dig(Terrain terrain)
        {
            var bank = GameObject.Find("OasisBank");
            if (bank == null) return;
            Vector3 at = bank.transform.position;
            float ground = PlacementHelper.Ground(terrain, at.x, at.z);
            bank.transform.position = new Vector3(at.x, ground + Rim, at.z);

            Bounds local = new Bounds();
            bool any = false;
            Vector3 middle = at;
            foreach (var mf in bank.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null || !mf.sharedMesh.name.EndsWith("_LOD0") ||
                    mf.sharedMesh.name.Contains("Water")) continue;
                if (!any) local = mf.sharedMesh.bounds; else local.Encapsulate(mf.sharedMesh.bounds);
                any = true;
                middle = mf.transform.TransformPoint(local.center);   // the outline is not centred on the pivot
                mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;   // wade in, not through
            }
            if (!any) { Debug.LogWarning("[DuneTools] oasis bank mesh not found, pool not dug"); return; }
            // The model is about 15 x 10 m; the mesh may be stored with other axes, so take the two long sides.
            float a = Mathf.Max(local.size.x, Mathf.Max(local.size.y, local.size.z)) * 0.5f;
            float c = local.size.x + local.size.y + local.size.z -
                      Mathf.Max(local.size.x, Mathf.Max(local.size.y, local.size.z)) -
                      Mathf.Min(local.size.x, Mathf.Min(local.size.y, local.size.z));
            float b = c * 0.5f;
            float scale = Mathf.Abs(bank.GetComponentInChildren<MeshFilter>(true).transform.lossyScale.x);
            a *= scale;
            b *= scale;

            TerrainData data = terrain.terrainData;
            int res = data.heightmapResolution;
            float step = data.size.x / (res - 1);
            float[,] h = data.GetHeights(0, 0, res, res);
            int dug = 0;
            int reach = Mathf.CeilToInt(a / step) + 1;
            int cx = Mathf.RoundToInt((at.x - terrain.transform.position.x) / step);
            int cz = Mathf.RoundToInt((at.z - terrain.transform.position.z) / step);
            for (int iz = cz - reach; iz <= cz + reach; iz++)
                for (int ix = cx - reach; ix <= cx + reach; ix++)
                {
                    var world = new Vector3(terrain.transform.position.x + ix * step, at.y,
                        terrain.transform.position.z + iz * step);
                    Vector3 p = Quaternion.Inverse(bank.transform.rotation) * (world - new Vector3(middle.x, at.y, middle.z));
                    float down = Within(p, a - DeepInside, b - DeepInside) ? HoleDepth
                        : Within(p, a - ShallowInside, b - ShallowInside) ? Dip : 0f;
                    if (down <= 0f) continue;
                    h[iz, ix] = Mathf.Max(0f, h[iz, ix] - down / data.size.y);
                    dug++;
                }
            data.SetHeights(0, 0, h);
            terrain.Flush();
            Debug.Log("[DuneTools] OASIS POOL OK half=" + a.ToString("0.0") + "x" + b.ToString("0.0") + " dug=" + dug +
                      " rim=" + (ground + Rim).ToString("0.00"));
        }
    }
}
