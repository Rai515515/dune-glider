// T74: fire from the two exhausts, spinning fans and the track the board leaves in the sand.
using UnityEngine;

namespace DuneGlider.Player
{
    [DefaultExecutionOrder(30)]
    public class EngineTrail : MonoBehaviour
    {
        public Transform board;
        public Material fire;        // soft, bright
        public Material track;       // soft, dark sand
        public Vector3 exhaust = new Vector3(0.075f, 0.13f, -0.80f);   // m on the board, right side

        SlideController slide;
        readonly ParticleSystem[] flames = new ParticleSystem[2];
        readonly Transform[] fans = new Transform[2];
        TrailRenderer line;

        void Start()
        {
            slide = GetComponent<SlideController>();
            var mouths = new Transform[2];
            if (board != null)
                foreach (var t in board.GetComponentsInChildren<Transform>(true))
                {
                    if (t.name.StartsWith("Fan_L")) fans[0] = t;
                    if (t.name.StartsWith("Fan_R")) fans[1] = t;
                    if (t.name.StartsWith("Exhaust_L")) mouths[0] = t;
                    if (t.name.StartsWith("Exhaust_R")) mouths[1] = t;
                }
            for (int i = 0; i < 2; i++)
            {
                flames[i] = Flame(i == 0 ? -1f : 1f);
                if (mouths[i] != null)
                    flames[i].transform.localPosition = board.InverseTransformPoint(mouths[i].position) + Vector3.back * 0.02f;
            }
            var go = new GameObject("BoardTrack");
            line = go.AddComponent<TrailRenderer>();
            line.time = 5f;
            line.minVertexDistance = 0.7f;
            line.widthMultiplier = 0.42f;
            line.alignment = LineAlignment.TransformZ;
            line.sharedMaterial = track;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.startColor = new Color(1f, 1f, 1f, 0.75f);
            line.endColor = new Color(1f, 1f, 1f, 0f);
            line.emitting = false;
        }

        ParticleSystem Flame(float side)
        {
            var go = new GameObject("Exhaust");
            go.transform.SetParent(board != null ? board : transform, false);
            go.transform.localPosition = new Vector3(exhaust.x * side, exhaust.y, exhaust.z);
            go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var p = go.AddComponent<ParticleSystem>();
            var main = p.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.82f, 0.45f), new Color(1f, 0.42f, 0.12f));
            main.maxParticles = 60;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            var shape = p.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 7f;
            shape.radius = 0.03f;
            var size = p.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.1f));
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = fire;
            return p;
        }

        void LateUpdate()
        {
            bool on = slide.IsSliding && !slide.EngineOff;
            for (int i = 0; i < 2; i++)
            {
                var emission = flames[i].emission;
                emission.rateOverTime = !on ? 0f : slide.Boosting ? 170f : 45f;
                var main = flames[i].main;
                main.startSpeedMultiplier = slide.Boosting ? 9f : 3.5f;
                main.startSizeMultiplier = slide.Boosting ? 0.3f : 0.13f;
                if (on && fans[i] != null) fans[i].Rotate(board.forward, 1400f * Time.deltaTime, Space.World);
            }
            Vector3 feet = transform.position + Vector3.down * 1.02f - transform.forward * 0.4f;
            line.transform.SetPositionAndRotation(feet, Quaternion.LookRotation(slide.GroundUp, transform.forward));
            line.emitting = slide.IsSliding && !slide.InAir;
        }
    }
}
