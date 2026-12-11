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
        public event Action HowToPlayRequested;
        public event Action ExitRequested;

        [SerializeField] private Button _play;
        [SerializeField] private Button _howToPlay;
        [SerializeField] private Button _exit;
        [SerializeField] private TMP_Text _gold;
        [SerializeField] private TMP_Text _wins;
        [SerializeField] private TMP_Text _defeats;

        private void OnEnable()
        {
            _play.onClick.AddListener(OnPlay);
            _exit.onClick.AddListener(OnExit);

            if (_howToPlay != null)
                _howToPlay.onClick.AddListener(OnHowToPlay);
        }

        private void OnDisable()
        {
            _play.onClick.RemoveListener(OnPlay);
            _exit.onClick.RemoveListener(OnExit);

            if (_howToPlay != null)
                _howToPlay.onClick.RemoveListener(OnHowToPlay);
        }

        public void ShowGold(int amount) => _gold.SetText("Gold: {0}", amount);

        public void ShowWins(int amount) => _wins.SetText("Wins: {0}", amount);

        public void ShowDefeats(int amount) => _defeats.SetText("Defeats: {0}", amount);

        public void SetPlayEnabled(bool enabled) => _play.interactable = enabled;

        public void SetHowToPlayEnabled(bool enabled)
        {
            if (_howToPlay != null)
                _howToPlay.interactable = enabled;
        }

        public void SetExitEnabled(bool enabled) => _exit.interactable = enabled;

        private void OnPlay() => PlayRequested?.Invoke();

        private void OnHowToPlay() => HowToPlayRequested?.Invoke();

        private void OnExit() => ExitRequested?.Invoke();
    }
}
