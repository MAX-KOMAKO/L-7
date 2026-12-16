using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.Wallet
{
    [CreateAssetMenu(menuName = "Configs/Meta/Wallet/NewStartWalletConfig", fileName = "StartWalletConfig")]
    public class StartWalletConfig : ScriptableObject
    {
        [SerializeField] private List<CurrencyConfig> _values;

        public void Validate()
        {
            if (_values == null || _values.Count == 0)
                throw new InvalidOperationException("Start wallet config is empty.");

            HashSet<CurrencyTypes> currencyTypes = new();

            foreach (CurrencyConfig config in _values)
            {
                if (config == null)
                    throw new InvalidOperationException("Start wallet config contains a missing currency entry.");

                if (Enum.IsDefined(typeof(CurrencyTypes), config.Type) == false)
                    throw new InvalidOperationException($"Unknown start wallet currency: {config.Type}.");

                if (config.Value < 0)
                    throw new InvalidOperationException($"Negative start balance for {config.Type}: {config.Value}.");

                if (currencyTypes.Add(config.Type) == false)
                    throw new InvalidOperationException($"Duplicate start wallet currency: {config.Type}.");
            }

            foreach (CurrencyTypes currencyType in Enum.GetValues(typeof(CurrencyTypes)))
            {
                if (currencyTypes.Contains(currencyType) == false)
                    throw new InvalidOperationException($"Missing start wallet currency: {currencyType}.");
            }
        }

        public int GetValueFor(CurrencyTypes currencyType)
            => _values.First(config => config.Type == currencyType).Value;

        [Serializable]
        private class CurrencyConfig
        {
            [field: SerializeField] public CurrencyTypes Type { get; private set; }
            [field: SerializeField] public int Value { get; private set; }
        }
    }
}
