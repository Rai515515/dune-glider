// Builds the playable slice "The Ember Basin" from code. Needs DesertTerrainBuilder to run first.
using DuneGlider.Creatures;
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DuneTools
{
    public static class SliceSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Generated/Slice01.unity";
        const string Folder = DesertTerrainBuilder.Folder;

        [MenuItem("DuneTools/Build Slice Scene")]
        public static void Build()
        {
            TestSceneBuilder.EnsureFolder("Assets/Scenes/Generated");
            TestSceneBuilder.EnsureFolder(Folder);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var sun = SceneCommon.SunAndSky(Folder, 0.0022f);
            new GameObject("World").AddComponent<DayNightCycle>().sun = sun;
            SceneCommon.CreatePostProcess(Folder);

            var data = AssetDatabase.LoadAssetAtPath<TerrainData>(DesertTerrainBuilder.DataPath);
            if (data == null) throw new System.Exception("[DuneTools] FAIL: terrain data not found");
            var terrain = Terrain.CreateTerrainGameObject(data).GetComponent<Terrain>();
            var ground = new Material(TestSceneBuilder.FindShaderOrFail("Universal Render Pipeline/Terrain/Lit"));
            ground.EnableKeyword("_NORMALMAP");   // art test: sand ripples
            TestSceneBuilder.SaveAsset(ground, Folder + "/TerrainMat.mat");
            terrain.materialTemplate = ground;
            terrain.drawInstanced = true;

            BuildRocks(terrain);
            WorldPlacesBuilder.Build(terrain);
            SafeRockBuilder.BuildZones(terrain);

            // T31: player starts at home (07:00); 1.05 puts the capsule's feet on the ground.
            var spawn = OnGround(terrain, 420f, 266f, 1.05f);
            var player = SceneCommon.PlayerAndCamera(Folder, spawn);
            var camp = new GameObject("Camp");
            camp.transform.position = spawn;
            player.AddComponent<RespawnManager>().camp = camp.transform;

            ProgressionBuilder.Build(terrain, player); // T66-T71: clients, shops, beds, camp, map, saving

            // T46: the oasis water/art is built by SurroundingsBuilder in WorldPlacesBuilder.Build.

            BuildBurrower(terrain);
            TripBuilder.Build(terrain, Folder); // T74
            DesertLifeBuilder.BuildSmall(terrain); // T76
            LightFires(); // T77

            StageCheck.Run();   // P2: can the talking camera see each speaker?

            CameraRoofs.Add();  // P3: tent cloth stops the camera

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[DuneTools] SLICE SCENE OK: " + ScenePath);
        }

        static void BuildBurrower(Terrain terrain)
        {
            var worm = new GameObject("Burrower");
            worm.transform.position = OnGround(terrain, 300f, 1200f, 0f);
            var ai = worm.AddComponent<BurrowerAI>();

            // 1. Sand: ~40 dark-sand patches conforming to the dune surface (T58: soft edges, no hard squares).
            const string particles = "Universal Render Pipeline/Particles/Unlit";
            var puff = FxArt.Puff(Folder);
            var sandMat = FxArt.Soft(Folder, "SandPatch", "Universal Render Pipeline/Lit",
                new Color(0.50f, 0.36f, 0.21f, 0.6f), puff);

            var verts = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var tris = new System.Collections.Generic.List<int>();
            const int grid = 5;
            const int side = grid + 1;
            var rng = new System.Random(12345);
            for (int i = 0; i < 40; i++)
            {
                double ang = rng.NextDouble() * Mathf.PI * 2.0;
                double dist = Mathf.Sqrt((float)rng.NextDouble()) * 205.0;
                float x = (float)(System.Math.Cos(ang) * dist);
                float z = (float)(System.Math.Sin(ang) * dist);
                float yaw = (float)(rng.NextDouble() * 360.0) * Mathf.Deg2Rad;
                float scale = 4f + (float)rng.NextDouble() * 6f;
                float cy = Mathf.Cos(yaw), sy = Mathf.Sin(yaw);
                int baseIndex = verts.Count;
                for (int gz = 0; gz < side; gz++)
                    for (int gx = 0; gx < side; gx++)
                    {
                        float u = (gx / (float)grid - 0.5f) * scale;
                        float v = (gz / (float)grid - 0.5f) * scale;
                        float rx = u * cy + v * sy;
                        float rz = -u * sy + v * cy;
                        float wx = 850f + x + rx, wz = 850f + z + rz;
                        float wy = terrain.SampleHeight(new Vector3(wx, 0f, wz)) + terrain.transform.position.y + 0.05f;
                        verts.Add(new Vector3(x + rx, wy, z + rz));
                        uvs.Add(new Vector2(gx / (float)grid, gz / (float)grid));
                    }
                for (int gz = 0; gz < grid; gz++)
                    for (int gx = 0; gx < grid; gx++)
                    {
                        int a = baseIndex + gz * side + gx;
                        int b = a + 1, c = a + side, d = c + 1;
                        tris.Add(a); tris.Add(c); tris.Add(b);
                        tris.Add(b); tris.Add(c); tris.Add(d);
                    }
            }
            var patchMesh = new Mesh { name = "SandPatchMesh" };
            patchMesh.SetVertices(verts);
            patchMesh.SetUVs(0, uvs);
            patchMesh.SetTriangles(tris, 0);
            patchMesh.RecalculateNormals();
            patchMesh.RecalculateBounds();
            TestSceneBuilder.SaveAsset(patchMesh, Folder + "/SandPatchMesh.asset");

            var patches = new GameObject("SandPatches");
            patches.transform.position = new Vector3(850f, 0f, 850f);
            patches.AddComponent<MeshFilter>().sharedMesh = patchMesh;
            var patchLook = patches.AddComponent<MeshRenderer>();
            patchLook.sharedMaterial = sandMat;
            patchLook.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            patches.AddComponent<SandPatchField>();
            ai.sandPatches = patches.transform;

            // 3. Birds: small dark quads that lift off ahead of the player.
            var birdsGo = new GameObject("WormBirds");
            birdsGo.transform.SetParent(worm.transform, false);
            var birds = birdsGo.AddComponent<ParticleSystem>();
            var bmain = birds.main;
            bmain.loop = true;
            bmain.playOnAwake = false;
            bmain.startLifetime = 3f;
            bmain.startSpeed = new ParticleSystem.MinMaxCurve(4f, 9f);
            bmain.startSize = new ParticleSystem.MinMaxCurve(0.6f, 1.1f);
            bmain.startColor = new Color(0.07f, 0.06f, 0.06f, 1f);
            bmain.gravityModifier = 0f;
            bmain.maxParticles = 150;
            bmain.simulationSpace = ParticleSystemSimulationSpace.World;
            var bemission = birds.emission;
            bemission.enabled = false;
            var bshape = birds.shape;
            bshape.enabled = true;
            bshape.shapeType = ParticleSystemShapeType.Cone;
            bshape.angle = 30f;
            bshape.radius = 2.5f;
            bshape.rotation = new Vector3(-75f, 0f, 0f);
            var birdMat = FxArt.Soft(Folder, "WormBirds", particles, new Color(0.07f, 0.06f, 0.06f, 1f),
                FxArt.Bird(Folder));
            birdsGo.GetComponent<ParticleSystemRenderer>().sharedMaterial = birdMat;
            ai.birds = birds;

            // 4. Spray: sand bursts circling toward the player / at the player.
            var sprayGo = new GameObject("WormSpray");
            sprayGo.transform.SetParent(worm.transform, false);
            var spray = sprayGo.AddComponent<ParticleSystem>();
            var smain = spray.main;
            smain.loop = true;
            smain.playOnAwake = false;
            smain.startLifetime = 1.6f;
            smain.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
            smain.startSize = new ParticleSystem.MinMaxCurve(1.2f, 3.2f);
            smain.startColor = new Color(0.97f, 0.83f, 0.60f, 1f);
            smain.gravityModifier = 0.35f;
            smain.maxParticles = 300;
            smain.simulationSpace = ParticleSystemSimulationSpace.World;
            var semission = spray.emission;
            semission.enabled = false;
            var sshape = spray.shape;
            sshape.enabled = true;
            sshape.shapeType = ParticleSystemShapeType.Cone;
            sshape.angle = 25f;
            sshape.radius = 1.6f;
            sshape.rotation = new Vector3(-80f, 0f, 0f);
            var sprayMat = FxArt.Soft(Folder, "WormSpray", particles, new Color(1f, 1f, 1f, 0.85f), puff);
            sprayGo.GetComponent<ParticleSystemRenderer>().sharedMaterial = sprayMat;
            ai.spray = spray;

            // Final strike: a tall sand column placeholder that rises out of the ground.
            var burstMat = SceneCommon.Lit(Folder, "WormBurst", new Color(0.58f, 0.44f, 0.27f));
            var column = SceneCommon.Shape(PrimitiveType.Cube, "WormBurstColumn", burstMat, false);
            column.transform.localScale = new Vector3(2.6f, 0.1f, 2.6f);
            column.SetActive(false);
            ai.burstColumn = column.transform;
            WormArt.Attach(ai);
            worm.AddComponent<WormSightings>(); // T74
        }

        public static Vector3 OnGround(Terrain terrain, float x, float z, float above)
        {
            float y = terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
            return new Vector3(x, y + above, z);
        }

        internal static Material Flame(string name)    // saving a material again deletes the first one, so one name per use
        {
            return FxArt.Soft(Folder, name, "Universal Render Pipeline/Particles/Unlit",
                new Color(1.8f, 1.35f, 0.9f, 0.85f), FxArt.Puff(Folder));
        }

        // T77: every campfire burns.
        static void LightFires()
        {
            var flame = Flame("CampFlame");
            foreach (var name in new[] { "Campfire", "GuildCampfire", "CampProp_Rebel_Fire" })
            {
                var logs = GameObject.Find(name);
                if (logs == null) { Debug.LogWarning("[DuneTools] no fire place " + name); continue; }
                var go = new GameObject(name + "_Flames");
                go.transform.position = logs.transform.position + Vector3.up * 0.22f;
                var glow = go.AddComponent<FireGlow>();
                glow.flame = flame;
                glow.alwaysLit = name == "GuildCampfire";
            }
        }

        // T54: the real rock shelf. SafeZone must sit on the objects that carry the colliders.
        static void BuildRockShelf(Vector3 ground, int index)
        {
            var shelf = Art2.TrySpawn(Art2.SafeRock, "SafeRock_" + (index + 1), null);
            shelf.transform.position = ground + Vector3.up * 0.45f;   // T76: sand used to poke over the plates
            shelf.transform.rotation = Quaternion.Euler(0f, index * 120f, 0f) * shelf.transform.rotation;
            if (shelf.GetComponentsInChildren<MeshCollider>(true).Length == 0)
                foreach (var mf in shelf.GetComponentsInChildren<MeshFilter>(true))
                    if (mf.name.EndsWith("_LOD0")) mf.gameObject.AddComponent<MeshCollider>();
            foreach (var col in shelf.GetComponentsInChildren<MeshCollider>(true))
                col.gameObject.AddComponent<SafeZone>();
        }

        // The Duet rock shelf when it exists; until then SafeRockBuilder makes shelves from rock pieces.
        static void BuildRocks(Terrain terrain)
        {
            if (!Art2.Has(Art2.SafeRock)) return;
            for (int i = 0; i < DesertTerrainBuilder.Rocks.Length; i++)
            {
                var c = DesertTerrainBuilder.Rocks[i];
                BuildRockShelf(OnGround(terrain, c.x, c.y, 0f), i);
            }
        }
    }
}
