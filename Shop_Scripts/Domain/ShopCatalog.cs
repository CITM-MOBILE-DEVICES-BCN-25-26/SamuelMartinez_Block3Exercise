using System;
using System.Collections.Generic;
using System.Linq;

namespace Shop
{
    public sealed class ShopCatalog
    {
        private readonly IReadOnlyDictionary<ShopItemType, IShopItem> items;

        public ShopCatalog(IEnumerable<IShopItem> shopItems)
        {
            if (shopItems == null)
                throw new ArgumentNullException(nameof(shopItems));

            var itemDictionary = shopItems.ToDictionary(item => item.Type);

            if (itemDictionary.Values.Any(item => item == null))
                throw new ArgumentException();

            items = itemDictionary;
        }

        public IShopItem GetItem(ShopItemType type)
        {
            if (!items.ContainsKey(type))
                throw new KeyNotFoundException();

            return items[type];
        }

        public IEnumerable<IShopItem> GetAllItems()
        {
            return items.Values;
        }
    }
}