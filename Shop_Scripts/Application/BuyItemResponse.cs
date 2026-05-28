namespace Shop
{
    public sealed class BuyItemResponse
    {
        public ShopItemType ItemType { get; }
        public PurchaseStatus Status { get; }
        public bool Success => Status == PurchaseStatus.Success;

        public BuyItemResponse(ShopItemType itemType, PurchaseStatus status)
        {
            ItemType = itemType;
            Status = status;
        }
    }
}