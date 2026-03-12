using BigJoker.Api;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.Networking;
using BigJoker.Networking.Socket;
using BigJoker.Store;
using BigJoker.UI.Popup;
using Photon.Pun;
using Photon.Realtime;
using RestAPI;
using SocketIOClient;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class HomeUI : UIBase
    {
        [SerializeField] private Button profileButton;
        [SerializeField] private TMP_Text name;
        [SerializeField] private TMP_Text gameVersionLabel;

        [SerializeField] private Button gameRulesButton;
        [SerializeField] private Button startGameButton;
        [SerializeField] private Button customGameButton;
        [SerializeField] private Button searchUserButton;

        [SerializeField] private Button settingsButton;
        [SerializeField] private Button friendRequestButton;
        [SerializeField] private Button logoutButton;

        [SerializeField] private InvitationPopup invitationPopup;

        [SerializeField] private GameObject HeaderFooterOutOfSafeArea;

        private PermissionPopup permissionPopup;
        private Image profilePic;

        private void OnEnable()
        {
            StateController.OnOffHeaderFooter += ToggleHeaderFooter;
            profilePic = profileButton.GetComponent<Image>();
            profileButton.onClick.AddListener(OnProfileButtonClick);
            gameRulesButton.onClick.AddListener(OnGameRulesButtonClick);
            startGameButton.onClick.AddListener(OnStartGameButtonClick);
            customGameButton.onClick.AddListener(OnCustomGameButtonClick);
            searchUserButton.onClick.AddListener(OnSearchUserButtonClick);
            settingsButton.onClick.AddListener(OnSettingsButtonClick);
            friendRequestButton.onClick.AddListener(OnFriendRequestButtonClick);
            logoutButton.onClick.AddListener(OnLogoutButtonClick);

            Memory.isPlayWithBot = false;
        }

        private void OnDisable()
        {
            StateController.OnOffHeaderFooter -= ToggleHeaderFooter;
            profileButton.onClick.RemoveListener(OnProfileButtonClick);
            gameRulesButton.onClick.RemoveListener(OnGameRulesButtonClick);
            startGameButton.onClick.RemoveListener(OnStartGameButtonClick);
            customGameButton.onClick.RemoveListener(OnCustomGameButtonClick);
            searchUserButton.onClick.RemoveListener(OnSearchUserButtonClick);
            settingsButton.onClick.RemoveListener(OnSettingsButtonClick);
            friendRequestButton.onClick.RemoveListener(OnFriendRequestButtonClick);
            logoutButton.onClick.RemoveListener(OnLogoutButtonClick);
        }

        private void ToggleHeaderFooter(bool activate)
        {
            HeaderFooterOutOfSafeArea.SetActive(activate);
        }

        IEnumerator GetName()
        {
            yield return new WaitForSeconds(10f);
            Debug.Log("uiStateFactory.Home.GetType().FullName: " + uiStateFactory.Home.GetType().FullName);
            Debug.Log("uiStateFactory.Home.GetType().FullName: " + uiStateFactory.GetType().FullName);
        }
        
        public void Configure(UIStateController uiStateController, LoadingPopup loadingPopup, ErrorPopup errorPopup, PermissionPopup permissionPopup)
        {
            Configure(uiStateController, loadingPopup, errorPopup);
            this.permissionPopup = permissionPopup;
        }

        public override void Initialize()
        {
            base.Initialize();
            NetworkManager.InitializeSocket();
            NetworkManager.AddSocketEventListener(SocketListenerEvent.ReceiveInvitation, OnInvitationReceived);

            gameVersionLabel.text = $"v{Application.version}";

            GameData.Create();
            SettingData.IsVideoMute = false;
            SettingData.IsAudioMute = false;

            if (ProfileData.Instance == null)
            {
                Memory.isPlayWithBot = false;
                Memory.botIndexList = new List<int>();

                ProfileData.Create();
                ApiBase.SetAuthToken(PlayerPrefs.GetString(GameManager.tokenKey));
                Debug.Log("TOKEN: " + PlayerPrefs.GetString(GameManager.tokenKey));
                loadingPopup.Show();
                AuthApi.GetProfile(OnGetDetails);
            }
            else
                SetProfile();

            Memory.isPlayWithBot = false;
            Memory.botIndexList = new List<int>();
        }

        public override void DeInitialize()
        {
            base.DeInitialize();
            NetworkManager.RemoveSocketEventListener(SocketListenerEvent.ReceiveInvitation);
        }

        public class Invitation
        {
            public string senderId;
            public string senderName;
            public string roomName;
        }

        private void OnInvitationReceived(SocketIOResponse response)
        {
            var r = response.GetValue<Invitation>();

            Debug.Log($"Invitation Received From: {r.senderName}");
            invitationPopup.Show(r);
        }

        private void OnGetDetails(bool success, AuthApi.GetProfileResponseData data)
        {
            if (success)
            {
                ProfileData.Instance.UserId = data.ResponseData.user_id;
                ProfileData.Instance.Email = data.ResponseData.email;
                ProfileData.Instance.UserName = data.ResponseData.name;
                // ProfileData.Instance.PhoneNo = data.ResponseData.phone_no;

                if (data.ResponseData.profile_pic == "0")
                    AuthApi.GetAvatar((_, avatarData) => DownloadAvatar(avatarData.ResponseData[0].path));
                else
                    DownloadAvatar(data.ResponseData.profile_pic);

                PhotonNetwork.NickName = ProfileData.Instance.UserName;
                PhotonNetwork.AuthValues = new AuthenticationValues(ProfileData.Instance.UserId);
                GameData.Instance.TurnSequence[0] = ProfileData.Instance.UserId;

                SetProfile();
            }
            else
                errorPopup.Show(data.ResponseMessage);
        }

        private void DownloadAvatar(string path)
        {
            AuthApi.DownloadImage(path, (success, texture) =>
            {
                loadingPopup.Hide();

                if (success)
                {
                    ProfileData.Instance.ProfilePic = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                    profilePic.sprite = ProfileData.Instance.ProfilePic;
                }
            });
        }

        private void OnProfileButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Account);
        }

        private void OnGameRulesButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.GameRule);
        }

        private void OnStartGameButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.FindPartner);
        }

        private void OnCustomGameButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.CustomGame);
        }

        private void OnSearchUserButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.SearchUser);
        }

        private void OnSettingsButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Setting);
        }

        private void OnFriendRequestButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.FriendRequest);
        }

        private void OnLogoutButtonClick()
        {
            permissionPopup.ShowLogoutPopup(() =>
            {
                PlayerPrefs.SetString(GameManager.tokenKey, "");
                // uiStateController.ChangeState(uiStateFactory.SignUp);
                uiStateController.ChangeState(uiStateFactory.Login);
            });
        }

        private void SetProfile()
        {
            name.text = ProfileData.Instance.UserName;
            profilePic.sprite = ProfileData.Instance.ProfilePic;

            Memory.isPlayWithBot = false;
            Memory.botIndexList = new List<int>();
        }
    }
}