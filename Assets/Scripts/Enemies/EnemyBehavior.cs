using System;
using UnityEngine;

namespace NeonSurvivor
{
    [Serializable]
    public struct EnemyTypeVisualSettings
    {
        public EnemyType Type;
        public ProceduralSpriteShape BadgeShape;
        public float OutlineThickness;
        public Color OutlineColor;
        public float RimBrightness;
        public Color BadgeColor;
    }

    [RequireComponent(typeof(Enemy))]
    public class EnemyVisualIdentity : MonoBehaviour
    {
        [SerializeField] private Material outlineMaterialTemplate;
        [SerializeField] private float badgeOffsetY = 0.42f;
        [SerializeField] private float badgeScale = 0.14f;
        [SerializeField] private int badgeSortingOrder = 3;
        [SerializeField] private float elitePulseSpeed = 2.5f;
        [SerializeField] private float elitePulseAmount = 0.12f;
        [SerializeField] private float elitePulseBrightnessMin = 0.85f;
        [SerializeField] private float elitePulseBrightnessMax = 1.45f;
        [SerializeField] private Color eliteOutlineColor = new Color(1f, 0.75f, 0.2f, 1f);
        [SerializeField] private float eliteOutlineThickness = 0.022f;
        [SerializeField] private EnemyTypeVisualSettings[] typeSettings =
        {
            new() { Type = EnemyType.Chaser, BadgeShape = ProceduralSpriteShape.Circle, OutlineThickness = 0.01f, OutlineColor = new Color(0.95f, 0.35f, 0.3f, 0.9f), RimBrightness = 0.3f, BadgeColor = new Color(1f, 0.45f, 0.4f, 0.95f) },
            new() { Type = EnemyType.Shooter, BadgeShape = ProceduralSpriteShape.Triangle, OutlineThickness = 0.012f, OutlineColor = new Color(0.35f, 0.55f, 1f, 0.95f), RimBrightness = 0.35f, BadgeColor = new Color(0.55f, 0.65f, 1f, 0.95f) },
            new() { Type = EnemyType.Swarmling, BadgeShape = ProceduralSpriteShape.Square, OutlineThickness = 0.008f, OutlineColor = new Color(0.75f, 0.95f, 0.25f, 0.9f), RimBrightness = 0.25f, BadgeColor = new Color(0.85f, 1f, 0.35f, 0.95f) },
            new() { Type = EnemyType.Tank, BadgeShape = ProceduralSpriteShape.Diamond, OutlineThickness = 0.028f, OutlineColor = new Color(0.05f, 0.05f, 0.1f, 1f), RimBrightness = 0.15f, BadgeColor = new Color(0.35f, 0.25f, 0.45f, 0.95f) },
            new() { Type = EnemyType.Splitter, BadgeShape = ProceduralSpriteShape.Hexagon, OutlineThickness = 0.014f, OutlineColor = new Color(0.35f, 0.9f, 0.45f, 0.95f), RimBrightness = 0.35f, BadgeColor = new Color(0.65f, 0.95f, 0.55f, 0.95f) },
            new() { Type = EnemyType.Splitling, BadgeShape = ProceduralSpriteShape.Circle, OutlineThickness = 0.008f, OutlineColor = new Color(0.55f, 0.9f, 0.45f, 0.85f), RimBrightness = 0.2f, BadgeColor = new Color(0.65f, 0.95f, 0.55f, 0.9f) }
        };

        private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
        private static readonly int OutlineThicknessId = Shader.PropertyToID("_OutlineThickness");
        private static readonly int RimBrightnessId = Shader.PropertyToID("_RimBrightness");
        private static readonly int PulseBrightnessId = Shader.PropertyToID("_PulseBrightness");

        private SpriteRenderer _bodyRenderer;
        private SpriteRenderer _badgeRenderer;
        private Material _outlineMaterial;
        private MaterialPropertyBlock _propertyBlock;
        private bool _isElite;
        private float _pulseTimer;
        private EnemyTypeVisualSettings _activeSettings;

        private void Awake()
        {
            _bodyRenderer = GetComponent<SpriteRenderer>();
            _propertyBlock = new MaterialPropertyBlock();
            EnsureBadgeRenderer();
            EnsureOutlineMaterial();
        }

        private void Update()
        {
            if (!_isElite || _bodyRenderer == null)
            {
                return;
            }

            _pulseTimer += Time.deltaTime * elitePulseSpeed;
            float pulse = 1f + Mathf.Sin(_pulseTimer) * elitePulseAmount;
            float brightness = Mathf.Lerp(elitePulseBrightnessMin, elitePulseBrightnessMax,
                0.5f + 0.5f * Mathf.Sin(_pulseTimer));
            ApplyOutline(eliteOutlineThickness * pulse, eliteOutlineColor,
                _activeSettings.RimBrightness * brightness, brightness);
        }

