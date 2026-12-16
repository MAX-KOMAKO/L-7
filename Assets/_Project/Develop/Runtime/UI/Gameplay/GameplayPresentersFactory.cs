using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Utilities.Timer;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayPresentersFactory
    {
        private readonly DIContainer _container;

        public GameplayPresentersFactory(DIContainer container)
        {
            _container = container;
        }

        public L7GameplayHudPresenter CreateHudPresenter(L7GameplayHudView view, Entity building, int campaignLevelNumber)
        {
            return new L7GameplayHudPresenter(
                view,
                building,
                _container.Resolve<WalletService>(),
                _container.Resolve<StageProviderService>(),
                _container.Resolve<TimerService>(),
                _container.Resolve<GameplayStatesContext>(),
                _container.Resolve<GameResultService>(),
                _container.Resolve<IAudioPlayer>(),
                _container.Resolve<PlacementService>(),
                _container.Resolve<RunBonusesSnapshot>(),
                campaignLevelNumber,
                _container.Resolve<IPauseService>(), _container.Resolve<LocalizationService>());
        }
    }
}
