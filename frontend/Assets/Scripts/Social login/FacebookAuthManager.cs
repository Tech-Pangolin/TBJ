using System;
using Assets.SimpleSignIn.Facebook.Scripts;
using UnityEngine;

namespace BigJoker
{
    public class FacebookAuthManager : Singleton<FacebookAuthManager>
    {
        public FacebookAuth FacebookAuth;
        private Action<UserInfo> facebookSigninAction;

        protected override void Awake()
        {
            canDestroy = false;
            base.Awake();
            FacebookAuth = new FacebookAuth();
        }
        public void SignIn(Action<UserInfo> complete)
        {
            this.facebookSigninAction = complete;
            FacebookAuth.SignIn(OnSignIn, caching: true);
        }

        private void OnSignIn(bool arg1, string arg2, UserInfo info)
        {
            facebookSigninAction?.Invoke(info);
        }
    }
}
