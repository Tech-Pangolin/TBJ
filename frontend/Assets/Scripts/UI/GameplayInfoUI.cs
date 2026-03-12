using Agora.Rtc;
using BigJoker.Data;
using BigJoker.DebugUtils;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.Store;
using BigJoker.Video;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class GameplayInfoUI : UIBase
    {
        [SerializeField] private VideoSurface videoSurfacePrefab;
        [SerializeField] private Sprite[] images;
        [SerializeField] private Button cameraButton;
        [SerializeField] private Button micButton;

        [SerializeField] private GameObject score;
        [SerializeField] private TMP_InputField setScoreInput;
        [SerializeField] private GameObject gamePlayTypeButtons;
        [SerializeField] private Button jokerJokerDeuceButton;
        [SerializeField] private Button jokerJokerAceButton;
        [SerializeField] private Button aceHighButton;
        [SerializeField] private Button beginMatchButton;
        [SerializeField] private TMP_Text settingScore;
        [SerializeField] private RawImage[] playerImages;

        [SerializeField] private GameObject mPivot;

        private RawImage rawImage;
        private VideoSurface[] videoSurfaces;

        [Header("Bot Settings:")]
        [SerializeField] GameObject mBotOneInfo;
        [SerializeField] GameObject mBotTwoInfo;


        private void OnEnable()
        {
            cameraButton.onClick.AddListener(OnCameraButtonClick);
            micButton.onClick.AddListener(OnMicButtonClick);

            jokerJokerDeuceButton.onClick.AddListener(OnJokerJokerDeuceButtonClick);
            jokerJokerAceButton.onClick.AddListener(OnJokerJokerAceButtonClick);
            aceHighButton.onClick.AddListener(OnAceHighButtonClick);

            beginMatchButton.onClick.AddListener(OnBeginMatchButtonClick);
            setScoreInput.onValueChanged.AddListener((value) => beginMatchButton.gameObject.SetActive(!string.IsNullOrEmpty(value)));

            mBotOneInfo.gameObject.SetActive(false);
            mBotTwoInfo.gameObject.SetActive(false);

            for (int i = 0; i < videoSurfaces.Length; i++)
            {
                if(videoSurfaces[i].gameObject != null)
                Destroy(videoSurfaces[i]?.gameObject);
            }

            videoSurfaces = null;
        }

        private void OnDisable()
        {
            cameraButton.onClick.RemoveListener(OnCameraButtonClick);
            micButton.onClick.RemoveListener(OnMicButtonClick);

            jokerJokerDeuceButton.onClick.RemoveListener(OnJokerJokerAceButtonClick);
            jokerJokerAceButton.onClick.RemoveListener(OnJokerJokerAceButtonClick);
            aceHighButton.onClick.RemoveListener(OnAceHighButtonClick);

            beginMatchButton.onClick.RemoveListener(OnBeginMatchButtonClick);
            setScoreInput.onValueChanged.RemoveAllListeners();
        }

        public override void Initialize()
        {
            base.Initialize();
            rawImage ??= playerImages[0];
            cameraButton.image.sprite = images[0];
            micButton.image.sprite = images[2];

            // GameData.Instance.MyIndex = Memory.isPlayWithBot ? 1 : 2;



            // todo: move to configure method

            if (videoSurfaces is null)
            {
                videoSurfaces = new VideoSurface[4];
                for (int i = 0; i < videoSurfaces.Length; i++)
                {
                    videoSurfaces[i] = Instantiate(videoSurfacePrefab, playerImages[i].transform);
                }

               
            }


            Memory.isOrder  = true;
            VideoHandler.AddVideoSurfaces(videoSurfaces);
            VideoHandler.GetAndJoinChannel();
          

            rawImage = videoSurfaces[0].GetComponent<RawImage>();
            rawImage.color = Color.white;

            if (PhotonNetwork.IsMasterClient)
            {
                settingScore.gameObject.SetActive(false);
                gamePlayTypeButtons.SetActive(true);
            }
            else
            {
                settingScore.gameObject.SetActive(true);
                settingScore.text = $"<font-weight=700><size=22>{PhotonNetwork.MasterClient.NickName}</size></font-weight> is setting score. ";
                gamePlayTypeButtons.SetActive(false);
            }

            if (SettingData.IsVideoMute)
                OnCameraButtonClick();

            if (SettingData.IsAudioMute)
                OnMicButtonClick();

            for (int i = 0; i < videoSurfaces.Length; i++)
            {
                RawImage img = videoSurfaces[i].GetComponent<RawImage>();

                if (img.texture != null && img.texture.width > 16)
                {
                    DevDebug.Log($"Img texture available at {i}", DebugColor.Gold);
                }
            }

            if (Memory.isPlayWithBot)
            {
                mBotOneInfo.gameObject.SetActive(true);
                mBotTwoInfo.gameObject.SetActive(true);

                playerImages[2].texture = null;
                playerImages[3].texture = null;

               

                Destroy(videoSurfaces[2].gameObject);
                Destroy(videoSurfaces[3].gameObject);
            }
        }

        public override void DeInitialize()
        {
            base.DeInitialize();

            score.SetActive(false);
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

        private void OnJokerJokerDeuceButtonClick()
        {
            GameData.Instance.GameplayType = GameplayType.JokerJokerDeuce;
            EnableScore();
        }

        private void OnJokerJokerAceButtonClick()
        {
            GameData.Instance.GameplayType = GameplayType.JokerJokerAce;
            EnableScore();
        }

        private void OnAceHighButtonClick()
        {
            GameData.Instance.GameplayType = GameplayType.AceHigh;
            EnableScore();
        }

        private void EnableScore()
        {
            gamePlayTypeButtons.SetActive(false);
            score.SetActive(true);

            DataHandler.SendGameplayTypeRaiseEvent(GameData.Instance.GameplayType);
        }

        private void OnBeginMatchButtonClick()
        {
            DataHandler.SendScoreRaiseEvent(int.Parse(setScoreInput.text));
            uiStateController.ChangeState(uiStateFactory.Gameplay, StateChangeMode.All);

            mPivot.SetActive(false);
            setScoreInput.text = "";
        }
    }
}