using BigJoker.Api;
using BigJoker.Data;
using BigJoker.DebugUtils;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.Networking;
using BigJoker.Networking.Socket;
using BigJoker.Store;
using BigJoker.UI.Popup;
using Photon.Pun;
using PolyAndCode.UI;
using SocketIOClient;
using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using static BigJoker.UI.FindPartnerUI;
using Random = System.Random;

namespace BigJoker.UI
{
    public class CustomGameUI : UIBase, IRecyclableScrollRectDataSource
    {
        [Header("Screens")]
        [SerializeField] private GameObject roomOptions;
        [SerializeField] private GameObject createRoom;
        [SerializeField] private GameObject joinRoom;

        [Header("Fields")]
        [SerializeField] private TMP_InputField gameRoomCodeInput;
        [SerializeField] private TextMeshProUGUI gameRoomCodeTxt;

        [Header("Buttons")]
        [SerializeField] private Button backButton;
        [SerializeField] private Button backButtonCrateGame;
        [SerializeField] private Button backButtonJoinGame;
        [SerializeField] private Button joinGameOptionButton;
        [SerializeField] private Button createGameOptionButton;
        [SerializeField] private Button shareCodeButton;
        [SerializeField] private Button startGameButton;
        [SerializeField] private Button joinGameButton;
        [FormerlySerializedAs("infoButton")][SerializeField] private Button createGameInfoButton;
        [SerializeField] private Button joinGameInfoButton;

        private GameInfoPopup gameInfoPopup;
        public RecyclableScrollRect recyclableScrollRect;
        // [SerializeField] private Button joinRoomButton;
        private NativeShare nativeShare = new();
        private List<FriendDetail> friends = new List<FriendDetail>();

        [SerializeField] TMP_Text availableFriendsTxt;

        private void OnEnable()
        { 
            backButton.onClick.AddListener(OnBackButtonClick);
            startGameButton.onClick.AddListener(OnCreateGameClicked);
            shareCodeButton.onClick.AddListener(OnShareCodeButtonClick);
            // joinRoomButton.onClick.AddListener(OnJoinRoomButtonClick);
            createGameInfoButton.onClick.AddListener(ShowCustomGameInstruction);
            joinGameInfoButton.onClick.AddListener(ShowCustomGameInstruction);

            createGameOptionButton.onClick.AddListener(OnCreateGameButtonOptionClicked);
            joinGameOptionButton.onClick.AddListener(OnJoinGameButtonOptionClicked);
            backButtonCrateGame.onClick.AddListener(CloseSubScreen);
            backButtonJoinGame.onClick.AddListener(CloseSubScreen);
            joinGameButton.onClick.AddListener(OnJoinRoomClicked);
            NetworkManager.CustomRoomNotFound += CustomRoomNotFound;

        }
        private void GetFriendsList()
        {
            NetworkManager.EmitGetFriendList(ProfileData.Instance.UserId);
        }
        private void OnFriendListReceived(SocketIOResponse response)
        {
            friends.Clear();
            friends = response.GetValue<FriendList>().friends;
            Invoke(nameof(InitializeScrollView), 0.3f);
        }
        private void InitializeScrollView()
        {
            recyclableScrollRect.Initialize(this);
        }
        private void OnDisable()
        {
            backButton.onClick.RemoveListener(OnBackButtonClick);
            startGameButton.onClick.RemoveListener(OnCreateGameClicked);
            shareCodeButton.onClick.RemoveListener(OnShareCodeButtonClick);
            // joinRoomButton.onClick.RemoveListener(OnJoinRoomButtonClick);
            createGameInfoButton.onClick.RemoveListener(ShowCustomGameInstruction);
            joinGameInfoButton.onClick.RemoveListener(ShowCustomGameInstruction);

            createGameOptionButton.onClick.RemoveListener(OnCreateGameButtonOptionClicked);
            joinGameOptionButton.onClick.RemoveListener(OnJoinGameButtonOptionClicked);
            backButtonCrateGame.onClick.RemoveListener(CloseSubScreen);
            backButtonJoinGame.onClick.RemoveListener(CloseSubScreen);
            joinGameButton.onClick.RemoveListener(OnJoinRoomClicked);

            NetworkManager.CustomRoomNotFound -= CustomRoomNotFound;
        }

        public void Configure(UIStateController uiStateController, LoadingPopup loadingPopup, ErrorPopup errorPopup, GameInfoPopup gameInfoPopup)
        {
            Configure(uiStateController, loadingPopup, errorPopup);
            this.gameInfoPopup = gameInfoPopup;
        }

