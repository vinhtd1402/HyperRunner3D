using UnityEngine;
using UnityEngine.UI;
using HyperRunner3D.Core;

namespace HyperRunner3D.UI
{
    /// <summary>
    /// Subscribes to GameManager events (Observer pattern) to update HUD, power-up status,
    /// and switch Menu/Pause/GameOver panels.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject gameOverPanel;

        [Header("HUD Text")]
        [SerializeField] private Text scoreText;
        [SerializeField] private Text coinsText;
        [SerializeField] private Text speedText;
        [SerializeField] private Text powerUpText;

        [Header("Game Over Text")]
        [SerializeField] private Text finalScoreText;
        [SerializeField] private Text highScoreText;

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += HandleStateChanged;
                GameManager.Instance.OnScoreChanged += HandleScoreChanged;
                GameManager.Instance.OnCoinsChanged += HandleCoinsChanged;
                GameManager.Instance.OnSpeedChanged += HandleSpeedChanged;
                GameManager.Instance.OnPowerUpChanged += HandlePowerUpChanged;

                HandleStateChanged(GameManager.Instance.CurrentState);
                HandleScoreChanged(GameManager.Instance.Score);
                HandleCoinsChanged(GameManager.Instance.Coins);
                HandleSpeedChanged(GameManager.Instance.SpeedMultiplier);
                HandlePowerUpChanged(GameManager.Instance.HasShield, GameManager.Instance.MagnetTimeRemaining);
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
            GameManager.Instance.OnScoreChanged -= HandleScoreChanged;
            GameManager.Instance.OnCoinsChanged -= HandleCoinsChanged;
            GameManager.Instance.OnSpeedChanged -= HandleSpeedChanged;
            GameManager.Instance.OnPowerUpChanged -= HandlePowerUpChanged;
        }

        private void HandleStateChanged(GameState state)
        {
            if (menuPanel != null) menuPanel.SetActive(state == GameState.Ready);
            if (hudPanel != null) hudPanel.SetActive(state == GameState.Playing);
            if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
            if (gameOverPanel != null) gameOverPanel.SetActive(state == GameState.GameOver);

            if (state == GameState.GameOver && GameManager.Instance != null)
            {
                if (finalScoreText != null) finalScoreText.text = $"Score: {GameManager.Instance.Score}";
                if (highScoreText != null) highScoreText.text = $"Best: {GameManager.Instance.HighScore}";
            }
        }

        private void HandleScoreChanged(int newScore)
        {
            if (scoreText != null) scoreText.text = $"Score: {newScore}";
        }

        private void HandleCoinsChanged(int newCoins)
        {
            if (coinsText != null) coinsText.text = $"Coins: {newCoins}";
        }

        private void HandleSpeedChanged(float multiplier)
        {
            if (speedText != null) speedText.text = $"Speed: {multiplier:F1}x";
        }

        private void HandlePowerUpChanged(bool hasShield, float magnetTime)
        {
            if (powerUpText == null) return;

            string status = "";
            if (hasShield) status += "[SHIELD] ";
            if (magnetTime > 0f) status += $"[MAGNET {magnetTime:F1}s]";
            powerUpText.text = status.Trim();
        }

        public void OnPlayButtonClicked() => GameManager.Instance?.StartGame();
        public void OnPauseButtonClicked() => GameManager.Instance?.TogglePause();
        public void OnRestartButtonClicked() => GameManager.Instance?.RestartGame();
    }
}
