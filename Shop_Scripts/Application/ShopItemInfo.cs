namespace Shop
{
    public sealed class ShopItemInfo
    {
        public int Cost { get; }
        public string Title { get; }
        public string DetailsText { get; }
        public bool CanBuy { get; }

        public ShopItemInfo(int cost, string title, string detailsText, bool canBuy)
        {
            Cost = cost;
            Title = title;
            DetailsText = detailsText;
            CanBuy = canBuy;
        }
    }
}