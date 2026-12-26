using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HyperRunner3D.Core
{
    public enum GameState
    {
        Ready,
        Playing,
        Paused,
        GameOver
    }

    /// <summary>
    /// Central singleton managing game state, score, coins, power-ups, and high-score persistence.
    /// Uses C# events (Observer pattern) so UI and audio stay decoupled from gameplay logic.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        private const string HighScoreKey = "HyperRunner_HighScore";

        public GameState CurrentState { get; private set; } = GameState.Ready;
        public int Score { get; private set; }
        public int Coins { get; private set; }
        public int HighScore { get; private set; }
        public float SpeedMultiplier { get; private set; } = 1f;

        public bool HasShield { get; private set; }
        public float MagnetTimeRemaining { get; private set; }
        public bool IsMagnetActive => MagnetTimeRemaining > 0f;

        public event Action<GameState> OnStateChanged;
        public event Action<int> OnScoreChanged;
        public event Action<int> OnCoinsChanged;
        public event Action<float> OnSpeedChanged;
        public event Action<bool, float> OnPowerUpChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        }

        private void Start()
        {
            SetState(GameState.Ready);
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (CurrentState != GameState.Playing) return;

            if (MagnetTimeRemaining > 0f)
            {
                MagnetTimeRemaining = Mathf.Max(0f, MagnetTimeRemaining - Time.deltaTime);
                OnPowerUpChanged?.Invoke(HasShield, MagnetTimeRemaining);
            }
        }

        public void StartGame()
        {
            Score = 0;
            Coins = 0;
            SpeedMultiplier = 1f;
            HasShield = false;
            MagnetTimeRemaining = 0f;

            OnScoreChanged?.Invoke(Score);
            OnCoinsChanged?.Invoke(Coins);
            OnSpeedChanged?.Invoke(SpeedMultiplier);
            OnPowerUpChanged?.Invoke(HasShield, MagnetTimeRemaining);

            Time.timeScale = 1f;
            SetState(GameState.Playing);
        }

        public void TogglePause()
        {
            if (CurrentState == GameState.Playing)
            {
                Time.timeScale = 0f;
                SetState(GameState.Paused);
            }
            else if (CurrentState == GameState.Paused)
            {
                Time.timeScale = 1f;
                SetState(GameState.Playing);
            }
        }

        public void TriggerGameOver()
        {
            if (CurrentState == GameState.GameOver) return;

            if (Score > HighScore)
            {
                HighScore = Score;
                PlayerPrefs.SetInt(HighScoreKey, HighScore);
                PlayerPrefs.Save();
            }

            AudioManager.Instance?.PlayGameOver();
            Time.timeScale = 1f;
            SetState(GameState.GameOver);
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void UpdateDistanceScore(int distanceScore)
        {
            if (CurrentState != GameState.Playing) return;
            int totalWithCoins = distanceScore + Coins * 10;
            if (totalWithCoins > Score)
            {
                Score = totalWithCoins;
                OnScoreChanged?.Invoke(Score);
            }
        }

        public void UpdateSpeedMultiplier(float multiplier)
        {
            SpeedMultiplier = multiplier;
            OnSpeedChanged?.Invoke(SpeedMultiplier);
        }

        public void AddCoin(int amount = 1)
        {
            if (CurrentState != GameState.Playing) return;
            Coins += amount;
            Score += 10 * amount;
            AudioManager.Instance?.PlayCoin();
            OnCoinsChanged?.Invoke(Coins);
            OnScoreChanged?.Invoke(Score);
        }

        public void ActivateShield()
        {
            HasShield = true;
            AudioManager.Instance?.PlayPowerUp();
            OnPowerUpChanged?.Invoke(HasShield, MagnetTimeRemaining);
        }

        public bool TryConsumeShield()
        {
            if (!HasShield) return false;
            HasShield = false;
            AudioManager.Instance?.PlayShieldBreak();
            OnPowerUpChanged?.Invoke(HasShield, MagnetTimeRemaining);
            return true;
        }

        public void ActivateMagnet(float duration = 6f)
        {
            MagnetTimeRemaining = duration;
            AudioManager.Instance?.PlayPowerUp();
            OnPowerUpChanged?.Invoke(HasShield, MagnetTimeRemaining);
        }

        private void SetState(GameState newState)
        {
            CurrentState = newState;
            OnStateChanged?.Invoke(CurrentState);
        }
    }
}
