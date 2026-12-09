using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameResultService : IDisposable
    {
        private const float ResultDisplaySeconds = 1.25f;

        private readonly PlayerStatsService _stats;
        private readonly WalletService _wallet;
        private readonly PlayerDataProvider _data;
        private readonly SceneSwitcherService _sceneSwitcher;
        private readonly ICoroutinesPerformer _coroutines;
        private readonly ReactiveVariable<string> _message = new(string.Empty);
        private Coroutine _resultRoutine;
        private bool _hasResult;

        public GameResultService(PlayerStatsService stats, WalletService wallet, PlayerDataProvider data,
            SceneSwitcherService sceneSwitcher, ICoroutinesPerformer coroutines)
        {
            _stats = stats;
            _wallet = wallet;
            _data = data;
            _sceneSwitcher = sceneSwitcher;
            _coroutines = coroutines;
        }

        public IReadOnlyVariable<string> Message => _message;

        public void Complete(bool won, int rewardGold)
        {
            if (_hasResult)
            {
                return;
            }

            _hasResult = true;

            if (won)
            {
                _stats.AddWin();
                _wallet.Add(CurrencyTypes.Gold, rewardGold);
            }
            else
            {
                _stats.AddDefeat();
            }

            _message.Value = won ? "Victory" : "Defeat";
            _resultRoutine = _coroutines.StartPerform(SaveAndReturn());
        }

        public void Abort()
        {
            Dispose();
            _message.Value = "Game error. Run stopped.";
        }

        public void Dispose()
        {
            if (_resultRoutine != null)
            {
                _coroutines.StopPerform(_resultRoutine);
                _resultRoutine = null;
            }
        }

        private IEnumerator SaveAndReturn()
        {
            bool saved = false;
            var operations = new Stack<IEnumerator>();
            operations.Push(_data.SaveAsync(() => saved = true));

            while (operations.Count > 0)
            {
                IEnumerator operation = operations.Peek();
                object step;

                try
                {
                    if (operation.MoveNext() == false)
                    {
                        operations.Pop();
                        continue;
                    }

                    step = operation.Current;
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    break;
                }

                if (step is IEnumerator nested)
                {
                    operations.Push(nested);
                }
                else
                {
                    yield return step;
                }
            }

            if (saved == false)
            {
                _resultRoutine = null;
                _message.Value = "Save failed. Run stopped.";
                Debug.LogError(_message.Value);
                yield break;
            }

            yield return new WaitForSecondsRealtime(ResultDisplaySeconds);

            _resultRoutine = null;
            yield return _sceneSwitcher.ProcessSwitchTo(Scenes.MainMenu);
        }
    }
}
