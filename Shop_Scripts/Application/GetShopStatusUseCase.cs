using System;
using System.Collections.Generic;

namespace Shop
{
    public sealed class GetShopStatusUseCase
    {
        private readonly IPlayerRepository playerRepository;
        private readonly ShopCatalog catalog;

        public GetShopStatusUseCase(IPlayerRepository playerRepository, ShopCatalog catalog)
        {
            this.playerRepository = playerRepository ?? throw new ArgumentNullException(nameof(playerRepository));
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        public ShopStatusResponse Execute()
        {
            Player player = playerRepository.Load();
            var itemsInfo = new Dictionary<ShopItemType, ShopItemInfo>();

            foreach (var item in catalog.GetAllItems())
            {
                bool canBuy = item.CheckStatus(player) == PurchaseStatus.Success;

                itemsInfo[item.Type] = new ShopItemInfo(
                    item.Cost,
                    item.Title,
                    item.GetDetailsText(player),
                    canBuy
                );
            }

            return new ShopStatusResponse(player.Coins, itemsInfo);
        }
    }
}