using Assets._Project.Develop.Runtime.Gameplay.Common;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore
{
    public partial class Entity : IDisposable
    {
        public event Action<Entity> Initialized;
        public event Action<Entity> InitializationFailed;

        private readonly Dictionary<Type, IEntityComponent> _components = new();

        private readonly List<IEntitySystem> _systems = new();

        private readonly List<IInitializableSystem> _initializables = new();
        private readonly List<IUpdatableSystem> _updatables = new();
        private readonly List<IDisposableSystem> _disposables = new();

        private bool _isInit;
        private bool _hasStartedInitialization;
        private bool _hasFailedInitialization;

        public bool IsInit => _isInit;

        public void Initialize()
        {
            if (_hasStartedInitialization)
                throw new InvalidOperationException("Entity can only be initialized once.");

            _hasStartedInitialization = true;

            int initializedCount = 0;

            try
            {
                foreach (IInitializableSystem initializable in _initializables)
                {
                    initializable.OnInit(this);
                    initializedCount++;
                }

                _isInit = true;
                Initialized?.Invoke(this);
            }
            catch
            {
                _isInit = false;
                _hasFailedInitialization = true;
                DisposeInitializedSystems(initializedCount);
                NotifyInitializationFailed();
                throw;
            }
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isInit == false)
                return;

            foreach (IUpdatableSystem updatable in _updatables)
                updatable.OnUpdate(deltaTime);
        }

        public void Dispose()
        {
            if (_hasFailedInitialization)
                return;

            foreach (IDisposableSystem disposable in _disposables)
                disposable.OnDispose();

            _isInit = false;
        }

        public Entity AddComponent<TComponent>(TComponent component) where TComponent : class, IEntityComponent
        {
            _components.Add(typeof(TComponent), component);
            return this;
        }

        public bool HasComponent<TComponent>() where TComponent : class, IEntityComponent
        {
            return _components.ContainsKey(typeof(TComponent));
        }

        public bool TryGetComponent<TComponent>(out TComponent component) where TComponent : class, IEntityComponent
        {
            if (_components.TryGetValue(typeof(TComponent), out IEntityComponent foundComponent))
            {
                component = (TComponent)foundComponent;
                return true;
            }

            component = null;
            return false;
        }

        public TComponent GetComponent<TComponent>() where TComponent : class, IEntityComponent
        {
            if (TryGetComponent(out TComponent component) == false)
                throw new ArgumentException($"Entity not exist {typeof(TComponent)}");

            return component;
        }

        public Entity AddSystem(IEntitySystem system)
        {
            if (_systems.Contains(system))
                throw new ArgumentException(system.GetType().ToString());

            _systems.Add(system);

            if (system is IInitializableSystem initializable)
            {
                _initializables.Add(initializable);

                if (_isInit)
                    initializable.OnInit(this);
            }

            if (system is IUpdatableSystem updatable)
                _updatables.Add(updatable);

            if (system is IDisposableSystem disposable)
                _disposables.Add(disposable);

            return this;
        }

        private void DisposeInitializedSystems(int initializedCount)
        {
            foreach (IDisposableSystem disposable in _disposables)
            {
                if (disposable is IInitializableSystem initializable
                    && _initializables.IndexOf(initializable) >= initializedCount)
                    continue;

                try
                {
                    disposable.OnDispose();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        private void NotifyInitializationFailed()
        {
            try
            {
                InitializationFailed?.Invoke(this);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}
