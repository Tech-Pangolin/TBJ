using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.FiniteStateMachine.StateFactories;
using BigJoker.Networking;
using BigJoker.UI;
using BigJoker.UI.Popup;
using Photon.Pun;
using Photon.Realtime;

namespace BigJoker.FiniteStateMachine.States
{
    public class FindPartnerState : State
    {
        private UIStateFactory uiStateFactory;
        private readonly FindPartnerUI findPartnerUI;
        private readonly GameInfoPopup gameInfoPopup;

        public FindPartnerState(UIStateController stateController, FindPartnerUI findPartnerUI, LoadingPopup loadingPopup, ErrorPopup errorPopup, GameInfoPopup gameInfoPopup)
            : base(stateController)
        {
            this.findPartnerUI = findPartnerUI;
            this.gameInfoPopup = gameInfoPopup;
            this.findPartnerUI.Configure(stateController, loadingPopup, errorPopup, gameInfoPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            findPartnerUI.Initialize();
            uiStateFactory ??= ((UIStateController)stateController).UIStateFactory;

            NetworkManager.InternetStatusChanged += OnInternetStatusChanged;
            NetworkManager.PlayerEnteredRoom += OnPlayerEnteredRoom;
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            findPartnerUI.DeInitialize();

            NetworkManager.InternetStatusChanged -= OnInternetStatusChanged;
            NetworkManager.PlayerEnteredRoom -= OnPlayerEnteredRoom;
        }

        private void OnInternetStatusChanged(bool status)
        {
            if (!status)
                gameInfoPopup.Disable();
        }

        private void OnPlayerEnteredRoom(Player newPlayer, TypedLobby lobby)
        {
            if (!PhotonNetwork.IsMasterClient || (PhotonNetwork.CurrentLobby != NetworkManager.findPartnerLobby 
                                                                                                               && PhotonNetwork.CurrentLobby != NetworkManager.customRoomLobby
                                                                                                               && PhotonNetwork.CurrentLobby != NetworkManager.findPartnerBOTLobby))
                return;

            PhotonNetwork.CurrentRoom.IsOpen = false;
            GameData.Instance.TurnSequence[0] = PhotonNetwork.LocalPlayer.UserId;
            GameData.Instance.TurnSequence[2] = newPlayer.UserId;

            GameData.Instance.Players[0].Name = PhotonNetwork.LocalPlayer.NickName;
            GameData.Instance.Players[2].Name = newPlayer.NickName;

            GameData.Instance.Players[0].IsTeamLeader = true;
            GameData.Instance.Players[2].IsTeamLeader = false;


            DataHandler.SendTurnSequenceRaiseEvent(GameData.Instance.TurnSequence, true, (code) =>
                stateController.ChangeState(uiStateFactory.ChooseTeam, StateChangeMode.All)
            );

            //todo : send List of playerData instead of whole game Data
            DataHandler.SendGameDataRaiseEvent(newPlayer.ActorNumber);

            PhotonNetwork.SendAllOutgoingCommands();
        }
    }
}