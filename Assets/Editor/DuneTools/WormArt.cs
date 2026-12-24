// T53: puts the worm, thrown sand, sand ridge and bird models on the Burrower when their files exist.
using System.Collections.Generic;
using DuneGlider.Creatures;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace DuneTools
{
    public static class WormArt
    {
        const string WormController = AnimationBuilder.Folder + "/Sandworm.controller";
        const string BirdController = AnimationBuilder.Folder + "/DesertBird.controller";

        public static void Attach(BurrowerAI ai)
        {
            var root = new GameObject("WormStrike");
            var strike = root.AddComponent<WormStrike>();
            AttachWorm(strike, root.transform);
            var burst = Art2.TrySpawn(Art2.SandBurst, "SandBurst", root.transform);
            if (burst != null)
            {
                strike.burst = burst.transform;
                Glow(burst);
            }
            var ridge = Art2.TrySpawn(Art2.SandRidge, "SandRidge", root.transform);
            if (ridge != null)
            {
                var wave = Art2.Clips(Art2.SandRidge);
                if (wave.ContainsKey("Ridge_Loop"))
                    AddAnimator(ridge, AnimationBuilder.Folder + "/SandRidge.controller", wave, "Ridge_Loop");
            }
            strike.ridge = ridge != null ? ridge.transform : SimpleRidge(root.transform); // T74
            ai.strike = strike;
            AttachBirds(ai);
        }

        // T77: thrown sand lets light through; without this its shaded side was dark brown.
        static void Glow(GameObject burst)
        {
            var made = new Dictionary<Material, Material>();
            foreach (var r in burst.GetComponentsInChildren<Renderer>(true))
            {
                var list = r.sharedMaterials;
                for (int i = 0; i < list.Length; i++)
                {
                    if (list[i] == null) continue;
                    if (!made.TryGetValue(list[i], out var light))
                    {
                        light = new Material(list[i]);
                        light.EnableKeyword("_EMISSION");
                        light.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                        light.SetTexture("_EmissionMap", light.GetTexture("_BaseMap"));
                        light.SetColor("_EmissionColor", new Color(0.62f, 0.58f, 0.52f));
                        TestSceneBuilder.SaveAsset(light, DesertTerrainBuilder.Folder + "/Burst_" + list[i].name + ".mat");
                        made[list[i]] = light;
                    }
                    list[i] = light;
                }
                r.sharedMaterials = list;
            }
        }

        // T74: until Duet's ridge arrives, a long heap of sand; the worm must be visible while it moves.
        static Transform SimpleRidge(Transform parent)
        {
            var sand = SceneCommon.Lit(DesertTerrainBuilder.Folder, "SandRidge", new Color(0.80f, 0.64f, 0.43f));
            var picture = AssetDatabase.LoadAssetAtPath<Texture2D>(DesertTerrainBuilder.Folder + "/SandDetail.png");
            if (picture != null)
            {
                sand.SetColor("_BaseColor", new Color(0.93f, 0.90f, 0.86f));
                sand.SetTexture("_BaseMap", picture);
                sand.SetTextureScale("_BaseMap", new Vector2(2f, 2f));
            }
            var ridge = new GameObject("SandRidge");
            ridge.transform.SetParent(parent, false);
            float[] along = { 3.4f, 0f, -3.6f, -7f }, wide = { 3.4f, 4.6f, 3.6f, 2.4f }, high = { 1.7f, 2.6f, 1.7f, 0.9f };
            for (int i = 0; i < along.Length; i++)
            {
                var heap = SceneCommon.Shape(PrimitiveType.Sphere, "Heap", sand, false);
                heap.transform.SetParent(ridge.transform, false);
                heap.transform.localPosition = new Vector3(i % 2 == 0 ? 0.25f : -0.2f, -0.15f, along[i]);
                heap.transform.localScale = new Vector3(wide[i], high[i], 7.5f);
            }
            return ridge.transform;
        }

        static void AttachWorm(WormStrike strike, Transform parent)
        {
            var model = Art2.TrySpawn(Art2.Worm, "SandwormModel", parent);
            if (model == null) return;
            var clips = Art2.Clips(Art2.Worm);
            if (!clips.ContainsKey("Breach") || !clips.ContainsKey("Dive"))
            {
                Debug.LogWarning("[Art2] Sandworm has no Breach/Dive clip - old sand column stays");
                Object.DestroyImmediate(model);
                return;
            }
            // The falling-sand sheets need see-through material; without it they look like planks.
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
                if (r.name.StartsWith("SandFall")) r.enabled = false;
            strike.canSwim = clips.ContainsKey("Swim_Loop");
            strike.worm = strike.canSwim ? AddAnimator(model, WormController, clips, "Breach", "Dive", "Swim_Loop")
                : AddAnimator(model, WormController, clips, "Breach", "Dive");
            strike.breachSeconds = clips["Breach"].length;
            strike.diveSeconds = clips["Dive"].length;
        }

        static void AttachBirds(BurrowerAI ai)
        {
            if (!Art2.Has(Art2.DesertBird)) return;
            var flock = new GameObject("BirdFlock");
            var bird = Art2.TrySpawn(Art2.DesertBird, "DesertBird", flock.transform);
            var clips = Art2.Clips(Art2.DesertBird);
            if (clips.ContainsKey("TakeOff") && clips.ContainsKey("Flap_Loop"))
            {
                AddAnimator(bird, BirdController, clips, "TakeOff", "Flap_Loop");
                ChainStates(BirdController, "TakeOff", "Flap_Loop");
            }
            bird.SetActive(false);
            ai.flock = flock.AddComponent<BirdFlock>();
        }

        internal static Animator AddAnimator(GameObject model, string path, Dictionary<string, AnimationClip> clips,
            params string[] states)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path) != null) AssetDatabase.DeleteAsset(path);
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
            foreach (var name in states)
                ctrl.layers[0].stateMachine.AddState(name).motion = clips[name];
            var animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();
            animator.runtimeAnimatorController = ctrl;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            return animator;
        }

        static void ChainStates(string path, string from, string to)
        {
            var states = AssetDatabase.LoadAssetAtPath<AnimatorController>(path).layers[0].stateMachine.states;
            AnimatorState a = null, b = null;
            foreach (var s in states)
            {
                if (s.state.name == from) a = s.state;
                if (s.state.name == to) b = s.state;
            }
            if (a == null || b == null) return;
            var next = a.AddTransition(b);
            next.hasExitTime = true;
            next.exitTime = 0.9f;
            next.duration = 0.1f;
        }
    }
}
