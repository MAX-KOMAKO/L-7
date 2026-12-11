using Assets._Project.Develop.Runtime.Configs.Gameplay.Building;
using Assets._Project.Develop.Runtime.Gameplay.Common;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Mines;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Attack;
using Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Shoot;
using Assets._Project.Develop.Runtime.Gameplay.Features.ContactTakeDamage;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Kamikaze;
using Assets._Project.Develop.Runtime.Gameplay.Features.LifeCycle;
using Assets._Project.Develop.Runtime.Gameplay.Features.Mines;
using Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Sensors;
using Assets._Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore
{
    public class EntitiesFactory
    {
        private const string BuildingPrefabPath = "Entities/CentralBuilding";

        private readonly DIContainer _container;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly CollidersRegistryService _collidersRegistryService;
        private readonly MonoEntitiesFactory _monoEntitiesFactory;

        public EntitiesFactory(DIContainer container)
        {
            _container = container;
            _entitiesLifeContext = _container.Resolve<EntitiesLifeContext>();
            _monoEntitiesFactory = _container.Resolve<MonoEntitiesFactory>();
            _collidersRegistryService = _container.Resolve<CollidersRegistryService>();
        }

        public Entity CreateBuilding(Vector3 position, LevelConfig levelConfig, PlayerExplosionConfig explosionConfig)
        {
            if (levelConfig == null)
            {
                throw new ArgumentNullException(nameof(levelConfig));
            }

            if (explosionConfig == null)
            {
                throw new ArgumentNullException(nameof(explosionConfig));
            }

            if (float.IsFinite(position.x) == false || float.IsFinite(position.y) == false || float.IsFinite(position.z) == false)
            {
                throw new ArgumentOutOfRangeException(nameof(position), "Building position must be finite.");
            }

            float health = levelConfig.BuildingMaxHealth;

            if (float.IsFinite(health) == false || health <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(levelConfig), "Building health must be finite and positive.");
            }

            if (float.IsFinite(explosionConfig.Damage) == false || explosionConfig.Damage < 0
                || float.IsFinite(explosionConfig.Radius) == false || explosionConfig.Radius <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(explosionConfig), "Explosion needs finite damage and a positive finite radius.");
            }

            AreaDamageSystem areaDamageSystem = new AreaDamageSystem(_container.Resolve<AreaTargetsFinder>());
            Entity building = CreateEmpty()
                .AddIsBuilding()
                .AddTeam(new ReactiveVariable<Teams>(Teams.MainHero))
                .AddCurrentHealth(new ReactiveVariable<float>(health))
                .AddMaxHealth(new ReactiveVariable<float>(health))
                .AddIsDead()
                .AddTakeDamageRequest()
                .AddTakeDamageEvent()
                .AddAreaDamage(new ReactiveVariable<float>(explosionConfig.Damage))
                .AddAreaDamageRadius(new ReactiveVariable<float>(explosionConfig.Radius))
                .AddAreaDamageMask(Layers.CharactersMask)
                .AddAreaDamageRequest()
                .AddComponent(new AreaDamagePerformed { Value = new ReactiveEvent<Vector3>() });

            ICompositeCondition canApplyDamage = new CompositeCondition()
                .Add(new FuncCondition(() => building.IsDead.Value == false))
                .Add(new FuncCondition(() => building.CurrentHealth.Value > 0));

            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => building.CurrentHealth.Value <= 0));

            building
                .AddCanApplyDamage(canApplyDamage)
                .AddMustDie(mustDie);

            _monoEntitiesFactory.Create(building, position, BuildingPrefabPath);

            return building
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(areaDamageSystem);
        }

        public Entity CreateHero(Vector3 position, HeroConfig config)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/Hero");

            entity
                .AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(config.MoveSpeed))
                .AddIsMoving()
                .AddRotationDirection()
                .AddRotationSpeed(new ReactiveVariable<float>(config.RotationSpeed))
                .AddMaxHealth(new ReactiveVariable<float>(config.MaxHealth))
                .AddCurrentHealth(new ReactiveVariable<float>(config.MaxHealth))
                .AddIsDead()
                .AddInDeathProcess()
                .AddDeathProcessInitialTime(new ReactiveVariable<float>(config.DeathProcessTime))
                .AddDeathProcessCurrentTime()
                .AddTakeDamageRequest()
                .AddTakeDamageEvent()
                .AddAttackProcessInitialTime(new ReactiveVariable<float>(config.AttackProcessTime))
                .AddAttackProcessCurrentTime()
                .AddInAttackProcess()
                .AddStartAttackRequest()
                .AddStartAttackEvent()
                .AddEndAttackEvent()
                .AddAttackDelayTime(new ReactiveVariable<float>(config.AttackDelayTime))
                .AddAttackDelayEndEvent()
                .AddInstantAttackDamage(new ReactiveVariable<float>(config.InstantAttackDamage))
                .AddAttackCanceledEvent()
                .AddAttackCooldownInitialTime(new ReactiveVariable<float>(config.AttackCooldown))
                .AddAttackCooldownCurrentTime()
                .AddInAttackCooldown();

            ICompositeCondition canMove = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition canRotate = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => entity.CurrentHealth.Value <= 0));

            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value))
                .Add(new FuncCondition(() => entity.InDeathProcess.Value == false));

            ICompositeCondition canApplyDamage = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition canStartAttack = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false))
                .Add(new FuncCondition(() => entity.InAttackProcess.Value == false))
                .Add(new FuncCondition(() => entity.IsMoving.Value == false))
                .Add(new FuncCondition(() => entity.InAttackCooldown.Value == false));

            ICompositeCondition mustCancelAttack = new CompositeCondition(LogicOperations.Or)
                .Add(new FuncCondition(() => entity.IsDead.Value))
                .Add(new FuncCondition(() => entity.IsMoving.Value));

            entity
                .AddCanMove(canMove)
                .AddCanRotate(canRotate)
                .AddMustDie(mustDie)
                .AddMustSelfRelease(mustSelfRelease)
                .AddCanApplyDamage(canApplyDamage)
                .AddCanStartAttack(canStartAttack)
                .AddMustCancelAttack(mustCancelAttack);

            entity
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem())
                .AddSystem(new AttackCancelSystem())
                .AddSystem(new StartAttackSystem())
                .AddSystem(new AttackProcessTimerSystem())
                .AddSystem(new AttackDelayEndTriggerSystem())
                .AddSystem(new InstantShootSystem(this))
                .AddSystem(new EndAttackSystem())
                .AddSystem(new AttackCooldownTimerSystem())
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new DisableCollidersOnDeathSystem())
                .AddSystem(new DeathProcessTimerSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));

            return entity;
        }

        public Entity CreateKamikaze(Vector3 position, KamikazeConfig config, Entity building)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            if (float.IsFinite(position.x) == false || float.IsFinite(position.y) == false || float.IsFinite(position.z) == false)
            {
                throw new ArgumentOutOfRangeException(nameof(position), "Kamikaze position must be finite.");
            }

            if (config.HasValidSettings() == false)
            {
                throw new ArgumentException("Kamikaze requires a prefab path, positive finite health, speeds and distance, and non-negative finite damage and death process time.", nameof(config));
            }

            BuildingHolderService buildingHolder = _container.Resolve<BuildingHolderService>();

            if (building != buildingHolder.Building || KamikazeTarget.IsAvailable(building, _entitiesLifeContext) == false)
            {
                throw new InvalidOperationException("The kamikaze requires a registered living building.");
            }

            MonoEntity prefab = _monoEntitiesFactory.LoadPrefab(config.PrefabPath);

            if (prefab.gameObject.activeSelf == false || prefab.TryGetComponent(out Rigidbody _) == false
                || prefab.TryGetComponent(out TransformEntityRegistrator _) == false
                || prefab.TryGetComponent(out RigidbodyEntityRegistrator _) == false
                || prefab.TryGetComponent(out DisableCollidersOnDeathRegistrator _) == false)
            {
                throw new ArgumentException("Kamikaze prefab is missing required Rigidbody or ECS registrators.", nameof(config));
            }

            Entity enemy = CreateEmpty()
                .AddTeam(new ReactiveVariable<Teams>(Teams.Enemies))
                .AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(config.MoveSpeed))
                .AddIsMoving()
                .AddRotationDirection()
                .AddRotationSpeed(new ReactiveVariable<float>(config.RotationSpeed))
                .AddCurrentTarget(new ReactiveVariable<Entity>(building))
                .AddCurrentHealth(new ReactiveVariable<float>(config.MaxHealth))
                .AddMaxHealth(new ReactiveVariable<float>(config.MaxHealth))
                .AddIsDead()
                .AddInDeathProcess()
                .AddDeathProcessInitialTime(new ReactiveVariable<float>(config.DeathProcessTime))
                .AddDeathProcessCurrentTime()
                .AddTakeDamageRequest()
                .AddTakeDamageEvent()
                .AddSelfExplosionDistance(new ReactiveVariable<float>(config.SelfExplosionDistance))
                .AddSelfExplosionDamage(new ReactiveVariable<float>(config.SelfExplosionDamage))
                .AddSelfExplosionRequest()
                .AddIsDetonated();

            ICompositeCondition canAct = new CompositeCondition()
                .Add(new FuncCondition(() => enemy.CurrentHealth.Value > 0 && enemy.IsDead.Value == false && enemy.IsDetonated.Value == false));
            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => enemy.CurrentHealth.Value <= 0 || enemy.IsDetonated.Value));
            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => enemy.IsDead.Value))
                .Add(new FuncCondition(() => enemy.InDeathProcess.Value == false));

            enemy
                .AddCanMove(canAct)
                .AddCanRotate(canAct)
                .AddCanApplyDamage(canAct)
                .AddMustDie(mustDie)
                .AddMustSelfRelease(mustSelfRelease);

            _monoEntitiesFactory.Create(enemy, position, prefab);

            return enemy
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem())
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new SelfExplosionSystem(buildingHolder, _entitiesLifeContext))
                .AddSystem(new DeathProcessTimerSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new DisableCollidersOnDeathSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));
        }

        public Entity CreateGhost(Vector3 position, GhostConfig config)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/Ghost");

            entity
                .AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(config.MoveSpeed))
                .AddIsMoving()
                .AddRotationDirection()
                .AddRotationSpeed(new ReactiveVariable<float>(config.RotationSpeed))
                .AddMaxHealth(new ReactiveVariable<float>(config.MaxHealth))
                .AddCurrentHealth(new ReactiveVariable<float>(config.MaxHealth))
                .AddIsDead()
                .AddInDeathProcess()
                .AddDeathProcessInitialTime(new ReactiveVariable<float>(config.DeathProcessTime))
                .AddDeathProcessCurrentTime()
                .AddTakeDamageRequest()
                .AddTakeDamageEvent()
                .AddContactsDetectingMask(Layers.CharactersMask)
                .AddContactCollidersBuffer(new Buffer<Collider>(64))
                .AddContactEntitiesBuffer(new Buffer<Entity>(64))
                .AddBodyContactDamage(new ReactiveVariable<float>(config.BodyContactDamage));

            ICompositeCondition canMove = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition canRotate = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => entity.CurrentHealth.Value <= 0));

            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value))
                .Add(new FuncCondition(() => entity.InDeathProcess.Value == false));

            ICompositeCondition canApplyDamage = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            entity
                .AddCanMove(canMove)
                .AddCanRotate(canRotate)
                .AddMustDie(mustDie)
                .AddMustSelfRelease(mustSelfRelease)
                .AddCanApplyDamage(canApplyDamage);

            entity
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem())
                .AddSystem(new BodyContactsDetectingSystem())
                .AddSystem(new BodyContactsEntitiesFilterSystem(_collidersRegistryService))
                .AddSystem(new DealDamageOnContactSystem())
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new DisableCollidersOnDeathSystem())
                .AddSystem(new DeathProcessTimerSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));

            return entity;
        }

        public Entity CreateProjectile(Vector3 position, Vector3 direction, float damage, Entity owner)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/Projectile");

            entity
                .AddMoveDirection(new ReactiveVariable<Vector3>(direction))
                .AddMoveSpeed(new ReactiveVariable<float>(10))
                .AddIsMoving()
                .AddRotationDirection(new ReactiveVariable<Vector3>(direction))
                .AddRotationSpeed(new ReactiveVariable<float>(9999))
                .AddIsDead()
                .AddContactsDetectingMask(Layers.CharactersMask | Layers.EnviromentMask)
                .AddContactCollidersBuffer(new Buffer<Collider>(64))
                .AddContactEntitiesBuffer(new Buffer<Entity>(64))
                .AddBodyContactDamage(new ReactiveVariable<float>(damage))
                .AddDeathMask(Layers.EnviromentMask)
                .AddIsTouchDeathMask()
                .AddIsTouchAnotherTeam()
                .AddTeam(new ReactiveVariable<Teams>(owner.Team.Value));

            ICompositeCondition canMove = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition canRotate = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition mustDie = new CompositeCondition(LogicOperations.Or)
                .Add(new FuncCondition(() => entity.IsTouchDeathMask.Value))
                .Add(new FuncCondition(() => entity.IsTouchAnotherTeam.Value));

            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value));

            entity
                .AddCanMove(canMove)
                .AddCanRotate(canRotate)
                .AddMustDie(mustDie)
                .AddMustSelfRelease(mustSelfRelease);

            entity
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem())
                .AddSystem(new BodyContactsDetectingSystem())
                .AddSystem(new BodyContactsEntitiesFilterSystem(_collidersRegistryService))
                .AddSystem(new DealDamageOnContactSystem())
                .AddSystem(new DeathMaskTouchDetectorSystem())
                .AddSystem(new AnotherTeamTouchDetectorSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new DisableCollidersOnDeathSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));

            _entitiesLifeContext.Add(entity);

            return entity;
        }

        public Entity CreateContactTrigger(Vector3 position)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/ContactTrigger");

            entity
                .AddContactsDetectingMask(Layers.CharactersMask)
                .AddContactCollidersBuffer(new Buffer<Collider>(64))
                .AddContactEntitiesBuffer(new Buffer<Entity>(64));

            entity
                .AddSystem(new BodyContactsDetectingSystem())
                .AddSystem(new BodyContactsEntitiesFilterSystem(_collidersRegistryService));

            _entitiesLifeContext.Add(entity);

            return entity;
        }

        public Entity CreateMine(Vector3 position, MineConfig config)
        {
            if (float.IsFinite(position.x) == false || float.IsFinite(position.y) == false || float.IsFinite(position.z) == false)
            {
                throw new ArgumentOutOfRangeException(nameof(position), "Mine position must be finite.");
            }

            MonoEntity prefab = LoadMinePrefab(config);
            AreaTargetsFinder targetsFinder = _container.Resolve<AreaTargetsFinder>();

            Entity mine = CreateEmpty()
                .AddTeam(new ReactiveVariable<Teams>(Teams.MainHero))
                .AddMineTriggerRadius(new ReactiveVariable<float>(config.TriggerRadius))
                .AddAreaDamage(new ReactiveVariable<float>(config.Damage))
                .AddAreaDamageRadius(new ReactiveVariable<float>(config.DamageRadius))
                .AddAreaDamageMask(Layers.CharactersMask)
                .AddAreaDamageRequest()
                .AddComponent(new AreaDamagePerformed { Value = new ReactiveEvent<Vector3>() })
                .AddIsDetonated()
                .AddIsDead();

            mine
                .AddMustDie(new CompositeCondition().Add(new FuncCondition(() => mine.IsDetonated.Value)))
                .AddMustSelfRelease(new CompositeCondition().Add(new FuncCondition(() => mine.IsDead.Value)));

            _monoEntitiesFactory.Create(mine, position, prefab);

            mine
                .AddSystem(new MineTriggerSystem(targetsFinder))
                .AddSystem(new AreaDamageSystem(targetsFinder))
                .AddSystem(new DeathSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));

            _entitiesLifeContext.Add(mine);
            return mine;
        }

        internal MonoEntity LoadMinePrefab(MineConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            if (string.IsNullOrWhiteSpace(config.PrefabPath) || config.Cost <= 0
                || IsPositiveFinite(config.TriggerRadius) == false || IsPositiveFinite(config.DamageRadius) == false
                || float.IsFinite(config.Damage) == false || config.Damage < 0)
            {
                throw new ArgumentException("Mine requires a prefab path, positive cost and radii, and non-negative finite damage.", nameof(config));
            }

            MonoEntity prefab = _monoEntitiesFactory.LoadPrefab(config.PrefabPath);

            if (prefab.gameObject.activeSelf == false || prefab.TryGetComponent(out TransformEntityRegistrator _) == false
                || prefab.GetComponentInChildren<Rigidbody>(true) != null || prefab.GetComponentInChildren<Collider>(true) != null)
            {
                throw new ArgumentException("Mine prefab requires a Transform registrator and no physics components.", nameof(config));
            }

            return prefab;
        }

        private static bool IsPositiveFinite(float value) => float.IsFinite(value) && value > 0;

        private Entity CreateEmpty() => new Entity();
    }
}
