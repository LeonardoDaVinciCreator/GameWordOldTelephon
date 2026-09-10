using UnityEngine;
using Manager;

namespace Manager
{
    public class SoundManager : ManagerBase<SoundManager>
    {
        [Header("Audio Source")]
        [SerializeField] private AudioSource _audioSource;

        [Header("Звуки")]
        [SerializeField] private AudioClip _clickSound;
        [SerializeField] private AudioClip _correctSound;
        [SerializeField] private AudioClip _wrongSound;
        [SerializeField] private AudioClip _levelCompleteSound;

        private float _volume = 1f;
        private bool _isSoundOn = true;
        private bool _isMusicOn = true;

        public bool IsSoundOn => _isSoundOn;
        public bool IsMusicOn => _isMusicOn;

        private const string VOLUME_KEY = "GameVolume";
        private const string SOUND_ON_KEY = "SoundOn";
        private const string MUSIC_ON_KEY = "MusicOn";

        protected override void Awake()
        {
            base.Awake();
            LoadSettings();
        }

        public void PlayClick() => Play(_clickSound);
        public void PlayCorrect() => Play(_correctSound);
        public void PlayWrong() => Play(_wrongSound);
        public void PlayLevelComplete() => Play(_levelCompleteSound);

        private void Play(AudioClip clip)
        {
            if (!_isSoundOn || clip == null || _audioSource == null) return;
            _audioSource.PlayOneShot(clip, _volume);
        }

        public void SetVolume(float volume)
        {
            _volume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(VOLUME_KEY, _volume);
            PlayerPrefs.Save();
            if (_audioSource != null)
                _audioSource.volume = _volume;
        }

        public void SetSoundEnabled(bool enabled)
        {
            _isSoundOn = enabled;
            PlayerPrefs.SetInt(SOUND_ON_KEY, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void SetMusicEnabled(bool enabled)
        {
            _isMusicOn = enabled;
            PlayerPrefs.SetInt(MUSIC_ON_KEY, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void LoadSettings()
        {
            _volume = PlayerPrefs.GetFloat(VOLUME_KEY, 1f);
            if (_audioSource != null)
                _audioSource.volume = _volume;

            _isSoundOn = PlayerPrefs.GetInt(SOUND_ON_KEY, 1) == 1;
            _isMusicOn = PlayerPrefs.GetInt(MUSIC_ON_KEY, 1) == 1;
        }
    }
}