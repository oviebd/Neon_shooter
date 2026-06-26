using UnityEngine;

namespace NeonSurvivor
{
    [DefaultExecutionOrder(-50)]
    public class MuzzleFlash : MonoBehaviour
    {
        [SerializeField] private Texture2D particleTexture;
        [SerializeField] private Color flashColor = new Color(0.4f, 1f, 1f, 1f);

        private ParticleSystem _particles;
        private bool _configured;

        public ParticleSystem Particles => _particles;

        private void Awake()
        {
            EnsureParticleSystem();

            if (_configured)
            {
                return;
            }

            StopAndClear();
            ConfigureBurst();
            _configured = true;
        }

        private void EnsureParticleSystem()
        {
            if (_particles == null)
            {
                _particles = GetComponent<ParticleSystem>();
            }

            if (_particles == null)
            {
                _particles = gameObject.AddComponent<ParticleSystem>();
            }
        }

        private void StopAndClear()
        {
            _particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void ConfigureBurst()
        {
            var main = _particles.main;
            main.playOnAwake = false;
            main.duration = 0.08f;
            main.loop = false;
            main.startLifetime = 0.12f;
            main.startSpeed = 1.5f;
            main.startSize = 0.2f;
            main.startColor = flashColor;
            main.maxParticles = 16;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = _particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)6, (short)10) });

            var shape = _particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.04f;

            var renderer = _particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingOrder = 10;

            if (particleTexture != null)
            {
                renderer.material = new Material(Shader.Find("Sprites/Default"))
                {
                    mainTexture = particleTexture
                };
            }
        }
    }
}
