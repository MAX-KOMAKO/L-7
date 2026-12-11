using Assets._Project.Develop.Runtime.Utilities.Audio;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono
{
    public class MonoEntity : MonoBehaviour
    {
        private readonly List<Collider> _registeredColliders = new();
        private readonly List<EntityView> _linkedViews = new();

        private CollidersRegistryService _collidersRegistryService;
        private IAudioPlayer _audioPlayer;
        private Entity _linkedEntity;

        public Entity LinkedEntity => _linkedEntity;

        public void Initialize(CollidersRegistryService collidersRegistryService, IAudioPlayer audioPlayer)
        {
            _collidersRegistryService = collidersRegistryService;
            _audioPlayer = audioPlayer ?? throw new ArgumentNullException(nameof(audioPlayer));
        }

        private void OnDestroy()
        {
            if (_linkedEntity != null)
                Cleanup(_linkedEntity);
        }

        public void Link(Entity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (_linkedEntity == entity)
                return;

            if (_linkedEntity != null)
                throw new InvalidOperationException("MonoEntity is already linked to another entity.");

            _linkedEntity = entity;

            foreach (MonoEntityRegistrator registrator in GetComponentsInChildren<MonoEntityRegistrator>())
                registrator.Register(entity);

            foreach (Collider collider in GetComponentsInChildren<Collider>())
            {
                _collidersRegistryService.Register(collider, entity);
                _registeredColliders.Add(collider);
            }

            foreach (EntityView view in GetComponentsInChildren<EntityView>(true))
            {
                _linkedViews.Add(view);

                if (view is AudioEntityView audioView)
                    audioView.Initialize(_audioPlayer);

                view.Link(entity);
            }
        }

        public void Cleanup(Entity entity)
        {
            if (_linkedEntity == null || _linkedEntity != entity)
                return;

            _linkedEntity = null;

            try
            {
                foreach (EntityView view in _linkedViews)
                {
                    if (view != null)
                        view.Cleanup(entity);
                }
            }
            finally
            {
                _linkedViews.Clear();

                foreach (Collider collider in _registeredColliders)
                    _collidersRegistryService.Unregister(collider);

                _registeredColliders.Clear();
            }
        }
    }
}
