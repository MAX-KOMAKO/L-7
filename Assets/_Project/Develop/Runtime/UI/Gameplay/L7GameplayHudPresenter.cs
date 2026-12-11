using Assets._Project.Develop.Runtime.Utilities.Audio;
using UnityEngine;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.Timer;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class L7GameplayHudPresenter : IPresenter
    {
        private const string VictoryMessage = "Victory";
        private const string DefeatMessage = "Defeat";

        private readonly L7GameplayHudView _view;
        private readonly IAudioPlayer _audioPlayer;
        private readonly Entity _building;
        private readonly IReadOnlyVariable<int> _gold;
        private readonly StageProviderService _stages;
        private readonly TimerService _timer;
        private readonly IReadOnlyVariable<bool> _resting;
        private readonly IReadOnlyVariable<string> _result;
        private IDisposable[] _subscriptions;
        private bool _resultSoundPlayed;

        public L7GameplayHudPresenter(L7GameplayHudView view, Entity building, WalletService wallet,
            StageProviderService stages, TimerService timer, GameplayStatesContext states, GameResultService result, IAudioPlayer audioPlayer)
        {
            _view = view;
            _audioPlayer = audioPlayer ?? throw new ArgumentNullException(nameof(audioPlayer));
            _building = building;
            _gold = wallet.GetCurrency(CurrencyTypes.Gold);
            _stages = stages;
            _timer = timer;
            _resting = states.IsResting;
            _result = result.Message;
        }

        public void Initialize()
        {
            RenderHealth();
            _view.ShowGold(_gold.Value);
            _view.ShowWave(_stages.CurrentStageNumber.Value, _stages.StagesCount);
            _view.ShowRestTime(_timer.CurrentTime.Value);
            _view.SetRestVisible(_resting.Value);
            _view.ShowResult(_result.Value);

            _subscriptions = new[]
            {
                _building.CurrentHealth.Subscribe((_, _) => RenderHealth()),
                _building.MaxHealth.Subscribe((_, _) => RenderHealth()),
                _gold.Subscribe((_, value) => _view.ShowGold(value)),
                _stages.CurrentStageNumber.Subscribe((_, value) => _view.ShowWave(value, _stages.StagesCount)),
                _timer.CurrentTime.Subscribe((_, value) => _view.ShowRestTime(value)),
                _resting.Subscribe((_, value) => _view.SetRestVisible(value)),
                _result.Subscribe(OnResultChanged)
            };
        }

        public void Dispose()
        {
            if (_subscriptions == null)
            {
                return;
            }

            foreach (IDisposable subscription in _subscriptions)
            {
                subscription.Dispose();
            }

            _subscriptions = null;
        }

        private void OnResultChanged(string oldValue, string newValue)
        {
            if (_resultSoundPlayed == false && (newValue == VictoryMessage || newValue == DefeatMessage))
            {
                _resultSoundPlayed = true;

                try
                {
                    _audioPlayer.PlayResult(newValue == VictoryMessage);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }

            _view.ShowResult(newValue);
        }

        private void RenderHealth() => _view.ShowHealth(_building.CurrentHealth.Value, _building.MaxHealth.Value);
    }
}
