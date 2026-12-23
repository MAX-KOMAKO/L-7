using Assets._Project.Develop.Runtime.Utilities.DataManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Meta.Features.Wallet
{
    public class WalletService : IDataReader<PlayerData>, IDataWriter<PlayerData>
    {
        private readonly Dictionary<CurrencyTypes, ReactiveVariable<int>> _currencies;

        public WalletService(
            Dictionary<CurrencyTypes, ReactiveVariable<int>> currencies, 
            PlayerDataProvider playerDataProvider)
        {
            _currencies = new Dictionary<CurrencyTypes, ReactiveVariable<int>>(currencies);
            playerDataProvider.RegisterWriter(this);
            playerDataProvider.RegisterReader(this);
        }

        public List<CurrencyTypes> AvailableCurrencies => _currencies.Keys.ToList();

        public IReadOnlyVariable<int> GetCurrency(CurrencyTypes type) => _currencies[type];

        public bool HasEnoughCurrency(CurrencyTypes type, int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            return _currencies[type].Value >= amount;
        }

        public bool CanAdd(CurrencyTypes type, int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            return (long)_currencies[type].Value + amount <= int.MaxValue;
        }

        public void Add(CurrencyTypes type, int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            AddToCurrency(_currencies[type], amount);
        }

        public bool TryAdd(CurrencyTypes type, int amount)
        {
            if (CanAdd(type, amount) == false)
                return false;

            AddToCurrency(_currencies[type], amount);

            return true;
        }

        public void Spend(CurrencyTypes type, int amount)
        {
            if (TrySpend(type, amount) == false)
                throw new InvalidOperationException("Not enough: " + type.ToString());
        }

        public bool TrySpend(CurrencyTypes type, int amount)
        {
            if (HasEnoughCurrency(type, amount) == false)
                return false;

            ReactiveVariable<int> currency = _currencies[type];
            currency.SetValueSafely(currency.Value - amount, Debug.LogException);

            return true;
        }

        public void ReadFrom(PlayerData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (data.WalletData == null)
                throw new ArgumentException("Missing saved wallet data.", nameof(data));

            foreach (KeyValuePair<CurrencyTypes, int> currency in data.WalletData)
            {
                if (Enum.IsDefined(typeof(CurrencyTypes), currency.Key) == false)
                    throw new ArgumentException($"Unknown saved currency: {currency.Key}.", nameof(data));

                if (currency.Value < 0)
                    throw new ArgumentOutOfRangeException(nameof(data), $"Negative saved balance for {currency.Key}: {currency.Value}.");
            }

            foreach (KeyValuePair<CurrencyTypes, int> currency in data.WalletData)
            {
                if (_currencies.ContainsKey(currency.Key))
                    _currencies[currency.Key].Value = currency.Value;
                else
                    _currencies.Add(currency.Key, new ReactiveVariable<int>(currency.Value));
            }
        }

        public void WriteTo(PlayerData data)
        {
            foreach (KeyValuePair<CurrencyTypes, ReactiveVariable<int>> currency in _currencies)
            {
                if (data.WalletData.ContainsKey(currency.Key))
                    data.WalletData[currency.Key] = currency.Value.Value;
                else
                    data.WalletData.Add(currency.Key, currency.Value.Value);
            }
        }

        internal void RestoreRunBalances(PlayerData snapshot)
        {
            foreach (KeyValuePair<CurrencyTypes, int> currency in snapshot.WalletData)
                _currencies[currency.Key].SetValueSafely(currency.Value, Debug.LogException);
        }

        private void AddToCurrency(ReactiveVariable<int> currency, int amount)
            => currency.SetValueSafely(checked(currency.Value + amount), Debug.LogException);
    }
}
