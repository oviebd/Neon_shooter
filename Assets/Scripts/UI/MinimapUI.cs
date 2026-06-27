using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public class MinimapUI : MonoBehaviour
    {
        private const int DotPoolSize = 40;
        private const float PanelDiameter = 195f;
        private const float MinimapPixelRadius = 87f;

        private static readonly Color PanelBackgroundColor = new Color(0.05f, 0.08f, 0.14f, 0.72f);
        private static readonly Color BorderColor = new Color(0.35f, 0.95f, 1f, 0.9f);
        private static readonly Color PlayerDotColor = new Color(0.85f, 0.98f, 1f, 1f);
        private static readonly Color ThreatGreen = new Color(0.35f, 0.95f, 0.45f, 1f);
        private static readonly Color ThreatYellow = new Color(0.95f, 0.92f, 0.25f, 1f);
        private static readonly Color ThreatOrange = new Color(1f, 0.62f, 0.2f, 1f);
        private static readonly Color ThreatRed = new Color(0.95f, 0.28f, 0.32f, 1f);

        private static readonly Vector2[] Tier2Offsets =
        {
            new Vector2(-2.5f, -2.5f),
            new Vector2(2.5f, 2.5f)
        };

        private static readonly Vector2[] Tier3Offsets =
        {
            new Vector2(0f, 5f),
            new Vector2(-4.5f, -3f),
            new Vector2(4.5f, -3f)
        };

        [SerializeField] private float referenceMaxThreatScore = 1200f;
        [SerializeField] private MinimapGrid minimapGrid;
        [SerializeField] private Transform player;

        private readonly Queue<MinimapDot> _dotPool = new();
        private readonly List<MinimapDot> _activeDots = new();
        private readonly List<MinimapCluster> _sortedClusters = new();
        private Transform _dotsRoot;
        private Transform _poolRoot;

        private void OnEnable()
        {
            Subscribe();
        }

        private void Start()
        {
            ResolveReferences();
            Subscribe();
            if (minimapGrid != null && minimapGrid.Clusters.Count > 0)
            {
                RenderClusters(minimapGrid.Clusters);
            }
        }

        private void OnDisable()
        {
            Unsubscribe();
            ReturnAllDots();
        }

        public void Build(Canvas canvas, MinimapGrid grid)
        {
            minimapGrid = grid;
            BuildPanel();
            BuildDotPool();
            Subscribe();
        }

        private void BuildPanel()
        {
            if (transform.Find("Panel") != null)
            {
                _dotsRoot = transform.Find("DotsRoot");
                Transform existingPool = transform.Find("DotPool");
                if (existingPool != null)
                {
                    _poolRoot = existingPool;
                }

                return;
            }

            RectTransform panelRect = GetComponent<RectTransform>();
            if (panelRect == null)
            {
                panelRect = gameObject.AddComponent<RectTransform>();
            }

            panelRect.anchorMin = new Vector2(1f, 1f);
            panelRect.anchorMax = new Vector2(1f, 1f);
            panelRect.pivot = new Vector2(1f, 1f);
            panelRect.anchoredPosition = new Vector2(-20f, -20f);
            panelRect.sizeDelta = new Vector2(PanelDiameter, PanelDiameter);

            var panelObject = new GameObject("Panel");
            panelObject.transform.SetParent(transform, false);
            RectTransform backgroundRect = panelObject.AddComponent<RectTransform>();
            backgroundRect.anchorMin = Vector2.zero;
            backgroundRect.anchorMax = Vector2.one;
            backgroundRect.offsetMin = Vector2.zero;
            backgroundRect.offsetMax = Vector2.zero;
            Image background = panelObject.AddComponent<Image>();
            background.raycastTarget = false;
            background.sprite = CreateDiscSprite(128);
            background.color = PanelBackgroundColor;

            var borderObject = new GameObject("BorderRing");
            borderObject.transform.SetParent(transform, false);
            RectTransform borderRect = borderObject.AddComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = Vector2.zero;
            borderRect.offsetMax = Vector2.zero;
            Image border = borderObject.AddComponent<Image>();
            border.raycastTarget = false;
            border.sprite = CreateRingSprite(128, 0.42f, 0.48f);
            border.color = BorderColor;

            var playerDotObject = new GameObject("PlayerDot");
            playerDotObject.transform.SetParent(transform, false);
            RectTransform playerRect = playerDotObject.AddComponent<RectTransform>();
            playerRect.anchorMin = new Vector2(0.5f, 0.5f);
            playerRect.anchorMax = new Vector2(0.5f, 0.5f);
            playerRect.pivot = new Vector2(0.5f, 0.5f);
            playerRect.sizeDelta = new Vector2(10f, 10f);
            Image playerDot = playerDotObject.AddComponent<Image>();
            playerDot.raycastTarget = false;
            playerDot.sprite = CreateDiscSprite(24);
            playerDot.color = PlayerDotColor;

            var dotsRootObject = new GameObject("DotsRoot");
            dotsRootObject.transform.SetParent(transform, false);
            RectTransform dotsRect = dotsRootObject.AddComponent<RectTransform>();
            dotsRect.anchorMin = Vector2.zero;
            dotsRect.anchorMax = Vector2.one;
            dotsRect.offsetMin = Vector2.zero;
            dotsRect.offsetMax = Vector2.zero;
            _dotsRoot = dotsRootObject.transform;
        }

        private void BuildDotPool()
        {
            if (_dotPool.Count > 0 || _dotsRoot == null)
            {
                return;
            }

            var poolRootObject = new GameObject("DotPool");
            poolRootObject.transform.SetParent(transform, false);
            _poolRoot = poolRootObject.transform;
            _poolRoot.gameObject.SetActive(false);

            for (int i = 0; i < DotPoolSize; i++)
            {
                var dotObject = new GameObject($"MinimapDot_{i}");
                dotObject.transform.SetParent(_poolRoot, false);
                MinimapDot dot = dotObject.AddComponent<MinimapDot>();
                dot.EnsureBuilt(_dotsRoot);
                dotObject.SetActive(false);
                dot.transform.SetParent(_poolRoot, false);
                _dotPool.Enqueue(dot);
            }
        }

        private void Subscribe()
        {
            if (minimapGrid != null)
            {
                minimapGrid.OnClustersUpdated -= HandleClustersUpdated;
                minimapGrid.OnClustersUpdated += HandleClustersUpdated;
            }

            if (VfxManager.Instance != null)
            {
                VfxManager.Instance.OnQualityChanged -= HandleVfxQualityChanged;
                VfxManager.Instance.OnQualityChanged += HandleVfxQualityChanged;
            }
        }

        private void Unsubscribe()
        {
            if (minimapGrid != null)
            {
                minimapGrid.OnClustersUpdated -= HandleClustersUpdated;
            }

            if (VfxManager.Instance != null)
            {
                VfxManager.Instance.OnQualityChanged -= HandleVfxQualityChanged;
            }
        }

        private void HandleVfxQualityChanged(VfxQualityLevel _)
        {
            if (minimapGrid != null)
            {
                RenderClusters(minimapGrid.Clusters);
            }
        }

        private void HandleClustersUpdated(IReadOnlyList<MinimapCluster> clusters)
        {
            RenderClusters(clusters);
        }

        private void RenderClusters(IReadOnlyList<MinimapCluster> clusters)
        {
            ReturnAllDots();

            if (clusters == null || clusters.Count == 0 || minimapGrid == null)
            {
                return;
            }

            ResolveReferences();
            if (player == null)
            {
                return;
            }

            _sortedClusters.Clear();
            for (int i = 0; i < clusters.Count; i++)
            {
                _sortedClusters.Add(clusters[i]);
            }

            _sortedClusters.Sort((a, b) => b.MaxThreatScore.CompareTo(a.MaxThreatScore));

            Vector2 playerPosition = player.position;
            float coverageRadius = Mathf.Max(0.01f, minimapGrid.CoverageRadius);

            for (int i = 0; i < _sortedClusters.Count; i++)
            {
                MinimapCluster cluster = _sortedClusters[i];
                Vector2 clusterUiPosition = WorldToMinimapPosition(cluster.AvgPosition, playerPosition, coverageRadius);
                Color threatColor = GetThreatColor(cluster.MaxThreatScore);
                int dotCount = GetVisibleDotCount(cluster.DensityTier);

                Vector2[] offsets = GetOffsetsForTier(dotCount);
                for (int dotIndex = 0; dotIndex < offsets.Length; dotIndex++)
                {
                    MinimapDot dot = RentDot();
                    if (dot == null)
                    {
                        return;
                    }

                    dot.Show(clusterUiPosition + offsets[dotIndex], threatColor, cluster.IsElite);
                    _activeDots.Add(dot);
                }
            }
        }

        private Vector2 WorldToMinimapPosition(Vector2 worldPosition, Vector2 playerPosition, float coverageRadius)
        {
            Vector2 worldOffset = worldPosition - playerPosition;
            Vector2 uiPosition = (worldOffset / coverageRadius) * MinimapPixelRadius;

            float magnitude = uiPosition.magnitude;
            if (magnitude > MinimapPixelRadius && magnitude > 0.001f)
            {
                uiPosition = uiPosition / magnitude * MinimapPixelRadius;
            }

            return uiPosition;
        }

        private int GetVisibleDotCount(int densityTier)
        {
            int cappedTier = densityTier;
            if (IsLowVfxQuality() && cappedTier > 2)
            {
                cappedTier = 2;
            }

            return Mathf.Clamp(cappedTier, 1, 3);
        }

        private static Vector2[] GetOffsetsForTier(int dotCount)
        {
            return dotCount switch
            {
                1 => new[] { Vector2.zero },
                2 => Tier2Offsets,
                _ => Tier3Offsets
            };
        }

        private Color GetThreatColor(float maxThreatScore)
        {
            float normalized = Mathf.Clamp01(maxThreatScore / Mathf.Max(1f, referenceMaxThreatScore));

            if (normalized < 0.33f)
            {
                return Color.Lerp(ThreatGreen, ThreatYellow, normalized / 0.33f);
            }

            if (normalized < 0.66f)
            {
                return Color.Lerp(ThreatYellow, ThreatOrange, (normalized - 0.33f) / 0.33f);
            }

            return Color.Lerp(ThreatOrange, ThreatRed, (normalized - 0.66f) / 0.34f);
        }

        private static bool IsLowVfxQuality()
        {
            return VfxManager.Instance != null && VfxManager.Instance.Quality == VfxQualityLevel.Low;
        }

        private MinimapDot RentDot()
        {
            if (_dotPool.Count == 0)
            {
                return null;
            }

            MinimapDot dot = _dotPool.Dequeue();
            dot.transform.SetParent(_dotsRoot, false);
            return dot;
        }

        private void ReturnAllDots()
        {
            for (int i = 0; i < _activeDots.Count; i++)
            {
                MinimapDot dot = _activeDots[i];
                dot.ResetForPool();
                dot.Hide();
                dot.transform.SetParent(_poolRoot, false);
                _dotPool.Enqueue(dot);
            }

            _activeDots.Clear();
        }

        private void ResolveReferences()
        {
            if (player != null)
            {
                return;
            }

            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        private static Sprite CreateDiscSprite(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float radius = size * 0.48f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = distance <= radius ? 1f : 0f;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite CreateRingSprite(int size, float innerRadiusFactor, float outerRadiusFactor)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float outerRadius = size * outerRadiusFactor;
            float innerRadius = size * innerRadiusFactor;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = 0f;

                    if (distance <= outerRadius && distance >= innerRadius)
                    {
                        alpha = 1f;
                    }

                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
