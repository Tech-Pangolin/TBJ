using System;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.Gameplay;
using BigJoker.Networking;
using BigJoker.UI;
using BigJoker.UI.Popup;
using BigJoker.Video;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Screen = UnityEngine.Device.Screen;

namespace BigJoker.FiniteStateMachine.States
{
    public class GameplayState : State
    {
        private readonly GameplayUI gameplayUI;
        private GameStateController gameStateController;

        private Timer[] timers;

        public GameplayState(UIStateController stateController, GameplayUI gameplayUI, LoadingPopup loadingPopup, ErrorPopup errorPopup, PermissionPopup permissionPopup)
            : base(stateController)
        {
            this.gameplayUI = gameplayUI;
            this.gameplayUI.Configure(stateController, loadingPopup, errorPopup, permissionPopup);

            timers = new[]
            {
                new Timer(40000),
                new Timer(40000),
                new Timer(40000),
                new Timer(40000)
            };

            for (int i = 0; i < timers.Length; i++)
                InitializeTimer(i);
            // gameplayUI.ScoreHandler.Configure(stateController);
        }

        private void InitializeTimer(int i)
        {
            timers[i].Elapsed += () =>
            {
                if (!PhotonNetwork.IsMasterClient)
                    return;

                NotifyPlayerAbandoned(i);
            };
        }

        private static void NotifyPlayerAbandoned(int playerIndex)
        {
            var userId = GameData.Instance.TurnSequence[playerIndex];
            var hasPlayerLeft = Array.Exists(PhotonNetwork.PlayerList, x => x.UserId == userId);

            if (!hasPlayerLeft)
            {
                // todo: remove player from the game explicitly
                // ban player from entering again
            }

            NetworkManager.NetworkEventSender.PlayerAbandonedGameRaiseEvent(playerIndex);
        }

        public override void Enter()
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            base.OnStateEnter(this);

            GameLogic gameLogic = new(GameData.Instance.GameplayType);
            gameStateController = new GameStateController(gameplayUI, gameLogic);

            gameplayUI.Initialize();
            stateController.StateChange += OnStateChange;
            DataHandler.GameDataReceived += OnGameDataReceived;
            NetworkManager.PlayerEnteredRoom += OnPlayerEnteredRoom;
            NetworkManager.PlayerLeftRoom += OnPlayerLeftRoom;

            if (GameData.SyncingGameData)
                gameStateController.ChangeState(gameStateController.GameStateFactory.GetState(GameData.Instance.CurrentStateName));
            else
            {
                GameData.Instance.CurrentStateName = GetType().FullName;
                gameStateController.ChangeState(gameStateController.GameStateFactory.Initialization);
            }
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            gameplayUI.DeInitialize();
            stateController.StateChange -= OnStateChange;
            DataHandler.GameDataReceived -= OnGameDataReceived;
            NetworkManager.PlayerEnteredRoom -= OnPlayerEnteredRoom;
            NetworkManager.PlayerLeftRoom -= OnPlayerLeftRoom;

            foreach (var timer in timers)
                timer.Stop();

            //todo: handle exit of gameStateControllers sub-active state exit.
            gameStateController.Dispose();
            gameStateController.ExitCurrentState(); // may introduce bugs check after build
            Screen.orientation = ScreenOrientation.Portrait;
        }

        private void OnPlayerEnteredRoom(Player newPlayer, TypedLobby lobby)
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            if (newPlayer.HasRejoined)
            {
                DataHandler.SendGameDataRaiseEvent(newPlayer.ActorNumber);
                var index = Array.FindIndex(GameData.Instance.TurnSequence, userId => userId == newPlayer.UserId);
                timers[index].Stop();
            }
        }

        private void OnStateChange(State current, State next)
        {
            if (current is GameplayState && next is GameplayInfoState)
            {
                Debug.Log($"OnStateChange : current : {current}, next : {next}");
                VideoHandler.Leave();
                GameData.Create(true);
                SettingData.IsVideoMute = false;
                SettingData.IsAudioMute = false;
            }
        }

        private void OnPlayerLeftRoom(Player otherPlayer, TypedLobby lobby)
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            var index = Array.FindIndex(GameData.Instance.TurnSequence, userId => userId == otherPlayer.UserId);

            timers[index].Start();
        }

        private void OnGameDataReceived()
        {
            gameplayUI.Refresh();
        }
    }
}