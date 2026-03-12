using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

namespace BigJoker.UI.Popup
{
    public class BidPopup : MonoBehaviour
    {
        [SerializeField] private TMP_InputField bidInput;
        [SerializeField] private Button placeBidButton;
        
        private Timer timer;
        
        private void OnEnable()
        {
            placeBidButton.onClick.AddListener(OnPlaceBidButtonClick);
            BidTimer();
        }

        private void OnDisable()
        {
            timer.Stop();
            placeBidButton.onClick.RemoveListener(OnPlaceBidButtonClick);
        }

        public event Action<int> BidSet;

        private void OnPlaceBidButtonClick()
        {
            BidSet?.Invoke(Convert.ToInt32(bidInput.text));
            bidInput.text = "";
        }

        private void BidTimer()
        {
            timer = new Timer(30000);
            timer.Elapsed += () =>
            {
                bidInput.text = "0";
                OnPlaceBidButtonClick();
                timer.Dispose();
            };
            timer.Start();
        }
    }
}