using BigJoker.Api;
using BigJoker.Data;
using BigJoker.DebugUtils;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.FiniteStateMachine.StateFactories;
using BigJoker.Networking;
using BigJoker.Store;
using BigJoker.UI;
using BigJoker.UI.Popup;
using Photon.Pun;
using Photon.Realtime;
using System.Linq;
using UnityEngine;

namespace BigJoker.FiniteStateMachine.States
{
    public class CustomGameState : State
    {
        private UIStateFactory uiStateFactory;
        private readonly CustomGameUI customGameUI;

        public CustomGameState(UIStateController stateController, CustomGameUI customGameUI, LoadingPopup loadingPopup, ErrorPopup errorPopup, GameInfoPopup gameInfoPopup)
            : base(stateController)
        {
            this.customGameUI = customGameUI;
            this.customGameUI.Configure(stateController, loadingPopup, errorPopup, gameInfoPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            DataHandler.GameDataReceived += OnGameDataReceived;
            NetworkManager.PlayerEnteredRoom += OnPlayerEnteredRoom;
            customGameUI.Initialize();
            uiStateFactory ??= ((UIStateController)stateController).UIStateFactory;

            GameData.Instance.TurnSequence[0] = ProfileData.Instance.UserId;
            GameData.Instance.Players[0].Name = ProfileData.Instance.UserName;

            GameData.Instance.CurrentStateName = GetType().FullName;
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            DataHandler.GameDataReceived -= OnGameDataReceived;
            NetworkManager.PlayerEnteredRoom -= OnPlayerEnteredRoom;
            customGameUI.DeInitialize();
        }

        private void OnPlayerEnteredRoom(Player newPlayer, TypedLobby lobby)
        {
            if (!PhotonNetwork.IsMasterClient || PhotonNetwork.CurrentLobby != NetworkManager.customRoomLobby)
                return;

            if (newPlayer.HasRejoined)
            {
                Debug.Log($"Sending data to actor : {newPlayer.NickName}");
                DataHandler.SendGameDataRaiseEvent(newPlayer.ActorNumber);
            }
            else
                BuildPlayerTurnSequence(newPlayer);

            if(Memory.isPlayWithBot && PhotonNetwork.CurrentRoom.PlayerCount == 2)
            {
                customGameUI.StartGame();

                return;
            }

            if (PhotonNetwork.CurrentRoom.PlayerCount == PhotonNetwork.CurrentRoom.MaxPlayers)
                customGameUI.StartGame();
        }

        //Todo: Move to DataHandler
        /// <summary>
        /// Use player id's to build sequence for user turn or seating arrangement.
        /// </summary>
        private static void BuildPlayerTurnSequence(Player player)
        {
            if (GameData.Instance.TurnSequence.Contains(player.UserId))
                return;

            for (int i = 1; i < GameData.Instance.TurnSequence.Length; i++)
                if (string.IsNullOrEmpty(GameData.Instance.TurnSequence[i]))
                {
                    GameData.Instance.TurnSequence[i] = player.UserId;
                    GameData.Instance.Players[i].Name = player.NickName;
                    break;
                }

            DataHandler.SendTurnSequenceRaiseEvent(GameData.Instance.TurnSequence);

            foreach (var p in PhotonNetwork.PlayerListOthers)
                //todo : send List of playerData instead of whole game Data
                DataHandler.SendGameDataRaiseEvent(p.ActorNumber);
        }

        private void OnGameDataReceived()
        {
            if (GameData.Instance.CurrentStateName == GetType().FullName)
                return;
            if (GameData.Instance.CurrentStateName == typeof(PartnerUpState).FullName)
                stateController.ChangeState(uiStateFactory.PartnerUp);
            else if (GameData.Instance.CurrentStateName == typeof(GameplayInfoState).FullName)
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