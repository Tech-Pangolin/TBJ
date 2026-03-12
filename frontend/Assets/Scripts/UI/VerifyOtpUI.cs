using System.Collections;
using BigJoker.Api;
using BigJoker.FiniteStateMachine.States;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class VerifyOtpUI : UIBase
    {
        [SerializeField] private TMP_InputField otpInput;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button verifyOtpButton;
        [SerializeField] private Button resendOtpButton;

        private TMP_Text resendOtpButtonText;
        private int seconds;
        private State previousState;

        private void Start()
        {
            resendOtpButtonText = resendOtpButton.GetComponentInChildren<TMP_Text>();
            resendOtpButtonText.fontWeight = FontWeight.SemiBold;
        }

        private void OnEnable()
        {
            closeButton.onClick.AddListener(OnCloseButtonClick);
            verifyOtpButton.onClick.AddListener(OnVerifyOtpButtonClick);
            resendOtpButton.onClick.AddListener(OnResendOtpButtonClick);
        }

        private void OnDisable()
        {
            closeButton.onClick.RemoveListener(OnCloseButtonClick);
            verifyOtpButton.onClick.RemoveListener(OnVerifyOtpButtonClick);
            resendOtpButton.onClick.RemoveListener(OnResendOtpButtonClick);
        }

        public override void Initialize()
        {
            base.Initialize();
            uiStateController.StateChanged += OnStateChanged;

            Clear(otpInput);
            Reset();
        }

        public override void DeInitialize()
        {
            base.DeInitialize();
            uiStateController.StateChanged -= OnStateChanged;
            StopAllCoroutines();
        }

        private void OnStateChanged(State previous, State currentState)
        {
            previousState = previous;
        }

        private void OnCloseButtonClick()
        {
            if(previousState is SignUpState || previousState is LoginState)
                uiStateController.ChangeState(uiStateFactory.Login);
            
            if(previousState is ForgotPasswordState)
                uiStateController.ChangeState(uiStateFactory.ForgotPassword);
        }

        private void OnVerifyOtpButtonClick()
        {
            if (otpInput.text.Length == 0)
                errorPopup.Show("Please enter OTP.");
            loadingPopup.Show();
            AuthApi.VerifyOtp(new(otpInput.text), VerifyOtpResponse);
        }

        private void VerifyOtpResponse(bool success, AuthApi.VerifyOtpResponseData data)
        {
            loadingPopup.Hide();
            if (success)
            {
                PlayerPrefs.SetString(GameManager.tokenKey, data.ResponseData.token);
                
                if (previousState is SignUpState || previousState is LoginState)
                {
                    uiStateController.ChangeState(uiStateFactory.Home);
                    GetSubscription.CheckSubscriptionMethod();
                }

                if (previousState is ForgotPasswordState)
                    uiStateController.ChangeState(uiStateFactory.ResetPassword);
            }
            else
                errorPopup.Show(data.ResponseMessage);
        }

        private void OnResendOtpButtonClick()
        {
            resendOtpButton.interactable = false;
            StartCoroutine(Timer());
            AuthApi.ResendOtp();
        }

        private void Reset()
        {
            seconds = 30;
            resendOtpButtonText.text = "Resend OTP";
            resendOtpButton.interactable = true;
        }

        private IEnumerator Timer()
        {
            while (seconds > 0)
            {
                resendOtpButtonText.text = $"Resend in {seconds}s";
                yield return new WaitForSeconds(1);
                seconds--;
            }

            Reset();
        }
    }
}