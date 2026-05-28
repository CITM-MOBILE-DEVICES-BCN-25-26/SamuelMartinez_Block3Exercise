using System;

namespace Shop
{
    public sealed class Player
    {
        public int Coins { get; private set; }
        public int Level { get; private set; }
        public int BombUses { get; private set; }
        public int ShieldUses { get; private set; }
        public bool HasDoubleCoins { get; private set; }

        public Player(int coins, int level, int bombUses, int shieldUses, bool hasDoubleCoins)
        {
            if (coins < 0)
                throw new ArgumentOutOfRangeException(nameof(coins));
            if (level < 1)
                throw new ArgumentOutOfRangeException(nameof(level));
            if (bombUses < 0)
                throw new ArgumentOutOfRangeException(nameof(bombUses));
            if (shieldUses < 0)
                throw new ArgumentOutOfRangeException(nameof(shieldUses));

            Coins = coins;
            Level = level;
            BombUses = bombUses;
            ShieldUses = shieldUses;
            HasDoubleCoins = hasDoubleCoins;
        }

        public void SpendCoins(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));
            if (Coins < amount)
                throw new InvalidOperationException();

            Coins -= amount;
        }

        public void AddBombUse()
        {
            BombUses++;
        }

        public void AddShieldUse()
        {
            ShieldUses++;
        }

        public void UnlockDoubleCoins()
        {
            HasDoubleCoins = true;
        }
    }
}