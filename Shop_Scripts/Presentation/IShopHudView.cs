namespace Shop
{
    public interface IShopHUDView
    {
        void SetCoins(int coins);
        void SetFeedback(string message);
        void PlaySuccessSound();
    }
}