using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BigJoker.UI.Popup
{
    public class PermissionPopup : MonoBehaviour
    {
        [SerializeField] private Image image;

        [SerializeField] private Sprite[] images;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text body;
        [SerializeField] private Button noButton;
        [SerializeField] private Button yesButton;

        private void OnEnable()
        {
            noButton.onClick.AddListener(OnNoButtonClick);
            yesButton.onClick.AddListener(OnYesButtonClick);
        }

        private void OnDisable()
        {
            noButton.onClick.RemoveListener(OnNoButtonClick);
            yesButton.onClick.RemoveListener(OnYesButtonClick);
        }

        private void OnNoButtonClick()
        {
            yesButton.onClick.RemoveAllListeners();
            Disable();
        }

        private void OnYesButtonClick()
        {
            yesButton.onClick.RemoveAllListeners();
            Disable();
        }

        private void Enable()
        {
            gameObject.SetActive(true);
        }

        private void Disable()
        {
            gameObject.SetActive(false);
        }

        public void ShowDeleteAccountPopup(UnityAction yesButtonClick)
        {
            Enable();
            image.sprite = images[0];
            title.text = "Delete Account";
            body.text = @"Are you sure you want to
Delete your account?";

            if (yesButtonClick != null)
                yesButton.onClick.AddListener(yesButtonClick);
        }

        public void ShowLogoutPopup(UnityAction yesButtonClick)
        {
            Enable();
            image.sprite = images[1];
            title.text = "Logout";
            body.text = "Are you sure you want to logout?";

            if (yesButtonClick != null)
                yesButton.onClick.AddListener(yesButtonClick);
        }

        public void ShowCloseGamePopup(UnityAction yesButtonClick)
        {
            Enable();
            image.sprite = images[4];
            title.text = "Home";
            body.text = "Are you sure you want to go to Home Screen?";

            if (yesButtonClick != null)
                yesButton.onClick.AddListener(yesButtonClick);
        }
    }
}