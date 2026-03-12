using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class SendFriendRequestView : MonoBehaviour
    {
        [SerializeField] private TMP_Text userName;
        [SerializeField] private Button button;

        public void Configure(string userName, bool isFriend, UnityAction onButtonClick)
        {
            this.userName.text = userName;
            button.onClick.AddListener(onButtonClick);

            if (isFriend)
                button.interactable = false;
        }


        private void OnDisable()
        {
            button.onClick.RemoveAllListeners();
        }
    }
}