using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono
{
    public abstract class EntityView : MonoBehaviour
    {
        private Entity _entity;
        private bool _isReady;

        private void OnDestroy()
        {
            if (_entity != null)
                Cleanup(_entity);
        }

        public void Link(Entity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (_entity == entity)
                return;

            if (_entity != null)
                throw new InvalidOperationException("EntityView is already linked to another entity.");

            _entity = entity;

            if (entity.IsInit)
                OnInitialized(entity);
            else
                entity.Initialized += OnInitialized;
        }

        public void Cleanup(Entity entity)
        {
            if (_entity == null || _entity != entity)
                return;

            _entity.Initialized -= OnInitialized;
            _entity = null;
            _isReady = false;

            try
            {
                OnCleanup();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
        }

        protected abstract void OnEntityStartedWork(Entity entity);

        protected virtual void OnCleanup()
        {
        }

        protected void ApplyVisual(Action action)
        {
            if (_isReady == false)
                return;

            try
            {
                action.Invoke();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
                Cleanup(_entity);
            }
        }

        private void OnInitialized(Entity entity)
        {
            if (_entity != entity || _isReady)
                return;

            entity.Initialized -= OnInitialized;
            _isReady = true;

            ApplyVisual(() => OnEntityStartedWork(entity));
        }
    }
}
