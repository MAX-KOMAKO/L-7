using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.DiamondShop
{
    [CreateAssetMenu(menuName = "Configs/Meta/DiamondShop", fileName = "DiamondShopConfig")]
    public class DiamondShopConfig : ScriptableObject
    {
        [SerializeField] private List<DiamondOfferConfig> _offers = new()
        {
            new DiamondOfferConfig("diamonds_10", "Мини", 10, 99),
            new DiamondOfferConfig("diamonds_25", "Старт", 25, 199),
            new DiamondOfferConfig("diamonds_60", "Базовый", 60, 399),
            new DiamondOfferConfig("diamonds_150", "Большой", 150, 799),
            new DiamondOfferConfig("diamonds_350", "Премиум", 350, 1499),
            new DiamondOfferConfig("diamonds_800", "Максимум", 800, 2999)
        };

        public IReadOnlyList<DiamondOfferConfig> Offers => _offers;

        public void Validate()
        {
            if (_offers == null || _offers.Count == 0)
                throw new InvalidOperationException("Diamond shop catalog is empty.");

            HashSet<string> ids = new();

            foreach (DiamondOfferConfig offer in _offers)
            {
                if (offer == null || string.IsNullOrWhiteSpace(offer.Id) || string.IsNullOrWhiteSpace(offer.Title)
                    || offer.Diamonds <= 0 || offer.PriceRubles <= 0)
                    throw new InvalidOperationException("Invalid diamond offer.");

                if (ids.Add(offer.Id) == false)
                    throw new InvalidOperationException($"Duplicate diamond offer ID: {offer.Id}.");
            }
        }
    }
}
