using System;

namespace Shop
{
    public sealed class BombShopItem : IShopItem
    {
        public ShopItemType Type => ShopItemType.Bomb;
        public int Cost { get; }
        public string Title => "Bomb";

        private readonly int maxUses;

        public BombShopItem(int cost, int maxUses)
        {
            if (cost < 0) throw new ArgumentOutOfRangeException(nameof(cost));
            if (maxUses <= 0) throw new ArgumentOutOfRangeException(nameof(maxUses));

            Cost = cost;
            this.maxUses = maxUses;
        }

        public PurchaseStatus CheckStatus(Player player)
        {
            if (player.Coins < Cost) return PurchaseStatus.NotEnoughCoins;
            if (player.BombUses >= maxUses) return PurchaseStatus.MaxUsesReached;
            return PurchaseStatus.Success;
        }

        public void Apply(Player player)
        {
            player.SpendCoins(Cost);
            player.AddBombUse();
        }

        public string GetDetailsText(Player player)
        {
            return $"Uses: {player.BombUses}/{maxUses}";
        }
    }
}