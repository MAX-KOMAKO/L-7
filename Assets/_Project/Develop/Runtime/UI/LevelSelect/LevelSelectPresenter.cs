using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Meta.Features.LevelsProgression;
using Assets._Project.Develop.Runtime.Meta.Features.Purchases;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using Assets._Project.Develop.Runtime.Utilities.Audio;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.LevelSelect
{
    public class LevelSelectPresenter : IPresenter
    {
        public event Action BackRequested;
        public event Action<LevelConfig> LevelSelected;

        private readonly LevelSelectView _view;
        private readonly IAudioPlayer _audioPlayer;

        private int _selectedLevel;

        private readonly ViewsFactory _viewsFactory;
        private readonly LevelsListConfig _catalog;
        private readonly LevelsProgressionService _progression;
        private readonly PurchaseSaveCoordinator _purchaseCoordinator;
        private readonly IReadOnlyVariable<int> _diamonds;
        private readonly Action[] _cardHandlers = new Action[LevelsListConfig.CampaignLevelCount];

        private IDisposable _diamondsSubscription;
        private IDisposable _purchaseSubscription;
        private bool _isVisible;
        private bool _isDisposed;

        public LevelSelectPresenter(LevelSelectView view, ViewsFactory viewsFactory, LevelsListConfig catalog,
            LevelsProgressionService progression, PurchaseSaveCoordinator purchaseCoordinator, WalletService wallet, IAudioPlayer audioPlayer)
        {
            _view = view;
            _audioPlayer = audioPlayer;
            _viewsFactory = viewsFactory;
            _catalog = catalog;
            _progression = progression;
            _purchaseCoordinator = purchaseCoordinator;
            _diamonds = wallet.GetCurrency(CurrencyTypes.Diamond);
        }

        public void Initialize()
        {
            _view.ValidateReferences(LevelsListConfig.CampaignLevelCount, LevelsListConfig.CampaignWaveCount);

            _view.BackRequested += OnBackRequested;

            for (int i = 0; i < _view.Cards.Count; i++)
            {
                int levelNumber = i + 1;
                _cardHandlers[i] = () => OnLevelRequested(levelNumber);
                _view.Cards[i].Clicked += _cardHandlers[i];
            }

            _diamondsSubscription = _diamonds.Subscribe((_, value) => RenderDiamonds(value));
            _purchaseSubscription = _purchaseCoordinator.Changed.Subscribe(RenderIfVisible);

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            Hide();
        }

        public void Show()
        {
            if (_isDisposed)
                return;

            _selectedLevel = 0;
            Render();
            _isVisible = true;
            _view.SetVisible(true);
        }

        public void Hide()
        {
            _isVisible = false;
            _view.SetVisible(false);
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _isVisible = false;

            _diamondsSubscription?.Dispose();
            _purchaseSubscription?.Dispose();

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;

            _view.BackRequested -= OnBackRequested;

            for (int i = 0; i < _cardHandlers.Length; i++)
                if (_cardHandlers[i] != null)
                    _view.Cards[i].Clicked -= _cardHandlers[i];

            _view.SetVisible(false);
            _viewsFactory.Release(_view);
        }

        private void RenderIfVisible()
        {
            if (_isVisible && _isDisposed == false)
                Render();
        }

        private void Render()
        {
            RenderDiamonds(_diamonds.Value);
            _view.SetBackEnabled(_selectedLevel == 0);

            for (int i = 0; i < _view.Cards.Count; i++)
            {
                int levelNumber = i + 1;
                int multiplier = LevelsListConfig.GetCampaignEnemyMultiplier(levelNumber);
                int stars = _progression.GetCampaignBestStars(levelNumber);
                bool unlocked = _progression.CanPlayCampaignLevel(levelNumber);

                _view.Cards[i].Show(levelNumber.ToString(), LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.LevelNumber, new object[] { levelNumber }), LocalizationSettings.StringDatabase.GetLocalizedString(LocalizationKeys.Table, LocalizationKeys.Enemies, new object[] { multiplier }), stars,
                    unlocked, unlocked && _purchaseCoordinator.CanStartRun && _selectedLevel == 0);
                _view.Cards[i].SetSelected(_selectedLevel == levelNumber);
            }
        }

        private void RenderDiamonds(int balance)
        {
            if (_isDisposed == false)
                _view.ShowDiamonds(balance.ToString());
        }

        private void OnBackRequested()
        {
            if (_isVisible && _isDisposed == false && _selectedLevel == 0)
                BackRequested?.Invoke();
        }

        private void OnLevelRequested(int levelNumber)
        {
            if (_isVisible == false || _isDisposed || _selectedLevel != 0 || _purchaseCoordinator.CanStartRun == false
                || _progression.CanPlayCampaignLevel(levelNumber) == false)
                return;

            LevelConfig level = _catalog.GetBy(levelNumber);
            _selectedLevel = levelNumber;
            Render();

            try
            {
                _audioPlayer.PlayButtonClick();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }

            LevelSelected?.Invoke(level);
        }

        private void OnSelectedLocaleChanged(Locale _) => RenderIfVisible();
    }
}
