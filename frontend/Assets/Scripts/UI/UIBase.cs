using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.FiniteStateMachine.StateFactories;
using BigJoker.Networking;
using BigJoker.Store;
using BigJoker.UI.Popup;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

namespace BigJoker.UI
{
    public class UIBase : MonoBehaviour
    {
        [SerializeField] private GameObject pivot;
        protected UIStateController uiStateController;

        protected UIStateFactory uiStateFactory;
        protected LoadingPopup loadingPopup;
        protected ErrorPopup errorPopup;

        public void Configure(UIStateController uiStateController, LoadingPopup loadingPopup, ErrorPopup errorPopup)
        {
            this.uiStateController = uiStateController;
            this.loadingPopup = loadingPopup;
            this.errorPopup = errorPopup;
        }

        public virtual void Initialize()
        {
            pivot.SetActive(true);
            uiStateFactory ??= uiStateController.UIStateFactory;
            NetworkManager.InternetStatusChanged += OnInternetStatusChanged;
            NetworkManager.PlayerLeftRoom += OnPlayerLeftRoom;
            NetworkManager.GoToHome += GoToHome;
            NetworkManager.FindTeamTimeout += OnFindTeamTimeout;
            NetworkManager.JoinFindTeamRoomAcknowledgementTimeout += OnJoinFindTeamRoomAcknowledgementTimeout;
            NetworkManager.PlayerAbandonedGame += OnPlayerAbandonedGame;
        }

        public virtual void DeInitialize()
        {
            pivot.SetActive(false);
            NetworkManager.InternetStatusChanged -= OnInternetStatusChanged;
            NetworkManager.PlayerLeftRoom -= OnPlayerLeftRoom;
            NetworkManager.GoToHome -= GoToHome;
            NetworkManager.FindTeamTimeout -= OnFindTeamTimeout;
            NetworkManager.JoinFindTeamRoomAcknowledgementTimeout -= OnJoinFindTeamRoomAcknowledgementTimeout;
            NetworkManager.PlayerAbandonedGame -= OnPlayerAbandonedGame;
        }

        private void GoToHome()
        {
            uiStateController.ChangeState(uiStateController.UIStateFactory.Home);
        }

        private void OnPlayerLeftRoom(Player player, TypedLobby lobby)
        {
            if (PhotonNetwork.CurrentLobby == NetworkManager.findPartnerLobby)
            {
                errorPopup.Show("Partner Left.");
                uiStateController.ChangeState(uiStateFactory.Home);
            }
        }

        private void OnInternetStatusChanged(bool status)
        {
            if (status)
            {
                errorPopup.Hide();
                if (GameData.Instance.CurrentLobbyName == "FindPartner")
                    if (!string.IsNullOrEmpty(GameData.Instance.PartnerUserId))
                    {
                        errorPopup.Show("Partner Left.");
                        uiStateController.ChangeState(uiStateFactory.Home);
                    }
            }
            else
            {
                loadingPopup.Hide();
                errorPopup.ShowInternetError("Please check your internet connection!");
            }
        }

        private void OnFindTeamTimeout()
        {
            errorPopup.Show("Could not find a Team to match with.");
            uiStateController.ChangeState(uiStateFactory.Home, StateChangeMode.All);
            uiStateController.ChangeState(uiStateFactory.Home);
        }

        private void OnJoinFindTeamRoomAcknowledgementTimeout()
        {
            errorPopup.Show("Partner Left.");
            uiStateController.ChangeState(uiStateFactory.Home);
        }

        private void OnPlayerAbandonedGame(int playerIndex)
        {
            errorPopup.Show($"{GameData.Instance.Players[playerIndex].Name} left the game.");


            if (!Memory.isPlayWithBot)
                return;

            Memory.isPlayWithBot = false;
            uiStateController.ChangeState(uiStateFactory.Home);
        }

        protected void Clear(params TMP_InputField[] inputFields)
        {
            foreach (var inputField in inputFields)
                inputField.text = "";
        }
    }
}