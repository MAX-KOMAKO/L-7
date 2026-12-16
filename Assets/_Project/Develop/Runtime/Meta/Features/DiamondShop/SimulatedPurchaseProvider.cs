using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using System;
using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Meta.Features.DiamondShop
{
    public class SimulatedPurchaseProvider : IPurchaseProvider
    {
        private const float ConfirmationDelay = 1.5f;

        private readonly ICoroutinesPerformer _coroutines;

        public SimulatedPurchaseProvider(ICoroutinesPerformer coroutines)
            => _coroutines = coroutines ?? throw new ArgumentNullException(nameof(coroutines));

        public void PurchaseAsync(string productId, Action<PurchaseResult> onCompleted)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Product ID is required.", nameof(productId));

            if (onCompleted == null)
                throw new ArgumentNullException(nameof(onCompleted));

            _coroutines.StartPerform(Confirm(onCompleted));
        }

        private IEnumerator Confirm(Action<PurchaseResult> onCompleted)
        {
            yield return new WaitForSecondsRealtime(ConfirmationDelay);
            onCompleted?.Invoke(new PurchaseResult(true, Guid.NewGuid().ToString()));
        }
    }
}
