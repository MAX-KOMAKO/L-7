using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class L7MainMenuPresenter : IPresenter
    {
        private readonly L7MainMenuView _view;
        private readonly LevelsListConfig _catalog;
        private readonly IReadOnlyVariable<int> _gold;
        private readonly PlayerStatsService _stats;
        private readonly SceneSwitcherService _sceneSwitcher;
        private readonly ICoroutinesPerformer _coroutines;

        private IDisposable _goldSubscription;
        private IDisposable _winsSubscription;
        private IDisposable _defeatsSubscription;
        private bool _isStarting;

        public L7MainMenuPresenter(L7MainMenuView view, LevelsListConfig catalog, WalletService wallet,
            PlayerStatsService stats, SceneSwitcherService sceneSwitcher, ICoroutinesPerformer coroutines)
        {
            _view = view;
            _catalog = catalog;
            _gold = wallet.GetCurrency(CurrencyTypes.Gold);
            _stats = stats;
            _sceneSwitcher = sceneSwitcher;
            _coroutines = coroutines;
        }

        public void Initialize()
        {
            _view.ShowGold(_gold.Value);
            _view.ShowWins(_stats.WinsCount.Value);
            _view.ShowDefeats(_stats.DefeatsCount.Value);
            _view.SetPlayEnabled(true);
            _goldSubscription = _gold.Subscribe((_, value) => _view.ShowGold(value));
            _winsSubscription = _stats.WinsCount.Subscribe((_, value) => _view.ShowWins(value));
            _defeatsSubscription = _stats.DefeatsCount.Subscribe((_, value) => _view.ShowDefeats(value));
            _view.PlayRequested += OnPlayRequested;
        }

        public void Dispose()
        {
            _view.PlayRequested -= OnPlayRequested;
            _goldSubscription?.Dispose();
            _winsSubscription?.Dispose();
            _defeatsSubscription?.Dispose();
        }

        private void OnPlayRequested()
        {
            if (_isStarting)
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
                _view.SetPlayEnabled(false);
                _coroutines.StartPerform(_sceneSwitcher.ProcessSwitchTo(Scenes.L7Gameplay, arguments));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                _isStarting = false;
                _view.SetPlayEnabled(true);
            }
        }
    }
}
