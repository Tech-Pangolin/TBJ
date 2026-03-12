using System.Collections.Generic;
using Agora.Rtc;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.Networking;
using BigJoker.Video;
using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class PartnerUpUI : UIBase
    {
        [SerializeField] private VideoSurface videoSurfacePrefab;
        [SerializeField] private Button[] seats;
        [SerializeField] private Transform[] playerVideos;

        [SerializeField] private Button backButton;
        // [SerializeField] private Button continueButton;

        private VideoSurface[] playerVideoSurfaces;

        private Dictionary<string, int> userIdToPlayerVideoSurfaceIndex = new(4);

        private bool seatTaken = false;

        private void OnEnable()
        {
            backButton.onClick.AddListener(OnBackButtonClick);

            // continueButton.onClick.AddListener(OnContinueButtonClick);
        }

        private void OnDisable()
        {
            backButton.onClick.RemoveListener(OnBackButtonClick);
            // continueButton.onClick.RemoveListener(OnContinueButtonClick);
        }

        public override void Initialize()
        {
            base.Initialize();
            DataHandler.SeatTaken += OnSeatTaken;

            // continueButton.gameObject.SetActive(PhotonNetwork.IsMasterClient);

            for (int i = 0; i < seats.Length; i++)
                InitializeSeatButtons(i);

            if (playerVideoSurfaces is null)
            {
                playerVideoSurfaces = new VideoSurface[4];
                for (int i = 0; i < playerVideoSurfaces.Length; i++)
                    playerVideoSurfaces[i] = Instantiate(videoSurfacePrefab, playerVideos[i].transform);
            }

            // Creating Mapping of userId's to their respective videoSurfaces in the playerVideoSurfaces array.
            for (int i = GameData.Instance.MyIndex; i < playerVideoSurfaces.Length + GameData.Instance.MyIndex; i++)
            {
                Debug.Log($"userIdToPlayerVideoSurfaceIndex {GameData.Instance.TurnSequence[i % playerVideoSurfaces.Length]} {i % playerVideoSurfaces.Length}, ");
                userIdToPlayerVideoSurfaceIndex.Add(GameData.Instance.TurnSequence[i % playerVideoSurfaces.Length], (i - GameData.Instance.MyIndex) % playerVideoSurfaces.Length);
            }

            VideoHandler.AddVideoSurfaces(playerVideoSurfaces);
            VideoHandler.GetAndJoinChannel();
            playerVideoSurfaces[0].GetComponent<RawImage>().color = Color.white;
        }

        private void InitializeSeatButtons(int i)
        {
            seats[i].onClick.AddListener(() =>
                {
                    if (seatTaken)
                        return;

                    seatTaken = true;
                    // raise event that seat is chosen
                    DataHandler.SendSeatTakenRaiseEvent(PhotonNetwork.LocalPlayer.UserId, i);
                }
            );
        }

        public override void DeInitialize()
        {
            base.DeInitialize();
            DataHandler.SeatTaken -= OnSeatTaken;
            VideoHandler.Leave();

            userIdToPlayerVideoSurfaceIndex.Clear();

            for (int i = 0; i < playerVideoSurfaces.Length; i++)
                if (playerVideoSurfaces[i] != null)
                    Destroy(playerVideoSurfaces[i].gameObject);

            playerVideoSurfaces = null;
            seatTaken = false;
        }

        private void OnSeatTaken(string userId, int seatIndex)
        {
            if (GameData.Instance.TurnSequence[GameData.Instance.MyIndex] == userId && seatIndex == -1)
                seatTaken = false;

            if (seatIndex == -1)
                return;

            Debug.Log($"User {NetworkManager.GetPlayer(userId).NickName} acquired seat {seatIndex}");
            playerVideoSurfaces[userIdToPlayerVideoSurfaceIndex[userId]].transform.SetParent(seats[seatIndex].transform);
            var rt = playerVideoSurfaces[userIdToPlayerVideoSurfaceIndex[userId]].GetComponent<RectTransform>();
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            if (PhotonNetwork.IsMasterClient && !GameData.Instance.IsAnySeatAvailable)
                uiStateController.ChangeState(uiStateFactory.GameplayInfo, StateChangeMode.All);
        }

        private void OnContinueButtonClick()
        {
            // if (string.IsNullOrEmpty(gameRoomCodeInput.text))
            //     errorPopup.Show("Please enter Room Code.");
            // else if (gameRoomCodeInput.text.Length < 6)
            //     errorPopup.Show("Room Code length should be greater than 6.");
            // else
            // {
            //     gameInfoPopup.ShowSearchingPopup("Waiting for others to join...");
            //     GameManager.JoinCustomRoom(gameRoomCodeInput.text);
            // }
        }

        private void OnBackButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Home);
        }
    }
}