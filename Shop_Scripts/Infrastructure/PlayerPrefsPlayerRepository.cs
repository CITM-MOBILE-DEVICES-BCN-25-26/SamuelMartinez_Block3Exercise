using Shop;
using System;
using UnityEngine;

namespace Shop
{
    public sealed class PlayerPrefsPlayerRepository : IPlayerRepository
    {
        private const string CoinsKey = "Coins";
        private const string LevelKey = "PlayerLevel";
        private const string BombUsesKey = "BombUses";
        private const string ShieldUsesKey = "ShieldUses";
        private const string HasDoubleCoinsKey = "HasDoubleCoins";

        public Player Load()
        {
            int coins = PlayerPrefs.GetInt(CoinsKey, 500);
            int level = PlayerPrefs.GetInt(LevelKey, 1);
            int bombUses = PlayerPrefs.GetInt(BombUsesKey, 0);
            int shieldUses = PlayerPrefs.GetInt(ShieldUsesKey, 0);
            bool hasDoubleCoins = PlayerPrefs.GetInt(HasDoubleCoinsKey, 0) == 1;

            return new Player(coins, level, bombUses, shieldUses, hasDoubleCoins);
        }

        public void Save(Player player)
        {
            if (player == null)
                throw new ArgumentNullException(nameof(player));

            PlayerPrefs.SetInt(CoinsKey, player.Coins);
            PlayerPrefs.SetInt(LevelKey, player.Level);
            PlayerPrefs.SetInt(BombUsesKey, player.BombUses);
            PlayerPrefs.SetInt(ShieldUsesKey, player.ShieldUses);
            PlayerPrefs.SetInt(HasDoubleCoinsKey, player.HasDoubleCoins ? 1 : 0);

            PlayerPrefs.Save();
        }
    }
}