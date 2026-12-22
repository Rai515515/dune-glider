// T43 item 3: the dark-sand clue patches follow the dune surface instead of being flat quads.
// Re-samples terrain height under every vertex when the patch field moves/drifts.
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(MeshFilter))]
    public class SandPatchField : MonoBehaviour
    {
        public float lift = 0.18f;      // m above terrain (stops distance z-fighting)
        public float refresh = 0.4f;    // s between terrain re-samples

        Mesh mesh;
        Vector3[] vertices;
        float timer;

        void Awake()
        {
            var mf = GetComponent<MeshFilter>();
            if (mf != null) mesh = mf.mesh;
            if (mesh != null) vertices = mesh.vertices;
            Conform();
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = refresh;
            Conform();
        }

        void Conform()
        {
            if (mesh == null || vertices == null) return;
            Terrain terrain = Terrain.activeTerrain;
            if (terrain == null) return;
            Vector3 origin = transform.position;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 p = vertices[i];
                float wx = origin.x + p.x;
                float wz = origin.z + p.z;
                float wy = terrain.SampleHeight(new Vector3(wx, 0f, wz)) + terrain.transform.position.y + lift;
                p.y = wy - origin.y;
                vertices[i] = p;
            }
            mesh.vertices = vertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }
    }
}
