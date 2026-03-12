using System.Collections.Generic;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.Networking;
using BigJoker.Networking.Socket;
using BigJoker.UI.Popup;
using Photon.Pun;
using SocketIOClient;
using UnityEngine;
using UnityEngine.UI;

using BigJoker.Store;

// using Networking.Socket;

namespace BigJoker.UI
{
    public class FindPartnerUI : UIBase
    {
        [SerializeField] private Button choosePartnerButton;
        [SerializeField] private Button randomPartnerButton;
        [SerializeField] private Button playComputerButton;
        [SerializeField] private Button returnToLobbyButton;
        [SerializeField] private InvitePopup invitePopup;

        private GameInfoPopup gameInfoPopup;

        private void OnEnable()
        {
            choosePartnerButton.onClick.AddListener(OnChoosePartnerButtonClick);
            randomPartnerButton.onClick.AddListener(OnRandomPartnerButtonClick);
            playComputerButton.onClick.AddListener(OnPlayComputerButtonClick);
            returnToLobbyButton.onClick.AddListener(OnReturnToLobbyButtonClick);
        }


        private void OnDisable()
        {
            choosePartnerButton.onClick.RemoveListener(OnChoosePartnerButtonClick);
            randomPartnerButton.onClick.RemoveListener(OnRandomPartnerButtonClick);
            playComputerButton.onClick.RemoveListener(OnPlayComputerButtonClick);
            returnToLobbyButton.onClick.RemoveListener(OnReturnToLobbyButtonClick);
        }

        public void Configure(UIStateController uiStateController, LoadingPopup loadingPopup, ErrorPopup errorPopup, GameInfoPopup gameInfoPopup)
        {
            Configure(uiStateController, loadingPopup, errorPopup);
            this.gameInfoPopup = gameInfoPopup;
        }

        public override void Initialize()
        {
            base.Initialize();
            NetworkManager.AddSocketEventListener(SocketListenerEvent.FriendList, OnFriendListReceived);
        }

        public override void DeInitialize()
        {
            base.DeInitialize();
            NetworkManager.RemoveSocketEventListener(SocketListenerEvent.FriendList);
            gameInfoPopup.Disable();
            invitePopup.gameObject.SetActive(false);
        }

        public class FriendList
        {
            public List<FriendDetail> friends;
        }

        public class FriendDetail
        {
            public string name { get; set; }
            public string email { get; set; }
            public string senderId { get; set; }
            public bool online { get; set; }
            public bool inGame { get; set; }
            public string status { get; set; }
        }

        private void OnFriendListReceived(SocketIOResponse response)
        {
            var r = response.GetValue<FriendList>();

            Debug.Log($"friend count : {r.friends.Count}");

            if (r.friends.Count == 0)
            {
                gameInfoPopup.ShowFindPartnerInfo(0, null);
            }
            else
            {
                Debug.Log($"Showing Invite Popup");
                invitePopup.Show(r.friends);
            }
        }

        private void OnChoosePartnerButtonClick()
        {
            GameManager.JoinCustomRoom(ProfileData.Instance.UserId);
            NetworkManager.EmitGetFriendList(ProfileData.Instance.UserId);
        }

        private void OnRandomPartnerButtonClick()
        {
            gameInfoPopup.ShowFindPartnerInfo(1, PhotonNetwork.Disconnect);
            SearchForRandomPartner();
        }

        private void SearchForRandomPartner(bool isBot = false)
        {
            GameManager.JoinFindPartnerRoom(isBot);
        }

        private void OnPlayComputerButtonClick()
        {
            Memory.isPlayWithBot = true;
            gameInfoPopup.ShowFindPartnerInfo(1, PhotonNetwork.Disconnect);
            //SearchForRandomPartner(true);

            Debug.Log($"BOT PLAY : {Memory.isPlayWithBot}");
            uiStateController.ChangeState(uiStateFactory.CustomGame);

          //  GameManager.JoinFindPartnerRoom();
        }

        private void OnReturnToLobbyButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Home);
        }
    }
}