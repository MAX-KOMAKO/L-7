using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.DataManagment.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Meta.Features.Purchases
{
    public class PurchaseSaveCoordinator
    {
        private readonly PlayerDataProvider _dataProvider;
        private readonly ICoroutinesPerformer _coroutines;
        private readonly ReactiveEvent _changed = new();

        private Guid _activeOperationId;
        private bool _isNotifying;

        public PurchaseSaveCoordinator(PlayerDataProvider dataProvider, ICoroutinesPerformer coroutines)
        {
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
            _coroutines = coroutines ?? throw new ArgumentNullException(nameof(coroutines));
        }

        public IReadOnlyEvent Changed => _changed;
        public PurchaseStates State { get; private set; }
        public bool IsBusy => State == PurchaseStates.AwaitingResult || State == PurchaseStates.Applying || IsSaving;
        public bool IsSaving => State == PurchaseStates.Saving;
        public bool HasPendingSave => IsSaving || State == PurchaseStates.SaveFailed;
        public bool CanStartRun => State == PurchaseStates.Idle;

        public bool TryBegin(out Guid operationId)
        {
            operationId = Guid.Empty;

            if (_isNotifying || CanStartRun == false)
                return false;

            operationId = Guid.NewGuid();
            _activeOperationId = operationId;
            SetState(PurchaseStates.AwaitingResult);
            return true;
        }

        public bool IsAwaitingResult(Guid operationId)
            => State == PurchaseStates.AwaitingResult && operationId != Guid.Empty && _activeOperationId == operationId;

        public bool TryCancel(Guid operationId)
        {
            if (_isNotifying || IsAwaitingResult(operationId) == false)
                return false;

            _activeOperationId = Guid.Empty;
            SetState(PurchaseStates.Idle);
            return true;
        }

        public bool TryComplete(Guid operationId, Func<bool> tryApply)
        {
            if (tryApply == null)
                throw new ArgumentNullException(nameof(tryApply));

            if (_isNotifying || IsAwaitingResult(operationId) == false)
                return false;

            _activeOperationId = Guid.Empty;
            State = PurchaseStates.Applying;
            bool applied;

            try
            {
                applied = tryApply.Invoke();
            }
            catch
            {
                SetState(PurchaseStates.Idle);
                throw;
            }

            if (applied == false)
            {
                SetState(PurchaseStates.Idle);
                return false;
            }

            SetState(PurchaseStates.Saving);
            StartSave();
            return true;
        }

        public bool TryRetrySave()
        {
            if (_isNotifying || State != PurchaseStates.SaveFailed)
                return false;

            SetState(PurchaseStates.Saving);
            StartSave();
            return true;
        }

        private void StartSave()
        {
            try
            {
                _coroutines.StartPerform(Save());
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);

                if (IsSaving)
                    SetState(PurchaseStates.SaveFailed);
            }
        }

        private IEnumerator Save()
        {
            bool saved = false;
            Stack<IEnumerator> operations = new();
            operations.Push(_dataProvider.SaveAsync(() => saved = true));

            try
            {
                while (operations.Count > 0)
                {
                    IEnumerator operation = operations.Peek();
                    object step;

                    try
                    {
                        if (operation.MoveNext() == false)
                        {
                            operations.Pop();
                            (operation as IDisposable)?.Dispose();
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
                        operations.Push(nested);
                    else
                        yield return step;
                }
            }
            finally
            {
                DisposeOperations(operations);
                SetState(saved ? PurchaseStates.Idle : PurchaseStates.SaveFailed);
            }
        }

        private void DisposeOperations(Stack<IEnumerator> operations)
        {
            while (operations.Count > 0)
            {
                try
                {
                    (operations.Pop() as IDisposable)?.Dispose();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        private void SetState(PurchaseStates state)
        {
            State = state;
            _isNotifying = true;

            try
            {
                _changed.InvokeSafely(Debug.LogException);
            }
            finally
            {
                _isNotifying = false;
            }
        }
    }
}
