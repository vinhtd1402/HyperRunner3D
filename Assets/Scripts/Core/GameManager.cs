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
    /// Central singleton managing game state, score, coins, and high-score persistence.
    /// Uses C# events (Observer pattern) so UI stays decoupled from gameplay logic.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        private const string HighScoreKey = "HyperRunner_HighScore";

        public GameState CurrentState { get; private set; } = GameState.Ready;
        public int Score { get; private set; }
        public int Coins { get; private set; }
        public int HighScore { get; private set; }

        public event Action<GameState> OnStateChanged;
        public event Action<int> OnScoreChanged;
        public event Action<int> OnCoinsChanged;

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

        public void StartGame()
        {
            Score = 0;
            Coins = 0;
            OnScoreChanged?.Invoke(Score);
            OnCoinsChanged?.Invoke(Coins);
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
            if (distanceScore > Score)
            {
                Score = distanceScore;
                OnScoreChanged?.Invoke(Score);
            }
        }

        public void AddCoin(int amount = 1)
        {
            if (CurrentState != GameState.Playing) return;
            Coins += amount;
            Score += 10 * amount;
            OnCoinsChanged?.Invoke(Coins);
            OnScoreChanged?.Invoke(Score);
        }

        private void SetState(GameState newState)
        {
            CurrentState = newState;
            OnStateChanged?.Invoke(CurrentState);
        }
    }
}
