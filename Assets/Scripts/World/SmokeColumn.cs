// P4: a tall slow column of dark smoke, made in code.
using UnityEngine;

namespace DuneGlider.World
{
    public class SmokeColumn : MonoBehaviour
    {
        public Material smoke;

        void Start()
        {
            var ps = gameObject.AddComponent<ParticleSystem>();
            ps.Stop();
            transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(9f, 13f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 5f);
            main.startSize = new ParticleSystem.MinMaxCurve(5f, 9f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 60;
            main.prewarm = true;
            var emission = ps.emission;
            emission.rateOverTime = 4f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 6f;
            shape.radius = 2f;
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 2.4f));
            var renderer = GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = smoke;
            ps.Play();
        }
    }
}
