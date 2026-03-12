using System;
using Assets.SimpleSignIn.Google.Scripts;
using BigJoker.Api;
using BigJoker.Data;
using GF;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class LoginUI : UIBase
    {
        [SerializeField] private TMP_InputField emailInput;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private Button signUpButton;
        [SerializeField] private Button signInButton;
        [SerializeField] private Button forgotPasswordButton;
        [SerializeField] private Button googleSignInBtn;
        [SerializeField] private Button appleSignInBtn;
        [SerializeField] private Button facebookSignInBtn;
        public AppleLoginPopup appleLoginPopup;
        void Awake()
        {
#if UNITY_ANDROID
            appleSignInBtn.gameObject.SetActive(false);
            googleSignInBtn.gameObject.SetActive(true);
#elif UNITY_IOS
            appleSignInBtn.gameObject.SetActive(true);
            googleSignInBtn.gameObject.SetActive(true);
#endif
        }
        private void OnEnable()
        {
            appleLoginPopup.gameObject.SetActive(false);
            signUpButton.onClick.AddListener(OnSignUpButtonClick);
            signInButton.onClick.AddListener(OnSignInButtonClick);
            googleSignInBtn.AddListener(null, GoogleSign);
            appleSignInBtn.AddListener(null, AppleSignIn);
            forgotPasswordButton.onClick.AddListener(OnForgotPasswordButtonClick);
        }

        private void AppleSignIn()
        {
            AppleSignInManager.Instance.SignInWithApple((user) =>
            {
                if (user == null)
                {
                    //show poup login failed.
                    errorPopup.Show("Login failed..!");
                }
                else if (string.IsNullOrEmpty(user.email) || string.IsNullOrEmpty(user.name))
                {
                    //show custom poup
                    appleLoginPopup.ShowAppleLoginPopup((name, email) =>
                    {
                        user.name = name;
                        user.email = email;
                        HandleLogin(user);
                    });
                }
                else
                {
                    HandleLogin(user);
                }
            });
        }

        private void GoogleSign()
        {
            GoogleAuthManager.Instance.SignIn((user) =>
            {
                if (user == null)
                {
                    //show poup login failed.
                    errorPopup.Show("Login failed..!");
                }
                else
                {
                    HandleLogin(user);
                }
            });
        }
        private void HandleLogin(UserInfo user)
        {
            AuthApi.SocialLogin(new AuthApi.SocialLoginRequest(user.name, user.email, user.sub), (success, res) =>
            {
                if (success)
                {
                    PlayerPrefs.SetString(GameManager.tokenKey, res.ResponseData);
                    uiStateController.ChangeState(uiStateFactory.Home);
                    GetSubscription.CheckSubscriptionMethod();
                }
                else
                    errorPopup.Show(res.ResponseMessage);
            });
        }
        private void OnDisable()
        {
            signUpButton.onClick.RemoveListener(OnSignUpButtonClick);
            signInButton.onClick.RemoveListener(OnSignInButtonClick);
            forgotPasswordButton.onClick.RemoveListener(OnForgotPasswordButtonClick);
        }

        public override void Initialize()
        {
            base.Initialize();
            ProfileData.Delete();
            Clear(emailInput, passwordInput);
        }

        private void OnSignUpButtonClick()
        {
            // uiStateController.ChangeState(uiStateFactory.SignUp);
            Application.OpenURL("https://thebigjokerapp.com/register");
        }

        private void OnSignInButtonClick()
        {
            if (emailInput.text.Length == 0)
                errorPopup.Show("Please enter Email.");
            else if (passwordInput.text.Length == 0)
                errorPopup.Show("Please enter Password.");
            else
            {
                loadingPopup.Show();
                AuthApi.Login(new(emailInput.text, passwordInput.text), LoginResponse);
            }
        }

        private void LoginResponse(bool success, AuthApi.LoginResponseData data)
        {
            loadingPopup.Hide();

            if (success)
            {
                PlayerPrefs.SetString(GameManager.tokenKey, data.ResponseData.token);
                if (data.ResponseData.verified)
                {
                    uiStateController.ChangeState(uiStateFactory.Home);
                    GetSubscription.CheckSubscriptionMethod();
                }
                else
                {
                    uiStateController.ChangeState(uiStateFactory.VerifyOtp);
                }
            }
            else
                errorPopup.Show(data.ResponseMessage);
        }

        private void OnForgotPasswordButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.ForgotPassword);
        }
    }
}