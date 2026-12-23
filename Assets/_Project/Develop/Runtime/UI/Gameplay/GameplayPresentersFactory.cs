using Assets._Project.Develop.Runtime.Utilities.Audio;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentUpgrades;
using Assets._Project.Develop.Runtime.Utilities.Timer;

using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;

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
            GameplayStatesContext states = _container.Resolve<GameplayStatesContext>();
            GameResultService result = _container.Resolve<GameResultService>();
            IPresenter[] children =
            {
                new HealthPresenter(view, building),
                new GoldPresenter(view, _container.Resolve<WalletService>().GetCurrency(CurrencyTypes.Gold)),
                new WavesAndRestPresenter(view, _container.Resolve<StageProviderService>(), _container.Resolve<TimerService>(), states.IsResting, campaignLevelNumber),
                new PlacementPresenter(view, _container.Resolve<PlacementService>(), states.IsResting),
                new RunBonusesPresenter(view, _container.Resolve<RunBonusesSnapshot>(), result),
                new ExitConfirmationPresenter(view, _container.Resolve<GameplayRunExitService>(), result, _container.Resolve<IAudioPlayer>())
            };

            return new L7GameplayHudPresenter(children);
        }

        public GameplayResultPopupPresenter CreateResultPopup(GameplayResultPopupView view)
        {
            return new GameplayResultPopupPresenter(view, _container.Resolve<GameResultService>(),
                _container.Resolve<GameplayRunExitService>(), _container.Resolve<StageProviderService>(), _container.Resolve<IAudioPlayer>(), _container.Resolve<ICoroutinesPerformer>());
        }
    }
}
