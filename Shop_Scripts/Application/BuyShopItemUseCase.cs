using System;

namespace Shop
{
    public sealed class BuyShopItemUseCase
    {
        private readonly IPlayerRepository playerRepository;
        private readonly ShopCatalog catalog;

        public BuyShopItemUseCase(IPlayerRepository playerRepository, ShopCatalog catalog)
        {
            this.playerRepository = playerRepository ?? throw new ArgumentNullException(nameof(playerRepository));
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        public BuyItemResponse Execute(ShopItemType itemType)
        {
            Player player = playerRepository.Load();
            IShopItem item = catalog.GetItem(itemType);

            PurchaseStatus status = item.CheckStatus(player);

            if (status == PurchaseStatus.Success)
            {
                item.Apply(player);
                playerRepository.Save(player);
            }

            return new BuyItemResponse(itemType, status);
        }
    }
}