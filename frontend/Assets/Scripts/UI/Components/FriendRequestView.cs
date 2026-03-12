using BigJoker.Api;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class FriendRequestView : MonoBehaviour
    {
        [SerializeField] private TMP_Text userName;
        [SerializeField] private Button addFriendButton;
        [SerializeField] private Button removeFriendButton;

        private string userId;

        public void Configure(string userName, string userId)
        {
            this.userName.text = userName;
            this.userId = userId;
        }

        private void OnEnable()
        {
            addFriendButton.onClick.AddListener(() =>
            {
                FriendRequestApi.AcceptRejectFriendRequest(new("1", userId), null);
                Destroy(gameObject);
            });

            removeFriendButton.onClick.AddListener(() =>
            {
                FriendRequestApi.AcceptRejectFriendRequest(new("2", userId), null);
                Destroy(gameObject);
            });
        }

        private void OnDisable()
        {
            addFriendButton.onClick.RemoveAllListeners();
            removeFriendButton.onClick.RemoveAllListeners();
        }
    }
}