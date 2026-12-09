using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Building
{
    public class BuildingHolderService : IInitializable, IDisposable
    {
        private readonly EntitiesLifeContext _entitiesLifeContext;

        public BuildingHolderService(EntitiesLifeContext entitiesLifeContext)
        {
            _entitiesLifeContext = entitiesLifeContext;
        }

        public Entity Building { get; private set; }

        public void Initialize()
        {
            _entitiesLifeContext.Added += OnEntityAdded;
        }

        public void Dispose()
        {
            _entitiesLifeContext.Added -= OnEntityAdded;
            Building = null;
        }

        private void OnEntityAdded(Entity entity)
        {
            if (entity.HasComponent<IsBuilding>() == false)
            {
                return;
            }

            if (Building != null)
            {
                throw new InvalidOperationException("A building is already registered for this session.");
            }

            Building = entity;
        }
    }
}
