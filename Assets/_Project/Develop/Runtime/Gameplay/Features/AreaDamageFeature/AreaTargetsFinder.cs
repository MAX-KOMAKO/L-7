using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using Assets._Project.Develop.Runtime.Utilities;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AreaDamageFeature
{
    public class AreaTargetsFinder
    {
        private const int InitialCapacity = 64;
        private const int MaximumCapacity = 4096;

        private readonly CollidersRegistryService _collidersRegistry;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly Buffer<Collider> _colliders = new(InitialCapacity);
        private readonly HashSet<Entity> _seenTargets = new();

        public AreaTargetsFinder(CollidersRegistryService collidersRegistry, EntitiesLifeContext entitiesLifeContext)
        {
            _collidersRegistry = collidersRegistry ?? throw new ArgumentNullException(nameof(collidersRegistry));
            _entitiesLifeContext = entitiesLifeContext ?? throw new ArgumentNullException(nameof(entitiesLifeContext));
        }

        public void FindTargets(Entity source, Vector3 center, float radius, LayerMask mask, List<Entity> results)
        {
            if (results == null)
            {
                throw new ArgumentNullException(nameof(results));
            }

            results.Clear();

            if (TryGetSourceTeam(source, out Teams sourceTeam) == false)
            {
                throw new ArgumentException("Source must be initialized, registered and have a team.", nameof(source));
            }

            if (float.IsFinite(center.x) == false || float.IsFinite(center.y) == false || float.IsFinite(center.z) == false)
            {
                throw new ArgumentOutOfRangeException(nameof(center), "Center coordinates must be finite.");
            }

            if (float.IsFinite(radius) == false || radius <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(radius), "Radius must be finite and positive.");
            }

            try
            {
                CollectColliders(center, radius, mask);

                for (int index = 0; index < _colliders.Count; index++)
                {
                    Entity target = _collidersRegistry.GetBy(_colliders.Items[index]);

                    if (target != null && _seenTargets.Add(target) && IsValidTarget(source, sourceTeam, target))
                    {
                        results.Add(target);
                    }
                }
            }
            finally
            {
                Array.Clear(_colliders.Items, 0, _colliders.Count);
                _colliders.Count = 0;
                _seenTargets.Clear();
            }
        }

        public bool IsValidTarget(Entity source, Entity target)
            => TryGetSourceTeam(source, out Teams sourceTeam) && IsValidTarget(source, sourceTeam, target);

        private void CollectColliders(Vector3 center, float radius, LayerMask mask)
        {
            while (true)
            {
                _colliders.Count = Physics.OverlapSphereNonAlloc(
                    center, radius, _colliders.Items, mask, QueryTriggerInteraction.Ignore);

                if (_colliders.Count < _colliders.Items.Length)
                {
                    return;
                }

                if (_colliders.Items.Length == MaximumCapacity)
                {
                    throw new InvalidOperationException($"Area target search reached its collider limit ({MaximumCapacity}).");
                }

                _colliders.Items = new Collider[Math.Min(_colliders.Items.Length * 2, MaximumCapacity)];
                _colliders.Count = 0;
            }
        }

        private bool TryGetSourceTeam(Entity source, out Teams team)
        {
            team = default;

            if (IsRegistered(source) == false || source.TryGetTeam(out ReactiveVariable<Teams> sourceTeam) == false
                || sourceTeam == null)
            {
                return false;
            }

            team = sourceTeam.Value;
            return true;
        }

        private bool IsValidTarget(Entity source, Teams sourceTeam, Entity target)
            => target != source
                && sourceTeam != Teams.Enemies
                && IsRegistered(target)
                && target.TryGetTeam(out ReactiveVariable<Teams> targetTeam)
                && targetTeam != null && targetTeam.Value == Teams.Enemies
                && target.TryGetTakeDamageRequest(out ReactiveEvent<float> request) && request != null
                && target.TryGetCanApplyDamage(out var permission) && permission != null
                && permission.Evaluate();

        private bool IsRegistered(Entity entity)
        {
            if (entity == null || entity.IsInit == false)
            {
                return false;
            }

            IReadOnlyList<Entity> entities = _entitiesLifeContext.Entities;

            for (int index = 0; index < entities.Count; index++)
            {
                if (entities[index] == entity)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
