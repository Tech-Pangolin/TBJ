using BigJoker.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI.Popup
{
    public class ErrorPopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text message;
        [SerializeField] private Button backButton;

        private void OnEnable()
        {
            backButton.onClick.AddListener(OnBackButtonClick);
        }

        private void OnDisable()
        {
            backButton.onClick.RemoveAllListeners();
        }

        private void OnBackButtonClick()
        {
            Hide();
        }

        public void Show(string errorMessage)
        {
            gameObject.SetActive(true);
            backButton.gameObject.SetActive(true);
            message.text = errorMessage;
            if (errorMessage == "Could not find a Team to match with.")
            {
                GameInfoPopup.Instance.DeactivateGameInfoPopup();
                backButton.onClick.AddListener(GameInfoPopup.Instance.DeactivateGameInfoPopup);
            }
        }

        public void ShowInternetError(string errorMessage)
        {
            gameObject.SetActive(true);
            backButton.gameObject.SetActive(false);
            message.text = errorMessage;
        }

        public void Hide()
        {
            if(GameData.IsInternetConnected)
                gameObject.SetActive(false);
            else
            {
                backButton.gameObject.SetActive(false);
                message.text = "Please check your internet connection!";
            }
        }
    }
}