using System;
using Assets._Project.Develop.Runtime.Utilities.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameplayStatesContext : IDisposable
    {
        private readonly GameplayStateMachine _gameplayStateMachine;

        private bool _isRunning;
        private bool _hasStopped;

        public GameplayStatesContext(GameplayStateMachine gameplayStateMachine, ReactiveVariable<bool> resting = null)
        {
            _gameplayStateMachine = gameplayStateMachine;
            IsResting = resting ?? new ReactiveVariable<bool>();
        }

        public IReadOnlyVariable<bool> IsResting { get; }

        public void Dispose()
        {
            Stop();
            _gameplayStateMachine.Dispose();
        }

        public void Run()
        {
            if (_hasStopped)
                throw new InvalidOperationException("A stopped gameplay context cannot be restarted.");

            if (_isRunning)
                return;

            _isRunning = true;
            _gameplayStateMachine.Enter();
        }

        public void Stop()
        {
            if (_isRunning == false)
            {
                return;
            }

            _isRunning = false;
            _hasStopped = true;
            _gameplayStateMachine.Exit();
        }

        public void Update(float deltaTime)
        {
            if (_isRunning == false)
                return;

            _gameplayStateMachine.Update(deltaTime);
        }
    }
}
