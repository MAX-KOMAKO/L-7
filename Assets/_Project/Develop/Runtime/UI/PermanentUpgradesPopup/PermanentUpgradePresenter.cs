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
        private readonly LocalizationService _localization;
        private readonly PermanentUpgradeType _type;
        private readonly PermanentUpgradesService _upgrades;
        private bool _canInteract;

        public PermanentUpgradePresenter(PermanentUpgradeView view, PermanentUpgradeType type, PermanentUpgradesService upgrades, LocalizationService localization)
        {
            _view = view;
            _localization = localization;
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
            _view.SetLevel(_localization.Text($"Мощность {level}/{PermanentUpgradesConfig.MaxLevel}", $"Power {level}/{PermanentUpgradesConfig.MaxLevel}"));
            _view.ShowOwnership(level > 0 ? string.Empty : _localization.Text("Не куплено", "Not owned"), level);
            _view.SetCurrent(GetEffect(_upgrades.GetPercent(_type)));
            bool hasNext = _upgrades.TryGetNextPrice(_type, out int price);
            _view.SetNext(hasNext ? _localization.Text($"Далее: {GetEffect(_upgrades.GetPercent(_type, level + 1))}", $"Next: {GetEffect(_upgrades.GetPercent(_type, level + 1))}") : string.Empty);
            _view.SetPrice(hasNext ? _localization.Text($"Повысить — {price} алм.", $"Upgrade — {price} gems") : string.Empty);
            _view.SetUpgradeVisible(hasNext);
            _view.SetBuyEnabled(_canInteract && _upgrades.CanPurchase(_type));

            string chargePrice = level == 0 ? _localization.Text("Нужен уровень 1", "Requires level 1") : stock == PermanentUpgradesConfig.MaxCharges
                ? _localization.Text("Запас полон", "Stock full") : _localization.Text($"Купить заряд — {_upgrades.GetChargePrice(_type)} алм.", $"Buy charge — {_upgrades.GetChargePrice(_type)} gems");
            _view.ShowCharge($"{stock}/{PermanentUpgradesConfig.MaxCharges}", chargePrice,
                _canInteract && _upgrades.CanPurchaseCharge(_type));
        }

        private string GetTitle()
        {
            switch (_type)
            {
                case PermanentUpgradeType.WaveHeal:
                    return _localization.Text("Восстановление", "Restoration");
                case PermanentUpgradeType.FirstEnemiesDamage:
                    return _localization.Text("Первый удар", "First strike");
                case PermanentUpgradeType.ClickDamage:
                    return _localization.Text("Усиление взрыва", "Blast boost");
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private string GetDescription()
        {
            return _type switch
            {
                PermanentUpgradeType.WaveHeal => _localization.Text("Лечение башни в начале каждой волны", "Heals the tower at the start of each wave"),
                PermanentUpgradeType.FirstEnemiesDamage => _localization.Text($"Урон первым {_upgrades.FirstEnemiesCount} врагам каждой волны", $"Damages the first {_upgrades.FirstEnemiesCount} enemies each wave"),
                PermanentUpgradeType.ClickDamage => _localization.Text("Повышенный урон от взрыва по щелчку", "Increases click blast damage"),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private string GetEffect(float percent)
        {
            return _type switch
            {
                PermanentUpgradeType.WaveHeal => _localization.Text($"{percent:0.##}% здоровья", $"{percent:0.##}% health"),
                PermanentUpgradeType.FirstEnemiesDamage => _localization.Text($"{percent:0.##}% урона", $"{percent:0.##}% damage"),
                PermanentUpgradeType.ClickDamage => _localization.Text($"+{percent:0.##}% урона", $"+{percent:0.##}% damage"),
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
