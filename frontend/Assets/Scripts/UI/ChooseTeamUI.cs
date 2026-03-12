using BigJoker.Actions;
using BigJoker.Api;
using BigJoker.Data;
using BigJoker.DebugUtils;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.Networking;
using BigJoker.Store;
using BigJoker.UI.Popup;
using ExitGames.Client.Photon;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Pun;
using Photon.Realtime;
using Photon.Realtime;
using System;
using System.Diagnostics.Tracing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class ChooseTeamUI : UIBase
    {
        [SerializeField] private Button teamsYouKnowButton;
        [SerializeField] private Button chooseRandomTeamButton;
        [SerializeField] private Button playComputerButton;
        [SerializeField] private Button cancelMatchButton;
        [SerializeField] private Button returnToLobbyButton;
        [SerializeField] private TMP_Text partneredWith;

        [SerializeField] private GameObject searching;

        private GameInfoPopup gameInfoPopup;

        [Space]
        [SerializeField] TMP_Text teamSelectText;
        [SerializeField] TMP_Text teamSelectReadyText;


        public  void SendRoomCode(Action onComplete, string roomID)
        {
            RaiseEventOptions raiseEventOptions = new RaiseEventOptions
            {
                Receivers = ReceiverGroup.Others
            };

            object content = roomID;
            PhotonNetwork.RaiseEvent((byte)RaiseEventCode.RoomIDCode, content, raiseEventOptions, SendOptions.SendReliable);

            onComplete?.Invoke();
        }

        private void OnEnable()
        {
           
            // teamsYouKnowButton.onClick.AddListener(OnProfileButtonClick);
            chooseRandomTeamButton.onClick.AddListener(OnChooseRandomTeamButtonClick);
            playComputerButton.onClick.AddListener(OnPlayComputerButtonClick);
            cancelMatchButton.onClick.AddListener(OnCancelMatchButtonClick);
            returnToLobbyButton.onClick.AddListener(OnReturnToLobbyButtonClick);

            PhotonNetwork.AddCallbackTarget(this);

            teamSelectText.text = "Random Team";
            teamSelectReadyText.text = "Random Team";

            Act.BotPlayAction += PlayBotAction;
        }

        private void OnDisable()
        {
            // teamsYouKnowButton.onClick.RemoveListener(OnProfileButtonClick);
            chooseRandomTeamButton.onClick.RemoveListener(OnPlayComputerButtonClick);
            playComputerButton.onClick.RemoveListener(OnPlayComputerButtonClick);
            cancelMatchButton.onClick.RemoveListener(OnCancelMatchButtonClick);
            returnToLobbyButton.onClick.RemoveListener(OnReturnToLobbyButtonClick);

            PhotonNetwork.RemoveCallbackTarget(this);

            Act.BotPlayAction -= PlayBotAction;
        }

        public void Configure(UIStateController uiStateController, LoadingPopup loadingPopup, ErrorPopup errorPopup, GameInfoPopup gameInfoPopup)
        {
            Configure(uiStateController, loadingPopup, errorPopup);
            this.gameInfoPopup = gameInfoPopup;
        }

        public override void Initialize()
        {
            base.Initialize();
            searching.SetActive(false);
            NetworkManager.JoinFindTeamRoomRequestReceived += OnJoinFindTeamRoomRequestReceived;

            DevDebug.Log($"Bot play: {Memory.isPlayWithBot} partner userID: {GameData.Instance.PartnerUserId}", DebugColor.Blue);

            if (GameData.Instance.MyPlayerData.IsTeamLeader)
            {
                partneredWith.text = $"You are partnered with <font-weight=700><size=18>{PhotonNetwork.PlayerListOthers[0].NickName}</size></font-weight>";
                teamsYouKnowButton.interactable = true;
                chooseRandomTeamButton.interactable = true;
                playComputerButton.interactable = true;
                cancelMatchButton.interactable = true;

             //GameApi.GetMatchRoomCode(new(GameData.Instance.PartnerUserId),
             //(success, responseData) =>
             //{
             //    if (success)
             //    {
             //        SendRoomCode(() =>
             //        {
             //            DevDebug.Log($"Game code: {responseData.ResponseData.gameCode}",DebugColor.Orange);
             //            GameData.Instance.MatchRoomId = responseData.ResponseData.gameCode;

             //        }, responseData.ResponseData.gameCode);
             //    }
             //    else
             //        errorPopup.Show(responseData.ResponseMessage);
             //});
                // returnToLobbyButton.interactable = true;
            }
            else
            {
                partneredWith.text = @$"You are partnered with <font-weight=700><size=18>{PhotonNetwork.PlayerListOthers[0].NickName}</size></font-weight>

Waiting for partner to start team searching.";
                teamsYouKnowButton.interactable = false;
                chooseRandomTeamButton.interactable = false;
                playComputerButton.interactable = false;
                cancelMatchButton.interactable = false;
                // returnToLobbyButton.interactable = false;
            }

            if (Memory.isPlayWithBot)
            {
                teamSelectText.text = "Play with Bots";
                teamSelectReadyText.text = "Start the game";


                return;
            }
        }

        void PlayBotAction()
        {
            Memory.isPlayWithBot = true;
            uiStateController.ChangeState(uiStateFactory.GameplayInfo);
        }

        public override void DeInitialize()
        {
            base.DeInitialize();
            NetworkManager.JoinFindTeamRoomRequestReceived -= OnJoinFindTeamRoomRequestReceived;
            gameInfoPopup.Disable();
        }

        private void OnProfileButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Account);
        }

        private void OnChooseRandomTeamButtonClick()
        {
            if(Memory.isPlayWithBot)
            {
                if (GameData.Instance.MyPlayerData.IsTeamLeader)
                {
                    RaiseEventOptions options = new RaiseEventOptions
                    {
                        Receivers = ReceiverGroup.All
                    };

                    PhotonNetwork.RaiseEvent(
                                          (byte)RaiseEventCode.AcknowlegeBotGamePlay,
                                          null,
                                          options,
                                          SendOptions.SendReliable
                                      );

                    //Act.BotPlayAction();
                }
                uiStateController.ChangeState(uiStateFactory.GameplayInfo);
                 
                return;
            }


            // searching.SetActive(true);
            gameInfoPopup.ShowSearchingPopup("Searching for team...");

            GameApi.GetMatchRoomCode(new(GameData.Instance.PartnerUserId),
                (success, responseData) =>
                {
                    if (success)
                    {
                        SendRoomCode(() =>
                        {
                            DevDebug.Log($"Game code: {responseData.ResponseData.gameCode}", DebugColor.Orange);
                            GameManager.JoinFindTeamRoom(responseData.ResponseData.gameCode);

                        }, responseData.ResponseData.gameCode);
                    }
                    else
                        errorPopup.Show(responseData.ResponseMessage);
                });
        }

        private void OnPlayComputerButtonClick()
        {
            // stateController.ChangeState(uiStateFactory.Gameplay);
        }

        private void OnCancelMatchButtonClick()
        {
            searching.SetActive(false);
        }

        private void OnReturnToLobbyButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Home);
        }

        private void OnJoinFindTeamRoomRequestReceived(string id)
        {
            GameData.Instance.MatchRoomId = id;

            gameInfoPopup.ShowSearchingPopup("Searching for team...");
        }
    }
}