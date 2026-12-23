using UnityEngine.Localization.Settings;
using UnityEngine.Localization;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class PlacementPresenter : IPresenter
    {
        private readonly L7GameplayHudView _view;
        private readonly PlacementService _placement;
        private readonly IReadOnlyVariable<bool> _resting;

        private IDisposable _selectionSubscription;
        private IDisposable _restSubscription;

        public PlacementPresenter(L7GameplayHudView view, PlacementService placement,
            IReadOnlyVariable<bool> resting)
        {
            _view = view;
            _placement = placement;
            _resting = resting;
        }

        public void Initialize()
        {
            _view.InitializePlacement(_placement.GetCost(PlacementType.Mine), _placement.GetCost(PlacementType.Puddle),
                _placement.GetCost(PlacementType.Turret));

            _view.PlacementSelected += OnSelected;

            _selectionSubscription = _placement.Selected.Subscribe((_, value) => _view.ShowSelection(value));
            _restSubscription = _resting.Subscribe((_, value) => _view.SetPlacementVisible(value));

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            _view.ShowSelection(_placement.Selected.Value);
            _view.SetPlacementVisible(_resting.Value);
        }

        public void Dispose()
        {
            _view.PlacementSelected -= OnSelected;

            _view.DisposePlacement();

            _selectionSubscription?.Dispose();
            _restSubscription?.Dispose();

            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
        }

        private void OnSelected(PlacementType type) => _placement.Select(type);

        private void RenderCosts() => _view.ShowPlacementCosts(_placement.GetCost(PlacementType.Mine),
            _placement.GetCost(PlacementType.Puddle), _placement.GetCost(PlacementType.Turret));

        private void OnSelectedLocaleChanged(Locale _) => RenderCosts();
    }
}
