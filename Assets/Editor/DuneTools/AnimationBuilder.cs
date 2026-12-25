// T42: builds Animator Controllers from code for Sora and every NPC using the Quaternius UAL clips.
// Called by RebuildAll on every rebuild; the .controller files are generated, never hand-made.
using System.Collections.Generic;
using System.Linq;
using DuneGlider.Animation;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace DuneTools
{
    public static class AnimationBuilder
    {
        public const string Folder = "Assets/Generated/Animation";
        public const string SoraControllerPath = Folder + "/Sora.controller";
        public const string NpcControllerPath = Folder + "/NpcIdle.controller";
        public const string GuardControllerPath = Folder + "/NpcGuard.controller";

        // Clip names chosen from the libraries.
        const string IdleLoop = "Idle_Loop";
        const string WalkLoop = "Walk_Loop";
        const string JogLoop = "Jog_Fwd_Loop";
        const string SprintLoop = "Sprint_Loop";
        const string JumpStart = "Jump_Start";
        const string JumpLoop = "Jump_Loop";
        const string JumpLand = "Jump_Land";
        // T60: plain standing clip; BoardStance plants the feet and bends the knees on top of it.
        const string BoardSlide = "Idle_Loop";
        const string IdleTalk = "Idle_Talking_Loop";
        const string GuardIdle = "Idle_FoldArms_Loop";

        // Imports the libraries Humanoid, logs every clip name and builds all controllers.
        public static int Build()
        {
            int clipCount = UalImport.EnsureImported();
            TestSceneBuilder.EnsureFolder(Folder);
            var clips = LoadClips();
            Debug.Log("[AnimationBuilder] UAL clips available: " + clips.Count);
            if (clips.Count == 0)
            {
                Debug.LogError("[AnimationBuilder] no UAL clips found - controllers not built");
                return clipCount;
            }

            BuildSora(clips);
            BuildNpc(clips, NpcControllerPath, ClipOrFallback(clips, IdleLoop));
            BuildNpc(clips, GuardControllerPath, ClipOrFallback(clips, GuardIdle));
            AssetDatabase.SaveAssets();
            return clipCount;
        }

        static Dictionary<string, AnimationClip> LoadClips()
        {
            var map = new Dictionary<string, AnimationClip>();
            foreach (var path in new[] { UalImport.Ual1Fbx, UalImport.Ual2Fbx })
            {
                string baseName = System.IO.Path.GetFileNameWithoutExtension(path);
                foreach (var clip in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())
                {
                    if (clip.name.StartsWith("__preview__")) continue;
                    string raw = clip.name;
                    map[raw] = clip;
                    string[] parts = raw.Split('|', '/');
                    string simple = parts.Length > 1 ? parts[parts.Length - 1] : raw;
                    if (!map.ContainsKey(simple)) map[simple] = clip;
                    if (simple.StartsWith(baseName))
                    {
                        string rest = simple.Substring(baseName.Length).TrimStart('_', '|', '.', '-');
                        if (rest.Length > 0 && !map.ContainsKey(rest)) map[rest] = clip;
                    }
                }
            }
            return map;
        }

        static AnimationClip ClipOrFallback(Dictionary<string, AnimationClip> clips, string name)
        {
            if (clips.TryGetValue(name, out var clip)) return clip;
            Debug.LogError("[AnimationBuilder] missing UAL clip: " + name);
            if (clips.TryGetValue(IdleLoop, out var idle)) return idle;
            return clips.Values.FirstOrDefault();
        }

        static void BuildSora(Dictionary<string, AnimationClip> clips)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(SoraControllerPath) != null)
                AssetDatabase.DeleteAsset(SoraControllerPath);
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(SoraControllerPath);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("Airborne", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("Sliding", AnimatorControllerParameterType.Bool);
            BoardClipBuilder.AddParameters(ctrl);
            var sm = ctrl.layers[0].stateMachine;

            var idle = ClipOrFallback(clips, IdleLoop);
            var walk = ClipOrFallback(clips, WalkLoop);
            var jog = ClipOrFallback(clips, JogLoop);
            var sprint = ClipOrFallback(clips, SprintLoop);
            var slide = ClipOrFallback(clips, BoardSlide);

            var tree = new BlendTree
            {
                name = "Locomotion",
                blendType = BlendTreeType.Simple1D,
                blendParameter = "Speed",
                useAutomaticThresholds = false
            };
            AssetDatabase.AddObjectToAsset(tree, ctrl);
            float midSpeed = (CharacterAnimMath.DefaultWalkSpeed + CharacterAnimMath.DefaultRunSpeed) * 0.5f;
            AddChild(tree, idle, CharacterAnimMath.IdleThreshold, 1f);
            AddChild(tree, walk, CharacterAnimMath.WalkThreshold,
                CharacterAnimMath.PlaybackScale(CharacterAnimMath.DefaultWalkSpeed, CharacterAnimMath.WalkClipSpeed));
            AddChild(tree, jog, CharacterAnimMath.JogThreshold,
                CharacterAnimMath.PlaybackScale(midSpeed, CharacterAnimMath.JogClipSpeed));
            AddChild(tree, sprint, CharacterAnimMath.SprintThreshold,
                CharacterAnimMath.PlaybackScale(CharacterAnimMath.DefaultRunSpeed, CharacterAnimMath.SprintClipSpeed));

            var loco = sm.AddState("Locomotion");
            loco.motion = tree;
            sm.defaultState = loco;

            var jumpStart = sm.AddState("JumpStart");
            jumpStart.motion = ClipOrFallback(clips, JumpStart);
            var jumpLoop = sm.AddState("JumpLoop");
            jumpLoop.motion = ClipOrFallback(clips, JumpLoop);
            var jumpLand = sm.AddState("JumpLand");
            jumpLand.motion = ClipOrFallback(clips, JumpLand);
            jumpLand.speed = 1.3f;
            var board = sm.AddState("BoardStance");
            board.motion = slide;

            var toJump = loco.AddTransition(jumpStart);
            toJump.hasExitTime = false; toJump.duration = 0.12f; toJump.hasFixedDuration = true;
            toJump.AddCondition(AnimatorConditionMode.If, 0f, "Airborne");

            var toBoard = loco.AddTransition(board);
            toBoard.hasExitTime = false; toBoard.duration = 0.22f; toBoard.hasFixedDuration = true;
            toBoard.AddCondition(AnimatorConditionMode.If, 0f, "Sliding");

            var toFall = jumpStart.AddTransition(jumpLoop);
            toFall.hasExitTime = false; toFall.duration = 0.18f; toFall.hasFixedDuration = true;
            toFall.AddCondition(AnimatorConditionMode.Less, 0.1f, "VerticalSpeed");

            var jumpStartLand = jumpStart.AddTransition(jumpLand);
            jumpStartLand.hasExitTime = false; jumpStartLand.duration = 0.12f; jumpStartLand.hasFixedDuration = true;
            jumpStartLand.AddCondition(AnimatorConditionMode.IfNot, 0f, "Airborne");

            var fallLand = jumpLoop.AddTransition(jumpLand);
            fallLand.hasExitTime = false; fallLand.duration = 0.12f; fallLand.hasFixedDuration = true;
            fallLand.AddCondition(AnimatorConditionMode.IfNot, 0f, "Airborne");

            var landToLoco = jumpLand.AddTransition(loco);
            landToLoco.hasExitTime = true; landToLoco.exitTime = 0.75f;
            landToLoco.duration = 0.25f; landToLoco.hasFixedDuration = true;

            var landToJump = jumpLand.AddTransition(jumpStart);
            landToJump.hasExitTime = false; landToJump.duration = 0.10f; landToJump.hasFixedDuration = true;
            landToJump.AddCondition(AnimatorConditionMode.If, 0f, "Airborne");

            var boardToLoco = board.AddTransition(loco);
            boardToLoco.hasExitTime = false; boardToLoco.duration = 0.25f; boardToLoco.hasFixedDuration = true;
            boardToLoco.AddCondition(AnimatorConditionMode.IfNot, 0f, "Sliding");
            BoardClipBuilder.Apply(ctrl, board, loco); // T55: real riding clips when the file exists

            Debug.Log("[AnimationBuilder] Sora controller: blend Idle=" + idle.name + " Walk=" + walk.name +
                      " Jog=" + jog.name + " Sprint=" + sprint.name + " thresholds 0/0.5/0.75/1" +
                      "; Jump=" + jumpStart.motion.name + "/" + jumpLoop.motion.name + "/" + jumpLand.motion.name +
                      "; BoardStance=" + slide.name);
        }

        static void AddChild(BlendTree tree, AnimationClip clip, float threshold, float timeScale)
        {
            tree.AddChild(clip, threshold);
            var children = tree.children;
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i].motion == clip && Mathf.Abs(children[i].threshold - threshold) < 0.0001f)
                    children[i].timeScale = timeScale;
            }
            tree.children = children;
        }

        static void Gait(AnimatorStateMachine sm, AnimatorState idle, string name, AnimationClip clip, int value, float speed)
        {
            var state = sm.AddState(name);
            state.motion = clip;
            state.speed = speed;
            var go = idle.AddTransition(state);
            go.hasExitTime = false; go.duration = 0.2f; go.hasFixedDuration = true;
            go.AddCondition(AnimatorConditionMode.Equals, value, "Gait");
            var stop = state.AddTransition(idle);
            stop.hasExitTime = false; stop.duration = 0.25f; stop.hasFixedDuration = true;
            stop.AddCondition(AnimatorConditionMode.NotEqual, value, "Gait");
        }

        static void BuildNpc(Dictionary<string, AnimationClip> clips, string path, AnimationClip idleClip)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path) != null)
                AssetDatabase.DeleteAsset(path);
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
            ctrl.AddParameter("Talking", AnimatorControllerParameterType.Bool);
            var sm = ctrl.layers[0].stateMachine;

            var idle = sm.AddState("Idle");
            idle.motion = idleClip;
            sm.defaultState = idle;
            var talk = sm.AddState("Talk");
            talk.motion = ClipOrFallback(clips, IdleTalk);

            // T84: people who walk and run.
            ctrl.AddParameter("Gait", AnimatorControllerParameterType.Int);
            Gait(sm, idle, "Walk", ClipOrFallback(clips, WalkLoop), 1, 1f);
            Gait(sm, idle, "Run", ClipOrFallback(clips, JogLoop), 2, 4.4f / CharacterAnimMath.JogClipSpeed);

            var toTalk = idle.AddTransition(talk);
            toTalk.hasExitTime = false; toTalk.duration = 0.3f; toTalk.hasFixedDuration = true;
            toTalk.AddCondition(AnimatorConditionMode.If, 0f, "Talking");

            var toIdle = talk.AddTransition(idle);
            toIdle.hasExitTime = false; toIdle.duration = 0.3f; toIdle.hasFixedDuration = true;
            toIdle.AddCondition(AnimatorConditionMode.IfNot, 0f, "Talking");

            Debug.Log("[AnimationBuilder] NPC controller " + path + ": Idle=" + idleClip.name + " Talk=" + talk.motion.name);
        }
    }
}
