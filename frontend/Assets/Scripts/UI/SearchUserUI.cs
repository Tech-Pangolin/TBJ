using BigJoker.Api;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class SearchUserUI : UIBase
    {
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_InputField searchInput;
        [SerializeField] private Button searchButton;
        [SerializeField] private ScrollRect searchUsersScrollView;
        [SerializeField] private SendFriendRequestView sendFriendRequestPrefab;

        private int pageNo = 1;
        private int elementsPerPage = 15;
        private bool canLoadData = true;
        private float scrollCooldownTime = 2f;
        private float lastScrollTime;

        private void OnEnable()
        {
            searchButton.onClick.AddListener(OnSearchUsersButtonClick);
            backButton.onClick.AddListener(OnBackButtonClick);
            searchUsersScrollView.onValueChanged.AddListener(OnScrollValueChanged);
        }

        private void OnDisable()
        {
            searchButton.onClick.RemoveListener(OnSearchUsersButtonClick);
            backButton.onClick.RemoveListener(OnBackButtonClick);
            searchUsersScrollView.onValueChanged.RemoveListener(OnScrollValueChanged);
        }

        public override void DeInitialize()
        {
            base.DeInitialize();

            searchInput.text = "";
            Reset();
        }


        private void OnSearchUsersButtonClick()
        {
            if (string.IsNullOrEmpty(searchInput.text))
                return;

            Reset();

            loadingPopup.Show();
            GameApi.SearchUser(new(searchInput.text, elementsPerPage, pageNo), SearchUserResponse);
        }


        private void SearchUserResponse(bool success, GameApi.SearchUserResponseData data)
        {
            loadingPopup.Hide();
            if (success)
            {
                foreach (var request in data.ResponseData.users)
                {
                    var requestView = Instantiate(sendFriendRequestPrefab, searchUsersScrollView.content);
                    requestView.Configure(request.name, request.friend_status, () =>
                    {
                        FriendRequestApi.SendFriendRequest(new(request._id), null);
                        Destroy(requestView.gameObject);
                    });
                }

                searchUsersScrollView.vertical = true;
                canLoadData = true;
            }
        }

        private void OnScrollValueChanged(Vector2 value)
        {
            if (canLoadData && value.y < 0.05f && Time.time - lastScrollTime > scrollCooldownTime)
            {
                canLoadData = false;
                lastScrollTime = Time.time;
                pageNo++;
                loadingPopup.Show();
                GameApi.SearchUser(new(searchInput.text, elementsPerPage, pageNo), SearchUserResponse);
            }
        }

        private void Reset()
        {
            for (var i = searchUsersScrollView.content.childCount - 1; i >= 0; i--)
                Destroy(searchUsersScrollView.content.GetChild(i).gameObject);

            canLoadData = true;
            searchUsersScrollView.vertical = false;
            pageNo = 1;
        }

        private void OnBackButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Home);
        }
    }
}