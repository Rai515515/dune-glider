// T74: the engine on the tail of the board. Uses Duet's BoardEngine.fbx when it exists; until then a simple
// twin brass turbine built from basic shapes.
using DuneGlider.Player;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class EngineArt
    {
        const string Model = ArtLookup.Root + "board/fbx/BoardEngine.fbx";

        public static void Attach(string folder, GameObject player, Transform board)
        {
            var mount = new GameObject("Engine");
            mount.transform.SetParent(board, false);
            mount.transform.localPosition = new Vector3(0f, 0.045f, -0.53f);   // behind the back foot
            var art = Art2.TrySpawn(Model, "BoardEngine", mount.transform);
            if (art == null) BuildSimple(folder, mount.transform);
            else ShareMaterial(art);

            var trail = player.AddComponent<EngineTrail>();
            trail.board = board;
            const string particles = "Universal Render Pipeline/Particles/Unlit";
            trail.fire = FxArt.Soft(folder, "EngineFire", particles, new Color(2.2f, 1.5f, 0.9f, 0.9f), FxArt.Puff(folder));
            trail.track = FxArt.Soft(folder, "BoardTrack", particles, new Color(0.42f, 0.30f, 0.17f, 0.5f), Track(folder));
        }

        // The two fans have no set of their own; they use the engine's metal.
        static void ShareMaterial(GameObject art)
        {
            Material metal = null;
            foreach (var r in art.GetComponentsInChildren<Renderer>(true))
                if (r.name.StartsWith("EngineMetal")) metal = r.sharedMaterial;
            foreach (var r in art.GetComponentsInChildren<Renderer>(true))
                if (r.name.StartsWith("Fan_") && metal != null) r.sharedMaterial = metal;
        }

        static void BuildSimple(string folder, Transform mount)
        {
            var brass = Metal(folder, "EngineBrass", new Color(0.72f, 0.50f, 0.22f), 0.55f);
            var dark = Metal(folder, "EngineDark", new Color(0.16f, 0.13f, 0.12f), 0.35f);
            var copper = Metal(folder, "EngineCopper", new Color(0.66f, 0.33f, 0.20f), 0.6f);
            foreach (float s in new[] { -1f, 1f })
            {
                Tube("Barrel", brass, mount, new Vector3(0.075f * s, 0.075f, 0f), 0.115f, 0.34f);
                Tube("Intake", dark, mount, new Vector3(0.075f * s, 0.075f, 0.172f), 0.095f, 0.012f);
                Tube("Ring", copper, mount, new Vector3(0.075f * s, 0.075f, 0.12f), 0.13f, 0.03f);
                Tube("Ring", copper, mount, new Vector3(0.075f * s, 0.075f, -0.09f), 0.13f, 0.03f);
                Tube("Exhaust", dark, mount, new Vector3(0.075f * s, 0.075f, -0.19f), 0.09f, 0.09f);
            }
            var tank = Tube("Tank", copper, mount, new Vector3(0f, 0.165f, 0.02f), 0.09f, 0.2f);
            tank.name = "Tank";
            var clamp = SceneCommon.Shape(PrimitiveType.Cube, "Clamp", dark, false);
            clamp.transform.SetParent(mount, false);
            clamp.transform.localPosition = new Vector3(0f, 0.012f, 0f);
            clamp.transform.localScale = new Vector3(0.24f, 0.03f, 0.1f);
        }

        // A round tube along the board. wide and lengthM in metres.
        static GameObject Tube(string name, Material material, Transform parent, Vector3 at, float wide, float lengthM)
        {
            var go = SceneCommon.Shape(PrimitiveType.Cylinder, name, material, false);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = new Vector3(wide, lengthM * 0.5f, wide);
            return go;
        }

        public static Material Metal(string folder, string name, Color colour, float smooth)
        {
            var m = SceneCommon.Lit(folder, name, colour);
            m.SetFloat("_Metallic", 0.75f);
            m.SetFloat("_Smoothness", smooth);
            EditorUtility.SetDirty(m);
            return m;
        }

        // Soft at both sides, even along its length.
        static Texture2D Track(string folder)
        {
            return FxArt.Paint(folder, "FxTrack", (x, y) => Mathf.SmoothStep(0f, 1f, (1f - Mathf.Abs(y)) * 2.2f));
        }
    }
}
