using UnityEngine.Audio;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Utilities.Audio
{
    public sealed class AudioManager : MonoBehaviour, IAudioPlayer, IInitializable, IDisposable
    {
        [SerializeField] private AudioMixer _mixer;
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private AudioSource _uiSource;

        [SerializeField] private AudioClip _explosion;
        [SerializeField] private AudioClip _towerHit;
        [SerializeField] private AudioClip _minePlaced;
        [SerializeField] private AudioClip _buttonClick;
        [SerializeField] private AudioClip _victory;
        [SerializeField] private AudioClip _defeat;

        private readonly HashSet<string> _reportedSounds = new();

        private GamePreferences _preferences;
        private AudioMixerSettings _mixerSettings;
        private bool _started;
        private bool _isInitialized;
        private bool _isDisposed;

        public void Configure(GamePreferences preferences) => _preferences = preferences;

        public void Initialize()
        {
            if (_isInitialized || _isDisposed)
                return;

            _isInitialized = true;
            try
            {
                DontDestroyOnLoad(gameObject);
                if (_preferences != null)
                    _preferences.Changed += OnPreferencesChanged;
            }
            catch (Exception exception)
            {
                ReportFailure(nameof(_musicSource), exception.Message);
            }
        }

        private void Start()
        {
            if (_isDisposed || _isInitialized == false)
                return;

            _started = true;
            _mixerSettings = new AudioMixerSettings(_mixer);
            OnPreferencesChanged();
            TryPlay(_musicSource, _musicSource != null ? _musicSource.clip : null, nameof(_musicSource), true);
        }

        private void OnPreferencesChanged()
        {
            if (_started == false || _isDisposed || _preferences == null)
                return;

            Preferences value = _preferences.Current;

            try
            {
                if (_mixerSettings.TryApply(value) == false)
                    ReportFailure("Настройки микшера", "Не удалось применить MasterVolume, MusicVolume, SFXVolume и UIVolume; используется отключение звука источников.");
            }
            catch (Exception exception)
            {
                ReportFailure("Настройки микшера", exception.Message);
            }

            if (_musicSource != null)
                _musicSource.mute = !value.Master || !value.Music;

            if (_sfxSource != null)
                _sfxSource.mute = !value.Master || !value.Effects;

            if (_uiSource != null)
                _uiSource.mute = !value.Master || !value.Effects;
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;

            if (_preferences != null)
                _preferences.Changed -= OnPreferencesChanged;

            if (this != null)
                Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (_preferences != null)
                _preferences.Changed -= OnPreferencesChanged;
        }

        public void PlayExplosion() => TryPlay(_sfxSource, _explosion, nameof(_explosion));

        public void PlayTowerHit() => TryPlay(_sfxSource, _towerHit, nameof(_towerHit));

        public void PlayMinePlaced() => TryPlay(_sfxSource, _minePlaced, nameof(_minePlaced));

        public void PlayButtonClick() => TryPlay(_uiSource, _buttonClick, nameof(_buttonClick));

        public void PlayResult(bool won)
        {
            if (won)
                TryPlay(_sfxSource, _victory, nameof(_victory));
            else
                TryPlay(_sfxSource, _defeat, nameof(_defeat));
        }

        private void TryPlay(AudioSource source, AudioClip clip, string sound, bool isMusic = false)
        {
            if (_isInitialized == false || _isDisposed)
                return;

            try
            {
                if (source == null || clip == null || source.isActiveAndEnabled == false)
                {
                    ReportFailure(sound, "AudioSource или AudioClip недоступен.");
                    return;
                }

                if (isMusic)
                {
                    if (source.isPlaying == false)
                        source.Play();
                }
                else
                {
                    source.PlayOneShot(clip);
                }
            }
            catch (Exception exception)
            {
                ReportFailure(sound, exception.Message);
            }
        }

        private void ReportFailure(string sound, string message)
        {
            if (_reportedSounds.Add(sound))
                Debug.LogWarning($"AudioManager: {sound}: {message}", this);
        }
    }
}
