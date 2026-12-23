using Assets._Project.Develop.Runtime.Utilities.Settings;
using UnityEngine.Localization;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.DiamondShop
{
    [Serializable]
    public class DiamondOfferConfig
    {
        [SerializeField] private string _id;
        [SerializeField] private LocalizedString _title;
        [SerializeField, Min(1)] private int _diamonds;
        [SerializeField, Min(1)] private int _priceRubles;

        public DiamondOfferConfig(string id, string titleKey, int diamonds, int priceRubles)
        {
            _id = id;
            _title = new LocalizedString(LocalizationKeys.Table, titleKey);
            _diamonds = diamonds;
            _priceRubles = priceRubles;
        }

        public string Id => _id;
        public LocalizedString Title => _title;
        public int Diamonds => _diamonds;
        public int PriceRubles => _priceRubles;
    }
}
