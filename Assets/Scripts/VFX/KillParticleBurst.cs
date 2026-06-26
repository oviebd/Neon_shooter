using UnityEngine;

namespace NeonSurvivor
{
    public class KillParticleBurst : MonoBehaviour
    {
        [SerializeField] private Texture2D particleTexture;

        private ParticleSystem _particles;
        private bool _configured;

        public void Configure(Texture2D texture)
        {
            particleTexture = texture;
            EnsureParticleSystem();
            StopAndClear();

            if (!_configured)
            {
                ConfigureBurst(isElite: false);
                _configured = true;
                return;
            }

            ApplyRenderer();
        }

        public void PlayAt(Vector3 worldPosition, bool isElite)
        {
            EnsureParticleSystem();
            StopAndClear();
            ApplyBurstSettings(isElite);
            transform.position = worldPosition;
            _particles.Play(true);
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
            if (_particles == null)
            {
                return;
            }

            _particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void ConfigureBurst(bool isElite)
        {
            ApplyBurstSettings(isElite);
            ApplyRenderer();
        }

        private void ApplyRenderer()
        {
            if (_particles == null)
            {
                return;
            }

            var renderer = _particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingOrder = 8;

            if (particleTexture == null)
            {
                return;
            }

            renderer.material = new Material(Shader.Find("Sprites/Default"))
            {
                mainTexture = particleTexture
            };
        }

        private void ApplyBurstSettings(bool isElite)
        {
            float particleMultiplier = VfxManager.Instance != null
                ? VfxManager.Instance.ParticleCountMultiplier
                : 1f;

            int maxParticles = Mathf.Max(1, Mathf.RoundToInt((isElite ? 32 : 16) * particleMultiplier));
            int burstMin = Mathf.Max(1, Mathf.RoundToInt((isElite ? 18 : 8) * particleMultiplier));
            int burstMax = Mathf.Max(burstMin, Mathf.RoundToInt((isElite ? 24 : 12) * particleMultiplier));

            var main = _particles.main;
            main.playOnAwake = false;
            main.duration = isElite ? 0.2f : 0.12f;
            main.loop = false;
            main.startLifetime = isElite ? 0.35f : 0.22f;
            main.startSpeed = isElite ? 3.5f : 2f;
            main.startSize = isElite ? 0.45f : 0.25f;
            main.startColor = isElite
                ? new Color(1f, 0.75f, 0.2f, 1f)
                : new Color(0.5f, 0.95f, 1f, 1f);
            main.maxParticles = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = _particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[]
            {
                new ParticleSystem.Burst(0f, (short)burstMin, (short)burstMax)
            });

            var shape = _particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = isElite ? 0.2f : 0.08f;
        }
    }
}
