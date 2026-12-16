using System;

namespace Assets._Project.Develop.Runtime.Meta.Features.DiamondShop
{
    public class PurchaseResult
    {
        public PurchaseResult(bool isSuccessful, string transactionId)
        {
            if (isSuccessful && string.IsNullOrWhiteSpace(transactionId))
                throw new ArgumentException("Successful purchase requires a transaction ID.", nameof(transactionId));

            IsSuccessful = isSuccessful;
            TransactionId = transactionId;
        }

        public bool IsSuccessful { get; }
        public string TransactionId { get; }
    }
}
