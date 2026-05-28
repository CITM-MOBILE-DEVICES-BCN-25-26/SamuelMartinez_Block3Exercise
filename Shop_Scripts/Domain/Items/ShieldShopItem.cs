using System;

namespace Shop
{
    public sealed class ShieldShopItem : IShopItem
    {
        public ShopItemType Type => ShopItemType.Shield;
        public int Cost { get; }
        public string Title => "Shield";

        private readonly int maxUses;

        public ShieldShopItem(int cost, int maxUses)
        {
            if (cost < 0) throw new ArgumentOutOfRangeException(nameof(cost));
            if (maxUses <= 0) throw new ArgumentOutOfRangeException(nameof(maxUses));

            Cost = cost;
            this.maxUses = maxUses;
        }

        public PurchaseStatus CheckStatus(Player player)
        {
            if (player.Coins < Cost) return PurchaseStatus.NotEnoughCoins;
            if (player.ShieldUses >= maxUses) return PurchaseStatus.MaxUsesReached;
            return PurchaseStatus.Success;
        }

        public void Apply(Player player)
        {
            player.SpendCoins(Cost);
            player.AddShieldUse();
        }

        public string GetDetailsText(Player player)
        {
            return $"Uses: {player.ShieldUses}/{maxUses}";
        }
    }
}