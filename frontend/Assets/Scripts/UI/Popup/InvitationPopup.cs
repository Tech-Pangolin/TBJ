using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI.Popup
{
    public class InvitationPopup : MonoBehaviour
    {
        [SerializeField] private InvitationView invitationView;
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

        public void Show(HomeUI.Invitation invitation)
        {
            gameObject.SetActive(true);


            var view = Instantiate(invitationView, scrollView.content);
            view.Configure(invitation.senderId, invitation.senderName,
                () =>
                {
                    Debug.Log($"Accepted {invitation.senderName}'s Invite ");
                    GameManager.JoinCustomRoom(invitation.roomName);
                    Destroy(view.gameObject);
                },
                () =>
                {
                    Debug.Log($"Rejected {invitation.senderName}'s Invite");
                    Destroy(view.gameObject);
                });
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