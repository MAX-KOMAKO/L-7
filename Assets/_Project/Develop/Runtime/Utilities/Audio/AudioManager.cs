using UnityEngine;

namespace Assets._Project.Develop.Runtime.Utilities.Audio
{
    public sealed class AudioManager : MonoBehaviour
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

        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            _musicSource.Play();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void PlayExplosion() => _sfxSource.PlayOneShot(_explosion);

        public void PlayTowerHit() => _sfxSource.PlayOneShot(_towerHit);

        public void PlayMinePlaced() => _sfxSource.PlayOneShot(_minePlaced);

        public void PlayButtonClick() => _uiSource.PlayOneShot(_buttonClick);

        public void PlayResult(bool won) => _sfxSource.PlayOneShot(won ? _victory : _defeat);
    }
}
