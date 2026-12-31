// P2: checks on the built world after the story run: speakers on stage, nothing left without a material.
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        readonly List<string> unseenLines = new List<string>();

        void SceneChecks()
        {
            Step("speakers_on_stage", unseenLines.Count == 0, Time.time, string.Join(" / ", unseenLines.ToArray()));

            var broken = new List<string>();
            foreach (var r in FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;
                foreach (var m in r.sharedMaterials)
                {
                    if (m != null && m.shader != null && m.shader.name != "Hidden/InternalErrorShader") continue;
                    broken.Add(r.transform.root.name + "/" + r.name);
                    break;
                }
            }
            Step("materials_present", broken.Count == 0, Time.time,
                broken.Count + " without a working material " + string.Join(", ", broken.GetRange(0, Mathf.Min(8, broken.Count)).ToArray()));
        }
    }
}
