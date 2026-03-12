using BigJoker.Api;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class ResetPasswordUI : UIBase
    {
        [SerializeField] private TMP_InputField newPasswordInput;
        [SerializeField] private TMP_InputField confirmPasswordInput;

        [SerializeField] private Button backButton;
        [SerializeField] private Button submitButton;

        private void OnEnable()
        {
            backButton.onClick.AddListener(OnBackButtonClick);
            submitButton.onClick.AddListener(OnSubmitButtonClick);
        }

        private void OnDisable()
        {
            backButton.onClick.RemoveListener(OnBackButtonClick);
            submitButton.onClick.RemoveListener(OnSubmitButtonClick);
        }

        public override void Initialize()
        {
            base.Initialize();
            Clear(newPasswordInput, confirmPasswordInput);
        }

        private void OnBackButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Login);
        }

        private void OnSubmitButtonClick()
        {
            if (newPasswordInput.text.Length == 0)
                errorPopup.Show("Please enter New Password.");
            else if (confirmPasswordInput.text.Length == 0)
                errorPopup.Show("Please enter Confirm Password.");
            else if (newPasswordInput.text != confirmPasswordInput.text)
                errorPopup.Show("Passwords didn't match.");
            else
            {
                loadingPopup.Show();
                AuthApi.UpdatePassword(new(newPasswordInput.text), (success, data) =>
                {
                    loadingPopup.Hide();
                    if (success)
                    {
                        PlayerPrefs.GetString(GameManager.tokenKey, "");
                        uiStateController.ChangeState(uiStateFactory.Login);
                    }
                    else
                        errorPopup.Show(data.ResponseMessage);
                });
            }
        }
    }
}