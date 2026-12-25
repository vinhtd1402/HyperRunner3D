using UnityEngine;
using UnityEngine.UI;
using HyperRunner3D.Core;

namespace HyperRunner3D.UI
{
    /// <summary>
    /// Subscribes to GameManager events to update HUD and switch Menu/Pause/GameOver panels.
    /// Uses legacy Unity UI Text (works out-of-the-box without TextMeshPro imports).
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

        [Header("Game Over Text")]
        [SerializeField] private Text finalScoreText;
        [SerializeField] private Text highScoreText;

        private void OnEnable()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.OnStateChanged += HandleStateChanged;
            GameManager.Instance.OnScoreChanged += HandleScoreChanged;
            GameManager.Instance.OnCoinsChanged += HandleCoinsChanged;
        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                // Ensure subscription if GameManager Awake ran after OnEnable
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
                GameManager.Instance.OnScoreChanged -= HandleScoreChanged;
                GameManager.Instance.OnCoinsChanged -= HandleCoinsChanged;

                GameManager.Instance.OnStateChanged += HandleStateChanged;
                GameManager.Instance.OnScoreChanged += HandleScoreChanged;
                GameManager.Instance.OnCoinsChanged += HandleCoinsChanged;

                HandleStateChanged(GameManager.Instance.CurrentState);
                HandleScoreChanged(GameManager.Instance.Score);
                HandleCoinsChanged(GameManager.Instance.Coins);
            }
        }

        private void OnDisable()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
            GameManager.Instance.OnScoreChanged -= HandleScoreChanged;
            GameManager.Instance.OnCoinsChanged -= HandleCoinsChanged;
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

        // Hook these to Unity UI Button OnClick()
        public void OnPlayButtonClicked() => GameManager.Instance?.StartGame();
        public void OnPauseButtonClicked() => GameManager.Instance?.TogglePause();
        public void OnRestartButtonClicked() => GameManager.Instance?.RestartGame();
    }
}
