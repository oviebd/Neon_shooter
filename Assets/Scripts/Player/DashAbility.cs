using System;
using System.Collections;
using UnityEngine;

namespace NeonSurvivor
{
    public class DashAbility : MonoBehaviour
    {
        [Header("Dash")]
        [SerializeField] private float dashDuration = 0.2f;
        [SerializeField] private float dashSpeedMultiplier = 2.5f;
        [SerializeField] private float dashInvincibilityDuration = 0.3f;
        [SerializeField] private float cooldownDuration = 3f;

        [Header("Trail VFX")]
        [SerializeField] private Color trailColor = new Color(0.35f, 0.95f, 1f, 0.85f);

        private PlayerMovement _movement;
        private PlayerHealth _health;
        private ParticleSystem _trailParticles;
        private float _cooldownTimer;
        private bool _isDashing;
        private Coroutine _dashRoutine;

        public event Action<float, float> OnCooldownChanged;

        public float CooldownRemaining => _cooldownTimer;
        public float CooldownDuration => cooldownDuration;
        public bool IsReady => _cooldownTimer <= 0f && !_isDashing;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
            _health = GetComponent<PlayerHealth>();
            EnsureTrailParticles();
        }

        private void Update()
        {
            if (_cooldownTimer <= 0f)
            {
                return;
            }

            _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);
            OnCooldownChanged?.Invoke(_cooldownTimer, cooldownDuration);

            if (_cooldownTimer <= 0f)
            {
                OnCooldownChanged?.Invoke(0f, cooldownDuration);
            }
        }

        public void TryActivate()
        {
            if (!IsReady || !GameManager.IsGameplayActive)
            {
                return;
            }

            if (_dashRoutine != null)
            {
                StopCoroutine(_dashRoutine);
            }

            _dashRoutine = StartCoroutine(DashRoutine());
        }

        private IEnumerator DashRoutine()
        {
            _isDashing = true;
            _cooldownTimer = cooldownDuration;
            OnCooldownChanged?.Invoke(_cooldownTimer, cooldownDuration);
            AudioManager.Instance?.PlayDash();

            _movement?.SetBurstSpeedMultiplier(dashSpeedMultiplier);
            _health?.GrantInvincibility(dashInvincibilityDuration);
            PlayTrail(true);

            yield return new WaitForSeconds(dashDuration);

            _movement?.SetBurstSpeedMultiplier(1f);
            PlayTrail(false);
            _isDashing = false;
            _dashRoutine = null;
        }

        private void PlayTrail(bool active)
        {
            if (_trailParticles == null)
            {
                return;
            }

            if (active)
            {
                _trailParticles.Play();
            }
            else
            {
                _trailParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        private void EnsureTrailParticles()
        {
            if (_trailParticles != null)
            {
                return;
            }

            var trailObject = new GameObject("DashTrail");
            trailObject.transform.SetParent(transform, false);
            trailObject.transform.localPosition = Vector3.zero;

            _trailParticles = trailObject.AddComponent<ParticleSystem>();
            ConfigureTrailParticles(_trailParticles);
            _trailParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void ConfigureTrailParticles(ParticleSystem particles)
        {
            var main = particles.main;
            main.playOnAwake = false;
            main.loop = true;
            main.startLifetime = 0.18f;
            main.startSpeed = 0.35f;
            main.startSize = 0.14f;
            main.startColor = trailColor;
            main.maxParticles = 32;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 48f;

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.08f;

            var colorOverLifetime = particles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(trailColor, 0f),
                    new GradientColorKey(trailColor, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0.85f, 0f),
                    new GradientAlphaKey(0f, 1f)
                });
            colorOverLifetime.color = gradient;

            ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingOrder = 8;
            renderer.material = new Material(Shader.Find("Sprites/Default"));
        }
    }
}
