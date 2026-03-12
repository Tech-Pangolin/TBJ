using BigJoker.Api;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class SignUpUI : UIBase
    {
        [SerializeField] private TMP_InputField usernameInput;
        [SerializeField] private TMP_InputField emailInput;
        [SerializeField] private TMP_InputField phoneInput;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private TMP_InputField confirmPasswordInput;

        [SerializeField] private Button signUpButton;
        [SerializeField] private Button signInButton;

        private void OnEnable()
        {
            signUpButton.onClick.AddListener(OnSignUpButtonClick);
            signInButton.onClick.AddListener(OnSignInButtonClick);
        }

        private void OnDisable()
        {
            signUpButton.onClick.RemoveListener(OnSignUpButtonClick);
            signInButton.onClick.RemoveListener(OnSignInButtonClick);
        }

        public override void Initialize()
        {
            base.Initialize();
            Clear(phoneInput, emailInput, usernameInput, passwordInput, confirmPasswordInput);
        }

        private void OnSignUpButtonClick()
        {
            if (usernameInput.text.Length == 0)
                errorPopup.Show("Please enter Username.");
            else if (emailInput.text.Length == 0)
                errorPopup.Show("Please enter Email.");
            else if (passwordInput.text.Length == 0)
                errorPopup.Show("Please enter Password.");
            else if (confirmPasswordInput.text.Length == 0)
                errorPopup.Show("Please enter Confirm Password.");
            else if (passwordInput.text != confirmPasswordInput.text)
                errorPopup.Show("Passwords didn't match.");
            else if (!string.IsNullOrEmpty(phoneInput.text))
            {
                if (phoneInput.text.Length < 5 || phoneInput.text.Length > 15)
                {
                    errorPopup.Show("The mobile number length must be between 5 and 15.");
                }
                else
                {
                    loadingPopup.Show();
                    AuthApi.Register(new(usernameInput.text, emailInput.text, passwordInput.text, phoneInput.text), RegisterResponse);
                }
            }
            else
            {
                loadingPopup.Show();
                AuthApi.Register(new(usernameInput.text, emailInput.text, passwordInput.text, phoneInput.text), RegisterResponse);
            }
        }

        private void OnSignInButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Login);
        }

        private void RegisterResponse(bool success, AuthApi.RegisterResponseData data)
        {
            loadingPopup.Hide();

            if (success)
            {
                PlayerPrefs.SetString(GameManager.tokenKey, data.ResponseData.token);
                uiStateController.ChangeState(uiStateFactory.VerifyOtp);
            }
            else
                errorPopup.Show(data.ResponseMessage);
        }
    }
}