        public override void DeInitialize()
        {
            base.DeInitialize();
            ResetData();
            gameInfoPopup.Disable();
            NetworkManager.RemoveSocketEventListener(SocketListenerEvent.FriendList);
        }
        public override void Initialize()
        {
            base.Initialize();
            NetworkManager.AddSocketEventListener(SocketListenerEvent.FriendList, OnFriendListReceived);
        }
        private void OnStartGameButtonClick()
        {
            DevDebug.Log($"Patner UI : {ProfileData.Instance.UserId}", DebugColor.Lime);

            LoadingPopup.ShowLoadingMethod();
            GameApi.GetMatchRoomCode(new(ProfileData.Instance.UserId),
                (success, responseData) =>
                {
                    LoadingPopup.HideLoadingMethod();
                    if (success)
                    {
                        DevDebug.Log($"Game code: {responseData.ResponseData.gameCode}", DebugColor.Orange);
                        GameData.Instance.MatchRoomId = responseData.ResponseData.gameCode;

                        if (string.IsNullOrEmpty(gameRoomCodeTxt.text))
                            errorPopup.Show("Please enter Room Code.");
                        else if (gameRoomCodeTxt.text.Length < 6)
                            errorPopup.Show("Room Code length should be in 6 digits.");
                        else
                        {
                            GameData.Instance.IsRoomOwner = true;
                            gameInfoPopup.ShowSearchingPopup("Waiting for others to join...");
                            GameManager.JoinCustomRoom(gameRoomCodeTxt.text);
                        }
                    }
                });
        }

        private void OnShareCodeButtonClick()
        {
            if (string.IsNullOrEmpty(gameRoomCodeTxt.text))
                errorPopup.Show("Please enter Room Code.");
            else if (gameRoomCodeTxt.text.Length < 6)
                errorPopup.Show("Room code length should be in 6 digits.");
            else
                nativeShare.SetText($"Use this code to play Big Joker with me. Code : {gameRoomCodeTxt.text}").Share();
        }

        private void OnBackButtonClick()
        {
            uiStateController.Back();
        }

        public void StartGame()
        {
            gameInfoPopup.Disable();
            PhotonNetwork.CurrentRoom.IsOpen = false;
            uiStateController.ChangeState(uiStateFactory.GameplayInfo, StateChangeMode.All);
        }

        private void ShowCustomGameInstruction()
        {
            gameInfoPopup.ShowGameplayInfo(GameplayType.CustomGame, null);
        }

        private void OnCreateGameButtonOptionClicked()
        {
            availableFriendsTxt.text = Memory.isPlayWithBot ? "Choose a friend" : "Available friends";

            roomOptions.SetActive(false);
            joinRoom.SetActive(false);
            createRoom.SetActive(true);
            GenerateRandomRoomCode();
            GetFriendsList();
        }

        private void OnJoinGameButtonOptionClicked()
        {
            DevDebug.Log($"Patner UI : {ProfileData.Instance.UserId}", DebugColor.Lime);

            LoadingPopup.ShowLoadingMethod();
            GameApi.GetMatchRoomCode(new(ProfileData.Instance.UserId),
                (success, responseData) =>
                {
                    LoadingPopup.HideLoadingMethod();
                    DevDebug.Log($"Game code: {responseData.ResponseData.gameCode}", DebugColor.Orange);
                    GameData.Instance.MatchRoomId = responseData.ResponseData.gameCode;

                    GameData.Instance.IsRoomOwner = false;
                    roomOptions.SetActive(false);
                    createRoom.SetActive(false);
                    joinRoom.SetActive(true);
                    gameRoomCodeInput.text = string.Empty;
                });
        }

        private void CloseSubScreen()
        {
            GameData.Instance.IsRoomOwner = false;
            createRoom.SetActive(false);
            joinRoom.SetActive(false);
            roomOptions.SetActive(true);
        }

        private void OnJoinRoomClicked()
        {
            if (string.IsNullOrEmpty(gameRoomCodeInput.text))
                errorPopup.Show("Please enter Room Code.");
            else if (gameRoomCodeInput.text.Length < 6) //"Room Code length should be greater than or equal to 6."
                errorPopup.Show("Room code length should be in 6 digits.");
            else
            {
                gameInfoPopup.ShowSearchingPopup("Waiting for others to join...");
                GameManager.JoinCustomRoom(gameRoomCodeInput.text.ToUpper());
            }
        }

        private void OnCreateGameClicked()
        {
            OnStartGameButtonClick();
        }

        private void GenerateRandomRoomCode()
        {
            string p = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            StringBuilder gameCode = new StringBuilder(6);

            for (int i = 0; i < 6; i++)
            {
                int index = random.Next(p.Length);
                gameCode.Append(p[index]);
            }

            gameRoomCodeTxt.text = gameCode.ToString().ToUpper();
        }

        private void CustomRoomNotFound(string message)
        {
            gameInfoPopup.Disable();
            errorPopup.Show(message/*"Room not found.\nAsk owner to create room."*/);
        }

        private void ResetData()
        {
            gameRoomCodeInput.text = string.Empty;
            gameRoomCodeTxt.text = string.Empty;
            roomOptions.SetActive(true);
            createRoom.SetActive(false);
            joinRoom.SetActive(false);
        }

        public int GetStartingIndex()
        {
            return 0;
        }

        public int GetItemCount()
        {
            return friends.Count;
        }

        public void SetCell(ICell cell, int index)
        {
            var item = cell as FriendsScrollItem;
            item.Initialize(friends[index]);
        }

        public void PageChanged(int index)
        {

        }
    }
}