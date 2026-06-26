using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NeonSurvivor
{
    public class AudioManager : MonoBehaviour
    {
        public const string SfxVolumeKey = "NeonSurvivor_SfxVolume";

        public static AudioManager Instance { get; private set; }

        private const int SfxPoolSize = 16;
        private const float LowHpThreshold = 0.2f;

        [Header("SFX Clips")]
        [SerializeField] private AudioClip gunfireClip;
        [SerializeField] private AudioClip enemyHitClip;
        [SerializeField] private AudioClip enemyDeathClip;
        [SerializeField] private AudioClip eliteDeathClip;
        [SerializeField] private AudioClip levelUpClip;
        [SerializeField] private AudioClip dashClip;
        [SerializeField] private AudioClip lowHpWarningClip;
        [SerializeField] private AudioClip uiClickClip;

        [Header("Volume")]
        [SerializeField] private float masterVolume = 1f;
        [SerializeField] private float sfxVolume = 1f;
        [SerializeField] private float lowHpLoopVolume = 0.55f;

        private readonly Queue<AudioSource> _sfxPool = new();
        private Transform _poolRoot;
        private AudioSource _lowHpSource;
        private PlayerHealth _playerHealth;
        private bool _lowHpLoopActive;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, sfxVolume);
            BuildSfxPool();
            EnsureLowHpSource();
        }

        public float SfxVolume => sfxVolume;

        public void SetSfxVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(SfxVolumeKey, sfxVolume);
            PlayerPrefs.Save();

            if (_lowHpLoopActive && _lowHpSource != null)
            {
                _lowHpSource.volume = masterVolume * sfxVolume * lowHpLoopVolume;
            }
        }

        private void Start()
        {
            _playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        private void Update()
        {
            UpdateLowHpWarning();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void PlayGunfire()
        {
            PlayOneShot(gunfireClip, 0.85f);
        }

        public void PlayEnemyHit()
        {
            PlayOneShot(enemyHitClip);
        }

        public void PlayEnemyDeath(bool isElite)
        {
            PlayOneShot(isElite ? eliteDeathClip : enemyDeathClip, isElite ? 1f : 0.9f);
        }

        public void PlayLevelUp()
        {
            PlayOneShot(levelUpClip);
        }

        public void PlayDash()
        {
            PlayOneShot(dashClip);
        }

        public void PlayUiClick()
        {
            PlayOneShot(uiClickClip, 0.75f);
        }

        private void UpdateLowHpWarning()
        {
            if (_playerHealth == null)
            {
                _playerHealth = FindFirstObjectByType<PlayerHealth>();
            }

            bool shouldPlay = ShouldPlayLowHpWarning();
            if (shouldPlay && !_lowHpLoopActive)
            {
                StartLowHpLoop();
            }
            else if (!shouldPlay && _lowHpLoopActive)
            {
                StopLowHpLoop();
            }
        }

        private bool ShouldPlayLowHpWarning()
        {
            if (Time.timeScale <= 0f)
            {
                return false;
            }

            if (_playerHealth == null || _playerHealth.IsDead || !GameManager.IsGameplayActive)
            {
                return false;
            }

            if (_playerHealth.MaxHealth <= 0f)
            {
                return false;
            }

            float ratio = _playerHealth.CurrentHealth / _playerHealth.MaxHealth;
            return ratio > 0f && ratio < LowHpThreshold;
        }

        private void StartLowHpLoop()
        {
            if (lowHpWarningClip == null || _lowHpSource == null)
            {
                return;
            }

            _lowHpLoopActive = true;
            _lowHpSource.clip = lowHpWarningClip;
            _lowHpSource.volume = masterVolume * lowHpLoopVolume;
            _lowHpSource.loop = true;
            _lowHpSource.Play();
        }

        private void StopLowHpLoop()
        {
            _lowHpLoopActive = false;

            if (_lowHpSource == null)
            {
                return;
            }

            _lowHpSource.Stop();
            _lowHpSource.clip = null;
        }

        private void BuildSfxPool()
        {
            _poolRoot = new GameObject("SfxPool").transform;
            _poolRoot.SetParent(transform, false);

            for (int i = 0; i < SfxPoolSize; i++)
            {
                var sourceObject = new GameObject($"SfxSource_{i}");
                sourceObject.transform.SetParent(_poolRoot, false);
                AudioSource source = sourceObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                _sfxPool.Enqueue(source);
            }
        }

        private void EnsureLowHpSource()
        {
            var lowHpObject = new GameObject("LowHpWarningSource");
            lowHpObject.transform.SetParent(transform, false);
            _lowHpSource = lowHpObject.AddComponent<AudioSource>();
            _lowHpSource.playOnAwake = false;
            _lowHpSource.loop = true;
            _lowHpSource.spatialBlend = 0f;
        }

        private void PlayOneShot(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null)
            {
                return;
            }

            AudioSource source = RentSource();
            if (source == null)
            {
                return;
            }

            source.clip = clip;
            source.loop = false;
            source.volume = masterVolume * sfxVolume * volumeScale;
            source.Play();
            StartCoroutine(ReturnSourceWhenDone(source, clip.length));
        }

        private AudioSource RentSource()
        {
            if (_sfxPool.Count == 0)
            {
                return null;
            }

            return _sfxPool.Dequeue();
        }

        private IEnumerator ReturnSourceWhenDone(AudioSource source, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            source.Stop();
            source.clip = null;
            _sfxPool.Enqueue(source);
        }
    }
}
