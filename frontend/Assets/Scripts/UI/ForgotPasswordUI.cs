using BigJoker.Api;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class ForgotPasswordUI : UIBase
    {
        [SerializeField] private TMP_InputField emailInput;
        [SerializeField] private Button verifyOtpButton;
        [SerializeField] private Button signInButton;

        private void OnEnable()
        {
            verifyOtpButton.onClick.AddListener(VerifyOtpButtonClick);
            signInButton.onClick.AddListener(OnSignInButtonClick);
        }

        private void OnDisable()
        {
            verifyOtpButton.onClick.RemoveListener(VerifyOtpButtonClick);
            signInButton.onClick.RemoveListener(OnSignInButtonClick);
        }

        public override void Initialize()
        {
            base.Initialize();
            Clear(emailInput);
        }

        private void VerifyOtpButtonClick()
        {
            if (emailInput.text.Length == 0)
                errorPopup.Show("Please enter Email.");
            else
            {
                loadingPopup.Show();
                AuthApi.ForgotPassword(new(emailInput.text), ForgotPasswordHandler);
            }
        }

        private void ForgotPasswordHandler(bool success, AuthApi.ForgotPasswordResponseData data)
        {
            loadingPopup.Hide();

            if (success)
                uiStateController.ChangeState(uiStateFactory.VerifyOtp);
            else
                errorPopup.Show(data.ResponseMessage);
        }

        private void OnSignInButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Login);
        }
    }
}