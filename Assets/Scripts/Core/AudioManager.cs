using UnityEngine;

namespace HyperRunner3D.Core
{
    /// <summary>
    /// Centralized audio player for SFX and BGM. Safe to run even when clips are not yet assigned.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Sound Effects")]
        [SerializeField] private AudioClip jumpClip;
        [SerializeField] private AudioClip slideClip;
        [SerializeField] private AudioClip laneSwitchClip;
        [SerializeField] private AudioClip coinClip;
        [SerializeField] private AudioClip powerUpClip;
        [SerializeField] private AudioClip shieldBreakClip;
        [SerializeField] private AudioClip gameOverClip;

        private AudioSource _sfxSource;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _sfxSource = GetComponent<AudioSource>();
        }

        public void PlayJump() => PlayClip(jumpClip);
        public void PlaySlide() => PlayClip(slideClip);
        public void PlayLaneSwitch() => PlayClip(laneSwitchClip);
        public void PlayCoin() => PlayClip(coinClip);
        public void PlayPowerUp() => PlayClip(powerUpClip);
        public void PlayShieldBreak() => PlayClip(shieldBreakClip);
        public void PlayGameOver() => PlayClip(gameOverClip);

        private void PlayClip(AudioClip clip)
        {
            if (clip != null && _sfxSource != null)
            {
                _sfxSource.PlayOneShot(clip);
            }
        }
    }
}
