using System.Collections.Generic;
using BigJoker.Api;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class SettingUI : UIBase
    {
        [SerializeField] private SendFriendRequestView friendPrefab;
        [SerializeField] private GameObject noFriendsText;

        [SerializeField] private ScrollRect friendRequestsScrollView;

        [SerializeField] private Button closeButton;
        [SerializeField] private Button feedbackButton;

        private void OnEnable()
        {
            closeButton.onClick.AddListener(OnCloseButtonClick);
            feedbackButton.onClick.AddListener(OnFeedbackButtonClick);
        }

        private void OnDisable()
        {
            closeButton.onClick.RemoveListener(OnCloseButtonClick);
            feedbackButton.onClick.RemoveListener(OnFeedbackButtonClick);
        }

        public override void Initialize()
        {
            base.Initialize();

            CleanUp();

            loadingPopup.Show();
            FriendRequestApi.GetFriendsList(OnGetFriendsList);
        }

        private void OnGetFriendsList(bool success, FriendRequestApi.FriendResponseData data)
        {
            loadingPopup.Hide();

            if (success)
                PopulateFriendRequest(data.ResponseData);
            else
                errorPopup.Show(data.ResponseMessage);
        }

        private void OnCloseButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Home);
        }

        private void OnFeedbackButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Feedback);
        }

        private void PopulateFriendRequest(List<FriendRequestApi.FriendInner> friendRequests)
        {
            if (friendRequests == null)
            {
                noFriendsText.SetActive(true);
                friendRequestsScrollView.gameObject.SetActive(false);
                return;
            }

            noFriendsText.SetActive(false);
            friendRequestsScrollView.gameObject.SetActive(true);

            foreach (var request in friendRequests)
            {
                var requestView = Instantiate(friendPrefab, friendRequestsScrollView.content);
                requestView.Configure(request.name, false, () =>
                {
                    Debug.Log($"Removing {request.name} with user id :{request.senderId}");
                    FriendRequestApi.RemoveFriend(new(request.senderId), null);
                    Destroy(requestView.gameObject);
                });
            }
        }

        private void CleanUp()
        {
            for (var i = friendRequestsScrollView.content.childCount - 1; i >= 0; i--)
                Destroy(friendRequestsScrollView.content.GetChild(i).gameObject);
        }
    }
}