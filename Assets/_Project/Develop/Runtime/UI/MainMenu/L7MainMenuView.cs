using Assets._Project.Develop.Runtime.UI.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class L7MainMenuView : MonoBehaviour, IView
    {
        public event Action PlayRequested;

        [SerializeField] private Button _play;
        [SerializeField] private TMP_Text _gold;
        [SerializeField] private TMP_Text _wins;
        [SerializeField] private TMP_Text _defeats;

        private void OnEnable() => _play.onClick.AddListener(OnPlay);

        private void OnDisable() => _play.onClick.RemoveListener(OnPlay);

        public void ShowGold(int amount) => _gold.SetText("Gold: {0}", amount);

        public void ShowWins(int amount) => _wins.SetText("Wins: {0}", amount);

        public void ShowDefeats(int amount) => _defeats.SetText("Defeats: {0}", amount);

        public void SetPlayEnabled(bool enabled) => _play.interactable = enabled;

        private void OnPlay() => PlayRequested?.Invoke();
    }
}
