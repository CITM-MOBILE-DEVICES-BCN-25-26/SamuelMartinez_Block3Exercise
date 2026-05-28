using System.Collections.Generic;
using UnityEngine;

namespace Shop
{
    public sealed class ShopBootstrap : MonoBehaviour
    {
        [SerializeField] private ShopHUDView hudView;
        [SerializeField] private List<ShopItemView> itemViews;

        [SerializeField] private int bombCost = 100;
        [SerializeField] private int bombMaxUses = 3;
        [SerializeField] private int shieldCost = 150;
        [SerializeField] private int shieldMaxUses = 2;
        [SerializeField] private int doubleCoinsCost = 300;
        [SerializeField] private int doubleCoinsRequiredLevel = 5;

        private ShopPresenter presenter;

        private void Awake()
        {
            IPlayerRepository playerRepository = new PlayerPrefsPlayerRepository();
            ShopCatalog catalog = CreateShopCatalog();

            var getShopStatusUseCase = new GetShopStatusUseCase(playerRepository, catalog);
            var buyShopItemUseCase = new BuyShopItemUseCase(playerRepository, catalog);

            presenter = new ShopPresenter(
                hudView,
                itemViews,
                getShopStatusUseCase,
                buyShopItemUseCase);

            presenter.Initialize();
        }

        private void OnDestroy()
        {
            presenter?.Dispose();
        }

        private ShopCatalog CreateShopCatalog()
        {
            return new ShopCatalog(new List<IShopItem>
            {
                new BombShopItem(bombCost, bombMaxUses),
                new ShieldShopItem(shieldCost, shieldMaxUses),
                new DoubleCoinsShopItem(doubleCoinsCost, doubleCoinsRequiredLevel)
            });
        }
    }
}