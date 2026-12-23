using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature
{
    public class StageProviderService : IDisposable
    {
        private readonly ReactiveVariable<int> _currentStageNumber = new();
        private readonly ReactiveVariable<StageResults> _currentStageResult = new(StageResults.Uncompleted);
        private readonly LevelConfig _levelConfig;
        private readonly StagesFactory _stagesFactory;

        private IStage _currentStage;
        private IDisposable _stageEndedSubscription;
        private bool _hasStarted;
        private bool _isDisposed;

        public StageProviderService(LevelConfig levelConfig, StagesFactory stagesFactory)
        {
            _levelConfig = levelConfig;
            _stagesFactory = stagesFactory;
        }

        public IReadOnlyVariable<int> CurrentStageNumber => _currentStageNumber;
        public IReadOnlyVariable<StageResults> CurrentStageResult => _currentStageResult;

        public int StagesCount => _levelConfig.StageConfigs.Count;

        public int CompletedStagesCount
        {
            get
            {
                int completedStages = CurrentStageNumber.Value;

                if (CurrentStageResult.Value != StageResults.Completed)
                    completedStages--;

                return Math.Max(0, Math.Min(completedStages, StagesCount));
            }
        }

        public bool HasNextStage() => _isDisposed == false && CurrentStageNumber.Value < StagesCount;

        public void SwitchToNext()
        {
            if (HasNextStage() == false)
            {
                throw new InvalidOperationException("There is no next stage.");
            }

            DisposeCurrent();

            int stageIndex = _currentStageNumber.Value;

            _currentStage = _stagesFactory.Create(_levelConfig.StageConfigs[stageIndex], _levelConfig);

            _hasStarted = false;
            _currentStageResult.Value = StageResults.Uncompleted;
            _currentStageNumber.Value = stageIndex + 1;
        }

        public void StartCurrent()
        {
            if (_currentStage == null || _hasStarted)
            {
                throw new InvalidOperationException("A selected stage can only start once.");
            }

            _hasStarted = true;

            _stageEndedSubscription = _currentStage.Completed.Subscribe(OnStageCompleted);

            _currentStage.Start();
        }

        public void UpdateCurrent(float deltaTime) => _currentStage?.Update(deltaTime);

        public void CleanupCurrent()
        {
            _stageEndedSubscription?.Dispose();
            _stageEndedSubscription = null;
            _currentStage?.Cleanup();
        }

        public void Dispose()
        {
            _isDisposed = true;
            DisposeCurrent();
        }

        private void OnStageCompleted() => _currentStageResult.Value = StageResults.Completed;

        internal void DisposeCurrent()
        {
            CleanupCurrent();
            _currentStage?.Dispose();
            _currentStage = null;
        }
    }
}
