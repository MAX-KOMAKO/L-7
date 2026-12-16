using Assets._Project.Develop.Runtime.UI.Core;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.LevelSelect
{
    public class LevelSelectView : MonoBehaviour, IView
    {
        public event Action BackRequested;

        [SerializeField] private Button _back;
        [SerializeField] private TMP_Text _diamonds;
        [SerializeField] private LevelCardView[] _cards;

        public IReadOnlyList<LevelCardView> Cards => _cards;

        private void OnEnable() => _back.onClick.AddListener(OnBack);

        private void OnDisable() => _back.onClick.RemoveListener(OnBack);

        public void ValidateReferences(int cardCount, int starsCount)
        {
            if (_back == null || _diamonds == null || _cards == null || _cards.Length != cardCount)
                throw new InvalidOperationException("Missing level select references.");

            HashSet<LevelCardView> uniqueCards = new();

            foreach (LevelCardView card in _cards)
            {
                if (card == null || uniqueCards.Add(card) == false)
                    throw new InvalidOperationException("Missing or duplicate level card.");

                card.ValidateReferences(starsCount);
            }
        }

        public void SetBackEnabled(bool enabled) => _back.interactable = enabled;

        public void ShowDiamonds(string balance) => _diamonds.text = balance;

        public void SetVisible(bool visible) => gameObject.SetActive(visible);

        private void OnBack() => BackRequested?.Invoke();
    }
}
