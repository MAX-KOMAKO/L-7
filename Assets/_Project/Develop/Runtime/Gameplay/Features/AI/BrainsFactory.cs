using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI.States;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Kamikaze;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies.Shooter;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Attack;
using Assets._Project.Develop.Runtime.Gameplay.Features.Turrets;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.Timer;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI
{
    public class BrainsFactory
    {
        private const float RandomDirectionInterval = 0.5f;
        private const float RandomMovementDuration = 2f;
        private const float RandomIdleDuration = 3f;
        private const float AttackAngleThreshold = 3f;

        private readonly TimerServiceFactory _timerServiceFactory;
        private readonly AIBrainsContext _brainsContext;
        private readonly IInputService _inputService;
        private readonly EntitiesLifeContext _entitiesLifeContext;

        public BrainsFactory(DIContainer container)
        {
            _timerServiceFactory = container.Resolve<TimerServiceFactory>();
            _brainsContext = container.Resolve<AIBrainsContext>();
            _inputService = container.Resolve<IInputService>();
            _entitiesLifeContext = container.Resolve<EntitiesLifeContext>();
        }

        public StateMachineBrain CreateMainHeroBrain(Entity entity, ITargetSelector targetSelector)
        {
            AIStateMachine combatState = CreateAutoAttackStateMachine(entity);

            PlayerInputMovementState movementState = new PlayerInputMovementState(entity, _inputService);

            ReactiveVariable<Entity> currentTarget = entity.CurrentTarget;

            ICompositeCondition fromMovementToCombatStateCondition = new CompositeCondition()
                .Add(new FuncCondition(() => currentTarget.Value != null))
                .Add(new FuncCondition(() => _inputService.Direction == Vector3.zero));

            ICompositeCondition fromCombatToMovementStateCondition = new CompositeCondition(LogicOperations.Or)
                .Add(new FuncCondition(() => currentTarget.Value == null))
                .Add(new FuncCondition(() => _inputService.Direction != Vector3.zero));

            AIStateMachine behaviour = new AIStateMachine();

            behaviour.AddState(movementState);
            behaviour.AddState(combatState);

            behaviour.AddTransition(movementState, combatState, fromMovementToCombatStateCondition);
            behaviour.AddTransition(combatState, movementState, fromCombatToMovementStateCondition);

            FindTargetState findTargetState = new FindTargetState(targetSelector, _entitiesLifeContext, entity);
            AIParallelState parallelState = new AIParallelState(findTargetState, behaviour);

            AIStateMachine rootStateMachine = new AIStateMachine();
            rootStateMachine.AddState(parallelState);

            StateMachineBrain brain = new StateMachineBrain(rootStateMachine);
            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        public StateMachineBrain CreateGhostBrain(Entity entity)
        {
            AIStateMachine stateMachine = CreateRandomMovementStateMachine(entity);
            StateMachineBrain brain = new StateMachineBrain(stateMachine);

            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        public IBrain CreateKamikazeBrain(Entity entity)
        {
            if (entity == null || entity.IsInit == false || _entitiesLifeContext.Entities.Contains(entity) == false)
            {
                throw new ArgumentException("Kamikaze must be initialized and registered before its brain is enabled.", nameof(entity));
            }

            ITargetSelector targetSelector = new NearestDamageableTargetSelector(
                entity, _entitiesLifeContext, EnemyAttackTarget.IsAllowedType);
            KamikazeBrain brain = new KamikazeBrain(entity, targetSelector, _entitiesLifeContext);
            _brainsContext.SetFor(entity, brain);
            return brain;
        }

        public IBrain CreateShooterBrain(Entity entity)
        {
            if (EntitiesHelper.IsRegistered(entity, _entitiesLifeContext) == false)
                throw new ArgumentException("Shooter must be initialized and registered before its brain is enabled.", nameof(entity));

            ITargetSelector targetSelector = new NearestDamageableTargetSelector(
                entity, _entitiesLifeContext, EnemyAttackTarget.IsAllowedType);
            ShooterBrain brain = new ShooterBrain(entity, targetSelector, _entitiesLifeContext);
            _brainsContext.SetFor(entity, brain);
            return brain;
        }

        public IBrain CreateTurretBrain(Entity entity, Func<Entity, bool> targetFilter)
        {
            if (EntitiesHelper.IsRegistered(entity, _entitiesLifeContext) == false || entity.HasComponent<IsTurret>() == false)
                throw new ArgumentException("Turret must be initialized and registered before its brain is enabled.", nameof(entity));

            if (targetFilter == null)
                throw new ArgumentNullException(nameof(targetFilter));

            IReadOnlyVariable<float> attackDistance = entity.AttackDistance;
            ITargetSelector targetSelector = new NearestDamageableTargetSelector(entity, _entitiesLifeContext,
                target => targetFilter.Invoke(target)
                    && EntitiesHelper.TryGetHorizontalOffset(entity, target, out Vector3 offset)
                    && offset != Vector3.zero && offset.sqrMagnitude <= attackDistance.Value * attackDistance.Value);

            TurretBrain brain = new TurretBrain(entity, targetSelector, _entitiesLifeContext);
            _brainsContext.SetFor(entity, brain);
            return brain;
        }

        private AIStateMachine CreateRandomMovementStateMachine(Entity entity)
        {
            List<IDisposable> disposables = new List<IDisposable>();

            RandomMovementState randomMovementState = new RandomMovementState(entity, RandomDirectionInterval);

            EmptyState emptyState = new EmptyState();

            TimerService movementTimer = _timerServiceFactory.Create(RandomMovementDuration);
            disposables.Add(movementTimer);
            disposables.Add(randomMovementState.Entered.Subscribe(movementTimer.Restart));

            TimerService idleTimer = _timerServiceFactory.Create(RandomIdleDuration);
            disposables.Add(idleTimer);
            disposables.Add(emptyState.Entered.Subscribe(idleTimer.Restart));

            FuncCondition movementTimerEndedCondition = new FuncCondition(() => movementTimer.IsOver);
            FuncCondition idleTimerEndedCondition = new FuncCondition(() => idleTimer.IsOver);

            AIStateMachine stateMachine = new AIStateMachine(disposables);

            stateMachine.AddState(randomMovementState);
            stateMachine.AddState(emptyState);

            stateMachine.AddTransition(randomMovementState, emptyState, movementTimerEndedCondition);
            stateMachine.AddTransition(emptyState, randomMovementState, idleTimerEndedCondition);

            return stateMachine;
        }

        private AIStateMachine CreateAutoAttackStateMachine(Entity entity)
        {
            RotateToTargetState rotateToTargetState = new RotateToTargetState(entity);

            AttackTriggerState attackTriggerState = new AttackTriggerState(entity);

            ICondition canAttack = entity.CanStartAttack;
            Transform transform = entity.Transform;
            ReactiveVariable<Entity> currentTarget = entity.CurrentTarget;

            ICompositeCondition fromRotateToAttackCondition = new CompositeCondition()
                .Add(canAttack)
                .Add(new FuncCondition(() =>
                {
                    Entity target = currentTarget.Value;

                    if (target == null)
                        return false;

                    float angleToTarget = Quaternion.Angle(transform.rotation, Quaternion.LookRotation(target.Transform.position - transform.position));
                    return angleToTarget < AttackAngleThreshold;
                }));

            ReactiveVariable<bool> inAttackProcess = entity.InAttackProcess;

            ICondition fromAttackToRotateStateCondition = new FuncCondition(() => inAttackProcess.Value == false);

            AIStateMachine stateMachine = new AIStateMachine();

            stateMachine.AddState(rotateToTargetState);
            stateMachine.AddState(attackTriggerState);

            stateMachine.AddTransition(rotateToTargetState, attackTriggerState, fromRotateToAttackCondition);
            stateMachine.AddTransition(attackTriggerState, rotateToTargetState, fromAttackToRotateStateCondition);

            return stateMachine;
        }
    }
}
