// T76: fills the empty desert with Duet's ruins, bones, cairns, plants, stones and animals.
// Big landmarks get level ground (BuildLandmarks, before the terrain is settled); small things follow the slope.
using System.Collections.Generic;
using DuneGlider.Creatures;
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class DesertLifeBuilder
    {
        const string Ruins = ArtLookup.Root + "env_ruins/fbx/", Scatter = ArtLookup.Root + "env_scatter/fbx/",
            Flora = ArtLookup.Root + "env_flora/fbx/";

        struct Mark
        {
            public string Path;
            public float X, Z, Yaw, Scale;
        }

        static Mark M(string path, float x, float z, float yaw, float scale = 1f)
        {
            return new Mark { Path = path, X = x, Z = z, Yaw = yaw, Scale = scale };
        }

        // Next to the usual roads, so there is always something on the horizon.
        static readonly Mark[] Landmarks =
        {
            M(Ruins + "RuinDoor.fbx", 548f, 408f, 215f, 1.35f),      // gate to tent A
            M(Ruins + "RuinColumn.fbx", 566f, 426f, 40f, 1.2f),
            M(Ruins + "RuinWall.fbx", 530f, 428f, 120f, 1.2f),
            M(Scatter + "RibBones.fbx", 742f, 600f, 70f, 2.2f),      // the desert's biggest bones
            M(Scatter + "RibBones.fbx", 1100f, 890f, 200f, 1.7f),
            M(Ruins + "RuinColumn.fbx", 1130f, 1010f, 300f, 1.3f),   // tent B to the camp
            M(Ruins + "RuinWall.fbx", 1148f, 1030f, 60f, 1.3f),
            M(Ruins + "RuinDoor.fbx", 460f, 720f, 20f, 1.5f),        // far west, for explorers
            M(Ruins + "RuinColumn.fbx", 440f, 742f, 100f, 1.3f),
            M(Ruins + "RuinWall.fbx", 1290f, 640f, 330f, 1.4f),      // far east
            M(Scatter + "RibBones.fbx", 880f, 1230f, 10f, 2.0f)
        };

        // Travel markers from the gate to the camp, and to the oasis.
        static readonly Vector2[] Cairns =
        {
            new Vector2(425f, 330f), new Vector2(478f, 398f), new Vector2(530f, 480f), new Vector2(592f, 580f),
            new Vector2(700f, 660f), new Vector2(1040f, 1034f), new Vector2(1098f, 1092f), new Vector2(1160f, 1150f),
            new Vector2(1210f, 1206f), new Vector2(980f, 1040f), new Vector2(640f, 730f), new Vector2(660f, 830f),
            new Vector2(720f, 960f), new Vector2(810f, 1040f)
        };

        public static void BuildLandmarks(Terrain terrain)
        {
            int n = 0;
            foreach (var m in Landmarks)
            {
                if (!Art2.Has(m.Path)) continue;
                var go = ArtLookup.Spawn(m.Path, PrimitiveType.Cube, Vector3.one, Color.grey, "Landmark_" + (++n));
                go.transform.localScale = Vector3.one * m.Scale;
                SolidArt.Add(go);
                PlacementHelper.PlaceOnTerrain(terrain, go, m.X, m.Z, m.Yaw);
            }
        }

        public static void BuildSmall(Terrain terrain)
        {
            var parent = new GameObject("DesertLife").transform;
            var rng = new System.Random(4711);
            int count = 0;
            foreach (var c in Cairns)
                if (Put(terrain, parent, Scatter + "Cairn.fbx", c.x, c.y, (float)rng.NextDouble() * 360f, 1.5f, 0.006f, false)) count++;

            // kind, how many, smallest and biggest size, screen size where it disappears
            count += Sow(terrain, parent, rng, Scatter + "StonePatch.fbx", 55, 0.9f, 1.7f, 0.010f);
            count += Sow(terrain, parent, rng, Scatter + "PebblePatch.fbx", 45, 1.0f, 1.8f, 0.014f);
            count += Sow(terrain, parent, rng, Flora + "ShrubDry.fbx", 60, 0.9f, 1.5f, 0.009f);
            count += Sow(terrain, parent, rng, Flora + "ShrubGreen.fbx", 30, 0.9f, 1.4f, 0.009f);
            count += Sow(terrain, parent, rng, Flora + "ThornBush.fbx", 32, 0.9f, 1.4f, 0.009f);
            count += Sow(terrain, parent, rng, Flora + "DeadTree.fbx", 14, 0.9f, 1.5f, 0.008f);
            count += Sow(terrain, parent, rng, Flora + "Acacia.fbx", 12, 0.8f, 1.2f, 0.008f);
            count += Sow(terrain, parent, rng, Flora + "Aloe.fbx", 26, 1.0f, 1.8f, 0.012f);
            count += Sow(terrain, parent, rng, ArtLookup.Root + "env_oasis/fbx/GrassTuftB.fbx", 60, 1.0f, 1.8f, 0.014f);
            // Rare patches of the flowers the powder is made from.
            foreach (var spot in new[] { new Vector2(742f, 790f), new Vector2(470f, 735f), new Vector2(1300f, 655f) })
                for (int i = 0; i < 9; i++)
                    if (Put(terrain, parent, Flora + "PetalFlowers.fbx", spot.x + (float)rng.NextDouble() * 9f - 4.5f,
                            spot.y + (float)rng.NextDouble() * 9f - 4.5f, (float)rng.NextDouble() * 360f, 1.4f, 0.012f, false)) count++;
            Animals(terrain, rng);
            Debug.Log("[DuneTools] DESERT LIFE OK small=" + count);
        }

        static int Sow(Terrain terrain, Transform parent, System.Random rng, string path, int many, float small, float big,
            float cull)
        {
            if (!Art2.Has(path)) return 0;
            int done = 0;
            for (int tries = 0; done < many && tries < many * 12; tries++)
            {
                // Two of three stand near the road between city and camp.
                float along = (float)rng.NextDouble(), side = ((float)rng.NextDouble() - 0.5f) * 2f;
                bool road = rng.NextDouble() < 0.66;
                float x = road ? 400f + along * 860f + side * 150f : 70f + (float)rng.NextDouble() * 1396f;
                float z = road ? 300f + along * 960f - side * 150f : 70f + (float)rng.NextDouble() * 1396f;
                if (!Free(terrain, x, z)) continue;
                float scale = Mathf.Lerp(small, big, (float)rng.NextDouble());
                if (Put(terrain, parent, path, x, z, (float)rng.NextDouble() * 360f, scale, cull, true)) done++;
            }
            return done;
        }

        // Not in the city, the camp, on tents, rocks or in the pool.
        static bool Free(Terrain terrain, float x, float z)
        {
            var p = new Vector2(x, z);
            if (Vector2.Distance(p, CityLayout.Center) < 112f || Vector2.Distance(p, new Vector2(420f, 260f)) < 24f) return false;
            if (Vector2.Distance(p, new Vector2(1250f, 1250f)) < 34f || Vector2.Distance(p, DesertTerrainBuilder.Oasis) < 24f) return false;
            if (Vector2.Distance(p, new Vector2(650f, 650f)) < 14f || Vector2.Distance(p, new Vector2(1000f, 1000f)) < 14f) return false;
            foreach (var r in DesertTerrainBuilder.Rocks) if (Vector2.Distance(p, r) < 36f) return false;
            foreach (var m in Landmarks) if (Vector2.Distance(p, new Vector2(m.X, m.Z)) < 13f) return false;
            Vector3 size = terrain.terrainData.size;
            return terrain.terrainData.GetSteepness(x / size.x, z / size.z) < 24f;
        }

        static GameObject Put(Terrain terrain, Transform parent, string path, float x, float z, float yaw, float scale,
            float cull, bool tilt)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) return null;
            var go = ArtLookup.Spawn(path, PrimitiveType.Cube, Vector3.one, Color.grey,
                System.IO.Path.GetFileNameWithoutExtension(path));
            Vector3 size = terrain.terrainData.size;
            Vector3 up = terrain.terrainData.GetInterpolatedNormal(x / size.x, z / size.z);
            if (!tilt) up = Vector3.up;
            go.transform.localScale = go.transform.localScale * scale;
            go.transform.SetPositionAndRotation(SliceSceneBuilder.OnGround(terrain, x, z, 0f),
                Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, yaw, 0f) * go.transform.rotation);
            go.transform.SetParent(parent, true);
            foreach (var lod in go.GetComponentsInChildren<ArtLod>(true)) lod.cullFraction = cull;
            foreach (var group in go.GetComponentsInChildren<LODGroup>(true))
            {
                var levels = group.GetLODs();
                if (levels.Length > 0) levels[levels.Length - 1].screenRelativeTransitionHeight = cull;
                for (int i = levels.Length - 2; i >= 0; i--)
                    levels[i].screenRelativeTransitionHeight =
                        Mathf.Max(levels[i].screenRelativeTransitionHeight, levels[i + 1].screenRelativeTransitionHeight + 0.01f);
                group.SetLODs(levels);
            }
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                if (scale < 1.3f && r.name.Contains("Pebble")) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        static readonly Dictionary<string, RuntimeAnimatorController> controllers =
            new Dictionary<string, RuntimeAnimatorController>();

        static void Animals(Terrain terrain, System.Random rng)
        {
            controllers.Clear();
            Herd(terrain, rng, "creature_hare/fbx/DesertHare.fbx", 10, 1.7f, "Idle", "Hop", "Run", 1.6f, 11f, 26f);
            Herd(terrain, rng, "creature_fox/fbx/DesertFox.fbx", 7, 1.7f, "Idle", "Trot", "Run", 1.5f, 10f, 30f);
            Herd(terrain, rng, "creature_lizard/fbx/SpinyLizard.fbx", 8, 2.2f, "Bask", "Walk", "Dart", 0.4f, 5f, 9f);
            Herd(terrain, rng, "creature_rat/fbx/DesertRat.fbx", 10, 1.3f, "Idle", "Walk", "Run", 0.35f, 3f, 6f);
            Herd(terrain, rng, "creature_scorpion/fbx/DesertScorpion.fbx", 8, 1.8f, "Idle", "Walk", "Walk", 0.12f, 0.4f, 3f);

            // Camels rest at the camp, the oasis, the city gate and with the travellers. They are not afraid.
            Vector2 gate = CityLayout.Center + CityLayout.Outward * 104f - CityLayout.SideDir * 13f;
            var spots = new[]
            {
                new Vector4(1262f, 1254f, 200f, 0f), new Vector4(1266f, 1251f, 170f, 1f), new Vector4(742f, 744f, 40f, 0f),
                new Vector4(gate.x, gate.y, 70f, 0f), new Vector4(gate.x + 4f, gate.y - 3f, 110f, 1f),
                new Vector4(1096f, 1070f, 250f, 1f), new Vector4(552f, 533f, 150f, 0f)
            };
            foreach (var s in spots)
            {
                var camel = Animal(terrain, "creature_camel/fbx/PackCamel.fbx", "PackCamel", s.x, s.y, s.z, 1f,
                    s.w > 0.5f ? "Sit_Idle" : "Idle");
                if (camel == null) continue;
                var body = camel.AddComponent<CapsuleCollider>();
                body.direction = 2;
                body.center = new Vector3(0f, 1.1f, 0f);
                body.height = 2.6f;
                body.radius = 0.6f;
            }
        }

        static void Herd(Terrain terrain, System.Random rng, string file, int many, float scale, string idle, string walk,
            string run, float walkSpeed, float runSpeed, float fear)
        {
            for (int i = 0, tries = 0; i < many && tries < 300; tries++)
            {
                float along = (float)rng.NextDouble(), side = ((float)rng.NextDouble() - 0.5f) * 200f;
                float x = 420f + along * 800f + side, z = 330f + along * 880f - side;
                if (!Free(terrain, x, z)) continue;
                i++;
                var go = Animal(terrain, file, System.IO.Path.GetFileNameWithoutExtension(file) + "_" + i, x, z,
                    (float)rng.NextDouble() * 360f, scale, idle, walk, run);
                if (go == null) return;
                var critter = go.AddComponent<Critter>();
                critter.animator = go.GetComponentInChildren<Animator>(true);
                critter.idle = idle;
                critter.walk = walk;
                critter.run = run;
                critter.walkSpeed = walkSpeed;
                critter.runSpeed = runSpeed;
                critter.fearRadius = fear;
            }
        }

        // An empty root (faces +Z, stands on the sand) with the model inside, playing its first clip.
        static GameObject Animal(Terrain terrain, string file, string name, float x, float z, float yaw, float scale,
            params string[] states)
        {
            string path = ArtLookup.Root + file;
            if (!Art2.Has(path)) return null;
            var clips = Art2.Clips(path);
            foreach (var s in states)
                if (!clips.ContainsKey(s)) { Debug.LogWarning("[DuneTools] " + file + " has no clip " + s); return null; }
            var root = new GameObject(name);
            var model = ArtLookup.Spawn(path, PrimitiveType.Cube, Vector3.one, Color.grey, "Model");
            model.transform.SetParent(root.transform, false);
            // One controller for the whole herd; building it again would take it away from the first animals.
            string key = System.IO.Path.GetFileNameWithoutExtension(file) + "_" + states[0];
            Animator animator;
            if (controllers.TryGetValue(key, out var ready) && ready != null)
            {
                animator = model.GetComponent<Animator>();
                if (animator == null) animator = model.AddComponent<Animator>();
                animator.runtimeAnimatorController = ready;
                animator.applyRootMotion = false;
            }
            else
            {
                animator = WormArt.AddAnimator(model, AnimationBuilder.Folder + "/" + key + ".controller", clips, states);
                controllers[key] = animator.runtimeAnimatorController;
            }
            animator.cullingMode = AnimatorCullingMode.CullCompletely;
            root.transform.localScale = Vector3.one * scale;
            root.transform.position = SliceSceneBuilder.OnGround(terrain, x, z, 0f);
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            foreach (var lod in root.GetComponentsInChildren<ArtLod>(true)) lod.cullFraction = 0.008f;
            return root;
        }
    }
}
