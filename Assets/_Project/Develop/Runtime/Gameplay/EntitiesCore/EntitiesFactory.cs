using Assets._Project.Develop.Runtime.Configs.Gameplay.Building;
using Assets._Project.Develop.Runtime.Gameplay.Common;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Mines;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Puddles;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.Turrets;
using Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Attack;
using Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Shoot;
using Assets._Project.Develop.Runtime.Gameplay.Features.ContactTakeDamage;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Kamikaze;
using Assets._Project.Develop.Runtime.Gameplay.Features.LifeCycle;
using Assets._Project.Develop.Runtime.Gameplay.Features.Mines;
using Assets._Project.Develop.Runtime.Gameplay.Features.Puddles;
using Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Sensors;
using Assets._Project.Develop.Runtime.Gameplay.Features.StatsFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagment;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore
{
    public class EntitiesFactory
    {
        private const string BuildingPrefabPath = "Entities/CentralBuilding";
        private const string HeroPrefabPath = "Entities/Hero";
        private const string GhostPrefabPath = "Entities/Ghost";
        private const string ProjectilePrefabPath = "Entities/Projectile";
        private const string ContactTriggerPrefabPath = "Entities/ContactTrigger";
        private const int ProjectileContactCapacity = 64;
        private const float ProjectileRotationSpeed = 9999;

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
            Dictionary<StatTypes, float> baseStats = new() { { StatTypes.Damage, explosionConfig.Damage } };
            Entity building = CreateEmpty()
                .AddBaseStats(baseStats)
                .AddModifiedStats(new ReactiveVariable<Dictionary<StatTypes, float>>(new Dictionary<StatTypes, float>(baseStats)))
                .AddStatsEffects(new StatsEffectsList())

                .AddIsBuilding()
                .AddTeam(new ReactiveVariable<Teams>(Teams.MainHero))

                .AddCurrentHealth(new ReactiveVariable<float>(health))
                .AddMaxHealth(new ReactiveVariable<float>(health))

                .AddIsDead()

                .AddTakeDamageRequest()
                .AddTakeDamageEvent()

                .AddAreaDamage(new ReactiveVariable<float>(baseStats[StatTypes.Damage]))
                .AddAreaDamageRadius(new ReactiveVariable<float>(explosionConfig.Radius))
                .AddAreaDamageMask(Layers.CharactersMask)
                .AddAreaDamageRequest()
                .AddAreaDamagePerformed(new ReactiveEvent<Vector3>());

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
                .AddSystem(new StatEffectsApplierSystem())
                .AddSystem(new AreaDamageStatSynchronizerSystem())
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(areaDamageSystem);
        }

        public Entity CreateHero(Vector3 position, HeroConfig config)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, HeroPrefabPath);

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

        public Entity CreateKamikaze(Vector3 position, KamikazeConfig config)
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

            MonoEntity prefab = _monoEntitiesFactory.LoadPrefab(config.PrefabPath);

            if (prefab.gameObject.activeSelf == false || prefab.TryGetComponent(out Rigidbody _) == false
                || prefab.TryGetComponent(out TransformEntityRegistrator _) == false
                || prefab.TryGetComponent(out RigidbodyEntityRegistrator _) == false
                || prefab.TryGetComponent(out DisableCollidersOnDeathRegistrator _) == false)
            {
                throw new ArgumentException("Kamikaze prefab is missing required Rigidbody or ECS registrators.", nameof(config));
            }

            Entity enemy = CreateEmpty()
                .AddIsKamikaze()
                .AddTeam(new ReactiveVariable<Teams>(Teams.Enemies))

                .AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(config.MoveSpeed))
                .AddIsMoving()

                .AddRotationDirection()
                .AddRotationSpeed(new ReactiveVariable<float>(config.RotationSpeed))
                .AddCurrentTarget()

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
                .AddSystem(new SelfExplosionSystem(_entitiesLifeContext))
                .AddSystem(new DeathProcessTimerSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new DisableCollidersOnDeathSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));
        }

        public Entity CreateShooter(Vector3 position, ShooterConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            if (IsFiniteVector(position) == false)
                throw new ArgumentOutOfRangeException(nameof(position));

            if (config.HasValidSettings() == false)
                throw new ArgumentException("Invalid shooter settings.", nameof(config));

            ProjectileConfig projectileConfig = _container.Resolve<ConfigsProviderService>().GetConfig<ProjectileConfig>();

            if (projectileConfig == null || projectileConfig.HasValidSettings() == false)
                throw new InvalidOperationException("Shooter requires a valid projectile config.");

            MonoEntity prefab = LoadShooterPrefab(config);

            Entity enemy = CreateEmpty()
                .AddTeam(new ReactiveVariable<Teams>(Teams.Enemies))

                .AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(config.MoveSpeed))
                .AddIsMoving()

                .AddRotationDirection()
                .AddRotationSpeed(new ReactiveVariable<float>(config.RotationSpeed))
                .AddCurrentTarget()

                .AddCurrentHealth(new ReactiveVariable<float>(config.MaxHealth))
                .AddMaxHealth(new ReactiveVariable<float>(config.MaxHealth))

                .AddIsDead()
                .AddInDeathProcess()
                .AddDeathProcessInitialTime(new ReactiveVariable<float>(config.DeathProcessTime))
                .AddDeathProcessCurrentTime()

                .AddTakeDamageRequest()
                .AddTakeDamageEvent();

            AddRangedAttackComponents(enemy, config.AttackDistance, config.AttackProcessTime,
                config.AttackDelayTime, config.InstantAttackDamage, config.AttackCooldown);

            Func<Entity, bool> targetFilter = EnemyAttackTarget.IsAllowedType;
            TargetedAttackCondition attackCondition = new TargetedAttackCondition(enemy, _entitiesLifeContext,
                targetFilter, config.AimTolerance);

            ICompositeCondition canAct = new CompositeCondition()
                .Add(new FuncCondition(() => enemy.CurrentHealth.Value > 0 && enemy.IsDead.Value == false));
            ICompositeCondition canStartAttack = new CompositeCondition()
                .Add(new FuncCondition(() => enemy.InAttackProcess.Value == false))
                .Add(new FuncCondition(() => enemy.InAttackCooldown.Value == false))
                .Add(new FuncCondition(() => enemy.MoveDirection.Value == Vector3.zero))
                .Add(attackCondition);
            ICompositeCondition mustCancelAttack = new CompositeCondition()
                .Add(new FuncCondition(() => enemy.AttackProcessCurrentTime.Value < enemy.AttackDelayTime.Value
                    && attackCondition.Evaluate() == false));
            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => enemy.CurrentHealth.Value <= 0));
            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => enemy.IsDead.Value))
                .Add(new FuncCondition(() => enemy.InDeathProcess.Value == false));

            enemy
                .AddCanMove(canAct)
                .AddCanRotate(canAct)
                .AddCanApplyDamage(canAct)
                .AddCanStartAttack(canStartAttack)
                .AddMustCancelAttack(mustCancelAttack)
                .AddMustDie(mustDie)
                .AddMustSelfRelease(mustSelfRelease);

            _monoEntitiesFactory.Create(enemy, position, prefab);

            enemy.AddSystem(new RigidbodyMovementSystem());
            return AddRangedCombatSystems(enemy, projectileConfig, targetFilter, attackCondition);
        }

        public Entity CreateTurret(Vector3 position, TurretConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            if (config.HasValidSettings() == false)
                throw new ArgumentException("Invalid turret settings.", nameof(config));

            return CreateTurretFromValidatedConfig(position, config);
        }

        internal Entity CreateTurretFromValidatedConfig(Vector3 position, TurretConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            ProjectileConfig projectileConfig = _container.Resolve<ConfigsProviderService>().GetConfig<ProjectileConfig>();

            if (projectileConfig == null || projectileConfig.HasValidSettings() == false)
                throw new InvalidOperationException("Turret requires a valid projectile config.");

            BrainsFactory brainsFactory = _container.Resolve<BrainsFactory>();
            MonoEntity prefab = LoadTurretPrefab(config);

            Entity turret = CreateEmpty()
                .AddTeam(new ReactiveVariable<Teams>(Teams.MainHero))
                .AddIsTurret()

                .AddRotationDirection()
                .AddRotationSpeed(new ReactiveVariable<float>(config.RotationSpeed))
                .AddCurrentTarget()

                .AddCurrentHealth(new ReactiveVariable<float>(config.MaxHealth))
                .AddMaxHealth(new ReactiveVariable<float>(config.MaxHealth))

                .AddIsDead()
                .AddInDeathProcess()
                .AddDeathProcessInitialTime(new ReactiveVariable<float>(config.DeathProcessTime))
                .AddDeathProcessCurrentTime()

                .AddTakeDamageRequest()
                .AddTakeDamageEvent();

            AddRangedAttackComponents(turret, config.AttackDistance, config.AttackProcessTime,
                config.AttackDelayTime, config.InstantAttackDamage, config.AttackCooldown);

            Func<Entity, bool> targetFilter = IsEnemyTarget;
            TargetedAttackCondition attackCondition = new TargetedAttackCondition(turret, _entitiesLifeContext,
                targetFilter, config.AimTolerance);

            ICompositeCondition canAct = new CompositeCondition()
                .Add(new FuncCondition(() => turret.CurrentHealth.Value > 0 && turret.IsDead.Value == false));
            ICompositeCondition canStartAttack = new CompositeCondition()
                .Add(new FuncCondition(() => turret.InAttackProcess.Value == false))
                .Add(new FuncCondition(() => turret.InAttackCooldown.Value == false))
                .Add(attackCondition);
            ICompositeCondition mustCancelAttack = new CompositeCondition()
                .Add(new FuncCondition(() => turret.AttackProcessCurrentTime.Value < turret.AttackDelayTime.Value
                    && attackCondition.Evaluate() == false));
            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => turret.CurrentHealth.Value <= 0));
            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => turret.IsDead.Value))
                .Add(new FuncCondition(() => turret.InDeathProcess.Value == false));

            turret
                .AddCanRotate(canAct)
                .AddCanApplyDamage(canAct)
                .AddCanStartAttack(canStartAttack)
                .AddMustCancelAttack(mustCancelAttack)
                .AddMustDie(mustDie)
                .AddMustSelfRelease(mustSelfRelease);

            AddRangedCombatSystems(turret, projectileConfig, targetFilter, attackCondition);

            _monoEntitiesFactory.Create(turret, position, prefab);
            RegisterTurret(turret, brainsFactory, targetFilter);
            return turret;
        }

        public Entity CreateGhost(Vector3 position, GhostConfig config)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, GhostPrefabPath);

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

            _monoEntitiesFactory.Create(entity, position, ProjectilePrefabPath);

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

        public Entity CreateExplosiveProjectile(
            Vector3 position, Vector3 direction, float damage, Entity owner,
            ProjectileConfig config, Func<Entity, bool> targetFilter)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            if (targetFilter == null)
                throw new ArgumentNullException(nameof(targetFilter));

            if (config.HasValidSettings() == false)
                throw new ArgumentException("Projectile configuration requires a prefab path and positive finite parameters.", nameof(config));

            return CreateExplosiveProjectileFromValidatedConfig(position, direction, damage, owner, config, targetFilter);
        }

        internal Entity CreateExplosiveProjectileFromValidatedConfig(
            Vector3 position, Vector3 direction, float damage, Entity owner,
            ProjectileConfig config, Func<Entity, bool> targetFilter)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            if (targetFilter == null)
                throw new ArgumentNullException(nameof(targetFilter));

            if (IsFiniteVector(position) == false)
                throw new ArgumentOutOfRangeException(nameof(position));

            if (IsFiniteVector(direction) == false || direction.normalized == Vector3.zero)
                throw new ArgumentOutOfRangeException(nameof(direction));

            if (float.IsFinite(damage) == false || damage < 0)
                throw new ArgumentOutOfRangeException(nameof(damage));

            if (EntitiesHelper.IsRegistered(owner, _entitiesLifeContext) == false
                || owner.TryGetTeam(out var ownerTeam) == false || ownerTeam == null)
                throw new ArgumentException("Projectile owner must be registered and have a team.", nameof(owner));

            Teams team = ownerTeam.Value;

            if (team != Teams.MainHero && team != Teams.Enemies)
                throw new ArgumentException("Invalid projectile owner team.", nameof(owner));

            if ((owner.TryGetIsDead(out var ownerIsDead) && (ownerIsDead == null || ownerIsDead.Value))
                || (owner.TryGetCurrentHealth(out var ownerHealth) && (ownerHealth == null || (ownerHealth.Value > 0) == false)))
                throw new InvalidOperationException("Inactive owner cannot create a projectile.");

            LayerMask contactMask = Layers.CharactersMask | Layers.EnviromentMask;
            LayerMask damageMask = team == Teams.Enemies ? contactMask : Layers.CharactersMask;
            MonoEntity prefab = _monoEntitiesFactory.LoadPrefab(config.PrefabPath);

            ValidateExplosiveProjectilePrefab(prefab, contactMask);

            AreaTargetsFinder targetsFinder = _container.Resolve<AreaTargetsFinder>();
            ReactiveVariable<float> remainingTime = new(config.Lifetime);
            Vector3 normalizedDirection = direction.normalized;

            Entity projectile = CreateEmpty()
                .AddTeam(new ReactiveVariable<Teams>(team))

                .AddMoveDirection(new ReactiveVariable<Vector3>(normalizedDirection))
                .AddMoveSpeed(new ReactiveVariable<float>(config.MoveSpeed))
                .AddIsMoving()

                .AddRotationDirection(new ReactiveVariable<Vector3>(normalizedDirection))
                .AddRotationSpeed(new ReactiveVariable<float>(ProjectileRotationSpeed))

                .AddIsDead()
                .AddIsDetonated()

                .AddContactsDetectingMask(contactMask)
                .AddContactCollidersBuffer(new Buffer<Collider>(ProjectileContactCapacity))
                .AddDeathMask(Layers.EnviromentMask)

                .AddAreaDamage(new ReactiveVariable<float>(damage))
                .AddAreaDamageRadius(new ReactiveVariable<float>(config.DamageRadius))
                .AddAreaDamageMask(damageMask)
                .AddAreaDamageRequest()
                .AddAreaDamagePerformed(new ReactiveEvent<Vector3>())

                .AddProjectileLifetimeRemaining(remainingTime)
                .AddIsWaveScoped();

            projectile
                .AddCanMove(new CompositeCondition().Add(new FuncCondition(() => projectile.IsDead.Value == false)))
                .AddCanRotate(new CompositeCondition().Add(new FuncCondition(() => projectile.IsDead.Value == false)))
                .AddMustDie(new CompositeCondition(LogicOperations.Or)
                    .Add(new FuncCondition(() => projectile.IsDetonated.Value))
                    .Add(new FuncCondition(() => remainingTime.Value <= 0)))
                .AddMustSelfRelease(new CompositeCondition().Add(new FuncCondition(() => projectile.IsDead.Value)));

            projectile
                .AddSystem(new ProjectileLifetimeSystem())
                .AddSystem(new BodyContactsDetectingSystem())
                .AddSystem(new ProjectileDetonationSystem(_collidersRegistryService, targetsFinder, targetFilter))
                .AddSystem(new AreaDamageSystem(targetsFinder, targetFilter))
                .AddSystem(new DeathSystem())
                .AddSystem(new DisableCollidersOnDeathSystem())
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));

            _monoEntitiesFactory.Create(projectile, position, prefab);

            try
            {
                _entitiesLifeContext.Add(projectile);
            }
            catch
            {
                if (projectile.IsInit)
                {
                    try
                    {
                        projectile.IsDead.Value = true;
                    }
                    finally
                    {
                        _entitiesLifeContext.Release(projectile);
                    }
                }

                throw;
            }

            return projectile;
        }

        public Entity CreateContactTrigger(Vector3 position)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, ContactTriggerPrefabPath);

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
            => CreateMineFromValidatedPrefab(position, config, LoadMinePrefab(config));

        internal Entity CreateMineFromValidatedPrefab(Vector3 position, MineConfig config, MonoEntity prefab)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab));

            AreaTargetsFinder targetsFinder = _container.Resolve<AreaTargetsFinder>();

            Entity mine = CreateEmpty()
                .AddTeam(new ReactiveVariable<Teams>(Teams.MainHero))

                .AddMineTriggerRadius(new ReactiveVariable<float>(config.TriggerRadius))

                .AddAreaDamage(new ReactiveVariable<float>(config.Damage))
                .AddAreaDamageRadius(new ReactiveVariable<float>(config.DamageRadius))
                .AddAreaDamageMask(Layers.CharactersMask)
                .AddAreaDamageRequest()
                .AddAreaDamagePerformed(new ReactiveEvent<Vector3>())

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

            try
            {
                _entitiesLifeContext.Add(mine);
            }
            catch
            {
                if (mine.IsInit)
                {
                    try
                    {
                        mine.IsDead.Value = true;
                    }
                    finally
                    {
                        _entitiesLifeContext.Release(mine);
                    }
                }

                throw;
            }

            return mine;
        }

        public Entity CreatePuddle(Vector3 position, PuddleConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            if (config.HasValidSettings() == false)
                throw new ArgumentException("Invalid puddle settings.", nameof(config));

            MonoEntity prefab = LoadPuddlePrefab(config);
            AreaTargetsFinder targetsFinder = _container.Resolve<AreaTargetsFinder>();
            ReactiveVariable<bool> isActive = new(false);

            Entity puddle = CreateEmpty()
                .AddTeam(new ReactiveVariable<Teams>(Teams.MainHero))

                .AddAreaDamage(new ReactiveVariable<float>(config.Damage))
                .AddAreaDamageRadius(new ReactiveVariable<float>(config.DamageRadius))
                .AddAreaDamageMask(Layers.CharactersMask)

                .AddIsPuddleActive(isActive)
                .AddPuddleDamageInterval(new ReactiveVariable<float>(config.DamageInterval))

                .AddIsWaveScoped()

                .AddSystem(new PuddleDamageSystem(targetsFinder));

            _monoEntitiesFactory.Create(puddle, position, prefab);

            try
            {
                _entitiesLifeContext.Add(puddle);
            }
            catch
            {
                if (puddle.IsInit)
                {
                    try
                    {
                        isActive.Value = false;
                    }
                    finally
                    {
                        _entitiesLifeContext.Release(puddle);
                    }
                }

                throw;
            }

            return puddle;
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

        private void AddRangedAttackComponents(Entity entity, float attackDistance, float attackProcessTime,
            float attackDelayTime, float damage, float attackCooldown)
        {
            entity
                .AddAttackDistance(new ReactiveVariable<float>(attackDistance))

                .AddAttackProcessInitialTime(new ReactiveVariable<float>(attackProcessTime))
                .AddAttackProcessCurrentTime()
                .AddInAttackProcess()
                .AddStartAttackRequest()
                .AddStartAttackEvent()
                .AddEndAttackEvent()

                .AddAttackDelayTime(new ReactiveVariable<float>(attackDelayTime))
                .AddAttackDelayEndEvent()

                .AddInstantAttackDamage(new ReactiveVariable<float>(damage))
                .AddAttackCanceledEvent()

                .AddAttackCooldownInitialTime(new ReactiveVariable<float>(attackCooldown))
                .AddAttackCooldownCurrentTime()
                .AddInAttackCooldown();
        }

        private Entity AddRangedCombatSystems(Entity entity, ProjectileConfig projectileConfig,
            Func<Entity, bool> targetFilter, TargetedAttackCondition attackCondition)
        {
            return entity
                .AddSystem(new RigidbodyRotationSystem())
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new AttackCancelSystem())
                .AddSystem(new AttackCooldownTimerSystem())
                .AddSystem(new StartAttackSystem())
                .AddSystem(new AttackProcessTimerSystem())
                .AddSystem(new AttackDelayEndTriggerSystem())
                .AddSystem(new TargetedShootSystem(this, projectileConfig, targetFilter, attackCondition))
                .AddSystem(new EndAttackSystem())
                .AddSystem(new DeathProcessTimerSystem())
                .AddSystem(new DeathSystem())
                .AddSystem(new DisableCollidersOnDeathSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));
        }

        private MonoEntity LoadShooterPrefab(ShooterConfig config)
        {
            MonoEntity prefab = _monoEntitiesFactory.LoadPrefab(config.PrefabPath);

            if (prefab.gameObject.activeSelf == false || prefab.TryGetComponent(out Rigidbody rigidbody) == false
                || rigidbody.isKinematic || rigidbody.useGravity
                || prefab.TryGetComponent(out TransformEntityRegistrator _) == false
                || prefab.TryGetComponent(out RigidbodyEntityRegistrator _) == false
                || prefab.TryGetComponent(out DisableCollidersOnDeathRegistrator _) == false
                || prefab.GetComponentInChildren<ShootPointEntityRegistrator>() == null)
                throw new ArgumentException("Shooter prefab is missing required physics or ECS registrators.", nameof(config));

            return prefab;
        }

        private MonoEntity LoadTurretPrefab(TurretConfig config)
        {
            MonoEntity prefab = _monoEntitiesFactory.LoadPrefab(config.PrefabPath);

            if (prefab.gameObject.activeSelf == false || prefab.TryGetComponent(out Rigidbody rigidbody) == false
                || rigidbody.isKinematic == false || rigidbody.useGravity
                || prefab.TryGetComponent(out TransformEntityRegistrator _) == false
                || prefab.TryGetComponent(out RigidbodyEntityRegistrator _) == false
                || prefab.TryGetComponent(out DisableCollidersOnDeathRegistrator _) == false
                || prefab.GetComponentInChildren<ShootPointEntityRegistrator>() == null)
                throw new ArgumentException("Turret prefab requires a kinematic Rigidbody without gravity and ECS registrators.", nameof(config));

            ValidateTurretColliders(prefab);

            return prefab;
        }

        private MonoEntity LoadPuddlePrefab(PuddleConfig config)
        {
            MonoEntity prefab = _monoEntitiesFactory.LoadPrefab(config.PrefabPath);

            if (prefab.gameObject.activeSelf == false || prefab.TryGetComponent(out TransformEntityRegistrator _) == false
                || prefab.GetComponentInChildren<Rigidbody>(true) != null || prefab.GetComponentInChildren<Collider>(true) != null)
                throw new ArgumentException("Puddle prefab requires a Transform registrator and no physics components.", nameof(config));

            return prefab;
        }

        private void RegisterTurret(Entity turret, BrainsFactory brainsFactory, Func<Entity, bool> targetFilter)
        {
            try
            {
                _entitiesLifeContext.Add(turret);
                brainsFactory.CreateTurretBrain(turret, targetFilter);
            }
            catch
            {
                if (turret.IsInit)
                {
                    try
                    {
                        turret.CurrentHealth.Value = 0;
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);
                    }
                    finally
                    {
                        _entitiesLifeContext.Release(turret);
                    }
                }

                throw;
            }
        }

        private static bool IsEnemyTarget(Entity target)
            => target.TryGetTeam(out var team) && team != null && team.Value == Teams.Enemies;

        private static void ValidateTurretColliders(MonoEntity prefab)
        {
            Collider[] colliders = prefab.GetComponentsInChildren<Collider>();
            foreach (Collider collider in colliders)
            {
                if (collider.enabled && collider.isTrigger == false && collider.gameObject.layer == Layers.Characters)
                    return;
            }

            throw new ArgumentException("Turret requires an enabled non-trigger collider on Characters layer.", nameof(prefab));
        }

        private static void ValidateExplosiveProjectilePrefab(MonoEntity prefab, LayerMask contactMask)
        {
            if (prefab.gameObject.activeSelf == false || prefab.TryGetComponent(out Rigidbody rigidbody) == false
                || rigidbody.isKinematic || rigidbody.useGravity
                || prefab.TryGetComponent(out RigidbodyEntityRegistrator _) == false
                || prefab.TryGetComponent(out TransformEntityRegistrator _) == false
                || prefab.GetComponentInChildren<BodyColliderRegistrator>() == null
                || prefab.GetComponentInChildren<DisableCollidersOnDeathRegistrator>() == null)
                throw new ArgumentException("Explosive projectile prefab requires active physics registrators and a dynamic Rigidbody without gravity.", nameof(prefab));

            foreach (Collider collider in prefab.GetComponentsInChildren<Collider>())
            {
                if ((contactMask.value & (1 << collider.gameObject.layer)) != 0)
                    throw new ArgumentException("Projectile colliders must be outside the contact detection mask.", nameof(prefab));
            }
        }

        private static bool IsFiniteVector(Vector3 value)
            => float.IsFinite(value.x) && float.IsFinite(value.y) && float.IsFinite(value.z);

        private static bool IsPositiveFinite(float value) => float.IsFinite(value) && value > 0;

        private Entity CreateEmpty() => new Entity();
    }
}
