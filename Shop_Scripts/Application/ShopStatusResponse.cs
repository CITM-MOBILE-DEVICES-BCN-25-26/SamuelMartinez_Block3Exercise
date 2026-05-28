using System.Collections.Generic;

namespace Shop
{
    public sealed class ShopStatusResponse
    {
        public int CurrentCoins { get; }
        public IReadOnlyDictionary<ShopItemType, ShopItemInfo> Items { get; }

        public ShopStatusResponse(int currentCoins, IReadOnlyDictionary<ShopItemType, ShopItemInfo> items)
        {
            CurrentCoins = currentCoins;
            Items = items;
        }
    }
}