using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameplayStateMachine : StateMachine<IUpdatableState>
    {
        private readonly bool _updateAfterTransition = true;

        public GameplayStateMachine(List<IDisposable> disposables) : base(disposables)
        {
        }

        public GameplayStateMachine() : base(new List<IDisposable>())
        {
        }

        public GameplayStateMachine(bool updateAfterTransition) : this()
        {
            _updateAfterTransition = updateAfterTransition;
        }

        protected override bool UpdateAfterTransition => _updateAfterTransition;

        protected override void UpdateLogic(float deltaTime)
        {
            base.UpdateLogic(deltaTime);

            CurrentState?.Update(deltaTime);
        }
    }
}
