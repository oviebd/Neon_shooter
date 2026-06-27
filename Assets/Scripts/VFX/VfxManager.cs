using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    public enum VfxQualityLevel
    {
        Low = 0,
        High = 1
    }

    public class VfxManager : MonoBehaviour
    {
        public const string VfxQualityKey = "NeonSurvivor_VfxQuality";

        public static VfxManager Instance { get; private set; }

        private const int PoolSize = 12;
        private const float LowQualityParticleMultiplier = 0.5f;

        [SerializeField] private VfxQualityLevel quality = VfxQualityLevel.High;

        [SerializeField] private Texture2D killBurstTexture;
        [SerializeField] private Texture2D eliteKillBurstTexture;

        private readonly Queue<KillParticleBurst> _pool = new();
        private Transform _poolRoot;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            quality = (VfxQualityLevel)PlayerPrefs.GetInt(VfxQualityKey, (int)quality);
            EnsureDefaultTextures();
            BuildPool();
        }

        public event Action<VfxQualityLevel> OnQualityChanged;

        public VfxQualityLevel Quality => quality;

        public float ParticleCountMultiplier =>
            quality == VfxQualityLevel.Low ? LowQualityParticleMultiplier : 1f;

        public void SetQuality(VfxQualityLevel newQuality)
        {
            if (quality == newQuality)
            {
                return;
            }

            quality = newQuality;
            PlayerPrefs.SetInt(VfxQualityKey, (int)quality);
            PlayerPrefs.Save();
            OnQualityChanged?.Invoke(quality);
        }

        private void EnsureDefaultTextures()
        {
            if (killBurstTexture == null)
            {
                killBurstTexture = Texture2D.whiteTexture;
            }

            if (eliteKillBurstTexture == null)
            {
                eliteKillBurstTexture = Texture2D.whiteTexture;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void ConfigureTextures(Texture2D normalTexture, Texture2D eliteTexture)
        {
            if (normalTexture != null)
            {
                killBurstTexture = normalTexture;
            }

            if (eliteTexture != null)
            {
                eliteKillBurstTexture = eliteTexture;
            }

            foreach (KillParticleBurst burst in _pool)
            {
                burst.Configure(killBurstTexture);
            }
        }

        public void PlayKillBurst(Vector3 worldPosition, bool isElite)
        {
            KillParticleBurst burst = RentBurst();
            if (burst == null)
            {
                return;
            }

            Texture2D texture = isElite && eliteKillBurstTexture != null
                ? eliteKillBurstTexture
                : killBurstTexture;
            burst.Configure(texture);
            burst.PlayAt(worldPosition, isElite);
            StartCoroutine(ReturnAfterDelay(burst, isElite ? 0.5f : 0.35f));
        }

        private void BuildPool()
        {
            _poolRoot = new GameObject("KillBurstPool").transform;
            _poolRoot.SetParent(transform, false);

            for (int i = 0; i < PoolSize; i++)
            {
                var burstObject = new GameObject($"KillBurst_{i}");
                burstObject.transform.SetParent(_poolRoot, false);
                KillParticleBurst burst = burstObject.AddComponent<KillParticleBurst>();
                burst.Configure(killBurstTexture);
                burstObject.SetActive(false);
                _pool.Enqueue(burst);
            }
        }

        private KillParticleBurst RentBurst()
        {
            if (_pool.Count == 0)
            {
                return null;
            }

            KillParticleBurst burst = _pool.Dequeue();
            burst.gameObject.SetActive(true);
            return burst;
        }

        private System.Collections.IEnumerator ReturnAfterDelay(KillParticleBurst burst, float delay)
        {
            yield return new WaitForSeconds(delay);
            burst.gameObject.SetActive(false);
            _pool.Enqueue(burst);
        }
    }
}
