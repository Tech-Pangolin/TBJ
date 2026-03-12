using System;
using Agora.Rtc;
using BigJoker.Actions;
using BigJoker.Api;
using BigJoker.Data;
using BigJoker.DebugUtils;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.Gameplay;
using BigJoker.Networking;
using BigJoker.Store;
using BigJoker.UI.Popup;
using BigJoker.Video;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class GameplayUI : UIBase
    {
        [SerializeField] private VideoSurface videoSurfacePrefab;
        [SerializeField] private Sprite[] images;
        [SerializeField] private Button homeButton;
        [SerializeField] private Button cameraButton;
        [SerializeField] private Button micButton;

        [SerializeField] private GameObject mGameInfoPivot;

        [SerializeField] private TMP_Text[] playerNames;
        [SerializeField] private RawImage[] playerImages;
        [field: SerializeField] public Image[] PlayerHighlights { get; private set; }

        [SerializeField] private Button[] sendFriendRequestButtons;
        [field: SerializeField] public BidPopup BidPopup { get; private set; }
        [field: SerializeField] public MatchInfoPopup MatchInfoPopup { get; private set; }
        [field: SerializeField] public CardView CardView { get; private set; }
        [field: SerializeField] public ScoreHandler ScoreHandler { get; private set; }

        private RawImage rawImage;
        private VideoSurface[] videoSurfaces;
        private PermissionPopup permissionPopup;

        private void OnEnable()
        {
            homeButton.onClick.AddListener(OnHomeButtonClick);
            cameraButton.onClick.AddListener(OnCameraButtonClick);
            micButton.onClick.AddListener(OnMicButtonClick);
            // ScoreHandler.PlayAgainButton.onClick.AddListener(OnPlayAgainButtonClick);
            MatchInfoPopup.homeButton.onClick.AddListener(OnMatchInfoHomeButtonClick);
            MatchInfoPopup.replayButton.onClick.AddListener(OnReplayButtonClick);
        }

        private void OnDisable()
        {
            homeButton.onClick.RemoveListener(OnHomeButtonClick);
            cameraButton.onClick.RemoveListener(OnCameraButtonClick);
            micButton.onClick.RemoveListener(OnMicButtonClick);
            // ScoreHandler.PlayAgainButton.onClick.RemoveListener(OnPlayAgainButtonClick);
            MatchInfoPopup.homeButton.onClick.RemoveListener(OnMatchInfoHomeButtonClick);
            MatchInfoPopup.replayButton.onClick.RemoveListener(OnReplayButtonClick);
        }

        public void Configure(UIStateController uiStateController, LoadingPopup loadingPopup, ErrorPopup errorPopup, PermissionPopup permissionPopup)
        {
            Configure(uiStateController, loadingPopup, errorPopup);
            this.permissionPopup = permissionPopup;
        }

        public override void Initialize()
        {
            base.Initialize();

            rawImage ??= playerImages[0];
           

            if(!Memory.isPlayWithBot)
             AddSendFriendRequestButtonListeners();

            if (videoSurfaces is null)
            {
                videoSurfaces = new VideoSurface[4];
                for (int i = 0; i < videoSurfaces.Length; i++)
                    videoSurfaces[i] = Instantiate(videoSurfacePrefab, playerImages[i].transform);
            }

            VideoHandler.AddVideoSurfaces(videoSurfaces);

            Memory.isOrder = false ;
            VideoHandler.UpdateVideoSurfaces();

            cameraButton.image.sprite = images[0];
            micButton.image.sprite = images[2];
            rawImage = videoSurfaces[0].GetComponent<RawImage>();
            rawImage.color = Color.white;

            if (SettingData.IsVideoMute)
                OnCameraButtonClick();

            if (SettingData.IsAudioMute)
                OnMicButtonClick();

            mGameInfoPivot.SetActive(false);

            SetPlayerNames();

            DataHandler.PlayerReneggedRequestReceived += OnPlayerRenegedRequestReceived;
        }

        public override void DeInitialize()
        {
            base.DeInitialize();
            RemoveSendFriendRequestButtonListeners();
            BidPopup.gameObject.SetActive(false);
            MatchInfoPopup.gameObject.SetActive(false);
            DataHandler.PlayerReneggedRequestReceived -= OnPlayerRenegedRequestReceived;

            foreach (var highlight in PlayerHighlights)
                highlight.gameObject.SetActive(false);


            for (int i = 0; i < videoSurfaces.Length; i++)
            {
                if(videoSurfaces[i] != null)
                 Destroy(videoSurfaces[i].gameObject);
            }

            videoSurfaces = null;
        }

        public void Refresh()
        {
            CardView.Refresh();
            ScoreHandler.Refresh();

            if (GameData.Instance.Team02Score >= GameData.Instance.Score || GameData.Instance.Team13Score >= GameData.Instance.Score)
                MatchInfoPopup.ShowScoreInfo(GameData.Instance.Team02Score, GameData.Instance.Team13Score);
        }

        private void OnHomeButtonClick()
        {
            permissionPopup.ShowCloseGamePopup(() =>
            {
                uiStateController.ChangeState(uiStateFactory.Home);

                // send an event to master saying this client will never join

                PhotonNetwork.Disconnect();
            });
        }

        private void OnCameraButtonClick()
        {
            if (cameraButton.image.sprite == images[0]) // camera on turn it off
            {
                VideoHandler.MuteVideo(true);
                rawImage.color = Color.black;
                cameraButton.image.sprite = images[1];
            }
            else
            {
                VideoHandler.MuteVideo(false);
                rawImage.color = Color.white;
                cameraButton.image.sprite = images[0];
            }
        }

        private void OnMicButtonClick()
        {
            if (micButton.image.sprite == images[2]) // mic on turn it off
            {
                VideoHandler.MuteAudio(true);
                micButton.image.sprite = images[3];
            }
            else
            {
                VideoHandler.MuteAudio(false);
                micButton.image.sprite = images[2];
            }
        }

        private void OnMatchInfoHomeButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Home);
        }

        private void OnReplayButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.GameplayInfo, StateChangeMode.All);
        }

        private void OnPlayerRenegedRequestReceived(int playerIndex)
        {
            errorPopup.Show($"{GameData.Instance.Players[playerIndex].Name} reneged.");
        }

        private void SetPlayerNames()
        {
            Debug.Log("1");
            var i = GameData.Instance.MyIndex;
            Debug.Log("2 GameData.Instance.MyIndex: " + GameData.Instance.MyIndex);       

            int botIndex = 1;

            foreach (var playerName in playerNames)
            {
                Debug.Log("3 playerName: " + playerName);
                var playerIndex = i % GameData.Instance.Players.Count;
                Debug.Log("4 playerIndex: " + playerIndex);
                try
                {
                    playerName.text = NetworkManager.GetPlayer(playerIndex).NickName;
                }
                catch (Exception e)
                {
                    string mbotName = "BOT";
                    playerName.text = Memory.isPlayWithBot ? $"{mbotName}": "Player Unknown";

                    if (Memory.isPlayWithBot)
                    {
                        int index = System.Array.IndexOf(playerNames, playerName);

                        DevDebug.Log($"BOT Player: {playerIndex} {index}", DebugColor.Silver);

                        //playerImages[index].texture = null;
                        //playerImages[index].color = Color.black;

                        Destroy(videoSurfaces[index]);
        
 
                        Memory.botIndexList.Add(playerIndex);
                    }

                    botIndex++;
                }

                Debug.Log("5 playerName.text: " + playerName.text);
                i++;
                Debug.Log("6 i++: " + i);
            }
        }

        private void AddSendFriendRequestButtonListeners()
        {
            for (int i = 1; i < sendFriendRequestButtons.Length; i++)
            {
                var button = sendFriendRequestButtons[i];
                button.gameObject.SetActive(true);
                var j = (GameData.Instance.MyIndex + i) % GameData.Instance.Players.Count;
                var data = new FriendRequestApi.SendFriendRequestData(GameData.Instance.TurnSequence[j]);

                button.onClick.AddListener(() =>
                {
                    loadingPopup.Show();
                    FriendRequestApi.SendFriendRequest(data, (success, data) =>
                    {
                        loadingPopup.Hide();
                        if (!success)
                            errorPopup.Show(data.ResponseMessage);
                    });
                    button.gameObject.SetActive(false);
                });
            }
        }

        private void RemoveSendFriendRequestButtonListeners()
        {
            for (int i = 1; i < sendFriendRequestButtons.Length; i++)
            {
                var button = sendFriendRequestButtons[i];
                button.onClick.RemoveAllListeners();
            }
        }

        public void ShowHighlight(int currentPlayerIndex)
        {
            var localCurrentPlayerIndex = (currentPlayerIndex - GameData.Instance.MyIndex + GameData.Instance.Players.Count) % GameData.Instance.Players.Count;

            for (int i = 0; i < PlayerHighlights.Length; i++)
                PlayerHighlights[i].gameObject.SetActive(localCurrentPlayerIndex == i);

            if (currentPlayerIndex == 1 || currentPlayerIndex == 3)
            {
                if (!PhotonNetwork.IsMasterClient)
                    return;

                DevDebug.Log($"Bot Play !!!", DebugColor.Lime);

                if (!Memory.isPlayWithBot)
                    return;

                int bidCount = UnityEngine.Random.Range(1, 10);

                Act.BotBetAction?.Invoke(bidCount);
            }
        }
    }
}