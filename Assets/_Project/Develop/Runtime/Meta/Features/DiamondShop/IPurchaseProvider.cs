using System;

namespace Assets._Project.Develop.Runtime.Meta.Features.DiamondShop
{
    public interface IPurchaseProvider
    {
        void PurchaseAsync(string productId, Action<PurchaseResult> onCompleted);
    }
}
