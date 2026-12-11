using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using System;
using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class L7MainMenuPresenter : IPresenter
    {
        private const float ExitClickDelay = 0.16f;

        private readonly L7MainMenuView _view;
        private readonly LevelsListConfig _catalog;
        private readonly IReadOnlyVariable<int> _gold;
        private readonly PlayerStatsService _stats;
        private readonly SceneSwitcherService _sceneSwitcher;
        private readonly ICoroutinesPerformer _coroutines;
        private readonly MainMenuPopupService _popupService;

        private IDisposable _goldSubscription;
        private IDisposable _winsSubscription;
        private IDisposable _defeatsSubscription;
        private Coroutine _exitProcess;

        private bool _isStarting;
        private bool _isExiting;
        private bool _isPopupOpen;
        private bool _isDisposed;

        public L7MainMenuPresenter(L7MainMenuView view, LevelsListConfig catalog, WalletService wallet,
            PlayerStatsService stats, SceneSwitcherService sceneSwitcher, ICoroutinesPerformer coroutines,
            MainMenuPopupService popupService)
        {
            _view = view;
            _catalog = catalog;
            _gold = wallet.GetCurrency(CurrencyTypes.Gold);
            _stats = stats;
            _sceneSwitcher = sceneSwitcher;
            _coroutines = coroutines;
            _popupService = popupService;
        }

        public void Initialize()
        {
            _view.ShowGold(_gold.Value);
            _view.ShowWins(_stats.WinsCount.Value);
            _view.ShowDefeats(_stats.DefeatsCount.Value);
            UpdateButtons();
            _goldSubscription = _gold.Subscribe((_, value) => _view.ShowGold(value));
            _winsSubscription = _stats.WinsCount.Subscribe((_, value) => _view.ShowWins(value));
            _defeatsSubscription = _stats.DefeatsCount.Subscribe((_, value) => _view.ShowDefeats(value));
            _view.PlayRequested += OnPlayRequested;
            _view.HowToPlayRequested += OnHowToPlayRequested;
            _view.ExitRequested += OnExitRequested;
        }

        public void Dispose()
        {
            _isDisposed = true;

            if (_exitProcess != null)
            {
                _coroutines.StopPerform(_exitProcess);
                _exitProcess = null;
            }

            _view.PlayRequested -= OnPlayRequested;
            _view.HowToPlayRequested -= OnHowToPlayRequested;
            _view.ExitRequested -= OnExitRequested;
            _goldSubscription?.Dispose();
            _winsSubscription?.Dispose();
            _defeatsSubscription?.Dispose();
        }

        private void OnHowToPlayRequested()
        {
            if (_isStarting || _isExiting || _isPopupOpen || _isDisposed)
                return;

            _isPopupOpen = true;
            UpdateButtons();

            try
            {
                _popupService.OpenHowToPlayPopup(OnPopupClosed);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                OnPopupClosed();
            }
        }

        private void OnPopupClosed()
        {
            _isPopupOpen = false;

            if (_isDisposed == false)
                UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool enabled = _isStarting == false && _isExiting == false && _isPopupOpen == false && _isDisposed == false;
            _view.SetPlayEnabled(enabled);
            _view.SetHowToPlayEnabled(enabled);
            _view.SetExitEnabled(enabled);
        }

        private void OnExitRequested()
        {
            if (_isStarting || _isExiting || _isPopupOpen || _isDisposed)
            {
                return;
            }

            _isExiting = true;
            UpdateButtons();
            _exitProcess = _coroutines.StartPerform(QuitAfterClick());
        }

        private IEnumerator QuitAfterClick()
        {
            yield return new WaitForSecondsRealtime(ExitClickDelay);
            _exitProcess = null;

            if (_isDisposed == false)
                Application.Quit();
        }

        private void OnPlayRequested()
        {
            if (_isStarting || _isExiting || _isPopupOpen || _isDisposed)
            {
                return;
            }

            try
            {
                if (_catalog == null || _catalog.Levels == null || _catalog.Levels.Count == 0)
                {
                    throw new InvalidOperationException("The L7 level catalog is empty or missing.");
                }

                foreach (LevelConfig level in _catalog.Levels)
                {
                    if (level == null)
                    {
                        throw new InvalidOperationException("The L7 level catalog contains a missing level.");
                    }

                    level.ValidateForWaves();
                }

                int index = UnityEngine.Random.Range(0, _catalog.Levels.Count);
                var arguments = new GameplayInputArgs(_catalog.Levels[index]);
                _isStarting = true;
                UpdateButtons();
                _coroutines.StartPerform(_sceneSwitcher.ProcessSwitchTo(Scenes.L7Gameplay, arguments));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                _isStarting = false;
                UpdateButtons();
            }
        }
    }
}
