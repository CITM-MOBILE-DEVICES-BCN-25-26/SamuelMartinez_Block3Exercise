using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

namespace Shop
{
    public sealed class ShopItemView : MonoBehaviour, IShopItemView
    {
        [SerializeField] private ShopItemType itemType;
        [SerializeField] private Button purchaseButton;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private TextMeshProUGUI detailsText;
        [SerializeField] private TextMeshProUGUI buttonText;

        public ShopItemType ItemType => itemType;

        public event Action<ShopItemType> OnItemClicked;

        private void Awake()
        {
            purchaseButton.onClick.AddListener(OnButtonClicked);
        }

        public void SetInteractable(bool interactable)
        {
            purchaseButton.interactable = interactable;
        }

        public void SetTitle(string title)
        {
            if (titleText != null)
            {
                titleText.text = title;
            }
        }

        public void SetCostText(string text)
        {
            if (costText != null)
            {
                costText.text = text;
            }
        }

        public void SetDetailsText(string text)
        {
            if (detailsText != null)
            {
                detailsText.text = text;
            }
        }

        public void SetButtonText(string text)
        {
            if (buttonText != null)
            {
                buttonText.text = text;
            }
        }

        private void OnButtonClicked()
        {
            OnItemClicked?.Invoke(itemType);
        }

        private void OnDestroy()
        {
            purchaseButton.onClick.RemoveListener(OnButtonClicked);
        }
    }
}