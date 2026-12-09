using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameplayPauseService : IPauseService
    {
        private readonly EntitiesLifeContext _life;
        private readonly IInputService _input;
        private readonly List<Rigidbody> _frozenBodies = new();

        public GameplayPauseService(EntitiesLifeContext life, IInputService input)
        {
            _life = life;
            _input = input;
        }

        public bool IsPaused { get; private set; }

        public void Pause()
        {
            if (IsPaused)
            {
                return;
            }

            IsPaused = true;
            _input.IsEnabled = false;

            foreach (Entity entity in _life.Entities)
            {
                if (entity.TryGetRigidbody(out Rigidbody body) && body != null && body.isKinematic == false)
                {
                    body.velocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                    body.isKinematic = true;
                    _frozenBodies.Add(body);
                }
            }
        }

        public void Unpause()
        {
            foreach (Rigidbody body in _frozenBodies)
            {
                if (body != null)
                {
                    body.isKinematic = false;
                }
            }

            _frozenBodies.Clear();
            IsPaused = false;
        }
    }
}
