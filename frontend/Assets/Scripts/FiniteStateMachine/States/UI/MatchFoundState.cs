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
    public class MatchFoundState : State
    {
        private readonly MatchFoundUI matchFoundUI;
        private UIStateFactory uiStateFactory;

        public MatchFoundState(UIStateController stateController, MatchFoundUI matchFoundUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.matchFoundUI = matchFoundUI;
            this.matchFoundUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            DataHandler.GameDataReceived += OnGameDataReceived;
            NetworkManager.PlayerEnteredRoom += OnPlayerEnteredRoom;
            matchFoundUI.Initialize();
            uiStateFactory ??= ((UIStateController)stateController).UIStateFactory;
            GameData.Instance.CurrentStateName = GetType().FullName;
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            DataHandler.GameDataReceived -= OnGameDataReceived;
            NetworkManager.PlayerEnteredRoom -= OnPlayerEnteredRoom;
            matchFoundUI.DeInitialize();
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