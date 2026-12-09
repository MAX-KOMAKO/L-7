using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Stages;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature
{
    public class WaveStage : IStage
    {
        private readonly WaveStageConfig _config;
        private readonly LevelConfig _level;
        private readonly EnemiesFactory _enemiesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly BuildingHolderService _buildingHolder;
        private readonly ReactiveEvent _completed = new();
        private readonly Dictionary<Entity, IDisposable> _deathSubscriptions = new();

        private int _spawned;
        private int _dead;
        private double _elapsedSinceSpawn;
        private bool _isActive;
        private bool _hasStarted;
        private bool _isDisposed;

        public WaveStage(WaveStageConfig config, LevelConfig level, EnemiesFactory enemiesFactory,
            EntitiesLifeContext entitiesLifeContext, BuildingHolderService buildingHolder)
        {
            _config = config;
            _level = level;
            _enemiesFactory = enemiesFactory;
            _entitiesLifeContext = entitiesLifeContext;
            _buildingHolder = buildingHolder;
        }

        public IReadOnlyEvent Completed => _completed;

        public void Start()
        {
            if (_hasStarted || _isDisposed)
            {
                throw new InvalidOperationException("A wave can only start once.");
            }

            _level.ValidateForWaves();
            _config.Validate(_level.FieldHalfExtents);

            if (_buildingHolder.Building == null || _buildingHolder.Building.IsInit == false
                || _buildingHolder.Building.CanApplyDamage.Evaluate() == false)
            {
                throw new InvalidOperationException("A living building is required to start a wave.");
            }

            _hasStarted = true;
            _isActive = true;
            SpawnEnemy();
        }

        public void Update(float deltaTime)
        {
            if (_isActive == false || _spawned == _config.EnemyCount)
            {
                return;
            }

            if (float.IsFinite(deltaTime) == false || deltaTime < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTime));
            }

            _elapsedSinceSpawn += deltaTime;

            while (_isActive && _spawned < _config.EnemyCount && _elapsedSinceSpawn >= _config.SpawnInterval)
            {
                _elapsedSinceSpawn -= _config.SpawnInterval;
                SpawnEnemy();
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

        private void SpawnEnemy()
        {
            float angle = UnityEngine.Random.Range(0f, 2f * Mathf.PI);
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * _config.SpawnDistance;
            Entity enemy = _enemiesFactory.Create(_buildingHolder.Building.Transform.position + offset, _config.EnemyConfig);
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
            }
        }

        private void OnEnemyDied(Entity enemy)
        {
            if (_isActive == false || _deathSubscriptions.Remove(enemy, out IDisposable subscription) == false)
            {
                return;
            }

            subscription.Dispose();
            _dead++;

            if (_spawned == _config.EnemyCount && _dead == _config.EnemyCount)
            {
                _isActive = false;
                _completed.Invoke();
            }
        }
    }
}
