using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Utilities.Timer;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class WavesAndRestPresenter : IPresenter
    {
        private readonly L7GameplayHudView _view;
        private readonly StageProviderService _stages;
        private readonly TimerService _timer;
        private readonly IReadOnlyVariable<bool> _resting;
        private readonly int _levelNumber;

        private IDisposable _waveSubscription;
        private IDisposable _timerSubscription;
        private IDisposable _restSubscription;

        public WavesAndRestPresenter(L7GameplayHudView view, StageProviderService stages, TimerService timer,
            IReadOnlyVariable<bool> resting, int levelNumber)
        {
            _view = view;
            _stages = stages;
            _timer = timer;
            _resting = resting;
            _levelNumber = levelNumber;
        }

        public void Initialize()
        {
            _waveSubscription = _stages.CurrentStageNumber.Subscribe((_, value) => _view.ShowWave(value, _stages.StagesCount));
            _timerSubscription = _timer.CurrentTime.Subscribe((_, value) => _view.ShowRestTime(value));
            _restSubscription = _resting.Subscribe((_, value) => _view.SetRestVisible(value));

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            Render();
        }

        public void Dispose()
        {
            _waveSubscription?.Dispose();
            _timerSubscription?.Dispose();
            _restSubscription?.Dispose();

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
        }

        private void Render()
        {
            int multiplier = _levelNumber == 0 ? 0 : LevelsListConfig.GetCampaignEnemyMultiplier(_levelNumber);

            _view.ShowCampaignLevel(_levelNumber, multiplier);
            _view.ShowWave(_stages.CurrentStageNumber.Value, _stages.StagesCount);
            _view.ShowRestTime(_timer.CurrentTime.Value);
            _view.SetRestVisible(_resting.Value);
        }

        private void OnSelectedLocaleChanged(Locale _) => Render();
    }
}
