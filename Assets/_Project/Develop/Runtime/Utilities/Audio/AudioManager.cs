using Assets._Project.Develop.Runtime.Infrastructure.DI;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Utilities.Audio
{
    public sealed class AudioManager : MonoBehaviour, IAudioPlayer, IInitializable, IDisposable
    {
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

        private bool _isInitialized;
        private bool _isDisposed;

        public void Initialize()
        {
            if (_isInitialized || _isDisposed)
                return;

            _isInitialized = true;
            try
            {
                DontDestroyOnLoad(gameObject);
                TryPlay(_musicSource, _musicSource != null ? _musicSource.clip : null, nameof(_musicSource), true);
            }
            catch (Exception exception)
            {
                ReportFailure(nameof(_musicSource), exception.Message);
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;

            if (this != null)
                Destroy(gameObject);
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
                    ReportFailure(sound, "AudioSource or AudioClip is unavailable.");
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
