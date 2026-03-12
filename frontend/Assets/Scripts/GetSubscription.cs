using System;
using System.Collections;
using System.Collections.Generic;
using BigJoker.Api;
using BigJoker.UI.Popup;
using UnityEngine;

namespace BigJoker
{
    public class GetSubscription : MonoBehaviour
    {
        [SerializeField] private SubscriptionPopup subscriptionPopup;

        public static event Action CheckSubscriptionEvent;

        private void OnEnable()
        {
            CheckSubscriptionEvent += CheckSubscription;
        }

        private void OnDisable()
        {
            CheckSubscriptionEvent -= CheckSubscription;
        }

        private void Start()
        {
            if (!string.IsNullOrEmpty(PlayerPrefs.GetString(GameManager.tokenKey)))
            {
                Debug.Log("Token: " + PlayerPrefs.GetString(GameManager.tokenKey));
                CheckSubscription();
            }
        }

        public static void CheckSubscriptionMethod()
        {
            CheckSubscriptionEvent?.Invoke();
        }

        private void CheckSubscription()
        {
            AuthApi.GetSubscription(HandleGetSubscription);
        }

        private void HandleGetSubscription(bool success, AuthApi.GetSubscriptionResponse response)
        {
            if (success)
            {
                DateTime expiryDate = DateTime.Parse(response.ResponseData.SubscriptionEndDate);
                
                if (expiryDate < DateTime.Now.Date || expiryDate == DateTime.Now.Date)
                {
                    if (response.ResponseData.remark == "subscription purchased")
                    {
                        subscriptionPopup.Show(
                            "Your Subscription has expired.\n\nRenew your subscription to continue playing.", false);
                    }
                    else if(response.ResponseData.remark == "Free trial")
                    {
                        subscriptionPopup.Show(
                            "Your free trial has expired.\n\nPurchase subscription to continue playing.", false);
                    }
                }
                else if (expiryDate.Date == DateTime.Now.Date.AddDays(3))
                {
                    if (response.ResponseData.remark == "subscription purchased")
                    {
                        subscriptionPopup.Show(
                            "Your Subscription will expire in 3 days.\n\nRenew your subscription to continue playing.", true);
                    }
                    else if(response.ResponseData.remark == "Free trial")
                    {
                        subscriptionPopup.Show(
                            "Your free trial will expire in 3 days.\n\nPurchase subscription to continue playing." ,true);
                    }
                }
                else if (expiryDate.Date == DateTime.Now.Date.AddDays(2))
                {
                    if (response.ResponseData.remark == "subscription purchased")
                    {
                        subscriptionPopup.Show(
                            "Your Subscription will expire in 2 days.\n\nRenew your subscription to continue playing." ,true);
                    }
                    else if(response.ResponseData.remark == "Free trial")
                    {
                        subscriptionPopup.Show(
                            "Your free trial will expire in 2 days.\n\nPurchase subscription to continue playing." ,true);
                    }
                }
                else if (expiryDate.Date == DateTime.Now.Date.AddDays(1))
                {
                    if (response.ResponseData.remark == "subscription purchased")
                    {
                        subscriptionPopup.Show(
                            "Your Subscription will expire tomorrow.\n\nRenew your subscription to continue playing." ,true);
                    }
                    else if(response.ResponseData.remark == "Free trial")
                    {
                        subscriptionPopup.Show(
                            "Your free trial will expire tomorrow.\n\nPurchase subscription to continue playing." ,true);
                    }
                }

                /*Debug.Log(DateTime.Now.Date);
                Debug.Log(expiryDate.Date);
                Debug.Log(DateTime.Now.Date.AddDays(4));
                Debug.Log(expiryDate.Date.AddDays(4));
                Debug.Log("Expiring in 4 days");
                Debug.Log(DateTime.Now.Date.AddDays(3));
                Debug.Log(expiryDate.Date.AddDays(3));
                Debug.Log("Expiring in 3 days");
                Debug.Log(DateTime.Now.Date.AddDays(2));
                Debug.Log(expiryDate.Date.AddDays(2));
                Debug.Log("Expiring in 2 days");
                Debug.Log(DateTime.Now.Date.AddDays(1));
                Debug.Log(expiryDate.Date.AddDays(1));
                Debug.Log("Expiring Tomorrow");*/

            }
        }
    }
}
