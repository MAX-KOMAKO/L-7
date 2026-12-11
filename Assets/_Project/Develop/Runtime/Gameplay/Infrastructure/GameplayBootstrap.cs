using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.MainHero;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.Infrastructure;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using Assets._Project.Develop.Runtime.Utilities.Timer;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using System;
using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayBootstrap : SceneBootstrap
    {
        [SerializeField] private Transform _hudLayer;

        private DIContainer _container;
        private GameplayInputArgs _inputArgs;
        private GameplayStatesContext _gameplayStatesContext;
        private EntitiesLifeContext _entitiesLifeContext;
        private AIBrainsContext _brainsContext;
        private IInputService _input;
        private IPauseService _pause;
        private GameResultService _result;
        private StageProviderService _stages;
        private L7GameplayHudPresenter _hudPresenter;

        private bool _isRunning;
        private bool _isShutdown;

        public override void ProcessRegistrations(DIContainer container, IInputSceneArgs sceneArgs = null)
        {
            if (sceneArgs is not GameplayInputArgs gameplayInputArgs)
            {
                throw new ArgumentException("Gameplay requires level arguments.", nameof(sceneArgs));
            }

            _container = container;
            _inputArgs = gameplayInputArgs;
            GameplayContextRegistrations.Process(container, gameplayInputArgs);
        }

        public override IEnumerator Initialize()
        {
            _entitiesLifeContext = _container.Resolve<EntitiesLifeContext>();
            _brainsContext = _container.Resolve<AIBrainsContext>();
            _gameplayStatesContext = _container.Resolve<GameplayStatesContext>();

            if (_inputArgs.Level != null)
            {
                if (_hudLayer == null)
                    throw new InvalidOperationException("L7 gameplay requires a HUD layer.");

                _input = _container.Resolve<IInputService>();
                _input.IsEnabled = false;
                _pause = _container.Resolve<IPauseService>();
                _result = _container.Resolve<GameResultService>();
                _stages = _container.Resolve<StageProviderService>();
                Entity building = _container.Resolve<BuildingFactory>().Create(Vector3.zero, _inputArgs.Level);

                InitializeHud(building);
            }
            else
            {
                _container.Resolve<MainHeroFactory>().Create(Vector3.zero);
            }

            yield break;
        }

        public override void Run()
        {
            if (_inputArgs.Level != null && _hudPresenter == null)
                throw new InvalidOperationException("L7 gameplay HUD was not initialized.");

            _isRunning = true;

            if (_input != null)
            {
                _input.IsEnabled = true;
            }

            try
            {
                _gameplayStatesContext.Run();
            }
            catch (Exception exception) when (_inputArgs.Level != null)
            {
                Abort(exception);
            }
        }

        public override void Shutdown()
        {
            if (_isShutdown)
            {
                return;
            }

            _isShutdown = true;
            _isRunning = false;
            _hudPresenter?.Dispose();
            _gameplayStatesContext?.Stop();

            if (_pause == null)
            {
                return;
            }

            _input.IsEnabled = false;
            _stages.DisposeCurrent();

            foreach (Entity entity in _entitiesLifeContext.Entities)
            {
                _entitiesLifeContext.Release(entity);
            }

            _entitiesLifeContext.ProcessReleaseRequests();
        }

        private void InitializeHud(Entity building)
        {
            L7GameplayHudView view = _container.Resolve<ViewsFactory>()
                .Create<L7GameplayHudView>(ViewIDs.L7GameplayHud, _hudLayer);

            L7GameplayHudPresenter presenter = new L7GameplayHudPresenter(
                view,
                building,
                _container.Resolve<WalletService>(),
                _stages,
                _container.Resolve<TimerService>(),
                _gameplayStatesContext,
                _result,
                _container.Resolve<IAudioPlayer>());

            presenter.Initialize();
            _hudPresenter = presenter;
        }

        private void Update()
        {
            if (_isRunning == false)
            {
                return;
            }

            try
            {
                if (_pause != null && _pause.IsPaused)
                {
                    _entitiesLifeContext.ProcessReleaseRequests();
                    return;
                }

                _brainsContext.Update(Time.deltaTime);
                _entitiesLifeContext.Update(Time.deltaTime);
                _gameplayStatesContext.Update(Time.deltaTime);

                if (_pause == null && Input.GetKeyDown(KeyCode.F))
                {
                    var switcher = _container.Resolve<SceneSwitcherService>();
                    _container.Resolve<ICoroutinesPerformer>().StartPerform(switcher.ProcessSwitchTo(Scenes.MainMenu));
                }
            }
            catch (Exception exception) when (_pause != null)
            {
                Abort(exception);
            }
        }

        private void Abort(Exception exception)
        {
            _isRunning = false;
            _pause.Pause();
            Debug.LogException(exception);
            _gameplayStatesContext.Stop();
            _pause.Pause();
            _result.Abort();
        }
    }
}
