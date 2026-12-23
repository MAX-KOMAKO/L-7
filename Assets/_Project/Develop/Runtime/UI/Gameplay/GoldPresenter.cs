using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GoldPresenter : IPresenter
    {
        private readonly L7GameplayHudView _view;
        private readonly IReadOnlyVariable<int> _gold;

        private IDisposable _subscription;

        public GoldPresenter(L7GameplayHudView view, IReadOnlyVariable<int> gold)
        {
            _view = view;
            _gold = gold;
        }

        public void Initialize()
        {
            _subscription = _gold.Subscribe((_, _) => Render());

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            Render();
        }

        public void Dispose()
        {
            _subscription?.Dispose();

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
        }

        private void Render() => _view.ShowGold(_gold.Value);

        private void OnSelectedLocaleChanged(Locale _) => Render();
    }
}
