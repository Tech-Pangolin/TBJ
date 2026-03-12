using System.Linq;
using BigJoker.Api;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.FiniteStateMachine.StateFactories;
using BigJoker.Networking;
using BigJoker.UI;
using BigJoker.UI.Popup;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace BigJoker.FiniteStateMachine.States
{
    public class ChooseTeamState : State
    {
        private UIStateFactory uiStateFactory;
        private readonly ChooseTeamUI chooseTeamUI;

        public ChooseTeamState(UIStateController stateController, ChooseTeamUI chooseTeamUI, LoadingPopup loadingPopup, ErrorPopup errorPopup, GameInfoPopup gameInfoPopup)
            : base(stateController)
        {
            this.chooseTeamUI = chooseTeamUI;
            this.chooseTeamUI.Configure(stateController, loadingPopup, errorPopup, gameInfoPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            chooseTeamUI.Initialize();
            uiStateFactory ??= ((UIStateController)stateController).UIStateFactory;

            GameData.Instance.CurrentStateName = GetType().FullName;
            NetworkManager.PlayerEnteredRoom += OnPlayerEnteredRoom;
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            chooseTeamUI.DeInitialize();

            //TODO: Remove this after moving player enter code.
            NetworkManager.findTeamTimer.Stop();
            NetworkManager.PlayerEnteredRoom -= OnPlayerEnteredRoom;
        }

        private void OnPlayerEnteredRoom(Player newPlayer, TypedLobby lobby)
        {
            if (!PhotonNetwork.IsMasterClient || PhotonNetwork.CurrentLobby != NetworkManager.findTeamLobby)
                return;

            if (newPlayer.HasRejoined)
            {
                Debug.Log($"Sending data to actor : {newPlayer.NickName}");
                DataHandler.SendGameDataRaiseEvent(newPlayer.ActorNumber);
            }
            else
            {
                BuildPlayerTurnSequence(newPlayer);

                if (PhotonNetwork.CurrentRoom.PlayerCount == PhotonNetwork.CurrentRoom.MaxPlayers)
                    // findTeamTimer.Stop();
                    StartGame();
            }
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

        private void StartGame()
        {
            PhotonNetwork.CurrentRoom.IsOpen = false;
            stateController.ChangeState(uiStateFactory.MatchFound, StateChangeMode.All);
            GameApi.StartGame(new() { gameCode = GameData.Instance.CurrentRoomId }, null);
        }
    }
}