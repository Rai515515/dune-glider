// T59: a wooden trapdoor in the street and real steps in the guild room, built from simple pieces.
// They replace the look of the two brown boxes; the Duet hatch and stair models still win when present.
using DuneGlider.World;
using UnityEngine;

namespace DuneTools
{
    public static class GuildSteps
    {
        const string Folder = DesertTerrainBuilder.Folder;

        public static void Trapdoor(Vector3 ground)
        {
            var wood = SceneCommon.Lit(Folder, "HatchWood", new Color(0.36f, 0.23f, 0.13f));
            var frame = SceneCommon.Lit(Folder, "HatchFrame", new Color(0.55f, 0.45f, 0.34f));
            var iron = SceneCommon.Lit(Folder, "HatchIron", new Color(0.12f, 0.11f, 0.11f));
            var root = new GameObject("GuildTrapdoor").transform;
            root.rotation = Quaternion.Euler(0f, CityLayout.GuildYaw, 0f);
            root.position = ground + root.forward * 0.9f;   // clear of the porch

            const float width = 2.2f, depth = 1.7f, edge = 0.22f;
            Part(root, frame, new Vector3(0f, 0.04f, (depth + edge) * 0.5f), new Vector3(width + 2f * edge, 0.16f, edge));
            Part(root, frame, new Vector3(0f, 0.04f, -(depth + edge) * 0.5f), new Vector3(width + 2f * edge, 0.16f, edge));
            Part(root, frame, new Vector3((width + edge) * 0.5f, 0.04f, 0f), new Vector3(edge, 0.16f, depth));
            Part(root, frame, new Vector3(-(width + edge) * 0.5f, 0.04f, 0f), new Vector3(edge, 0.16f, depth));
            const int planks = 6;
            float each = width / planks;
            for (int i = 0; i < planks; i++)
                Part(root, wood, new Vector3(-width * 0.5f + each * (i + 0.5f), 0.03f + 0.008f * (i % 2), 0f),
                    new Vector3(each - 0.025f, 0.08f, depth - 0.02f));
            Part(root, iron, new Vector3(0f, 0.085f, 0.5f), new Vector3(width - 0.1f, 0.02f, 0.11f));
            Part(root, iron, new Vector3(0f, 0.085f, -0.5f), new Vector3(width - 0.1f, 0.02f, 0.11f));
            Part(root, iron, new Vector3(0f, 0.12f, -0.2f), new Vector3(0.34f, 0.05f, 0.05f)); // handle
        }

        // Steps climbing to a dark opening in the middle of the +Z wall.
        public static void Steps(Transform room)
        {
            var stone = SceneCommon.Lit(Folder, "GuildStepStone", new Color(0.5f, 0.4f, 0.3f));
            var dark = SceneCommon.Lit(Folder, "GuildStepDark", new Color(0.03f, 0.025f, 0.02f));
            const int steps = 8;
            const float rise = 0.26f, run = 0.3f, front = 12.6f;
            for (int i = 0; i < steps; i++)
            {
                float top = rise * (i + 1), z0 = front + run * i;
                Part(room, stone, new Vector3(0f, top * 0.5f, (z0 + 15f) * 0.5f),
                    new Vector3(2.4f, top, 15f - z0), true);
            }
            Part(room, dark, new Vector3(0f, rise * steps + 1.15f, 14.97f), new Vector3(1.8f, 2.3f, 0.08f));
        }

        static void Part(Transform parent, Material mat, Vector3 local, Vector3 size, bool solid = false)
        {
            var go = SceneCommon.Shape(PrimitiveType.Cube, "Part", mat, solid);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            go.transform.localScale = size;
        }
    }
}
