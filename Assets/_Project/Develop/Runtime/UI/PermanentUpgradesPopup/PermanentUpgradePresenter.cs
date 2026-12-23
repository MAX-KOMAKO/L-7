using UnityEngine.Localization.Settings;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Configs.Meta.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.UI.Core;
using System;

namespace Assets._Project.Develop.Runtime.UI.PermanentUpgradesPopup
{
    public class PermanentUpgradePresenter : IPresenter
    {
        private readonly PermanentUpgradeView _view;
        private readonly PermanentUpgradeType _type;
        private readonly PermanentUpgradesService _upgrades;

        private bool _canInteract;

        public PermanentUpgradePresenter(PermanentUpgradeView view, PermanentUpgradeType type, PermanentUpgradesService upgrades)
        {
            _view = view;
            _type = type;
            _upgrades = upgrades;
        }

        public void Initialize()
        {
            _view.BuyRequested += OnBuyRequested;
            _view.ChargeRequested += OnChargeRequested;

            Refresh();
        }

        public void Dispose()
        {
            _view.BuyRequested -= OnBuyRequested;
            _view.ChargeRequested -= OnChargeRequested;
        }

        public void SetInteractionEnabled(bool enabled)
        {
            _canInteract = enabled;
            Refresh();
        }

        public void Refresh()
        {
            int level = _upgrades.GetLevel(_type);
            int stock = _upgrades.GetCharges(_type);
            _view.SetTitle(GetTitle());
            _view.SetDescription(GetDescription());
            _view.SetLevel(LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Power, new object[] { level, PermanentUpgradesConfig.MaxLevel }));
            _view.ShowOwnership(level > 0 ? string.Empty : LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.NotOwned), level);
            _view.SetCurrent(GetEffect(_upgrades.GetPercent(_type)));
            bool hasNext = _upgrades.TryGetNextPrice(_type, out int price);
            _view.SetNext(hasNext ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.NextUpgradeEffect, new object[] { GetEffect(_upgrades.GetPercent(_type, level + 1)) }) : string.Empty);
            _view.SetPrice(hasNext ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.UpgradeGems, new object[] { price }) : string.Empty);
            _view.SetUpgradeVisible(hasNext);
            _view.SetBuyEnabled(_canInteract && _upgrades.CanPurchase(_type));

            string chargePrice = level == 0 ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.RequiresLevel1) : stock == PermanentUpgradesConfig.MaxCharges
                ? LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.StockFull) : LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.BuyChargeGems, new object[] { _upgrades.GetChargePrice(_type) });
            _view.ShowCharge($"{stock}/{PermanentUpgradesConfig.MaxCharges}", chargePrice,
                _canInteract && _upgrades.CanPurchaseCharge(_type));
        }

        private string GetTitle()
        {
            switch (_type)
            {
                case PermanentUpgradeType.WaveHeal:
                    return LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Restoration);

                case PermanentUpgradeType.FirstEnemiesDamage:
                    return LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.FirstStrike);

                case PermanentUpgradeType.ClickDamage:
                    return LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.BlastBoost);

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private string GetDescription()
        {
            return _type switch
            {
                PermanentUpgradeType.WaveHeal => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.WaveHealDescription),
                PermanentUpgradeType.FirstEnemiesDamage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.FirstEnemiesDamageDescription, new object[] { _upgrades.FirstEnemiesCount }),
                PermanentUpgradeType.ClickDamage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.IncreasesClickBlastDamage),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private string GetEffect(float percent)
        {
            return _type switch
            {
                PermanentUpgradeType.WaveHeal => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.HealPercent, new object[] { percent }),
                PermanentUpgradeType.FirstEnemiesDamage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.DamagePercent, new object[] { percent }),
                PermanentUpgradeType.ClickDamage => LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.BlastDamagePercent, new object[] { percent }),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private void OnChargeRequested()
        {
            if (_canInteract)
                _upgrades.TryPurchaseCharge(_type);
        }

        private void OnBuyRequested()
        {
            if (_canInteract)
                _upgrades.TryPurchase(_type);
        }
    }
}
