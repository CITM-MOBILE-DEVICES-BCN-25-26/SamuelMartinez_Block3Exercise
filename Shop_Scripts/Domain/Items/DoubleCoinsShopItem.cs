using System;

namespace Shop
{
    public sealed class DoubleCoinsShopItem : IShopItem
    {
        public ShopItemType Type => ShopItemType.DoubleCoins;
        public int Cost { get; }
        public string Title => "Double Coins";

        private readonly int requiredLevel;

        public DoubleCoinsShopItem(int cost, int requiredLevel)
        {
            if (cost < 0) throw new ArgumentOutOfRangeException(nameof(cost));
            if (requiredLevel < 1) throw new ArgumentOutOfRangeException(nameof(requiredLevel));

            Cost = cost;
            this.requiredLevel = requiredLevel;
        }

        public PurchaseStatus CheckStatus(Player player)
        {
            if (player.Coins < Cost) return PurchaseStatus.NotEnoughCoins;
            if (player.Level < requiredLevel) return PurchaseStatus.RequiredLevelNotReached;
            if (player.HasDoubleCoins) return PurchaseStatus.AlreadyOwned;
            return PurchaseStatus.Success;
        }

        public void Apply(Player player)
        {
            player.SpendCoins(Cost);
            player.UnlockDoubleCoins();
        }

        public string GetDetailsText(Player player)
        {
            return player.HasDoubleCoins ? "Already Owned" : $"Requires Level: {requiredLevel}";
        }
    }
}