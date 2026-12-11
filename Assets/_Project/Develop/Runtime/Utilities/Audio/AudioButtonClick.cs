using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Utilities.Audio
{
    public sealed class AudioButtonClick : MonoBehaviour
    {
        private IAudioPlayer _audioPlayer;

        public void Initialize(IAudioPlayer audioPlayer)
            => _audioPlayer = audioPlayer ?? throw new ArgumentNullException(nameof(audioPlayer));

        public void Play()
        {
            try
            {
                _audioPlayer?.PlayButtonClick();
            }
            catch (Exception exception)
            {
                _audioPlayer = null;
                Debug.LogException(exception, this);
            }
        }
    }
}
