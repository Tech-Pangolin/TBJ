using System.Collections.Generic;
using BigJoker.Networking;
using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI.Popup
{
    public class InvitePopup : MonoBehaviour
    {
        [SerializeField] private InviteFriendView inviteFriendView;
        [SerializeField] private ScrollRect scrollView;
        [SerializeField] private Button backButton;

        private void OnEnable()
        {
            backButton.onClick.AddListener(OnBackButtonClick);
        }

        private void OnDisable()
        {
            backButton.onClick.RemoveListener(OnBackButtonClick);
        }

        private void OnBackButtonClick()
        {
            Hide();
        }

        public void Show(List<FindPartnerUI.FriendDetail> friends)
        {
            gameObject.SetActive(true);

            foreach (var friend in friends)
            {
                if (!friend.online || friend.inGame)
                    continue;

                var friendView = Instantiate(inviteFriendView, scrollView.content);
                friendView.Configure(friend.senderId, friend.name, () =>
                {
                    Debug.Log($"Inviting friend : {friend.name}");
                    friendView.SetInviteButtonInteractable(false);
                    NetworkManager.EmitInviteFriend(friend.senderId, PhotonNetwork.CurrentRoom.Name);
                });
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            CleanUp();
        }

        private void CleanUp()
        {
            for (var i = scrollView.content.childCount - 1; i >= 0; i--)
                Destroy(scrollView.content.GetChild(i).gameObject);
        }
    }
}