using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;

namespace Assets._Project.Develop.Runtime.UI.MainMenu.HowToPlayPopup
{
    public class HowToPlayPopupPresenter : PopupPresenterBase
    {
        private const string Instructions = "During a wave: left-click the field to blast enemies.\n\n"
            + "Between waves: left-click to place mines using gold.\n\n"
            + "Protect the tower through all waves. Win to earn gold.";

        private readonly HowToPlayPopupView _view;

        public HowToPlayPopupPresenter(HowToPlayPopupView view, ICoroutinesPerformer coroutinesPerformer)
            : base(coroutinesPerformer)
        {
            _view = view;
        }

        protected override PopupViewBase PopupView => _view;

        public override void Initialize()
        {
            base.Initialize();
            _view.SetText(Instructions);
        }
    }
}
