using System;

namespace Shop
{
    public interface IShopItemView
    {
        ShopItemType ItemType { get; }
        event Action<ShopItemType> OnItemClicked;

        void SetInteractable(bool interactable);
        void SetTitle(string title);
        void SetCostText(string costText);
        void SetDetailsText(string detailsText);
        void SetButtonText(string detailsText);
    }
}