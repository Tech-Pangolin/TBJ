using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class PasswordInput : MonoBehaviour
    {
        [SerializeField] private Sprite[] images;
        [SerializeField] private Button togglePasswordButton;
        [SerializeField] private TMP_InputField inputField;

        private void OnEnable()
        {
            ResetField();
            togglePasswordButton.onClick.AddListener(OnTogglePasswordButtonClick);
        }

        private void OnDisable()
        {
            togglePasswordButton.onClick.RemoveListener(OnTogglePasswordButtonClick);
        }

        private void OnTogglePasswordButtonClick()
        {
            if (inputField.contentType == TMP_InputField.ContentType.Password)
            {
                togglePasswordButton.image.sprite = images[0];
                inputField.contentType = TMP_InputField.ContentType.Standard;
            }
            else
            {
                togglePasswordButton.image.sprite = images[1];
                inputField.contentType = TMP_InputField.ContentType.Password;
            }

            inputField.ForceLabelUpdate();
        }

        private void ResetField()
        {
            togglePasswordButton.image.sprite = images[1];
            inputField.contentType = TMP_InputField.ContentType.Password;
            inputField.ForceLabelUpdate();
        }
    }
}