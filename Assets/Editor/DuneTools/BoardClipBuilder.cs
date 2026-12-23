// T55: replaces Sora's still crouch on the board with real riding clips when Sora_BoardClips.fbx exists.
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace DuneTools
{
    public static class BoardClipBuilder
    {
        // Parameters set by PlayerAnimation: Lean -1..1 (left..right), BoardSpeed 0..1, BoardAir.
        public static void AddParameters(AnimatorController ctrl)
        {
            ctrl.AddParameter("Lean", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("BoardSpeed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("BoardAir", AnimatorControllerParameterType.Bool);
        }

        public static void Apply(AnimatorController ctrl, AnimatorState board, AnimatorState loco)
        {
            if (!Art2.Has(Art2.BoardClips)) return;
            var clips = Art2.Clips(Art2.BoardClips);
            foreach (var need in new[] { "Board_Ride_Loop", "Board_CarveLeft_Loop", "Board_CarveRight_Loop" })
                if (!clips.ContainsKey(need))
                {
                    Debug.LogWarning("[Art2] missing clip " + need + " - old board crouch stays");
                    return;
                }

            var carve = Tree(ctrl, "Carve", "Lean");
            carve.AddChild(clips["Board_CarveLeft_Loop"], -1f);
            carve.AddChild(Straight(ctrl, clips), 0f);
            carve.AddChild(clips["Board_CarveRight_Loop"], 1f);
            board.motion = carve;

            var sm = ctrl.layers[0].stateMachine;
            if (!clips.ContainsKey("Board_Air_Loop") || !clips.ContainsKey("Board_Land")) return;
            var air = sm.AddState("BoardAir");
            air.motion = clips["Board_Air_Loop"];
            var land = sm.AddState("BoardLand");
            land.motion = clips["Board_Land"];

            Link(board, air, 0.12f).AddCondition(AnimatorConditionMode.If, 0f, "BoardAir");
            Link(air, land, 0.06f).AddCondition(AnimatorConditionMode.IfNot, 0f, "BoardAir");
            var done = land.AddTransition(board);
            done.hasExitTime = true; done.exitTime = 0.8f; done.duration = 0.15f; done.hasFixedDuration = true;
            Link(air, loco, 0.2f).AddCondition(AnimatorConditionMode.IfNot, 0f, "Sliding");
            Link(land, loco, 0.2f).AddCondition(AnimatorConditionMode.IfNot, 0f, "Sliding");
        }

        // Riding straight: relaxed at normal speed, tucked when fast.
        static Motion Straight(AnimatorController ctrl, Dictionary<string, AnimationClip> clips)
        {
            if (!clips.ContainsKey("Board_Tuck_Loop")) return clips["Board_Ride_Loop"];
            var tree = Tree(ctrl, "Straight", "BoardSpeed");
            tree.AddChild(clips["Board_Ride_Loop"], 0.45f);
            tree.AddChild(clips["Board_Tuck_Loop"], 0.95f);
            return tree;
        }

        static BlendTree Tree(AnimatorController ctrl, string name, string parameter)
        {
            var tree = new BlendTree
            {
                name = name, blendType = BlendTreeType.Simple1D, blendParameter = parameter, useAutomaticThresholds = false
            };
            AssetDatabase.AddObjectToAsset(tree, ctrl);
            return tree;
        }

        static AnimatorStateTransition Link(AnimatorState from, AnimatorState to, float seconds)
        {
            var t = from.AddTransition(to);
            t.hasExitTime = false; t.duration = seconds; t.hasFixedDuration = true;
            return t;
        }
    }
}
