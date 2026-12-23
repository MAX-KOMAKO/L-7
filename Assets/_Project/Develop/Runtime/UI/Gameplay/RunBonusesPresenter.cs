using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Gameplay.States;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class RunBonusesPresenter : IPresenter
    {
        private readonly L7GameplayHudView _view;
        private readonly RunBonusesSnapshot _bonuses;
        private readonly GameResultService _result;

        private IDisposable _resultSubscription;

        public RunBonusesPresenter(L7GameplayHudView view, RunBonusesSnapshot bonuses,
            GameResultService result)
        {
            _view = view;
            _bonuses = bonuses;
            _result = result;
        }

        public void Initialize()
        {
            _view.ValidateBonusReferences();

            _resultSubscription = _result.Result.Subscribe((_, value) => _view.SetBonusPanelVisible(value == null));

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            _view.SetBonusPanelVisible(_result.Result.Value == null);
            RenderBonuses();
        }

        public void Dispose()
        {
            _resultSubscription?.Dispose();

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
        }

        private void RenderBonuses()
        {
            RenderBonus(_view.WaveHealBonus, PermanentUpgradeType.WaveHeal, LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Restoration), false);
            RenderBonus(_view.FirstEnemiesBonus, PermanentUpgradeType.FirstEnemiesDamage, LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.FirstStrike), false);
            RenderBonus(_view.ClickDamageBonus, PermanentUpgradeType.ClickDamage, LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.BlastBoost), true);
        }

        private void RenderBonus(RunBonusView view, PermanentUpgradeType type, string title, bool positive)
        {
            int stock = _bonuses.GetCharges(type);
            bool active = _bonuses.IsActive(type);
            float percent = _bonuses.GetPercent(type);
            string prefix = positive ? "+" : string.Empty;
            string status = active ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Active) : LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.NoCharges);

            view.Show(stock.ToString(), status, $"{title} {prefix}{percent:0.##}%", active);
        }

        private void OnSelectedLocaleChanged(Locale _) => RenderBonuses();
    }
}
