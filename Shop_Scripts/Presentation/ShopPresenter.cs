using System;
using System.Collections.Generic;

namespace Shop
{
    public sealed class ShopPresenter : IDisposable
    {
        private readonly IShopHUDView hudView;
        private readonly IEnumerable<IShopItemView> itemViews;
        private readonly GetShopStatusUseCase getShopStatusUseCase;
        private readonly BuyShopItemUseCase buyShopItemUseCase;

        public ShopPresenter(
            IShopHUDView hudView,
            IEnumerable<IShopItemView> itemViews,
            GetShopStatusUseCase getShopStatusUseCase,
            BuyShopItemUseCase buyShopItemUseCase)
        {
            this.hudView = hudView ?? throw new ArgumentNullException(nameof(hudView));
            this.itemViews = itemViews ?? throw new ArgumentNullException(nameof(itemViews));
            this.getShopStatusUseCase = getShopStatusUseCase ?? throw new ArgumentNullException(nameof(getShopStatusUseCase));
            this.buyShopItemUseCase = buyShopItemUseCase ?? throw new ArgumentNullException(nameof(buyShopItemUseCase));
        }

        public void Initialize()
        {
            foreach (var itemView in itemViews)
            {
                itemView.OnItemClicked += HandleItemClicked;
            }

            RefreshStatus();
            hudView.SetFeedback("Select an item to buy.");
        }

        public void Dispose()
        {
            foreach (var itemView in itemViews)
            {
                itemView.OnItemClicked -= HandleItemClicked;
            }
        }

        private void HandleItemClicked(ShopItemType itemType)
        {
            BuyItemResponse response = buyShopItemUseCase.Execute(itemType);

            hudView.SetFeedback(GetFeedbackFor(response));

            if (response.Success)
            {
                hudView.PlaySuccessSound();
            }

            RefreshStatus();
        }

        private void RefreshStatus()
        {
            ShopStatusResponse status = getShopStatusUseCase.Execute();

            hudView.SetCoins(status.CurrentCoins);

            foreach (var itemView in itemViews)
            {
                UpdateItemDisplay(itemView, status);
            }
        }

        private void UpdateItemDisplay(IShopItemView itemView, ShopStatusResponse status)
        {
            if (status.Items.TryGetValue(itemView.ItemType, out ShopItemInfo itemInfo))
            {
                itemView.SetInteractable(itemInfo.CanBuy);
                itemView.SetTitle(itemInfo.Title);
                itemView.SetCostText($"Cost: {itemInfo.Cost} coins");
                itemView.SetDetailsText(itemInfo.DetailsText);
                itemView.SetButtonText("Buy " + itemInfo.Title);
            }
        }

        private string GetFeedbackFor(BuyItemResponse response)
        {
            string itemName = response.ItemType.ToString();

            switch (response.Status)
            {
                case PurchaseStatus.Success:
                    return $"{itemName} purchased!";
                case PurchaseStatus.NotEnoughCoins:
                    return $"Not enough coins for {itemName}";
                case PurchaseStatus.MaxUsesReached:
                    return $"{itemName} already at max uses";
                case PurchaseStatus.RequiredLevelNotReached:
                    return $"Need level 5 for {itemName}";
                case PurchaseStatus.AlreadyOwned:
                    return $"{itemName} already purchased";
                default:
                    throw new ArgumentOutOfRangeException(nameof(response.Status), response.Status, null);
            }
        }
    }
}