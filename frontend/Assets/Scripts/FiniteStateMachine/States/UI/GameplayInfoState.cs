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
    public class GameplayInfoState : State
    {
        private UIStateFactory uiStateFactory;
        private readonly GameplayInfoUI gameplayInfoUI;

        public GameplayInfoState(UIStateController stateController, GameplayInfoUI gameplayInfoUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.gameplayInfoUI = gameplayInfoUI;
            gameplayInfoUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            gameplayInfoUI.Initialize();
            uiStateFactory ??= ((UIStateController)stateController).UIStateFactory;
            DataHandler.GameDataReceived += OnGameDataReceived;
            GameData.Instance.CurrentStateName = GetType().FullName;
            NetworkManager.PlayerEnteredRoom += OnPlayerEnteredRoom;
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            gameplayInfoUI.DeInitialize();
            DataHandler.GameDataReceived -= OnGameDataReceived;
            NetworkManager.PlayerEnteredRoom -= OnPlayerEnteredRoom;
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
            if (GameData.Instance.CurrentStateName == typeof(GameplayInfoState).FullName)
                return;

            if ((GameData.Instance.CurrentStateName == typeof(InitializationState).FullName) ||
                (GameData.Instance.CurrentStateName == typeof(BiddingState).FullName) ||
                (GameData.Instance.CurrentStateName == typeof(MatchState).FullName))
            {
                GameData.SyncingGameData = true;
                stateController.ChangeState(uiStateFactory.Gameplay);
            }
        }
    }
}