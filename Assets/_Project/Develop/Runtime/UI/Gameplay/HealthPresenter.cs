using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class HealthPresenter : IPresenter
    {
        private readonly L7GameplayHudView _view;
        private readonly Entity _building;

        private IDisposable _currentSubscription;
        private IDisposable _maximumSubscription;

        public HealthPresenter(L7GameplayHudView view, Entity building)
        {
            _view = view;
            _building = building;
        }

        public void Initialize()
        {
            _currentSubscription = _building.CurrentHealth.Subscribe((_, _) => Render());
            _maximumSubscription = _building.MaxHealth.Subscribe((_, _) => Render());

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            Render();
        }

        public void Dispose()
        {
            _currentSubscription?.Dispose();
            _maximumSubscription?.Dispose();

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
        }

        private void Render() => _view.ShowHealth(_building.CurrentHealth.Value, _building.MaxHealth.Value);

        private void OnSelectedLocaleChanged(Locale _) => Render();
    }
}
