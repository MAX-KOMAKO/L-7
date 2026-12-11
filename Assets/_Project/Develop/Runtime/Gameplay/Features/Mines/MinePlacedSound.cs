using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.Audio;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Mines
{
    public sealed class MinePlacedSound : IInitializable, IDisposable
    {
        private readonly MinePlacementService _placement;
        private readonly IAudioPlayer _audioPlayer;

        private IDisposable _subscription;

        public MinePlacedSound(MinePlacementService placement, IAudioPlayer audioPlayer)
        {
            _placement = placement ?? throw new ArgumentNullException(nameof(placement));
            _audioPlayer = audioPlayer ?? throw new ArgumentNullException(nameof(audioPlayer));
        }

        public void Initialize()
        {
            if (_subscription == null)
                _subscription = _placement.MinePlaced.Subscribe(OnMinePlaced);
        }

        public void Dispose()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void OnMinePlaced()
        {
            if (_subscription == null)
                return;

            try
            {
                _audioPlayer.PlayMinePlaced();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Dispose();
            }
        }
    }
}
