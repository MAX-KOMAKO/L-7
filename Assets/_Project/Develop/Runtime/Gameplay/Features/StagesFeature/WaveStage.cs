using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Stages;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Gameplay.Features.PermanentUpgrades;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature
{
    public class WaveStage : IStage
    {
        private const float FullCircle = 2f * Mathf.PI;

        private readonly WaveStageConfig _config;
        private readonly LevelConfig _level;
        private readonly EnemiesFactory _enemiesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly BuildingHolderService _buildingHolder;
        private readonly FirstEnemiesDamageEffect _firstEnemiesDamage;
        private readonly ReactiveEvent _completed = new();
        private readonly Dictionary<Entity, IDisposable> _deathSubscriptions = new();

        private int _enemyCount;
        private int _spawned;
        private int _dead;
        private double _elapsedSinceSpawn;
        private bool _isActive;
        private bool _hasStarted;
        private bool _isDisposed;

        public WaveStage(WaveStageConfig config, LevelConfig level, EnemiesFactory enemiesFactory,
            EntitiesLifeContext entitiesLifeContext, BuildingHolderService buildingHolder, FirstEnemiesDamageEffect firstEnemiesDamage)
        {
            _config = config;
            _level = level;
            _enemiesFactory = enemiesFactory;
            _entitiesLifeContext = entitiesLifeContext;
            _buildingHolder = buildingHolder;
            _firstEnemiesDamage = firstEnemiesDamage;
        }

        public IReadOnlyEvent Completed => _completed;

        public void Start()
        {
            if (_hasStarted || _isDisposed)
            {
                throw new InvalidOperationException("A wave can only start once.");
            }

            _level.ValidateForWaves();

            if (IsBuildingAlive() == false)
            {
                throw new InvalidOperationException("A living building is required to start a wave.");
            }

            _enemyCount = _config.TotalEnemyCount;
            _hasStarted = true;
            _isActive = true;
            SpawnBatch();
        }

        public void Update(float deltaTime)
        {
            if (CanSpawnEnemy() == false)
            {
                return;
            }

            _elapsedSinceSpawn += deltaTime;

            while (CanSpawnEnemy() && _elapsedSinceSpawn >= _config.SpawnInterval)
            {
                _elapsedSinceSpawn -= _config.SpawnInterval;
                SpawnBatch();
            }
        }

        public void Cleanup()
        {
            _isActive = false;

            foreach (KeyValuePair<Entity, IDisposable> subscription in _deathSubscriptions)
            {
                subscription.Value.Dispose();
                _entitiesLifeContext.Release(subscription.Key);
            }

            _deathSubscriptions.Clear();
        }

        public void Dispose()
        {
            _isDisposed = true;
            Cleanup();
        }

        private bool IsBuildingAlive()
        {
            Entity building = _buildingHolder.Building;
            return building != null && building.IsInit && building.CanApplyDamage.Evaluate();
        }

        private bool CanSpawnEnemy() => _isActive && _spawned < _enemyCount && IsBuildingAlive();

        private void SpawnBatch()
        {
            int batchSize = Mathf.Min(_level.SpawnBatchSize, _enemyCount - _spawned);
            float startAngle = UnityEngine.Random.Range(0f, FullCircle);
            float angleStep = FullCircle / batchSize;

            for (int index = 0; index < batchSize && CanSpawnEnemy(); index++)
            {
                SpawnEnemy(startAngle + angleStep * index);
            }
        }

        private void SpawnEnemy(float angle)
        {
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * _config.SpawnDistance;
            Entity enemy = _enemiesFactory.Create(_buildingHolder.Building.Transform.position + offset, _config.GetEnemyConfig(_spawned));
            _spawned++;

            if (_isActive == false)
            {
                _entitiesLifeContext.Release(enemy);
                return;
            }

            _deathSubscriptions.Add(enemy, enemy.IsDead.Subscribe((_, isDead) =>
            {
                if (isDead)
                {
                    OnEnemyDied(enemy);
                }
            }));

            if (enemy.IsDead.Value)
            {
                OnEnemyDied(enemy);
                return;
            }

            if (_isActive)
                _firstEnemiesDamage.Apply(enemy, _spawned);
        }

        private void OnEnemyDied(Entity enemy)
        {
            if (_isActive == false || _deathSubscriptions.Remove(enemy, out IDisposable subscription) == false)
            {
                return;
            }

            subscription.Dispose();
            _dead++;

            if (_spawned == _enemyCount && _dead == _enemyCount)
            {
                _isActive = false;
                _completed.Invoke();
            }
        }
    }
}
