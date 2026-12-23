using Assets._Project.Develop.Runtime.Configs.Meta.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagment;
using Assets._Project.Develop.Runtime.Meta.Features.Purchases;
using Assets._Project.Develop.Runtime.Utilities.DataManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades
{
    public class PermanentUpgradesService : IReadOnlyPermanentUpgrades, IDataReader<PlayerData>, IDataWriter<PlayerData>
    {
        private readonly WalletService _wallet;
        private readonly PlayerDataProvider _data;
        private readonly ConfigsProviderService _configs;
        private readonly PurchaseSaveCoordinator _purchaseCoordinator;

        private Dictionary<PermanentUpgradeType, int> _levels = new();
        private Dictionary<PermanentUpgradeType, int> _charges = new();
        private PermanentUpgradesConfig _config;

        public PermanentUpgradesService(WalletService wallet, PlayerDataProvider data,
            ConfigsProviderService configs, PurchaseSaveCoordinator purchaseCoordinator)
        {
            _wallet = wallet;
            _data = data;
            _configs = configs;
            _purchaseCoordinator = purchaseCoordinator ?? throw new ArgumentNullException(nameof(purchaseCoordinator));
            _data.RegisterReader(this);
            _data.RegisterWriter(this);
        }

        public bool RequiresMigration { get; private set; }

        public int FirstEnemiesCount => _config.FirstEnemiesCount;

        public int GetLevel(PermanentUpgradeType type) => _levels[type];

        public float GetPercent(PermanentUpgradeType type) => GetPercent(type, GetLevel(type));

        public float GetPercent(PermanentUpgradeType type, int level) => _config.GetPercent(type, level);

        public int GetCharges(PermanentUpgradeType type) => _charges[type];

        public int GetChargePrice(PermanentUpgradeType type) => _config.GetChargePrice(type);

        public bool CanPurchaseCharge(PermanentUpgradeType type)
            => _purchaseCoordinator.CanStartRun && CanApplyChargePurchase(type);

        public bool TryPurchaseCharge(PermanentUpgradeType type)
        {
            if (CanPurchaseCharge(type) == false || _purchaseCoordinator.TryBegin(out Guid operationId) == false)
                return false;

            return _purchaseCoordinator.TryComplete(operationId, () => TryApplyChargePurchase(type));
        }

        public RunBonusesSnapshot CreateRunSnapshot()
        {
            if (RequiresMigration || _purchaseCoordinator.CanStartRun == false)
                throw new InvalidOperationException("Cannot create a run while profile changes are pending.");

            return new RunBonusesSnapshot(this);
        }

        public void ValidateRunConsumption(RunBonusesSnapshot snapshot)
        {
            foreach (PermanentUpgradeType type in _levels.Keys)
                if (snapshot.IsActive(type) && GetCharges(type) <= 0)
                    throw new InvalidOperationException("Active run bonus has no charge.");
        }

        public void ConsumeRunCharges(RunBonusesSnapshot snapshot)
        {
            ValidateRunConsumption(snapshot);

            foreach (PermanentUpgradeType type in _levels.Keys)
                if (snapshot.IsActive(type))
                    _charges[type]--;
        }

        internal void RestoreRunCharges(PlayerData snapshot)
        {
            _charges = new Dictionary<PermanentUpgradeType, int>(snapshot.PermanentUpgradeCharges);
        }

        public void SaveMigration()
        {
            if (RequiresMigration == false)
                return;

            if (_purchaseCoordinator.TryBegin(out Guid operationId) == false)
                throw new InvalidOperationException("Cannot start profile migration save.");

            _purchaseCoordinator.TryComplete(operationId, () =>
            {
                RequiresMigration = false;

                return true;
            });
        }

        public bool TryGetNextPrice(PermanentUpgradeType type, out int price)
        {
            int level = GetLevel(type);
            price = level < PermanentUpgradesConfig.MaxLevel ? _config.GetPrice(level) : 0;

            return level < PermanentUpgradesConfig.MaxLevel;
        }

        public bool CanPurchase(PermanentUpgradeType type)
            => _purchaseCoordinator.CanStartRun && TryGetNextPrice(type, out int price) && _wallet.HasEnoughCurrency(CurrencyTypes.Diamond, price);

        public bool TryPurchase(PermanentUpgradeType type)
        {
            if (CanPurchase(type) == false || _purchaseCoordinator.TryBegin(out Guid operationId) == false)
                return false;

            return _purchaseCoordinator.TryComplete(operationId, () => TryApplyPurchase(type));
        }

        public void ReadFrom(PlayerData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            PermanentUpgradesConfig config = _configs.GetConfig<PermanentUpgradesConfig>();

            if (config == null)
                throw new InvalidOperationException("Missing PermanentUpgradesConfig.");

            config.Validate();
            ValidateSavedKeys(data.PermanentUpgradeLevels, nameof(data.PermanentUpgradeLevels));
            ValidateSavedKeys(data.PermanentUpgradeCharges, nameof(data.PermanentUpgradeCharges));

            Dictionary<PermanentUpgradeType, int> levels = new();
            Dictionary<PermanentUpgradeType, int> chargesByType = new();
            bool requiresMigration = data.PermanentUpgradeCharges == null;

            foreach (PermanentUpgradeType type in Enum.GetValues(typeof(PermanentUpgradeType)))
            {
                int level = 0;
                data.PermanentUpgradeLevels?.TryGetValue(type, out level);

                if (level < 0 || level > PermanentUpgradesConfig.MaxLevel)
                    throw new InvalidOperationException($"Invalid saved upgrade level for {type}.");

                int charges = 0;

                if (requiresMigration)
                    charges = level > 0 ? PermanentUpgradesConfig.LegacyCharges : 0;
                else
                    data.PermanentUpgradeCharges.TryGetValue(type, out charges);

                if (charges < 0 || charges > PermanentUpgradesConfig.MaxCharges || (level == 0 && charges != 0))
                    throw new InvalidOperationException($"Invalid saved charge count for {type}.");

                levels.Add(type, level);
                chargesByType.Add(type, charges);
            }

            _config = config;
            _levels = levels;
            _charges = chargesByType;
            RequiresMigration = requiresMigration;
        }

        public void WriteTo(PlayerData data)
        {
            data.PermanentUpgradeLevels = new Dictionary<PermanentUpgradeType, int>(_levels);
            data.PermanentUpgradeCharges = new Dictionary<PermanentUpgradeType, int>(_charges);
        }

        private void ValidateSavedKeys(Dictionary<PermanentUpgradeType, int> values, string collectionName)
        {
            if (values == null)
                return;

            foreach (PermanentUpgradeType type in values.Keys)
                if (Enum.IsDefined(typeof(PermanentUpgradeType), type) == false)
                    throw new InvalidOperationException($"Unknown saved upgrade type in {collectionName}: {type}.");
        }

        private bool CanApplyChargePurchase(PermanentUpgradeType type)
            => GetLevel(type) > 0 && GetCharges(type) < PermanentUpgradesConfig.MaxCharges
                && _wallet.HasEnoughCurrency(CurrencyTypes.Diamond, GetChargePrice(type));

        private bool TryApplyChargePurchase(PermanentUpgradeType type)
        {
            if (CanApplyChargePurchase(type) == false)
                return false;

            int price = GetChargePrice(type);
            int previous = GetCharges(type);
            int expectedBalance = _wallet.GetCurrency(CurrencyTypes.Diamond).Value - price;
            _charges[type] = previous + 1;

            try
            {
                if (_wallet.TrySpend(CurrencyTypes.Diamond, price))
                    return true;
            }
            catch (Exception exception) when (_wallet.GetCurrency(CurrencyTypes.Diamond).Value == expectedBalance)
            {
                Debug.LogException(exception);

                return true;
            }
            catch
            {
                _charges[type] = previous;

                throw;
            }

            _charges[type] = previous;

            return false;
        }

        private bool TryApplyPurchase(PermanentUpgradeType type)
        {
            if (TryGetNextPrice(type, out int price) == false || _wallet.HasEnoughCurrency(CurrencyTypes.Diamond, price) == false)
                return false;

            int previousLevel = GetLevel(type);
            int expectedBalance = _wallet.GetCurrency(CurrencyTypes.Diamond).Value - price;
            _levels[type] = previousLevel + 1;

            try
            {
                if (_wallet.TrySpend(CurrencyTypes.Diamond, price))
                    return true;
            }
            catch (Exception exception) when (_wallet.GetCurrency(CurrencyTypes.Diamond).Value == expectedBalance)
            {
                Debug.LogException(exception);

                return true;
            }
            catch
            {
                _levels[type] = previousLevel;

                throw;
            }

            _levels[type] = previousLevel;

            return false;
        }
    }
}
