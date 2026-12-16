using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.DiamondShop
{
    [Serializable]
    public class DiamondOfferConfig
    {
        [SerializeField] private string _id;
        [SerializeField] private string _title;
        [SerializeField, Min(1)] private int _diamonds;
        [SerializeField, Min(1)] private int _priceRubles;

        public DiamondOfferConfig(string id, string title, int diamonds, int priceRubles)
        {
            _id = id;
            _title = title;
            _diamonds = diamonds;
            _priceRubles = priceRubles;
        }

        public string Id => _id;
        public string Title => _title;
        public int Diamonds => _diamonds;
        public int PriceRubles => _priceRubles;
    }
}
