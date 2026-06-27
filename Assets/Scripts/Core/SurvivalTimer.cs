using UnityEngine;

namespace NeonSurvivor
{
    public class SurvivalTimer : MonoBehaviour
    {
        public static SurvivalTimer Instance { get; private set; }

        [SerializeField] private bool startOnAwake = true;

        private bool _isRunning;

        public float ElapsedTime { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _isRunning = startOnAwake;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (!_isRunning)
            {
                return;
            }

            ElapsedTime += Time.deltaTime;
        }

        public void ResetTimer()
        {
            ElapsedTime = 0f;
        }

        public void SetRunning(bool isRunning)
        {
            _isRunning = isRunning;
        }
    }

    [RequireComponent(typeof(SpriteRenderer))]
    public class ArenaFloorVisual : MonoBehaviour
    {
        [SerializeField] private Color baseColor = new Color(0.04f, 0.06f, 0.12f, 1f);
        [SerializeField] private Color gridColor = new Color(0.4f, 0.95f, 1f, 0.18f);
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private float lineWidth = 0.035f;
        [SerializeField, Range(0f, 1f)] private float circuitNodeStrength = 0.12f;
        [SerializeField] private Material floorMaterialTemplate;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int GridColorId = Shader.PropertyToID("_GridColor");
        private static readonly int CellSizeId = Shader.PropertyToID("_CellSize");
        private static readonly int LineWidthId = Shader.PropertyToID("_LineWidth");
        private static readonly int CircuitStrengthId = Shader.PropertyToID("_CircuitStrength");

        private SpriteRenderer _renderer;
        private Material _runtimeMaterial;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            ApplyVisual();
        }

        private void OnDestroy()
        {
            if (_runtimeMaterial != null)
            {
                Destroy(_runtimeMaterial);
            }
        }

        public void ApplyVisual()
        {
            if (_renderer == null)
            {
                return;
            }

            EnsureMaterial();
            PushMaterialProperties();
            _renderer.color = Color.white;
            _renderer.sharedMaterial = _runtimeMaterial;
        }

        private void EnsureMaterial()
        {
            if (_runtimeMaterial != null)
            {
                return;
            }

            if (floorMaterialTemplate != null)
            {
                _runtimeMaterial = new Material(floorMaterialTemplate);
                return;
            }

            Shader shader = Shader.Find("NeonSurvivor/ArenaGridFloor");
            if (shader != null)
            {
                _runtimeMaterial = new Material(shader);
            }
        }

        private void PushMaterialProperties()
        {
            if (_runtimeMaterial == null)
            {
                return;
            }

            _runtimeMaterial.SetColor(BaseColorId, baseColor);
            _runtimeMaterial.SetColor(GridColorId, gridColor);
            _runtimeMaterial.SetFloat(CellSizeId, cellSize);
            _runtimeMaterial.SetFloat(LineWidthId, lineWidth);
            _runtimeMaterial.SetFloat(CircuitStrengthId, circuitNodeStrength);
        }
    }
}