        public void Apply(EnemyType type, bool isElite, Color bodyTint)
        {
            _bodyRenderer ??= GetComponent<SpriteRenderer>();
            EnsureBadgeRenderer();
            EnsureOutlineMaterial();
            _isElite = isElite;
            _pulseTimer = 0f;
            _activeSettings = ResolveSettings(type);

            if (_bodyRenderer != null && _outlineMaterial != null)
            {
                _bodyRenderer.sharedMaterial = _outlineMaterial;
            }

            if (_badgeRenderer != null)
            {
                _badgeRenderer.sprite = ProceduralSpriteFactory.GetShape(_activeSettings.BadgeShape, 24);
                _badgeRenderer.color = _activeSettings.BadgeColor;
                _badgeRenderer.transform.localPosition = new Vector3(0f, badgeOffsetY, 0f);
                _badgeRenderer.transform.localScale = Vector3.one * badgeScale;
            }

            if (!isElite)
            {
                ApplyOutline(_activeSettings.OutlineThickness, _activeSettings.OutlineColor,
                    _activeSettings.RimBrightness, 1f);
            }
            else
            {
                ApplyOutline(eliteOutlineThickness, eliteOutlineColor,
                    _activeSettings.RimBrightness * elitePulseBrightnessMax, elitePulseBrightnessMax);
            }

            if (_bodyRenderer != null)
            {
                _bodyRenderer.color = bodyTint;
            }
        }

        public void ResetVisual()
        {
            _isElite = false;
            _pulseTimer = 0f;
            if (_badgeRenderer != null)
            {
                _badgeRenderer.enabled = true;
            }
        }

        private void OnDestroy()
        {
            if (_outlineMaterial != null && outlineMaterialTemplate == null)
            {
                Destroy(_outlineMaterial);
            }
        }

        private EnemyTypeVisualSettings ResolveSettings(EnemyType type)
        {
            for (int i = 0; i < typeSettings.Length; i++)
            {
                if (typeSettings[i].Type == type)
                {
                    return typeSettings[i];
                }
            }

            return typeSettings.Length > 0 ? typeSettings[0] : default;
        }

        private void EnsureBadgeRenderer()
        {
            if (_badgeRenderer != null)
            {
                return;
            }

            Transform existing = transform.Find("TypeBadge");
            if (existing != null)
            {
                _badgeRenderer = existing.GetComponent<SpriteRenderer>();
                return;
            }

            var badgeObject = new GameObject("TypeBadge");
            badgeObject.transform.SetParent(transform, false);
            _badgeRenderer = badgeObject.AddComponent<SpriteRenderer>();
            _badgeRenderer.sortingOrder = badgeSortingOrder;
        }

        private void EnsureOutlineMaterial()
        {
            if (_outlineMaterial != null)
            {
                return;
            }

            if (outlineMaterialTemplate != null)
            {
                _outlineMaterial = new Material(outlineMaterialTemplate);
                return;
            }

            Shader shader = Shader.Find("NeonSurvivor/NeonSpriteOutline");
            if (shader != null)
            {
                _outlineMaterial = new Material(shader);
            }
        }

        private void ApplyOutline(float thickness, Color outlineColor, float rimBrightness, float pulseBrightness)
        {
            if (_bodyRenderer == null)
            {
                return;
            }

            _propertyBlock.SetColor(OutlineColorId, outlineColor);
            _propertyBlock.SetFloat(OutlineThicknessId, thickness);
            _propertyBlock.SetFloat(RimBrightnessId, rimBrightness);
            _propertyBlock.SetFloat(PulseBrightnessId, pulseBrightness);
            _bodyRenderer.SetPropertyBlock(_propertyBlock);
        }
    }

    public abstract class EnemyBehavior : MonoBehaviour
    {
        protected Enemy Host { get; private set; }
        protected Transform Player { get; private set; }
        protected Rigidbody2D Body { get; private set; }

        public virtual void Initialize(Enemy host, Transform player, EnemyRuntimeStats stats)
        {
            Host = host;
            Player = player;
            Body = host.Body;
        }

        public abstract void TickMovement();

        protected Vector2 DirectionToPlayer()
        {
            if (Player == null)
            {
                return Vector2.zero;
            }

            return ((Vector2)Player.position - (Vector2)Host.transform.position).normalized;
        }
    }
}
