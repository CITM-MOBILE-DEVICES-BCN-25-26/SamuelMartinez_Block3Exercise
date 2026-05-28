using Shop;
using TMPro;
using UnityEngine;

namespace Shop
{
    public sealed class ShopHUDView : MonoBehaviour, IShopHUDView
    {
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private TextMeshProUGUI feedbackText;
        [SerializeField] private AudioSource audioSource;

        public void SetCoins(int coins)
        {
            coinsText.text = $"Coins: {coins}";
        }

        public void SetFeedback(string message)
        {
            feedbackText.text = message;
        }

        public void PlaySuccessSound()
        {
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }
    }
}