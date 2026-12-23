// T47: small sand spray behind the board while sliding. Built in code, no assets.
using UnityEngine;

namespace DuneGlider.Player
{
    [RequireComponent(typeof(SlideController))]
    public class SlideSpray : MonoBehaviour
    {
        public float minSpeed = 3f;
        public float maxSpeed = 32f;
        public Color sand = new Color(0.78f, 0.65f, 0.45f, 0.85f);
        public Material sprayMaterial;   // generated in SceneCommon so the shader is in the build

        SlideController slide;
        ParticleSystem particles;

        void Awake()
        {
            slide = GetComponent<SlideController>();
            Build();
            slide.Landed += (air, flips, clean) =>
            {
                if (air > 0.3f && particles != null) particles.Emit(Mathf.RoundToInt(Mathf.Clamp(air * 30f, 12f, 60f)));
            };
        }

        void Build()
        {
            var go = new GameObject("SlideSpray");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, -0.9f, 0.35f);
            particles = go.AddComponent<ParticleSystem>();

            var main = particles.main;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.75f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.5f);
            main.startColor = sand;
            main.gravityModifier = 0.7f;
            main.maxParticles = 260;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = particles.emission;
            emission.rateOverTime = 0f;

            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 24f;
            shape.radius = 0.25f;
            shape.rotation = new Vector3(0f, 180f, 0f); // back down the slope, behind the board

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            if (sprayMaterial != null) renderer.sharedMaterial = sprayMaterial;
            else
            {
                var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                if (shader != null)
                {
                    var material = new Material(shader);
                    if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", sand);
                    if (material.HasProperty("_Color")) material.SetColor("_Color", sand);
                    renderer.sharedMaterial = material;
                }
            }
            particles.Stop();
        }

        void LateUpdate()
        {
            if (particles == null || slide == null) return;
            bool spraying = slide.IsSliding && !slide.InAir && slide.SlideSpeed > minSpeed;
            var emission = particles.emission;
            emission.rateOverTime = spraying
                ? Mathf.Lerp(18f, 150f, Mathf.InverseLerp(minSpeed, maxSpeed, slide.SlideSpeed)) * (0.7f + 0.8f * Mathf.Abs(slide.Steer))
                : 0f;
            if (spraying && !particles.isPlaying) particles.Play();
            else if (!spraying && particles.isPlaying)
                particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
