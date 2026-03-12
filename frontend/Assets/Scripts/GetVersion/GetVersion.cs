using System;
using System.Collections;
using System.Collections.Generic;
using BigJoker.Api;
using BigJoker.UI.Popup;
using UnityEngine;

namespace BigJoker
{
    public class GetVersion : MonoBehaviour
    {
        [SerializeField] private GameVersionPopup gameVersionPopup;
        private object latestVersion;

        void Start()
        {
            AuthApi.GetVersion(HandleGetVersion);
        }

        private void HandleGetVersion(bool success, AuthApi.GetVersionResponse response)
        {
            if (success)
            {
                var currentVersion = new Version(Application.version);
#if UNITY_ANDROID
                var latestVersion = new Version(response.ResponseData.android_latest_version);
#elif UNITY_IOS
                var latestVersion = new Version(response.ResponseData.ios_latest_version);
#endif
                Debug.Log(currentVersion);
                Debug.Log(latestVersion);
                
                var result = currentVersion.CompareTo(latestVersion);
                Debug.Log(result);

                if (result < 0)
                {
                    gameVersionPopup.ShowVersionPopup("Your app is not upto date please update the app.");
                }
            }
        }
    }
}
