// T49: switches art LOD renderers by screen size when a model has no imported LODGroup.
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace DuneGlider.World
{
    public class ArtLod : MonoBehaviour
    {
        public Renderer[] renderers;
        public float lod0Fraction = 0.30f; // screen height fraction where LOD0 stops
        public float lod1Fraction = 0.10f; // screen height fraction where LOD1 stops
        public float cullFraction = 0f;    // T76: smaller than this on the screen = not drawn at all
        public float refresh = 0.2f;

        class Family
        {
            public readonly Dictionary<int, Renderer> byLevel = new Dictionary<int, Renderer>();
        }

        readonly List<Family> families = new List<Family>();
        Camera cam;
        float timer;
        float size;

        void Awake()
        {
            if (renderers == null) return;
            var map = new Dictionary<string, Family>();
            foreach (var r in renderers)
            {
                if (r == null) continue;
                string n = r.name;
                var mf = r.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null) n = mf.sharedMesh.name;
                var m = Regex.Match(n, @"_LOD(\d+)$");
                if (!m.Success) continue;
                int lv = int.Parse(m.Groups[1].Value);
                string key = n.Substring(0, m.Index);
                if (!map.TryGetValue(key, out var fam))
                {
                    fam = new Family();
                    map[key] = fam;
                    families.Add(fam);
                }
                fam.byLevel[lv] = r;
            }
            if (families.Count == 0) { enabled = false; return; }
            foreach (var r in renderers)
                if (r != null) size = Mathf.Max(size, r.bounds.size.magnitude);
            Apply();
        }

        void OnEnable() { timer = 0f; Apply(); }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = refresh;
            Apply();
        }

        void Apply()
        {
            if (families.Count == 0 || renderers == null) return;
            if (cam == null) cam = Camera.main;
            if (cam == null) return;
            Bounds b = renderers[0] != null ? renderers[0].bounds : new Bounds(transform.position, Vector3.one);
            float dist = Mathf.Max(0.5f, Vector3.Distance(cam.transform.position, b.center));
            float frac = size / (2f * dist * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad));
            int target = frac >= lod0Fraction ? 0 : frac >= lod1Fraction ? 1 : 2;
            if (frac < cullFraction)
            {
                foreach (var r in renderers) if (r != null) r.enabled = false;
                return;
            }
            foreach (var fam in families)
            {
                int chosen = -1;
                if (fam.byLevel.ContainsKey(target)) chosen = target;
                else
                {
                    int bestAbove = int.MaxValue, bestBelow = -1;
                    foreach (int lv in fam.byLevel.Keys)
                    {
                        if (lv > target && lv < bestAbove) bestAbove = lv;
                        if (lv < target && lv > bestBelow) bestBelow = lv;
                    }
                    chosen = bestAbove != int.MaxValue ? bestAbove : bestBelow;
                }
                foreach (var kv in fam.byLevel)
                    if (kv.Value != null) kv.Value.enabled = kv.Key == chosen;
            }
        }
    }
}
