// P3: measurements from the built game: what hides Sora from the camera, how bright faces are while
// talking (with and without the fill light), and what a scene costs.
using System.Collections;
using System.Collections.Generic;
using DuneGlider.CameraRig;
using DuneGlider.World;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        readonly List<float> darkFace = new List<float>(), litFace = new List<float>();
        int talkShots, clothShots;    // dialogue camera, checked apart from the walking camera

        IEnumerator CameraProbe()
        {
            var rig = cam.GetComponent<ThirdPersonCamera>();
            int full = rig.collisionMask;
            var roofs = FindObjectsByType<CameraRoof>(FindObjectsSortMode.None);
            int before = 0, after = 0, views = 0, disabledCloth = 0, missingCloth = 0, jammed = 0;
            foreach (var roof in roofs)
            {
                var shape = roof.GetComponent<MeshCollider>();
                // CameraRoof is a collider child of the LOD1 mesh; its parent tent holds all cloth LODs.
                var mesh = roof.transform.parent;
                var tent = mesh != null && mesh.parent != null ? mesh.parent : mesh;
                var cloth = new List<Renderer>();
                if (tent != null)
                    foreach (var renderer in tent.GetComponentsInChildren<Renderer>(true))
                        if (renderer.name.Contains("Cloth")) cloth.Add(renderer);
                if (cloth.Count == 0) missingCloth++;
                Vector3 c = shape.bounds.center;
                foreach (var off in new[] { Vector3.zero, Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
                {
                    Vector3 p = c + off * 2.5f;
                    Place(new Vector3(p.x, Ground(p.x, p.z) + 1.1f, p.z));
                    for (int yaw = 0; yaw < 360; yaw += 45)
                    {
                        views++;
                        for (int fixedNow = 0; fixedNow < 2; fixedNow++)
                        {
                            rig.collisionMask = fixedNow == 1 ? full : full & Solid;
                            rig.Face(yaw);
                            yield return new WaitForSeconds(0.25f);
                            Vector3 head = player.transform.position + Vector3.up * 0.6f, way = cam.transform.position - head;
                            if (fixedNow == 1)
                            {
                                if (way.magnitude < 1.2f) jammed++;
                                // Do not award a PASS for simply hiding cloth; check each sampled view.
                                // Ignore LOD-managed enabled flags: forceRenderingOff is the cutaway switch.
                                if (cloth.Exists(renderer => renderer != null && renderer.forceRenderingOff)) disabledCloth++;
                            }
                            if (!shape.Raycast(new Ray(head, way.normalized), out _, way.magnitude)) continue;
                            if (fixedNow == 1) after++; else before++;
                        }
                    }
                }
                Vector3 front = c + Vector3.back * 2.5f;
                Place(new Vector3(front.x, Ground(front.x, front.z) + 1.1f, front.z));
                rig.Face(0f);
                yield return new WaitForSeconds(0.5f);
                yield return Shot("roof_" + views);
            }
            rig.collisionMask = full;
            // P4 measured 2/240 blocked and 17/240 too-close samples. Neither ratio may regress;
            // no cloth may disappear deliberately. The visual target is zero blocked samples.
            int jamLimit = views * 17 / 240, blockLimit = views * 2 / 240;
            Step("camera_under_tents", roofs.Length > 0 && after <= blockLimit &&
                jammed <= jamLimit && disabledCloth == 0 && missingCloth == 0, Time.time,
                "tents=" + roofs.Length + " views=" + views + " roofBetween before=" + before + " after=" + after +
                " blockLimit=" + blockLimit + " disabledClothViews=" + disabledCloth + " missingCloth=" + missingCloth +
                " closerThan1.2m=" + jammed + " limit=" + jamLimit);
        }

        // Sora hidden by something solid at corners and slopes around the places people go.
        IEnumerator CornerProbe()
        {
            var rig = cam.GetComponent<ThirdPersonCamera>();
            var places = new[] { CityLayout.Center, CityLayout.GatePoint, CityLayout.GuildDoorPosition,
                new Vector2(422f, 262f), new Vector2(733f, 1122f), new Vector2(1250f, 1248f) };
            int hidden = 0, views = 0;
            var names = new List<string>();
            foreach (var at in places)
            {
                Place(new Vector3(at.x, Ground(at.x, at.y) + 1.1f, at.y));
                for (int yaw = 0; yaw < 360; yaw += 45)
                {
                    rig.Face(yaw);
                    yield return new WaitForSeconds(0.3f);
                    views++;
                    Vector3 head = player.transform.position + Vector3.up * 0.6f;
                    if (!Physics.Linecast(head, cam.transform.position, out var hit, ~0, QueryTriggerInteraction.Ignore) ||
                        hit.transform.root == player.transform.root) continue;
                    hidden++;
                    if (names.Count < 6 && !names.Contains(hit.collider.name)) names.Add(hit.collider.name);
                }
            }
            Step("camera_corners", hidden <= views / 10, Time.time, "hidden " + hidden + "/" + views + " " + string.Join(",", names.ToArray()));
        }

        IEnumerator FaceMeter()
        {
            if (DialogueBox.Head == null) yield break;
            yield return new WaitForSecondsRealtime(0.8f);
            for (int on = 0; on < 2; on++)
            {
                DialogueBox.FillOn = on == 1;
                yield return null;
                yield return null;
                if (DialogueBox.Head == null) break;
                var rt = RenderTexture.GetTemporary(640, 360, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                cam.targetTexture = rt;
                yield return new WaitForEndOfFrame();
                cam.Render();
                if (on == 1)
                {
                    talkShots++;
                    if (Physics.Linecast(DialogueBox.Head.position, cam.transform.position, 1 << CameraRoof.Layer)) clothShots++;
                }
                Vector3 v = cam.WorldToViewportPoint(DialogueBox.Head.position + Vector3.up * 0.07f);
                if (v.z > 0f && v.x > 0.05f && v.x < 0.95f && v.y > 0.05f && v.y < 0.95f)
                {
                    var old = RenderTexture.active;
                    RenderTexture.active = rt;
                    var tex = new Texture2D(24, 24, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(Mathf.Clamp(v.x * 640f - 12f, 0f, 616f), Mathf.Clamp(v.y * 360f - 12f, 0f, 336f), 24, 24), 0, 0);
                    RenderTexture.active = old;
                    float sum = 0f;
                    foreach (var c in tex.GetPixels()) sum += c.grayscale;
                    (on == 1 ? litFace : darkFace).Add(sum / (24f * 24f));
                    Destroy(tex);
                }
                cam.targetTexture = null;
                RenderTexture.ReleaseTemporary(rt);
            }
            DialogueBox.FillOn = true;
        }

        static string Faces(List<float> list)
        {
            if (list.Count == 0) return "none";
            float sum = 0f;
            int dim = 0, hot = 0;
            foreach (var f in list) { sum += f; if (f < 0.2f) dim++; if (f > 0.85f) hot++; }
            return "n=" + list.Count + " mean=" + (sum / list.Count).ToString("0.00") + " dim=" + dim + " washedOut=" + hot;
        }

        string FaceSummary() => accept || SaveKeeper.SaveTest ? "" :
            "\nFACE BRIGHTNESS (0-1) without fill: " + Faces(darkFace) + " | with fill: " + Faces(litFace) +
            "\nDIALOGUE CAMERA: cloth between face and camera in " + clothShots + " of " + talkShots + " shots";

        IEnumerator CostProbe(string where)
        {
            var calls = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            var passes = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
            var tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
            var ms = new List<float>();
            float end = Time.realtimeSinceStartup + 20f;
            while (Time.realtimeSinceStartup < end) { yield return null; ms.Add(Time.unscaledDeltaTime * 1000f); }
            ms.Sort();
            Step("cost_" + where, ms.Count > 0, Time.time, "SOFTWARE RENDERER, not a device: frames=" + ms.Count +
                " p50=" + ms[ms.Count / 2].ToString("0") + "ms p95=" + ms[ms.Count * 95 / 100].ToString("0") +
                "ms drawCalls=" + calls.LastValue + " setPass=" + passes.LastValue + " triangles=" + tris.LastValue +
                " allocatedMB=" + (Profiler.GetTotalAllocatedMemoryLong() >> 20) +
                " graphicsMB=" + (Profiler.GetAllocatedMemoryForGraphicsDriver() >> 20));
            calls.Dispose();
            passes.Dispose();
            tris.Dispose();
        }
    }
}
