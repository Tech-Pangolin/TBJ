using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI.Popup
{
    public class SubscriptionPopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text message;
        [SerializeField] private TMP_Text btnTxt;
        [SerializeField] private Button subscribeButton;
        [SerializeField] private Button closeButton;

        private string subscriptionURL = "https://thebigjokerapp.com/";

        private void OnEnable()
        {
            closeButton.onClick.AddListener(Hide);
            subscribeButton.onClick.AddListener(Subscribe);
        }

        private void OnDisable()
        {
            closeButton.onClick.RemoveListener(Hide);
            subscribeButton.onClick.RemoveListener(Subscribe);
        }

        public void Show(string message, bool showCrossButton)
        {
            closeButton.gameObject.SetActive(showCrossButton);
            gameObject.SetActive(true);
            this.message.text = message;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Subscribe()
        {
            Application.OpenURL(subscriptionURL);
        }
        
    }
}