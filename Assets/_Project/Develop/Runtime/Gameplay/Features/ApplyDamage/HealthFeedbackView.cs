using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage
{
    public class HealthFeedbackView : EntityView
    {
        [SerializeField] private RectTransform _barRoot;
        [SerializeField] private Image _fillImage;
        [SerializeField] private FloatingDamageView _damagePrefab;
        [SerializeField, Min(0)] private float _barHeight = 0.5f;
        [SerializeField, Min(0)] private float _barBelowDistance = 0.8f;
        [SerializeField, Min(0)] private float _damageHeight = 1.6f;
        [SerializeField, Min(0)] private float _damageAboveDistance = 0.8f;

        private Transform _source;
        private Camera _camera;
        private IReadOnlyVariable<float> _currentHealth;
        private IReadOnlyVariable<float> _maxHealth;
        private IDisposable _healthSubscription;
        private IDisposable _maxHealthSubscription;

        protected override void OnEntityStartedWork(Entity entity)
        {
            if (_barRoot == null || _fillImage == null || _damagePrefab == null)
                throw new InvalidOperationException("Health feedback view references are missing.");

            _source = entity.Transform;
            _camera = Camera.main;
            _currentHealth = entity.CurrentHealth;
            _maxHealth = entity.MaxHealth;
            _healthSubscription = _currentHealth.Subscribe(OnHealthChanged);
            _maxHealthSubscription = _maxHealth.Subscribe(OnMaxHealthChanged);
            RenderHealth();
        }

        protected override void OnCleanup()
        {
            _healthSubscription?.Dispose();
            _maxHealthSubscription?.Dispose();
            _healthSubscription = null;
            _maxHealthSubscription = null;
            _currentHealth = null;
            _maxHealth = null;
            _source = null;
            _camera = null;

            if (_barRoot != null)
                _barRoot.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (_source == null || _camera == null)
                return;

            Vector3 below = Vector3.ProjectOnPlane(-_camera.transform.up, Vector3.up).normalized;
            _barRoot.SetPositionAndRotation(
                _source.position + Vector3.up * _barHeight + below * _barBelowDistance,
                _camera.transform.rotation);
        }

        private void OnHealthChanged(float oldValue, float newValue)
        {
            ApplyVisual(() =>
            {
                RenderHealth();

                float damage = oldValue - newValue;
                if (damage > 0 && _camera != null)
                {
                    FloatingDamageView damageView = CreateDamageView();
                    damageView.Initialize(damage, _camera);
                }
            });
        }

        private void OnMaxHealthChanged(float oldValue, float newValue) => ApplyVisual(RenderHealth);

        private FloatingDamageView CreateDamageView()
        {
            Vector3 above = Vector3.ProjectOnPlane(_camera.transform.up, Vector3.up).normalized;
            Vector3 position = _source.position + Vector3.up * _damageHeight + above * _damageAboveDistance;

            return Instantiate(_damagePrefab, position, _camera.transform.rotation);
        }

        private void RenderHealth()
        {
            float maximum = _maxHealth.Value;
            float current = _currentHealth.Value;
            _fillImage.fillAmount = maximum > 0 ? Mathf.Clamp01(current / maximum) : 0;
            _barRoot.gameObject.SetActive(current > 0);
        }
    }
}
