using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono
{
    public class MonoEntity : MonoBehaviour
    {
        private CollidersRegistryService _collidersRegistryService;

        private Entity _linkedEntity;

        private readonly List<Collider> _registeredColliders = new();

        public Entity LinkedEntity => _linkedEntity;

        public void Initialize(CollidersRegistryService collidersRegistryService)
        {
            _collidersRegistryService = collidersRegistryService;
        }

        public void Link(Entity entity)
        {
            _linkedEntity = entity;

            MonoEntityRegistrator[] registrators = GetComponentsInChildren<MonoEntityRegistrator>();

            if (registrators != null)
                foreach (MonoEntityRegistrator registrator in registrators)
                    registrator.Register(entity);

            foreach (Collider collider in GetComponentsInChildren<Collider>())
            {
                _collidersRegistryService.Register(collider, entity);
                _registeredColliders.Add(collider);
            }
        }

        public void Cleanup(Entity entity)
        {
            foreach (Collider collider in _registeredColliders)
                _collidersRegistryService.Unregister(collider);

            _registeredColliders.Clear();
            _linkedEntity = null;
        }
    }
}
