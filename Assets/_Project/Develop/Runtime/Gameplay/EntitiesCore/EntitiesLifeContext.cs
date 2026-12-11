using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore
{
    public class EntitiesLifeContext : IDisposable
    {
        public event Action<Entity> Added;
        public event Action<Entity> Released;

        private readonly List<Entity> _entities = new();
        private readonly Queue<Entity> _releaseRequests = new();
        private readonly HashSet<Entity> _pendingRelease = new();
        private bool _isProcessingRelease;

        public IReadOnlyList<Entity> Entities => _entities;

        public void Add(Entity entity)
        {
            _entities.Add(entity);

            try
            {
                entity.Initialize();
            }
            catch
            {
                _entities.Remove(entity);
                _pendingRelease.Remove(entity);
                throw;
            }

            Added?.Invoke(entity);
        }

        public void Update(float deltaTime)
        {
            for (int index = 0; index < _entities.Count; index++)
            {
                _entities[index].OnUpdate(deltaTime);
            }

            ProcessReleaseRequests();
        }

        public void Release(Entity entity)
        {
            if (entity != null && _entities.Contains(entity) && _pendingRelease.Add(entity))
            {
                _releaseRequests.Enqueue(entity);
            }
        }

        public void ProcessReleaseRequests()
        {
            if (_isProcessingRelease)
            {
                return;
            }

            _isProcessingRelease = true;

            try
            {
                while (_releaseRequests.Count > 0)
                {
                    Entity entity = _releaseRequests.Dequeue();
                    _pendingRelease.Remove(entity);

                    if (_entities.Remove(entity))
                    {
                        entity.Dispose();
                        Released?.Invoke(entity);
                    }
                }
            }
            finally
            {
                _isProcessingRelease = false;
            }
        }

        public void Dispose()
        {
            foreach (Entity entity in _entities)
                entity.Dispose();

            _entities.Clear();
            _releaseRequests.Clear();
            _pendingRelease.Clear();
        }
    }
}
