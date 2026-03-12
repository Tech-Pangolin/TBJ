using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class InviteFriendView : MonoBehaviour
    {
        [SerializeField] private TMP_Text userName;
        [SerializeField] private Button button;

        private string id;

        public void Configure(string id, string userName, UnityAction onButtonClick)
        {
            this.id = id;
            this.userName.text = userName;
            button.onClick.AddListener(onButtonClick);
        }

        public void SetInviteButtonInteractable(bool enable)
        {
            button.interactable = enable;
        }

        private void OnDisable()
        {
            button.onClick.RemoveAllListeners();
        }
    }
}