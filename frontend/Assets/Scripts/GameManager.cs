using System.Threading;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.Networking;
using BigJoker.Video;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.Rendering;

namespace BigJoker
{
    public enum GameMode : byte
    {
        SinglePlayer,
        Multiplayer
    }

    public enum GameplayType : byte
    {
        JokerJokerDeuce,
        JokerJokerAce,
        AceHigh,
        CustomGame
    }

    public class GameManager : MonoBehaviour
    {
        [SerializeField] private UIReference uiReference;
        [SerializeField] private GameObject Reporter;
        public const string tokenKey = "token";

        private const string AppId = "321f1387-68a9-4166-9d3f-3fe222fb8715";
        private const string DevelopmentRegion = "in";
        private const string ProductionRegion = "us";
        private string CurrentRegion { get; set; }

        private NetworkManager networkManager;
        private static GameManager instance;
        private UIStateController uiStateController;

        private static CancellationTokenSource Token = new();

        private string[] permissionList = new[] { Permission.Camera, Permission.Microphone };


        [SerializeField] private TMP_Dropdown regionSelection;

        private void OnValidate()
        {
            uiReference = FindObjectOfType<UIReference>();
        }

        private void Start()
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            CheckForPermission();

            DebugManager.instance.enableRuntimeUI = false;
            VideoHandler.Configure();

            regionSelection.onValueChanged.AddListener(OnRegionSelectionChanged);

            DataHandler.StartReceivingEvents();
            FirebaseManager.StartReceivingEvents();
            FirebaseManager.Initialize();

            instance = this;
            GameData.Register();

            SetPhotonSettings();

#if UNITY_EDITOR || DEVELOPMENT_BUILD
           // gameObject.AddComponent<Debugger>();
            //gameObject.AddComponent<NetworkTestDebugger>();
           //Instantiate(Reporter);
            //CurrentRegion = DevelopmentRegion;
#else
            CurrentRegion = DevelopmentRegion;
        //    Debug.unityLogger.logEnabled = false;
#endif
            networkManager = new NetworkManager(CurrentRegion, Token);

            regionSelection.value = regionSelection.options.FindIndex(option => option.text == CurrentRegion);
            uiStateController = new UIStateController(uiReference);

            if (string.IsNullOrEmpty(PlayerPrefs.GetString(tokenKey)))
                uiStateController.ChangeState(uiStateController.UIStateFactory.Login);
            else
                uiStateController.ChangeState(uiStateController.UIStateFactory.Home);
        }

        private void OnDestroy()
        {
            Token.Cancel();
            Token.Dispose(); // todo: look into this that it doesn't produce memory leak.
            networkManager.StopReceivingEvents();
            DataHandler.StopReceivingEvents();
            FirebaseManager.StopReceivingEvents();
        }

        private void SetPhotonSettings()
        {
            PhotonNetwork.GameVersion = Application.version;
            PhotonNetwork.NetworkingClient.AppId = AppId;
            // PhotonNetwork.QuickResends = 3;
            // PhotonNetwork.MaxResendsBeforeDisconnect = 7;
            // PhotonNetwork.NetworkingClient.LoadBalancingPeer.DisconnectTimeout = 30000;
        }

        public static void JoinFindPartnerRoom(bool isBot = false)
        {
            instance.networkManager.JoinFindPartnerRoom(isBot);
        }

        public static void JoinFindTeamRoom(string matchRoomId)
        {
            instance.networkManager.JoinFindTeamRoom(matchRoomId);
        }

        public static void JoinCustomRoom(string roomCode)
        {
            instance.networkManager.JoinCustomRoom(roomCode);
        }

        private void CheckForPermission()
        {
            foreach (var permission in permissionList)
                if (!Permission.HasUserAuthorizedPermission(permission))
                    Permission.RequestUserPermission(permission);
        }

        private void OnRegionSelectionChanged(int i)
        {
            CurrentRegion = regionSelection.captionText.text;
            networkManager.SetNetworkRegion(CurrentRegion);
        }
    }
}