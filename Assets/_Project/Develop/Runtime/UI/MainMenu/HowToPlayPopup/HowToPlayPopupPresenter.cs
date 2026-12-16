using Assets._Project.Develop.Runtime.Utilities.Settings;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;

namespace Assets._Project.Develop.Runtime.UI.MainMenu.HowToPlayPopup
{
    public class HowToPlayPopupPresenter : PopupPresenterBase
    {
        private const string Instructions = "Во время волны нажимайте ЛКМ на игровое поле, чтобы взрывать противников.\n\n"
            + "Между волнами выберите мину, турель или токсичную лужу и нажмите на поле для размещения за золото.\n\n"
            + "В кампании шесть уровней по три волны. За каждую завершённую волну даётся одна звезда. "
            + "Следующий уровень открывается после получения хотя бы одной звезды на предыдущем, даже при поражении. "
            + "Сохраняется лучший результат уровня. На каждом новом уровне противников вдвое больше. "
            + "Победа за все три волны приносит золото и алмазы.\n\n"
            + "Между боями повышайте мощность улучшений и покупайте заряды за алмазы. Один заряд действует на все три волны и расходуется при победе или поражении. Без заряда бонус не действует. В магазине алмазов действует тестовая оплата без списания реальных денег.";

        private const string EnglishInstructions = "During a wave, left-click the battlefield to blast enemies.\n\n"
            + "Between waves, select a mine, turret or toxic puddle, then click the battlefield to place it using gold.\n\n"
            + "The campaign has six levels, each with three waves. Each completed wave earns one star. "
            + "The next level unlocks after earning at least one star on the previous level, even in defeat. "
            + "Your best result is saved. Each new level has twice as many enemies. "
            + "Winning all three waves earns gold and diamonds.\n\n"
            + "Between battles, upgrade ability power and buy charges with diamonds. One charge lasts all three waves and is spent on victory or defeat. Without a charge the ability is inactive. The diamond shop uses simulated payments; no real money is charged.";

        private readonly HowToPlayPopupView _view;
        private readonly LocalizationService _localization;

        public HowToPlayPopupPresenter(HowToPlayPopupView view, ICoroutinesPerformer coroutinesPerformer, LocalizationService localization)
            : base(coroutinesPerformer)
        {
            _view = view;
            _localization = localization;
        }

        protected override PopupViewBase PopupView => _view;

        public override void Initialize()
        {
            base.Initialize();
            _view.SetText(_localization.Text(Instructions, EnglishInstructions));
        }
    }
}
