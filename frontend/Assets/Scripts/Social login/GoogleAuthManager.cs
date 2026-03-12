using System;
using Assets.SimpleSignIn.Google.Scripts;
using UnityEngine;

namespace BigJoker
{
    public class GoogleAuthManager : Singleton<GoogleAuthManager>
    {
        public GoogleAuth GoogleAuth;
        private Action<UserInfo> OnSignInComplete;
        protected override void Awake()
        {
            canDestroy = false;
            base.Awake();
            GoogleAuth = new GoogleAuth();
        }
        public void SignIn(Action<UserInfo> complete)
        {
            OnSignInComplete = complete;
            GoogleAuth.SignIn(OnSignIn, caching: true);
        }

        private void OnSignIn(bool arg1, string arg2, UserInfo info)
        {
            OnSignInComplete?.Invoke(info);
        }
    }
}
