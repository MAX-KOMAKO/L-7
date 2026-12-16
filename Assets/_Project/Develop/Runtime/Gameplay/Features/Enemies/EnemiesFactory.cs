using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies
{
    public class EnemiesFactory
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly BrainsFactory _brainsFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;

        public EnemiesFactory(DIContainer container)
        {
            _entitiesFactory = container.Resolve<EntitiesFactory>();
            _brainsFactory = container.Resolve<BrainsFactory>();
            _entitiesLifeContext = container.Resolve<EntitiesLifeContext>();
        }

        public Entity Create(Vector3 position, EntityConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            Entity entity;

            switch (config)
            {
                case KamikazeConfig kamikazeConfig:
                    entity = _entitiesFactory.CreateKamikaze(position, kamikazeConfig);
                    RegisterEnemy(entity, _brainsFactory.CreateKamikazeBrain);
                    return entity;

                case ShooterConfig shooterConfig:
                    entity = _entitiesFactory.CreateShooter(position, shooterConfig);
                    RegisterEnemy(entity, _brainsFactory.CreateShooterBrain);
                    return entity;

                case GhostConfig ghostConfig:
                    entity = _entitiesFactory.CreateGhost(position, ghostConfig);
                    _brainsFactory.CreateGhostBrain(entity);
                    break;

                default:
                    throw new ArgumentException($"Not support {config.GetType()} type config");
            }

            entity.AddTeam(new ReactiveVariable<Teams>(Teams.Enemies));

            _entitiesLifeContext.Add(entity);

            return entity;
        }

        private void RegisterEnemy(Entity entity, Func<Entity, IBrain> createBrain)
        {
            try
            {
                _entitiesLifeContext.Add(entity);
                createBrain.Invoke(entity);
            }
            catch
            {
                if (entity.IsInit)
                {
                    try
                    {
                        entity.CurrentHealth.Value = 0;
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);
                    }
                    finally
                    {
                        _entitiesLifeContext.Release(entity);
                    }
                }

                throw;
            }
        }
    }
}
