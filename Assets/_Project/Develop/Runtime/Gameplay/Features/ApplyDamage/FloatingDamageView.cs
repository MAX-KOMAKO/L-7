using System;
using System.Globalization;
using TMPro;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage
{
    public class FloatingDamageView : MonoBehaviour
    {
        private const string DamagePrefix = "-";
        private const string DamageFormat = "0.##";

        [SerializeField] private TMP_Text _text;
        [SerializeField, Min(0.01f)] private float _duration = 0.8f;
        [SerializeField, Min(0)] private float _riseDistance = 0.7f;

        private Camera _camera;
        private Vector3 _startPosition;
        private Color _startColor;
        private float _elapsed;

        public void Initialize(float damage, Camera camera)
        {
            if (_text == null || camera == null || _duration <= 0)
            {
                Destroy(gameObject);
                throw new InvalidOperationException("Floating damage view is not configured.");
            }

            _camera = camera;
            _startPosition = transform.position;
            _startColor = _text.color;
            _text.text = DamagePrefix + damage.ToString(DamageFormat, CultureInfo.InvariantCulture);
        }

        private void Update()
        {
            if (_camera == null)
            {
                Destroy(gameObject);
                return;
            }

            _elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(_elapsed / _duration);
            transform.SetPositionAndRotation(_startPosition + _camera.transform.up * (_riseDistance * progress),
                _camera.transform.rotation);
            Color color = _startColor;
            color.a *= 1 - progress;
            _text.color = color;

            if (progress >= 1)
                Destroy(gameObject);
        }
    }
}
