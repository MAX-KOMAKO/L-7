using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameplayPauseService : IPauseService, IDisposable
    {
        private readonly IInputService _input;
        private float _previousTimeScale;
        private bool _previousInputEnabled;

        public GameplayPauseService(IInputService input) => _input = input;

        public bool IsPaused { get; private set; }

        public void Pause()
        {
            if (IsPaused)
                return;

            _previousTimeScale = Time.timeScale;
            _previousInputEnabled = _input.IsEnabled;
            IsPaused = true;
            _input.IsEnabled = false;
            Time.timeScale = 0;
        }

        public void Unpause()
        {
            if (IsPaused == false)
                return;

            Time.timeScale = _previousTimeScale;
            _input.IsEnabled = _previousInputEnabled;
            IsPaused = false;
        }

        public void Dispose() => Unpause();
    }
}
