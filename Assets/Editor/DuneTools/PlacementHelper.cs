// T43 item 2/3: places world pieces on real renderer bounds, flattens/smooths terrain under each
// footprint, keeps the model's original rotation plus yaw, and logs bottom/ground gaps and up direction.
using System.Collections.Generic;
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class PlacementHelper
    {
        struct Entry
        {
            public GameObject go;
            public Quaternion originalRotation;
            public Bounds local;
            public float target;
        }

        static readonly List<Entry> placed = new List<Entry>();
        const float GroundOffset = 0.02f;   // m above the flattened ground
        const float FlatPad = 1.5f;         // m of flat ground beyond the footprint
        const float BlendMargin = 3f;       // m of smooth blend from flat pad back to the dune
        const float WarnGap = 0.2f;         // m allowed bottom-vs-ground error

        public static void Begin()
        {
            placed.Clear();
        }

        public static float Ground(Terrain terrain, float x, float z)
        {
            return terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
        }

        // Rotates a spawned piece to original model rotation + yaw, flattens its footprint, grounds its bounds.
        public static GameObject PlaceOnTerrain(Terrain terrain, GameObject go, float x, float z, float yaw)
        {
            Quaternion originalRotation = go.transform.rotation;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f) * originalRotation;
            go.transform.position = new Vector3(x, 0f, z);

            Bounds local;
            if (!LocalBounds(go, out local)) local = new Bounds(Vector3.zero, new Vector3(4f, 2f, 4f));
            // T43: sample the untouched dune here; all footprints are flattened together in FlattenAndGround()
            // so one piece can never drag the next piece's target height around a slope.
            float target = SampleFootprintGround(terrain, go.transform, local);

            float minOffsetY = WorldBounds(go).min.y; // root y is 0 here
            bool pivot = StandsOnPivot(go);
            go.transform.position = new Vector3(x, ArtRules.RootY(pivot, target, minOffsetY, GroundOffset), z);

            Bounds b = WorldBounds(go);
            float ground = Ground(terrain, b.center.x, b.center.z);
            Vector3 up = go.transform.up;
            Debug.Log("[DuneTools] place " + go.name + " yaw=" + yaw.ToString("0.0") +
                      " origRot=" + F(originalRotation.eulerAngles) + " up=" + F(up) +
                      " bottom=" + b.min.y.ToString("0.000") + " ground=" + ground.ToString("0.000") +
                      " target=" + target.ToString("0.000") +
                      " pivotOff=" + PivotOffset(b, go.transform).ToString("0.00") + "m");

            placed.Add(new Entry { go = go, originalRotation = originalRotation, local = local, target = target });
            return go;
        }

        // T43: flattens every footprint at once from the untouched terrain heights (order-independent:
        // footprint cores stay dead flat; outside margins blend to the dune), then grounds and logs each piece.
        public static void FlattenAndGround(Terrain terrain)
        {
            TerrainData data = terrain.terrainData;
            int res = data.heightmapResolution;
            Vector3 tpos = terrain.transform.position;
            Vector3 size = data.size;
            float stepX = size.x / (res - 1), stepZ = size.z / (res - 1);
            float[,] orig = data.GetHeights(0, 0, res, res);
            float[,] flatSum = new float[res, res];
            float[,] flatCount = new float[res, res];
            float[,] blendW = new float[res, res];
            float[,] blendWT = new float[res, res];
            float reach = FlatPad + BlendMargin;

            // Pieces placed on the same origin (home dome + its yard) must share one pad height,
            // otherwise their overlapping flat footprints average into a small step.
            var originSum = new Dictionary<long, float>();
            var originCount = new Dictionary<long, int>();
            foreach (var entry in placed)
            {
                if (entry.go == null) continue;
                long key = OriginKey(entry.go.transform.position);
                originSum[key] = (originSum.TryGetValue(key, out float sum) ? sum : 0f) + entry.target;
                originCount[key] = (originCount.TryGetValue(key, out int count) ? count : 0) + 1;
            }

            foreach (var entry in placed)
            {
                if (entry.go == null) continue;
                Transform t = entry.go.transform;
                Bounds local = entry.local;
                float halfX = Mathf.Max(0.1f, local.size.x * 0.5f);
                float halfZ = Mathf.Max(0.1f, local.size.z * 0.5f);
                long key = OriginKey(t.position);
                float pieceTarget = originSum[key] / Mathf.Max(1, originCount[key]);
                float targetNorm = Mathf.Clamp01((pieceTarget - tpos.y) / size.y);
                Vector3 s = t.lossyScale;
                float sx = Mathf.Max(0.001f, Mathf.Abs(s.x));
                float sz = Mathf.Max(0.001f, Mathf.Abs(s.z));
                Bounds world = WorldBounds(entry.go);
                int ix0 = Mathf.Clamp(Mathf.FloorToInt((world.min.x - reach - tpos.x) / size.x * (res - 1)), 0, res - 1);
                int ix1 = Mathf.Clamp(Mathf.CeilToInt((world.max.x + reach - tpos.x) / size.x * (res - 1)), 0, res - 1);
                int iz0 = Mathf.Clamp(Mathf.FloorToInt((world.min.z - reach - tpos.z) / size.z * (res - 1)), 0, res - 1);
                int iz1 = Mathf.Clamp(Mathf.CeilToInt((world.max.z + reach - tpos.z) / size.z * (res - 1)), 0, res - 1);
                for (int iz = iz0; iz <= iz1; iz++)
                {
                    float wz = tpos.z + iz * stepZ;
                    for (int ix = ix0; ix <= ix1; ix++)
                    {
                        float wx = tpos.x + ix * stepX;
                        Vector3 p = t.InverseTransformPoint(new Vector3(wx, 0f, wz));
                        float dx = Mathf.Max(0f, Mathf.Abs(p.x - local.center.x) - halfX) * sx;
                        float dz = Mathf.Max(0f, Mathf.Abs(p.z - local.center.z) - halfZ) * sz;
                        float dist = Mathf.Sqrt(dx * dx + dz * dz);
                        if (dist >= reach) continue;
                        if (dist <= 0.001f)
                        {
                            flatSum[iz, ix] += targetNorm;
                            flatCount[iz, ix] += 1f;
                        }
                        else
                        {
                            float weight = dist <= FlatPad
                                ? 1f
                                : 1f - Mathf.SmoothStep(0f, 1f, (dist - FlatPad) / BlendMargin);
                            blendW[iz, ix] += weight;
                            blendWT[iz, ix] += targetNorm * weight;
                        }
                    }
                }
            }

            float[,] final = new float[res, res];
            for (int iz = 0; iz < res; iz++)
                for (int ix = 0; ix < res; ix++)
                {
                    float h = orig[iz, ix];
                    if (flatCount[iz, ix] > 0f) h = flatSum[iz, ix] / flatCount[iz, ix];
                    else if (blendW[iz, ix] > 0f)
                    {
                        float w = Mathf.Min(1f, blendW[iz, ix]);
                        h = Mathf.Lerp(h, blendWT[iz, ix] / blendW[iz, ix], w);
                    }
                    final[iz, ix] = h;
                }
            data.SetHeights(0, 0, final);
            terrain.Flush();

            int warnings = 0;
            float maxAbs = 0f;
            foreach (var entry in placed)
            {
                if (entry.go == null) continue;
                Transform t = entry.go.transform;
                Bounds local;
                if (!LocalBounds(entry.go, out local)) continue;
                float target = SampleFootprintGround(terrain, t, local);
                float minOffsetY = WorldBounds(entry.go).min.y - t.position.y;
                bool pivot = StandsOnPivot(entry.go);
                t.position = new Vector3(t.position.x,
                    ArtRules.RootY(pivot, target, minOffsetY, GroundOffset), t.position.z);

                Bounds b = WorldBounds(entry.go);
                float ground = Ground(terrain, b.center.x, b.center.z);
                // T50: shared-set models sink below their pivot on purpose, so check the pivot instead.
                float diff = (pivot ? t.position.y : b.min.y) - ground;
                float abs = Mathf.Abs(diff);
                if (abs > maxAbs) maxAbs = abs;
                Vector3 up = t.up;
                Debug.Log("[DuneTools] ground " + entry.go.name + " bottom=" + b.min.y.ToString("0.000") +
                          " ground=" + ground.ToString("0.000") + " diff=" + diff.ToString("0.000") +
                          " pivotOff=" + PivotOffset(b, t).ToString("0.00") + "m" +
                          " up=" + F(up) + " origUp=" + F(entry.originalRotation * Vector3.up));
                if (abs > WarnGap)
                {
                    warnings++;
                    Debug.LogWarning("[DuneTools] ground WARN " + entry.go.name + " bottom-ground=" +
                                     diff.ToString("0.000") + "m (> " + WarnGap + "m)");
                }
            }
            Debug.Log("[DuneTools] placement ground check: pieces=" + placed.Count + " warnings=" + warnings +
                      " maxAbsDiff=" + maxAbs.ToString("0.000") + "m");
        }

        // T62: every model has its zero height at ground level; parts below it (cellar stairs, well
        // shaft, roots) belong under the sand. The pool bank keeps the old rule, its water is tuned to it.
        static bool StandsOnPivot(GameObject go)
        {
            if (go.name == "OasisBank" || go.name == "OasisElderStaff") return false;   // T78: the staff's pivot is its grip
            if (PrefabUtility.IsPartOfModelPrefab(go)) return true;
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
                if (mf.sharedMesh != null && ArtRules.SharedSetOf(mf.sharedMesh.name) != null) return true;
            return false;
        }

        static long OriginKey(Vector3 p)
        {
            return (long)Mathf.RoundToInt(p.x * 100f) * 1000000L + Mathf.RoundToInt(p.z * 100f);
        }

        static float SampleFootprintGround(Terrain terrain, Transform t, Bounds local)
        {
            float halfX = Mathf.Max(0.1f, local.size.x * 0.5f);
            float halfZ = Mathf.Max(0.1f, local.size.z * 0.5f);
            float sum = 0f;
            int n = 0;
            for (int iz = 0; iz < 3; iz++)
                for (int ix = 0; ix < 3; ix++)
                {
                    float lx = local.center.x + (ix - 1) * 0.8f * halfX;
                    float lz = local.center.z + (iz - 1) * 0.8f * halfZ;
                    Vector3 w = t.TransformPoint(new Vector3(lx, 0f, lz));
                    sum += Ground(terrain, w.x, w.z);
                    n++;
                }
            return sum / Mathf.Max(1, n);
        }

        public static Bounds WorldBounds(GameObject go)
        {
            bool any = false;
            Vector3 min = Vector3.one * float.MaxValue, max = Vector3.one * float.MinValue;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                Bounds lb = RendererLocalBounds(r);
                for (int i = 0; i < 8; i++)
                {
                    Vector3 sign = new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f,
                        (i & 4) == 0 ? -1f : 1f);
                    Vector3 c = lb.center + Vector3.Scale(lb.extents, sign);
                    Vector3 w = r.transform.TransformPoint(c);
                    min = Vector3.Min(min, w);
                    max = Vector3.Max(max, w);
                    any = true;
                }
            }
            if (!any) return new Bounds(go.transform.position, Vector3.one);
            return new Bounds((min + max) * 0.5f, max - min);
        }

        // Bounds in the root object's local space (oriented footprint, unscaled root axes).
        static bool LocalBounds(GameObject go, out Bounds local)
        {
            Transform root = go.transform;
            bool any = false;
            Vector3 min = Vector3.one * float.MaxValue, max = Vector3.one * float.MinValue;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                Bounds lb = RendererLocalBounds(r);
                for (int i = 0; i < 8; i++)
                {
                    Vector3 sign = new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f,
                        (i & 4) == 0 ? -1f : 1f);
                    Vector3 c = lb.center + Vector3.Scale(lb.extents, sign);
                    Vector3 w = r.transform.TransformPoint(c);
                    Vector3 l = root.InverseTransformPoint(w);
                    min = Vector3.Min(min, l);
                    max = Vector3.Max(max, l);
                    any = true;
                }
            }
            local = any ? new Bounds((min + max) * 0.5f, max - min) : new Bounds(Vector3.zero, Vector3.zero);
            return any;
        }

        static Bounds RendererLocalBounds(Renderer r)
        {
            Bounds lb = r.localBounds;
            if (lb.size.sqrMagnitude >= 1e-9f) return lb;
            if (r is SkinnedMeshRenderer smr && smr.sharedMesh != null) return smr.sharedMesh.bounds;
            var mf = r.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null) return mf.sharedMesh.bounds;
            return new Bounds(Vector3.zero, Vector3.one * 0.01f);
        }

        static float PivotOffset(Bounds b, Transform t)
        {
            float dx = b.center.x - t.position.x, dz = b.center.z - t.position.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        static string F(Vector3 v)
        {
            return "(" + v.x.ToString("0.00") + ", " + v.y.ToString("0.00") + ", " + v.z.ToString("0.00") + ")";
        }
    }
}
