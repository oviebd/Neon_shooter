using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NeonSurvivor
{
    public class ShieldBubbleAbility : MonoBehaviour
    {
        private const string DefaultShieldSpritePath =
            "Assets/Art/kenney_particle-pack/PNG (Transparent)/circle_05.png";

        [Header("Shield")]
        [SerializeField] private int maxCharges = 2;
        [SerializeField] private float rechargeDuration = 8f;

        [Header("Visual")]
        [SerializeField] private Sprite shieldSprite;
        [SerializeField] private Color shieldColor = new Color(0.35f, 0.9f, 1f, 0.5f);
        [SerializeField] private float shieldDiameter = 1.35f;
        [SerializeField] private float pulseSpeed = 2.5f;
        [SerializeField] private float pulseAmount = 0.08f;

        private PlayerHealth _health;
        private SpriteRenderer _shieldRenderer;
        private ParticleSystem _shieldParticles;
        private int _charges;
        private float _rechargeTimer;
        private bool _isRecharging;
        private float _pulseTimer;

        public event Action<int, int> OnChargesChanged;
        public event Action<float, float> OnRechargeChanged;

        public int Charges => _charges;
        public int MaxCharges => maxCharges;
        public bool IsCharged => _charges > 0;
        public float RechargeRemaining => _rechargeTimer;
        public float RechargeDuration => rechargeDuration;

        private void Awake()
        {
            _health = GetComponent<PlayerHealth>();
            _charges = maxCharges;
            ResolveShieldSprite();
            EnsureShieldVisual();
            RefreshVisual();
        }

        private void Start()
        {
            OnChargesChanged?.Invoke(_charges, maxCharges);
            RefreshVisual();
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.OnDamageIntercepted += HandleDamageIntercepted;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.OnDamageIntercepted -= HandleDamageIntercepted;
            }
        }

        public void Configure(Sprite bubbleSprite)
        {
            if (bubbleSprite != null)
            {
                shieldSprite = bubbleSprite;
            }

            if (_shieldRenderer != null)
            {
                ApplyShieldSprite();
                RefreshVisual();
            }
        }

        private void Update()
        {
            TickRecharge();
            AnimateVisual();
        }

        private void TickRecharge()
        {
            if (!_isRecharging)
            {
                return;
            }

            _rechargeTimer = Mathf.Max(0f, _rechargeTimer - Time.deltaTime);
            OnRechargeChanged?.Invoke(_rechargeTimer, rechargeDuration);

            if (_rechargeTimer > 0f)
            {
                return;
            }

            _isRecharging = false;
            _charges = maxCharges;
            OnChargesChanged?.Invoke(_charges, maxCharges);
            OnRechargeChanged?.Invoke(0f, rechargeDuration);
            RefreshVisual();
        }

        private void AnimateVisual()
        {
            if (_shieldRenderer == null || !_shieldRenderer.enabled)
            {
                SetParticlesActive(false);
                return;
            }

            _pulseTimer += Time.deltaTime * pulseSpeed;
            float pulse = 1f + Mathf.Sin(_pulseTimer) * pulseAmount;
            _shieldRenderer.transform.localScale = Vector3.one * (GetShieldScale() * pulse);

            Color color = shieldColor;
            color.a = shieldColor.a * (0.9f + 0.1f * _charges / Mathf.Max(1, maxCharges));
            _shieldRenderer.color = color;
            SetParticlesActive(true);
        }

        private bool HandleDamageIntercepted(float damage)
        {
            if (_charges <= 0 || damage <= 0f)
            {
                return false;
            }

            _charges--;
            OnChargesChanged?.Invoke(_charges, maxCharges);
            RefreshVisual();

            if (_charges <= 0)
            {
                BeginRecharge();
            }

            return true;
        }

        private void BeginRecharge()
        {
            _isRecharging = true;
            _rechargeTimer = rechargeDuration;
            OnRechargeChanged?.Invoke(_rechargeTimer, rechargeDuration);
        }

        private void RefreshVisual()
        {
            if (_shieldRenderer == null)
            {
                return;
            }

            bool visible = _charges > 0;
            _shieldRenderer.enabled = visible;
            SetParticlesActive(visible);

            if (!visible)
            {
                return;
            }

            _shieldRenderer.transform.localScale = Vector3.one * GetShieldScale();
            _shieldRenderer.color = shieldColor;
        }

        private float GetShieldScale()
        {
            if (_shieldRenderer.sprite == null)
            {
                return shieldDiameter;
            }

            float spriteDiameter = Mathf.Max(
                _shieldRenderer.sprite.bounds.size.x,
                _shieldRenderer.sprite.bounds.size.y);
            return spriteDiameter > 0.001f ? shieldDiameter / spriteDiameter : shieldDiameter;
        }

        private void EnsureShieldVisual()
        {
            if (_shieldRenderer == null)
            {
                var shieldObject = new GameObject("ShieldBubbleVisual");
                shieldObject.transform.SetParent(transform, false);
                shieldObject.transform.localPosition = Vector3.zero;

                _shieldRenderer = shieldObject.AddComponent<SpriteRenderer>();
                ApplySortingFromPlayer();
                ApplyShieldSprite();
            }

            EnsureShieldParticles();
        }

        private void ApplyShieldSprite()
        {
            if (_shieldRenderer == null)
            {
                return;
            }

            _shieldRenderer.sprite = shieldSprite != null ? shieldSprite : CreateFallbackSprite();
            _shieldRenderer.drawMode = SpriteDrawMode.Simple;
            _shieldRenderer.color = shieldColor;
        }

        private void ApplySortingFromPlayer()
        {
            SpriteRenderer playerRenderer = GetComponent<SpriteRenderer>()
                ?? GetComponentInChildren<SpriteRenderer>();

            if (playerRenderer == null)
            {
                _shieldRenderer.sortingOrder = 8;
                return;
            }

            _shieldRenderer.sortingLayerID = playerRenderer.sortingLayerID;
            _shieldRenderer.sortingOrder = playerRenderer.sortingOrder + 2;
        }

        private void EnsureShieldParticles()
        {
            if (_shieldParticles != null)
            {
                return;
            }

            var particleObject = new GameObject("ShieldBubbleParticles");
            particleObject.transform.SetParent(_shieldRenderer.transform, false);
            particleObject.transform.localPosition = Vector3.zero;

            _shieldParticles = particleObject.AddComponent<ParticleSystem>();
            ConfigureShieldParticles(_shieldParticles);
            _shieldParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void ConfigureShieldParticles(ParticleSystem particles)
        {
            var main = particles.main;
            main.playOnAwake = false;
            main.loop = true;
            main.startLifetime = 0.45f;
            main.startSpeed = 0.05f;
            main.startSize = 0.08f;
            main.startColor = new Color(shieldColor.r, shieldColor.g, shieldColor.b, 0.55f);
            main.maxParticles = 24;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            var emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = 10f;

            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.42f;
            shape.radiusThickness = 0.15f;

            var colorOverLifetime = particles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(shieldColor, 0f),
                    new GradientColorKey(shieldColor, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0.6f, 0f),
                    new GradientAlphaKey(0f, 1f)
                });
            colorOverLifetime.color = gradient;

            ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingLayerID = _shieldRenderer.sortingLayerID;
            renderer.sortingOrder = _shieldRenderer.sortingOrder + 1;
            renderer.material = new Material(Shader.Find("Sprites/Default"));
        }

        private void SetParticlesActive(bool active)
        {
            if (_shieldParticles == null)
            {
                return;
            }

            if (active && !_shieldParticles.isPlaying)
            {
                _shieldParticles.Play();
            }
            else if (!active && _shieldParticles.isPlaying)
            {
                _shieldParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        private void ResolveShieldSprite()
        {
            if (shieldSprite != null)
            {
                return;
            }

            shieldSprite = LoadKenneyCircleSprite();
        }

        private static Sprite LoadKenneyCircleSprite()
        {
#if UNITY_EDITOR
            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(DefaultShieldSpritePath);
            foreach (UnityEngine.Object asset in assets)
            {
                if (asset is Sprite sprite)
                {
                    return sprite;
                }
            }
#endif
            return null;
        }

        private static Sprite CreateFallbackSprite()
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float outerRadius = size * 0.48f;
            float innerRadius = size * 0.34f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = 0f;

                    if (distance <= outerRadius && distance >= innerRadius)
                    {
                        float ringT = (distance - innerRadius) / (outerRadius - innerRadius);
                        alpha = Mathf.Lerp(0.75f, 0.2f, ringT);
                    }
                    else if (distance < innerRadius)
                    {
                        alpha = 0.08f * (1f - distance / innerRadius);
                    }

                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                100f);
        }
    }
}
