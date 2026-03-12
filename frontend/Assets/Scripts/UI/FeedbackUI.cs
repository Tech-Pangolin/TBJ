using BigJoker.Api;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class FeedbackUI : UIBase
    {
        [SerializeField] private TMP_InputField feedbackInput;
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

        private void OnBackButtonClick()
        {
            uiStateController.Back();
        }

        private void OnSubmitButtonClick()
        {
            if (feedbackInput.text.Length == 0)
                errorPopup.Show("Please enter Feedback.");
            else
                AuthApi.SendFeedback(new(feedbackInput.text), null);
        }
    }
}