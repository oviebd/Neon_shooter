using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    public class OrbitBlades : Weapon
    {
        [Header("Orbit Blades")]
        [SerializeField] private int baseBladeCount = 2;
        [SerializeField] private float baseDamage = 9f;
        [SerializeField] private float orbitRadius = 1.2f;
        [SerializeField] private float rotationSpeed = 180f;
        [SerializeField] private Sprite bladeSprite;
        [SerializeField] private Color bladeColor = new(0.75f, 0.35f, 1f, 1f);
        [SerializeField] private float bladeScale = 0.22f;

        private readonly List<OrbitBlade> _blades = new();
        private float _orbitAngle;

        public override Color LoadoutIconColor => bladeColor;

        public void Configure(Sprite sprite)
        {
            if (sprite != null)
            {
                bladeSprite = sprite;
            }
        }

        protected override void Awake()
        {
            level = 1;
            damage = baseDamage;
            base.Awake();
            ApplyLevelScaling();
            BuildBlades();
        }

        protected override void ApplyLevelScaling()
        {
            damage = baseDamage + (level - 1) * 3f;
            int bladeCount = baseBladeCount + (level - 1);
            RebuildBlades(bladeCount);
        }

        protected override void Update()
        {
            if (!GameManager.IsGameplayActive)
            {
                return;
            }

            _orbitAngle += rotationSpeed * Time.deltaTime;
            UpdateBladePositions();
        }

        protected override bool TryFire()
        {
            return false;
        }

        public ShotDamage GetBladeDamage()
        {
            return GetShotDamage();
        }

        public void SetBladeCount(int count)
        {
            RebuildBlades(Mathf.Clamp(count, baseBladeCount, baseBladeCount + MaxLevel - 1));
        }

        private void RebuildBlades(int count)
        {
            if (_blades.Count == count)
            {
                return;
            }

            ClearBlades();
            BuildBlades(count);
        }

        private void BuildBlades()
        {
            BuildBlades(baseBladeCount + (level - 1));
        }

        private void BuildBlades(int bladeCount)
        {
            if (_blades.Count > 0)
            {
                return;
            }

            for (int i = 0; i < bladeCount; i++)
            {
                var bladeObject = new GameObject($"OrbitBlade_{i}");
                bladeObject.transform.SetParent(transform, false);
                bladeObject.transform.localScale = Vector3.one * bladeScale;

                OrbitBlade blade = bladeObject.AddComponent<OrbitBlade>();
                blade.Initialize(this, bladeSprite, bladeColor);
                _blades.Add(blade);
            }

            UpdateBladePositions();
        }

        private void UpdateBladePositions()
        {
            if (_blades.Count == 0)
            {
                return;
            }

            float step = 360f / _blades.Count;
            Vector3 center = transform.root.position;

            for (int i = 0; i < _blades.Count; i++)
            {
                float angle = (_orbitAngle + step * i) * Mathf.Deg2Rad;
                Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * orbitRadius;
                _blades[i].transform.position = center + offset;

                Vector3 lookDirection = offset.normalized;
                if (lookDirection.sqrMagnitude > 0.001f)
                {
                    float zRotation = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg - 90f;
                    _blades[i].transform.rotation = Quaternion.Euler(0f, 0f, zRotation);
                }
            }
        }

        private void ClearBlades()
        {
            foreach (OrbitBlade blade in _blades)
            {
                if (blade != null)
                {
                    Destroy(blade.gameObject);
                }
            }

            _blades.Clear();
        }

        private void OnDisable()
        {
            foreach (OrbitBlade blade in _blades)
            {
                if (blade != null)
                {
                    blade.gameObject.SetActive(false);
                }
            }
        }

        private void OnEnable()
        {
            foreach (OrbitBlade blade in _blades)
            {
                if (blade != null)
                {
                    blade.gameObject.SetActive(true);
                }
            }
        }
    }
}
