using UnityEngine;
using AppleAuth;
using AppleAuth.Enums;
using AppleAuth.Interfaces;
using AppleAuth.Native;
using AppleAuth.Extensions;
using System;
using Assets.SimpleSignIn.Google.Scripts;
namespace BigJoker
{
    public class AppleSignInManager : Singleton<AppleSignInManager>
    {
        private IAppleAuthManager appleAuthManager;
        protected override void Awake()
        {
            canDestroy = false;
            base.Awake();
        }
        void Start()
        {
            if (AppleAuthManager.IsCurrentPlatformSupported)
            {
                var deserializer = new PayloadDeserializer();
                appleAuthManager = new AppleAuthManager(deserializer);
            }
        }

        void Update()
        {
            appleAuthManager?.Update();
        }

        public void SignInWithApple(Action<UserInfo> complete)
        {
            var loginArgs = new AppleAuthLoginArgs(
                LoginOptions.IncludeEmail | LoginOptions.IncludeFullName
            );

            appleAuthManager.LoginWithAppleId(
                loginArgs,
                credential =>
                {
                    var appleIdCredential = credential as IAppleIDCredential;

                    string userId = appleIdCredential.User;
                    string email = null;
                    string fullName = null;
                    try
                    {
                        fullName = appleIdCredential.FullName?.GivenName;
                    }
                    catch (Exception e)
                    {
                        if (string.IsNullOrEmpty(fullName))
                        {
                            fullName = "Player";
                        }
                    }
                    try
                    {
                        email = appleIdCredential.Email;       // First time only
                    }
                    catch (Exception e){}
                    string identityToken = System.Text.Encoding.UTF8.GetString(
                        appleIdCredential.IdentityToken
                    );

                    Debug.Log("Apple User ID: " + userId);
                    complete?.Invoke(new UserInfo(userId, fullName, email));

                },
                error =>
                {
                    Debug.LogError("Apple Sign-In failed: " + error);
                    complete?.Invoke(null);
                }
            );
        }
    }
}