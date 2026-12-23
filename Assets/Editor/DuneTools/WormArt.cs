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
            if (burst != null) strike.burst = burst.transform;
            var ridge = Art2.TrySpawn(Art2.SandRidge, "SandRidge", root.transform);
            if (ridge != null) strike.ridge = ridge.transform;
            ai.strike = strike;
            AttachBirds(ai);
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
            strike.worm = AddAnimator(model, WormController, clips, "Breach", "Dive");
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

        static Animator AddAnimator(GameObject model, string path, Dictionary<string, AnimationClip> clips,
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
