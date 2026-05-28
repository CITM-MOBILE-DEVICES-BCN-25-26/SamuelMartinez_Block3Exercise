namespace Shop
{
    public interface IShopItem
    {
        ShopItemType Type { get; }
        int Cost { get; }
        string Title { get; }

        PurchaseStatus CheckStatus(Player player);
        void Apply(Player player);
        string GetDetailsText(Player player);
    }
}