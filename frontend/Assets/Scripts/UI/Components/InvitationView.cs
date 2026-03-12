using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class InvitationView : MonoBehaviour
    {
        [SerializeField] private TMP_Text userName;
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;

        private string id;

        public void Configure(string id, string userName, UnityAction onYesButtonClick, UnityAction onNoButtonClick)
        {
            this.id = id;
            this.userName.text = userName;
            yesButton.onClick.AddListener(onYesButtonClick);
            noButton.onClick.AddListener(onNoButtonClick);
        }

        private void OnDisable()
        {
            yesButton.onClick.RemoveAllListeners();
            noButton.onClick.RemoveAllListeners();
        }
    }
}