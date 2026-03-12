using BigJoker.Actions;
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
    public class PartnerUpState : State
    {
        private UIStateFactory uiStateFactory;
        private readonly PartnerUpUI partnerUpUI;

        public PartnerUpState(UIStateController stateController, PartnerUpUI partnerUpUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.partnerUpUI = partnerUpUI;
            this.partnerUpUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            DataHandler.GameDataReceived += OnGameDataReceived;
            NetworkManager.PlayerEnteredRoom += OnPlayerEnteredRoom;
            partnerUpUI.Initialize();
            uiStateFactory ??= ((UIStateController)stateController).UIStateFactory;

            GameData.Instance.CurrentStateName = GetType().FullName;
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            DataHandler.GameDataReceived -= OnGameDataReceived;
            NetworkManager.PlayerEnteredRoom -= OnPlayerEnteredRoom;
            partnerUpUI.DeInitialize();
        }

        private void OnPlayerEnteredRoom(Player newPlayer, TypedLobby lobby)
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            if (newPlayer.HasRejoined)
                DataHandler.SendGameDataRaiseEvent(newPlayer.ActorNumber);
        }

        private void OnGameDataReceived()
        {
            if (GameData.Instance.CurrentStateName == GetType().FullName)
                return;

            if (GameData.Instance.CurrentStateName == typeof(GameplayInfoState).FullName)
                stateController.ChangeState(uiStateFactory.GameplayInfo);
            else if ((GameData.Instance.CurrentStateName == typeof(InitializationState).FullName) ||
                     (GameData.Instance.CurrentStateName == typeof(BiddingState).FullName) ||
                     (GameData.Instance.CurrentStateName == typeof(MatchState).FullName))
            {
                GameData.SyncingGameData = true;
                stateController.ChangeState(uiStateFactory.Gameplay);
            }
        }
    }
}