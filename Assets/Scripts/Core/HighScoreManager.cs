using UnityEngine;

namespace NeonSurvivor
{
    public class HighScoreManager : MonoBehaviour
    {
        public const string BestTimeKey = "NeonSurvivor_BestTime";
        public const string BestKillsKey = "NeonSurvivor_BestKills";

        public static HighScoreManager Instance { get; private set; }

        public float BestSurvivalTime { get; private set; }
        public int BestKillCount { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            LoadFromPrefs();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public static float GetBestSurvivalTime()
        {
            return Instance != null ? Instance.BestSurvivalTime : PlayerPrefs.GetFloat(BestTimeKey, 0f);
        }

        public static int GetBestKillCount()
        {
            return Instance != null ? Instance.BestKillCount : PlayerPrefs.GetInt(BestKillsKey, 0);
        }

        public RunRecordResult RecordRun(float survivalTime, int killCount)
        {
            var result = new RunRecordResult();

            if (survivalTime > BestSurvivalTime)
            {
                BestSurvivalTime = survivalTime;
                PlayerPrefs.SetFloat(BestTimeKey, survivalTime);
                result.NewBestTime = true;
            }

            if (killCount > BestKillCount)
            {
                BestKillCount = killCount;
                PlayerPrefs.SetInt(BestKillsKey, killCount);
                result.NewBestKills = true;
            }

            if (result.NewBestTime || result.NewBestKills)
            {
                PlayerPrefs.Save();
            }

            return result;
        }

        public void LoadFromPrefs()
        {
            BestSurvivalTime = PlayerPrefs.GetFloat(BestTimeKey, 0f);
            BestKillCount = PlayerPrefs.GetInt(BestKillsKey, 0);
        }

        public struct RunRecordResult
        {
            public bool NewBestTime;
            public bool NewBestKills;
        }
    }
}
