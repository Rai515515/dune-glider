// ART TEST ONLY (branch art-test/people-v2). Runs in the built player with -peopleshoot <folder>:
// poses every person with the game's clips, photographs them and notes anything that looks broken.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace DuneGlider.UI
{
    public class PeopleShoot : MonoBehaviour
    {
        public GameObject[] people;
        public AnimationClip[] clips;       // idle, walk, jog, talk
        public AnimationClip[] boardClips;

        readonly StringBuilder report = new StringBuilder();
        string dir;
        Camera cam;
        PlayableGraph graph;

        IEnumerator Start()
        {
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-peopleshoot") dir = args[i + 1];
            if (dir == null) yield break;
            Directory.CreateDirectory(dir);
            cam = Camera.main;
            Application.runInBackground = true;
            QualitySettings.shadowDistance = 30f;
            report.AppendLine("graphics: " + SystemInfo.graphicsDeviceName + " / " + SystemInfo.graphicsDeviceType);
            foreach (var p in people) p.SetActive(false);

            foreach (var p in people)
            {
                p.SetActive(true);
                var anim = p.GetComponentInChildren<Animator>();
                anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                anim.applyRootMotion = false;
                anim.runtimeAnimatorController = null;
                var custom = p.GetComponentsInChildren<MonoBehaviour>(true);
                foreach (var c in custom) c.enabled = false;
                var lodGroup = p.GetComponentInChildren<LODGroup>(true);
                if (lodGroup) lodGroup.enabled = false;
                report.AppendLine("== " + p.name);
                // Close-ups: without this, Unity skips meshes whose T-pose bounds are off screen (lowered hands).
                foreach (var r in p.GetComponentsInChildren<SkinnedMeshRenderer>(true)) r.updateWhenOffscreen = true;

                Lod(p, 0);
                Pose(anim, clips[0], 0.2f);
                Measure(p, anim, "idle");
                var head = anim.GetBoneTransform(HumanBodyBones.Head);
                Vector3 h = head.position + Vector3.up * 0.07f;
                yield return Shot(p.name + "_1full", new Vector3(0f, 1.05f, 3.6f), new Vector3(0f, 0.93f, 0f), 32f);
                yield return Shot(p.name + "_2face", h + new Vector3(0.28f, 0.02f, 0.82f), h, 28f);
                Face(p, 100f);
                yield return Shot(p.name + "_3blink", h + new Vector3(0.28f, 0.02f, 0.82f), h, 28f);
                Face(p, 0f);
                Mouth(p, 100f);
                Vector3 mouth = head.position + Vector3.up * -0.055f + Vector3.forward * 0.08f;
                yield return Shot(p.name + "_3talk", mouth + new Vector3(0.12f, 0f, 0.75f), mouth, 12f);
                Mouth(p, 0f);
                yield return Shot(p.name + "_3shut", mouth + new Vector3(0.12f, 0f, 0.75f), mouth, 12f);
                yield return Shot(p.name + "_4back", new Vector3(1.6f, 1.3f, -3.2f), new Vector3(0f, 0.93f, 0f), 32f);
                string[] names = { "idle", "walk", "jog", "talk" };
                for (int c = 1; c < clips.Length; c++)
                {
                    if (!clips[c]) continue;
                    foreach (float t in new[] { 0.1f, 0.6f })
                    {
                        Pose(anim, clips[c], t);
                        Measure(p, anim, names[c] + " " + t);
                    }
                    Pose(anim, clips[c], 0.3f);
                    yield return Shot(p.name + "_5" + names[c], new Vector3(2.9f, 1.15f, 2.0f), new Vector3(0f, 0.93f, 0f), 32f);
                }
                Pose(anim, clips[1], 0.8f);
                yield return Shot(p.name + "_5walkb", new Vector3(2.9f, 1.15f, 2.0f), new Vector3(0f, 0.93f, 0f), 32f);
                foreach (bool fist in new[] { false, true })
                {
                    Pose(anim, clips[0], 0.2f);
                    if (fist) Fist(anim);
                    foreach (var side in new[] { HumanBodyBones.LeftHand, HumanBodyBones.RightHand })
                    {
                        var hand = anim.GetBoneTransform(side);
                        var tip = anim.GetBoneTransform(side == HumanBodyBones.LeftHand
                            ? HumanBodyBones.LeftMiddleProximal : HumanBodyBones.RightMiddleProximal);
                        Vector3 at = tip ? Vector3.Lerp(hand.position, tip.position, 1.1f) : hand.position;
                        float sx = Mathf.Sign(at.x - p.transform.position.x);
                        string tag = p.name + "_8" + (fist ? "fist" : "open") + (side == HumanBodyBones.LeftHand ? "L" : "R");
                        yield return Shot(tag + "a", at + new Vector3(sx * 0.6f, 0.08f, 0.18f), at, 20f);
                        yield return Shot(tag + "b", at + new Vector3(sx * 0.15f, 0.05f, 0.6f), at, 20f);
                    }
                }
                Pose(anim, clips[0], 0.2f);
                for (int lod = 1; lod <= 2; lod++)
                {
                    Lod(p, lod);
                    head = anim.GetBoneTransform(HumanBodyBones.Head);
                    yield return Shot(p.name + "_6lod" + lod, new Vector3(0f, 1.05f, 3.6f), new Vector3(0f, 0.93f, 0f), 32f);
                }
                Lod(p, 0);
                if (p.name == "Sora")
                    foreach (var clip in boardClips)
                    {
                        Pose(anim, clip, 0.45f);
                        Measure(p, anim, clip.name);
                        yield return Shot("Sora_7" + clip.name.Replace('|', '_'), new Vector3(2.6f, 1.2f, 2.3f),
                            new Vector3(0f, 0.85f, 0f), 34f);
                    }
                if (graph.IsValid()) graph.Destroy();
                p.SetActive(false);
            }
            File.WriteAllText(Path.Combine(dir, "play_report.txt"), report.ToString());
            Application.Quit(0);
        }

        static void Lod(GameObject p, int level)
        {
            foreach (var r in p.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (r.name.Contains("_LOD")) r.enabled = r.name.EndsWith("_LOD" + level);
        }

        static void Face(GameObject p, float weight)
        {
            foreach (var r in p.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                for (int i = 0; i < r.sharedMesh.blendShapeCount; i++)
                {
                    string n = r.sharedMesh.GetBlendShapeName(i);
                    if (n.Contains("Blink") || n.Contains("MouthOpen")) r.SetBlendShapeWeight(i, weight);
                }
        }

        static void Mouth(GameObject p, float weight)
        {
            foreach (var r in p.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                for (int i = 0; i < r.sharedMesh.blendShapeCount; i++)
                    if (r.sharedMesh.GetBlendShapeName(i).Contains("MouthOpen")) r.SetBlendShapeWeight(i, weight);
        }

        // Curls every finger through Unity's own humanoid muscles.
        static void Fist(Animator anim)
        {
            var handler = new HumanPoseHandler(anim.avatar, anim.transform);
            var pose = new HumanPose();
            handler.GetHumanPose(ref pose);
            for (int i = 0; i < HumanTrait.MuscleCount; i++)
            {
                string n = HumanTrait.MuscleName[i];
                if (n.EndsWith("Stretched") && (n.Contains("Index") || n.Contains("Middle") || n.Contains("Ring") || n.Contains("Little")))
                    pose.muscles[i] = -0.9f;
                else if (n.EndsWith("Stretched") && n.Contains("Thumb")) pose.muscles[i] = -0.3f;
            }
            handler.SetHumanPose(ref pose);
            handler.Dispose();
        }

        void Pose(Animator anim, AnimationClip clip, float fraction)
        {
            if (graph.IsValid()) graph.Destroy();
            graph = PlayableGraph.Create("shoot");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            var output = AnimationPlayableOutput.Create(graph, "out", anim);
            var playable = AnimationClipPlayable.Create(graph, clip);
            playable.SetTime(clip.length * fraction);
            output.SetSourcePlayable(playable);
            graph.Evaluate(0f);
        }

        // Bakes the skinned meshes to find exploded or sunken geometry in this pose.
        void Measure(GameObject p, Animator anim, string pose)
        {
            var mesh = new Mesh();
            float minY = 99f, maxY = -99f, far = 0f;
            bool nan = false;
            foreach (var r in p.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (!r.enabled) continue;
                r.BakeMesh(mesh, true);
                var m = r.transform.localToWorldMatrix;
                Matrix4x4 world = Matrix4x4.TRS(r.transform.position, r.transform.rotation, Vector3.one);
                foreach (var v in mesh.vertices)
                {
                    var w = world.MultiplyPoint3x4(v);
                    if (float.IsNaN(w.x + w.y + w.z)) { nan = true; continue; }
                    minY = Mathf.Min(minY, w.y);
                    maxY = Mathf.Max(maxY, w.y);
                    far = Mathf.Max(far, new Vector2(w.x - p.transform.position.x, w.z - p.transform.position.z).magnitude);
                }
            }
            Destroy(mesh);
            report.AppendLine($"  {pose}: lowest={minY:F3} top={maxY:F3} widest={far:F2} nan={nan}");
        }

        IEnumerator Shot(string name, Vector3 from, Vector3 look, float fov)
        {
            cam.transform.position = from;
            cam.transform.LookAt(look);
            cam.fieldOfView = fov;
            var rt = RenderTexture.GetTemporary(720, 960, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB, 4);
            cam.targetTexture = rt;
            yield return null;
            yield return new WaitForEndOfFrame();
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(720, 960, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 720, 960), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            cam.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), tex.EncodeToJPG(90));
            Destroy(tex);
        }
    }
}
