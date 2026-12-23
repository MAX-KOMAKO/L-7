using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.MainHero;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.Timer;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.LevelsProgression;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using Assets._Project.Develop.Runtime.Gameplay.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Meta.Features.PlayerStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameplayStatesFactory
    {
        private readonly DIContainer _container;

        public GameplayStatesFactory(DIContainer container)
        {
            _container = container;
        }

        public PreperationState CreatePreperationState()
        {
            return new PreperationState(_container.Resolve<PreperationTriggerService>());
        }

        public StageProcessState CreateStageProcessState()
        {
            return new StageProcessState(_container.Resolve<StageProviderService>());
        }

        public WinState CreateWinState(GameplayInputArgs inputArgs)
        {
            return new WinState(
                _container.Resolve<IInputService>(),
                _container.Resolve<LevelsProgressionService>(),
                inputArgs,
                _container.Resolve<PlayerDataProvider>(),
                _container.Resolve<SceneSwitcherService>(),
                _container.Resolve<ICoroutinesPerformer>());
        }

        public DefeatState CreateDefeatState()
        {
            return new DefeatState(
                _container.Resolve<IInputService>(),
                _container.Resolve<SceneSwitcherService>(),
                _container.Resolve<ICoroutinesPerformer>());
        }

        public GameplayStateMachine CreateGameplayStateMachine(GameplayInputArgs gameplayInputArgs, ReactiveVariable<bool> resting = null)
        {
            if (gameplayInputArgs.Level != null)
            {
                return CreateL7StateMachine(gameplayInputArgs.Level.RewardGold, gameplayInputArgs.Level.RewardDiamond,
                    resting ?? new ReactiveVariable<bool>());
            }

            PreperationTriggerService preperationTriggerService = _container.Resolve<PreperationTriggerService>();
            StageProviderService stageProviderService = _container.Resolve<StageProviderService>();
            MainHeroHolderService mainHeroHolderService = _container.Resolve<MainHeroHolderService>();

            GameplayStateMachine coreLoopState = CreateCoreLoopState();

            DefeatState defeatState = CreateDefeatState();
            WinState winState = CreateWinState(gameplayInputArgs);

            ICompositeCondition coreLoopToWinStateCondition = new CompositeCondition()
                .Add(new FuncCondition(() => preperationTriggerService.HasMainHeroContact.Value))
                .Add(new FuncCondition(() => stageProviderService.CurrentStageResult.Value == StageResults.Completed))
                .Add(new FuncCondition(() => stageProviderService.HasNextStage() == false));

            ICompositeCondition coreLoopToDefeatStateCondition = new CompositeCondition()
                .Add(new FuncCondition(() =>
                {
                    if (mainHeroHolderService.MainHero != null)
                        return mainHeroHolderService.MainHero.IsDead.Value;

                    return false;
                }));

            GameplayStateMachine gameplayCycle = new GameplayStateMachine();

            gameplayCycle.AddState(coreLoopState);
            gameplayCycle.AddState(winState);
            gameplayCycle.AddState(defeatState);

            gameplayCycle.AddTransition(coreLoopState, winState, coreLoopToWinStateCondition);
            gameplayCycle.AddTransition(coreLoopState, defeatState, coreLoopToDefeatStateCondition);

            return gameplayCycle;
        }

        public GameplayStateMachine CreateCoreLoopState()
        {
            PreperationTriggerService preperationTriggerService = _container.Resolve<PreperationTriggerService>();
            StageProviderService stageProviderService = _container.Resolve<StageProviderService>();

            PreperationState preperationState = CreatePreperationState();
            StageProcessState stageProcessState = CreateStageProcessState();

            ICompositeCondition preperationToStageProcessCondition = new CompositeCondition()
                .Add(new FuncCondition(() => preperationTriggerService.HasMainHeroContact.Value))
                .Add(new FuncCondition(() => stageProviderService.HasNextStage()));

            FuncCondition stageProcessToPreperationCondition =
                new FuncCondition(() => stageProviderService.CurrentStageResult.Value == StageResults.Completed);

            GameplayStateMachine coreLoopState = new GameplayStateMachine();

            coreLoopState.AddState(preperationState);
            coreLoopState.AddState(stageProcessState);

            coreLoopState.AddTransition(preperationState, stageProcessState, preperationToStageProcessCondition);
            coreLoopState.AddTransition(stageProcessState, preperationState, stageProcessToPreperationCondition);

            return coreLoopState;
        }

        private GameplayStateMachine CreateL7StateMachine(int rewardGold, int rewardDiamond, ReactiveVariable<bool> isResting)
        {
            var stageProvider = _container.Resolve<StageProviderService>();
            var buildingHolder = _container.Resolve<BuildingHolderService>();
            var inputService = _container.Resolve<IInputService>();
            var restTimer = _container.Resolve<TimerService>();
            var pauseService = _container.Resolve<IPauseService>();
            var gameResultService = _container.Resolve<GameResultService>();

            var stageProcessState = new StageProcessState(stageProvider, buildingHolder, inputService, _container.Resolve<EntitiesLifeContext>(),
                new WaveStartHealEffect(_container.Resolve<RunBonusesSnapshot>()));
            var preperationState = new PreperationState(restTimer, inputService, _container.Resolve<PlacementService>(), isResting);
            var coreLoopStateMachine = new GameplayStateMachine(updateAfterTransition: false);
            coreLoopStateMachine.AddState(stageProcessState);
            coreLoopStateMachine.AddState(preperationState);
            coreLoopStateMachine.AddTransition(stageProcessState, preperationState, new FuncCondition(() =>
                stageProvider.CurrentStageResult.Value == StageResults.Completed && stageProvider.HasNextStage()));
            coreLoopStateMachine.AddTransition(preperationState, stageProcessState, new FuncCondition(() => restTimer.IsOver));

            var exit = _container.Resolve<GameplayRunExitService>();
            var popups = _container.Resolve<GameplayPopupService>();
            var stats = _container.Resolve<PlayerStatsService>();
            var winState = new WinState(pauseService, gameResultService, stageProvider,
                _container.Resolve<WalletService>(), stats, exit, popups, rewardGold, rewardDiamond);
            var defeatState = new DefeatState(pauseService, gameResultService, stageProvider, stats, exit, popups);
            var gameStateMachine = new GameplayStateMachine(updateAfterTransition: false);
            gameStateMachine.AddState(coreLoopStateMachine);
            gameStateMachine.AddState(defeatState);
            gameStateMachine.AddState(winState);
            gameStateMachine.AddTransition(coreLoopStateMachine, defeatState, new FuncCondition(() => buildingHolder.Building.CurrentHealth.Value <= 0));
            gameStateMachine.AddTransition(coreLoopStateMachine, winState, new FuncCondition(() =>
                stageProvider.CurrentStageNumber.Value > 0 && stageProvider.HasNextStage() == false
                && stageProvider.CurrentStageResult.Value == StageResults.Completed && buildingHolder.Building.CurrentHealth.Value > 0));

            return gameStateMachine;
        }
    }
}
