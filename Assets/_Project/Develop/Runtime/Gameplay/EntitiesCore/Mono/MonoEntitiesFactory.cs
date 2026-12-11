using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagment;
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono
{
    public class MonoEntitiesFactory : IInitializable, IDisposable
    {
        private readonly ResourcesAssetsLoader _resources;

        private readonly EntitiesLifeContext _entitiesLifeContext;

        private readonly CollidersRegistryService _collidersRegistryService;
        private readonly IAudioPlayer _audioPlayer;

        private readonly Dictionary<Entity, MonoEntity> _entityToMono = new();

        public MonoEntitiesFactory(
            ResourcesAssetsLoader resources,
            EntitiesLifeContext entitiesLifeContext,
            CollidersRegistryService collidersRegistryService,
            IAudioPlayer audioPlayer)
        {
            _resources = resources;
            _entitiesLifeContext = entitiesLifeContext;
            _collidersRegistryService = collidersRegistryService;
            _audioPlayer = audioPlayer ?? throw new ArgumentNullException(nameof(audioPlayer));
        }

        public void Initialize()
        {
            _entitiesLifeContext.Released += OnEntityReleased;
        }

        public void Dispose()
        {
            _entitiesLifeContext.Released -= OnEntityReleased;

            foreach (KeyValuePair<Entity, MonoEntity> pair in _entityToMono)
                CleanupFor(pair.Key, pair.Value);

            _entityToMono.Clear();
        }

        public MonoEntity Create(Entity entity, Vector3 position, string path)
            => Create(entity, position, LoadPrefab(path));

        internal MonoEntity LoadPrefab(string path)
        {
            MonoEntity prefab = _resources.Load<MonoEntity>(path);

            if (prefab == null)
            {
                throw new InvalidOperationException($"MonoEntity prefab not found at Resources path '{path}'.");
            }

            return prefab;
        }

        internal MonoEntity Create(Entity entity, Vector3 position, MonoEntity prefab)
        {
            MonoEntity viewInstance = Object.Instantiate(prefab, position, Quaternion.identity, null);

            try
            {
                viewInstance.Initialize(_collidersRegistryService, _audioPlayer);
                viewInstance.Link(entity);
                _entityToMono.Add(entity, viewInstance);
                entity.InitializationFailed += OnEntityReleased;

                return viewInstance;
            }
            catch
            {
                try
                {
                    viewInstance.Cleanup(entity);
                }
                finally
                {
                    Object.Destroy(viewInstance.gameObject);
                }

                throw;
            }
        }

        private void OnEntityReleased(Entity entity)
        {
            if (_entityToMono.Remove(entity, out MonoEntity monoEntity))
                CleanupFor(entity, monoEntity);
        }

        private void CleanupFor(Entity entity, MonoEntity monoEntity)
        {
            entity.InitializationFailed -= OnEntityReleased;

            if (monoEntity == null)
                return;

            try
            {
                monoEntity.Cleanup(entity);
            }
            finally
            {
                Object.Destroy(monoEntity.gameObject);
            }
        }
    }
}
