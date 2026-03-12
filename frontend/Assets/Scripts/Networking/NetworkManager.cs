using BigJoker.Api;
using BigJoker.Data;
using BigJoker.DebugUtils;
using BigJoker.Networking.Socket;
using BigJoker.Store;
using BigJoker.UI.Popup;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using SocketIOClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Networking;
using Random = UnityEngine.Random;

namespace BigJoker.Networking
{
    public abstract class NetworkCallBacks : IConnectionCallbacks, IMatchmakingCallbacks, IInRoomCallbacks, ILobbyCallbacks, IWebRpcCallback, IErrorInfoCallback
    {
        protected void StartReceivingEvents()
        {
            PhotonNetwork.AddCallbackTarget(this);
        }

        protected void StopReceivingEvents()
        {
            PhotonNetwork.RemoveCallbackTarget(this);
        }

        public virtual void OnConnected()
        {
        }

        public virtual void OnConnectedToMaster()
        {
        }

        public virtual void OnDisconnected(DisconnectCause cause)
        {
            
        }

        public virtual void OnRegionListReceived(RegionHandler regionHandler)
        {
        }

        public virtual void OnCustomAuthenticationResponse(Dictionary<string, object> data)
        {
        }

        public virtual void OnCustomAuthenticationFailed(string debugMessage)
        {
        }

        public virtual void OnFriendListUpdate(List<FriendInfo> friendList)
        {
        }

        public virtual void OnCreatedRoom()
        {
        }

        public virtual void OnCreateRoomFailed(short returnCode, string message)
        {
        }

        public virtual void OnJoinedRoom()
        {
        }

        public virtual void OnJoinRoomFailed(short returnCode, string message)
        {
        }

        public virtual void OnJoinRandomFailed(short returnCode, string message)
        {
        }

        public virtual void OnLeftRoom()
        {
        }

        public virtual void OnPlayerEnteredRoom(Player newPlayer)
        {
        }

        public virtual void OnPlayerLeftRoom(Player otherPlayer)
        {
        }

        public virtual void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
        {
        }

        public virtual void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
        {
        }

        public virtual void OnMasterClientSwitched(Player newMasterClient)
        {
        }

        public virtual void OnJoinedLobby()
        {
        }

        public virtual void OnLeftLobby()
        {
        }

        public virtual void OnRoomListUpdate(List<RoomInfo> roomList)
        {
        }

        public virtual void OnLobbyStatisticsUpdate(List<TypedLobbyInfo> lobbyStatistics)
        {
        }

        public virtual void OnWebRpcResponse(OperationResponse response)
        {
        }

        public virtual void OnErrorInfo(ErrorInfo errorInfo)
        {
        }
    }

    public class NetworkManager : NetworkCallBacks
    {
        public static class NetworkEventSender
        {
            public static void JoinFindTeamRoomRaiseEvent(bool receiveAcknowledgement = false, Action<RaiseEventCode> acknowledgementReceived = null, Action<RaiseEventCode> acknowledgementTimeout = null)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others
                };

                if (receiveAcknowledgement)
                {
                    var ackHandler = new AcknowledgementHandler(RaiseEventCode.JoinFindTeamRoomEventCode);
                    ackHandler.AcknowledgementReceived += acknowledgementReceived;
                    ackHandler.AcknowledgementTimeout += acknowledgementTimeout;
                }

                object content = receiveAcknowledgement;
                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.JoinFindTeamRoomEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void PlayerAbandonedGameRaiseEvent(int playerIndex)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others
                };

                object content = playerIndex;
                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.PlayerAbandonedGameEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                PlayerAbandonedGame?.Invoke(playerIndex);
            }
        }

        private sealed class NetworkEventReceiver : EventReceiver
        {
            private NetworkManager networkManager;

            public NetworkEventReceiver(NetworkManager networkManager)
            {
                this.networkManager = networkManager;
                StartReceivingEvents();
            }

            protected override void OnEvent(EventData photonEvent)
            {
                var eventCode = (RaiseEventCode)photonEvent.Code;

                switch (eventCode)
                {
                    case RaiseEventCode.JoinFindTeamRoomEventCode:
                    {
                        var receiveAcknowledgement = (bool)photonEvent.CustomData;

                        NetworkTestDebugger.DisconnectBeforeSendingJoinFindTeamRoomAck();

                        if (receiveAcknowledgement)
                        {
                            AcknowledgementHandler.SendAcknowledgementRaiseEvent(RaiseEventCode.JoinFindTeamRoomEventCode, photonEvent.Sender);
                            PhotonNetwork.SendAllOutgoingCommands();
                        }

                        networkManager.Connect(findTeamLobby);
                        findTeamTimer.Start();
                        break;
                    }
                    case RaiseEventCode.PlayerAbandonedGameEventCode:
                    {
                        var playerIndex = (int)photonEvent.CustomData;
                        PlayerAbandonedGame?.Invoke(playerIndex);
                        break;
                    }

                    case RaiseEventCode.RoomIDCode:

                        var roomID = (string)photonEvent.CustomData;
                        GameData.Instance.MatchRoomId = roomID;
                        Debug.LogWarning($"Got room ID : {roomID}");

                        break;
                }
            }
        }

        #region Events

        public static event Action<SocketIOResponse> UserStatus;

        public static event Action GoToHome;
        public static event Action<string> CustomRoomNotFound;
        public static event Action TeamFound;
        public static event Action<bool> InternetStatusChanged;
        public static event Action<Player, TypedLobby> PlayerLeftRoom;
        public static event Action<string> JoinFindTeamRoomRequestReceived;
        public static event Action JoinFindTeamRoomAcknowledgementTimeout;

        public static event Action FindTeamLobbyReconnection;

        public static event Action FindTeamTimeout;
        public static event Action<int> PlayerAbandonedGame;

        #endregion

        #region PrivateVariables

        private static SocketManager socketManager;

        private static CancellationTokenSource Token;
        private static CancellationTokenSource canToken;
        private static NetworkEventReceiver eventReceiver;
        private string region;

        private const string URL = "https://www.google.com/";

        private const string FindPartnerWithBOT = "FindPartner_BOT";
        private const string FindPartner = "FindPartner";
        private const string FindTeam = "FindTeam";
        private const string CustomRoom = "CustomRoom";

        public static TypedLobby findPartnerBOTLobby = new(FindPartnerWithBOT, LobbyType.Default);
        public static TypedLobby findPartnerLobby = new(FindPartner, LobbyType.Default);
        public static TypedLobby findTeamLobby = new(FindTeam, LobbyType.Default);
        public static TypedLobby customRoomLobby = new(CustomRoom, LobbyType.Default);
        private static TypedLobby currentLobby;

        #endregion

        #region Timers

        // private readonly Timer findPartnerTimer = new(10000);
        public static readonly Timer findTeamTimer = new(30);

        #endregion

        public NetworkManager(string region, CancellationTokenSource token)
        {
            socketManager = new SocketManager();

            Token = token;
            this.region = region;
            eventReceiver = new NetworkEventReceiver(this);
            StartReceivingEvents();
            InternetStatusChanged += OnInternetStatusChanged;
            MonitorInternetConnection();

            //findTeamTimer.Elapsed += () =>
            //{
            //    friendFound = true; // fix to stop FindFriend calling continuously for when client disconnects and goes to home screen.

            //    GameApi.DestroyRoom(new (GameData.Instance.MatchRoomId), (success, response) =>
            //    {
            //        Debug.Log(response.ResponseMessage);
            //    });
                
            //    FindTeamTimeout?.Invoke();
            //};

            NetworkTestDebugger.RegisterAction(nameof(FindFriend), FindFriend);
            NetworkTestDebugger.RegisterAction("ConnectPartnerLobby", () => Connect(findPartnerLobby));
            NetworkTestDebugger.RegisterAction("ConnectTeamLobby", () => Connect(findTeamLobby));
            NetworkTestDebugger.RegisterAction("Disconnect", () =>
            {
                currentLobby = null;
                PhotonNetwork.Disconnect();
            });

            NetworkTestDebugger.RegisterAction(nameof(HandleFindTeamLobbyReconnection), HandleFindTeamLobbyReconnection);

            #region Listeners

            // socketManager.ListenFor(SocketManager, OnUserStatus);
            //
            // socket.On(Disconnect, (response) => { Debug.Log($"Disconnect"); });
            // socket.On(UserStatus, (response) => { Debug.Log($"UserStatus {response}"); });
            // socket.On(FriendList, (response) => { Debug.Log($"Received Friend List {response}"); });
            // socket.On(ReceiveInvitation, (response) => { Debug.Log($"Invitation Received From {response}"); });
            // socket.On(ConnectError, (response) => { Debug.Log($"Error : {response}"); });

            #endregion
        }

        public static void InitializeSocket()
        {
            string t = PlayerPrefs.GetString("token");
            socketManager.Init(t);
        }

        public new void StopReceivingEvents()
        {
            socketManager.DeInit();
            eventReceiver.StopReceivingEvents();
            // findPartnerTimer.Dispose();
            findTeamTimer.Dispose();
            InternetStatusChanged -= OnInternetStatusChanged;
            base.StopReceivingEvents();
        }


        #region Emitters

        public static void EmitGetFriendList(string userId)
        {
            socketManager.EmitGetFriendList(userId);
        }

        public static void EmitInviteFriend(string friendUserId, string roomName)
        {
            socketManager.EmitInviteFriend(friendUserId, roomName);
        }

        public static void EmitJoinRoom()
        {
            socketManager.EmitJoinRoom();
        }

        public static void EmitExitRoom()
        {
            socketManager.EmitExitRoom();
        }

        #endregion

        #region Listeners

        public static void AddSocketEventListener(SocketListenerEvent e, Action<SocketIOResponse> onEvent)
        {
            socketManager.AddSocketEventListener(e, onEvent);
        }

        public static void RemoveSocketEventListener(SocketListenerEvent e)
        {
            socketManager.RemoveSocketEventListener(e);
        }

        #endregion

        #region InternetChecking

        private async void MonitorInternetConnection()
        {
            bool flag = false;

            while (true)
            {
                if (Token.IsCancellationRequested)
                    return;

                var isConnected = await IsConnectedToInternet();

                if (isConnected == flag)
                {
                    GameData.IsInternetConnected = isConnected;
                    InternetStatusChanged?.Invoke(isConnected);
                    flag = !flag;
                }
            }
        }

        private static async Task<bool> IsConnectedToInternet()
        {
            using var request = new UnityWebRequest(URL);
            request.timeout = 3;

            request.SendWebRequest();
            while (!request.isDone)
                await Task.Delay(1000);

            return request.error == null;
        }

        private void OnInternetStatusChanged(bool status)
        {
            Debug.Log($"Connected to Internet : {status}");
            if (status)
            {
                if (currentLobby == findTeamLobby)
                {
                    FindTeamLobbyReconnection?.Invoke();
                    HandleFindTeamLobbyReconnection();
                    return;
                }

                if (currentLobby == customRoomLobby)
                    HandleCustomRoomLobbyReconnection();
            }
        }

        #endregion

        #region Public Functions

        public void SetNetworkRegion(string region)
        {
            this.region = region;
        }

        /// <summary>
        /// Room for finding a partner to play with.
        /// </summary>
        public void JoinFindPartnerRoom(bool isBot = false)
        {
            TypedLobby typedLobby = isBot ? findPartnerBOTLobby : findPartnerLobby;
            Connect(typedLobby);
        }

        /// <summary>
        /// Room for finding a team to play with.
        /// </summary>
        public async void JoinFindTeamRoom(string matchRoomId)
        {
            canToken=new CancellationTokenSource();
            //findTeamTimer.Start();
            GameData.Instance.MatchRoomId = matchRoomId;
            currentLobby = findTeamLobby;

            Debug.Log($"Start searching the room {matchRoomId}");

            JoinFindTeamRoomRepeater();
        }

        private void JoinFindTeamRoomRepeater()
        {
            //  Connect(findTeamLobby);

            Debug.Log("Photon network connection.... ");

            if (PhotonNetwork.IsConnectedAndReady)
            {
                Debug.Log("Photon nwtwork is connected and trying to find the room of players ");

                NetworkEventSender.JoinFindTeamRoomRaiseEvent(true, (_) => Connect(findTeamLobby), (_) => { } /*JoinFindTeamRoomAcknowledgementTimeout?.Invoke()*/);
                PhotonNetwork.SendAllOutgoingCommands();
            }
            else
                Connect(findTeamLobby);
        }
        
        public void JoinCustomRoom(string matchRoomId)
        {
            GameData.Instance.MatchRoomId = matchRoomId;

            TypedLobby lobby = Memory.isPlayWithBot ? findPartnerBOTLobby : customRoomLobby;
            currentLobby = lobby;

            Connect(customRoomLobby);
        }

        public override void OnRoomListUpdate(List<RoomInfo> roomList)
        {
            DevDebug.Log("Room list updated!",DebugColor.Silver);

            foreach (RoomInfo room in roomList)
            {
                if (room.RemovedFromList)
                {
                    DevDebug.Log("Room Removed: " + room.Name,DebugColor.Salmon);
                }
                else
                {
                    DevDebug.Log("Room Found: " + room.Name +
                              " | Players: " + room.PlayerCount +
                              "/" + room.MaxPlayers,DebugColor.Salmon);
                }
            }
        }

        #endregion

        #region Private  Functions

        private void Connect(TypedLobby lobby)
        {
            Debug.Log($"Going to connect ...{lobby.Name} ");

            currentLobby = lobby;
            GameData.Instance.CurrentLobbyName = currentLobby.Name;
            PhotonNetwork.Disconnect();
            PhotonNetwork.ConnectToRegion(region);
        }

        private void JoinOrCreateRoom(string currentRoomName = null)
        {
            var maxPlayers = 2;
            var playerTtl = 0;
            var emptyRoomTtl = 0;
            string[] expectedUsers = null;

            if (currentLobby == findPartnerLobby || currentLobby == findPartnerBOTLobby)
            {
                RoomOptions roomOptions = new RoomOptions()
                {
                    MaxPlayers = maxPlayers,
                    PublishUserId = true,
                    PlayerTtl = playerTtl,
                    EmptyRoomTtl = emptyRoomTtl,
                };

                PhotonNetwork.JoinRandomOrCreateRoom(roomName: currentRoomName, roomOptions: roomOptions, typedLobby: currentLobby);
                return;
            }

            maxPlayers = 4;
            playerTtl = 37000;
            emptyRoomTtl = 0;

            if (currentLobby == findTeamLobby)
            {
                Debug.LogWarning($"Finding the team ... {currentRoomName}");

                if (GameData.Instance.MyPlayerData.IsTeamLeader)
                    expectedUsers = new[] { GameData.Instance.PartnerUserId };

                RoomOptions roomOptions = new RoomOptions()
                {
                    MaxPlayers = maxPlayers,
                    PublishUserId = true,
                    PlayerTtl = playerTtl,
                    EmptyRoomTtl = emptyRoomTtl,
                };

                PhotonNetwork.JoinOrCreateRoom(roomName: currentRoomName, roomOptions: roomOptions, typedLobby: currentLobby, expectedUsers: expectedUsers);
                return;
            }

            if (currentLobby == customRoomLobby)
            {
                RoomOptions roomOptions = new RoomOptions()
                {
                    MaxPlayers = maxPlayers,
                    PublishUserId = true,
                    PlayerTtl = playerTtl,
                    EmptyRoomTtl = emptyRoomTtl,
                };

                
                if(GameData.Instance.IsRoomOwner)
                {
                    PhotonNetwork.JoinOrCreateRoom(roomName: currentRoomName, roomOptions: roomOptions,
                        typedLobby: currentLobby);
                }
                else
                {
                    PhotonNetwork.JoinRoom(roomName: currentRoomName);
                }
            }
        }

        private void HandleFindTeamLobbyReconnection()
        {
            #region MatchStarted

            // in gameplay state

            if (GameData.Instance.IsMatchStarted)
            {
                ReconnectAndRejoin();
                return;
            }

            #endregion

            #region InMatchRoom

            // in MatchFound To GameplayInfo State.

            if (GameData.Instance.IsInMatchRoom)
            {
                ReconnectAndRejoin();
                return;
            }

            #endregion

            #region NotInMatchRoom

            // in ChooseTeam State

            if (!GameData.Instance.IsInMatchRoom)
            {
                if (GameData.Instance.MyPlayerData.IsTeamLeader)
                    JoinFindTeamRoom(GameData.Instance.MatchRoomId);

                else
                    FindFriend();
            }

            #endregion
        }

        private void HandleCustomRoomLobbyReconnection()
        {
            #region MatchStarted

            // in gameplay state

            if (GameData.Instance.IsMatchStarted)
            {
                ReconnectAndRejoin();
                return;
            }

            #endregion

            #region InMatchRoom

            // in MatchFound To GameplayInfo State.

            if (GameData.Instance.IsInMatchRoom)
            {
                ReconnectAndRejoin();
                return;
            }

            #endregion

            #region NotInMatchRoom

            // in CustomRoom State
            if (!GameData.Instance.IsInMatchRoom && GameData.Instance.MatchRoomId != null)
                JoinOrCreateRoom(GameData.Instance.MatchRoomId);

            #endregion
        }

        private bool reconnectAndRejoinCalled;

        private bool ReconnectAndRejoin()
        {
            if (GameData.Instance.IsInRoom)
                reconnectAndRejoinCalled = PhotonNetwork.ReconnectAndRejoin();

            return reconnectAndRejoinCalled;
        }

        private bool friendFound = false;

        private async void FindFriend()
        {
            var friend = new[] { GameData.Instance.PartnerUserId };
            friendFound = false;
            // findPartnerTimer.Start();

            while (!friendFound)
            {
                if (Token.IsCancellationRequested)
                    return;
                PhotonNetwork.FindFriends(friend);
                await Task.Delay(2000);
            }
        }

        #endregion

        #region Photon Callbacks

        public override void OnConnectedToMaster()
        {
            Debug.Log($"Client : {PhotonNetwork.LocalPlayer.NickName} with user Id : {PhotonNetwork.LocalPlayer.UserId} Connected To Master Server");
            PhotonNetwork.JoinLobby(currentLobby);

            NetworkTestDebugger.DisconnectBeforeJoiningLobby(currentLobby);
        }

        public override void OnDisconnected(DisconnectCause cause)
        {
            Debug.Log($"Client Disconnected due to : {cause} :::  {currentLobby}");
            Token?.Cancel();
            canToken?.Cancel();

            if (currentLobby == findPartnerLobby || currentLobby == findPartnerBOTLobby)
            {
                Token?.Cancel();
                canToken?.Cancel();
            }
            
            if (cause is DisconnectCause.ApplicationQuit)
                return;
        }

        public async override void OnJoinedLobby()
        {
            Debug.Log($"Joined Lobby : {PhotonNetwork.CurrentLobby}");
            canToken=new CancellationTokenSource();
            await CallMethodRepeatedlyAsync(OnJoinedLobbyRepeater, Random.Range(60,100), () => !IsConditionFulfilled());
        }
        
        private async Task CallMethodRepeatedlyAsync(System.Action method, int delayMilliseconds, System.Func<bool> condition)
        {
            while (!canToken.IsCancellationRequested && condition())
            {
                method();
                await Task.Delay(delayMilliseconds);
            }
        }

        private void OnJoinedLobbyRepeater()
        {
            // Debug.Log("Method called");

            DevDebug.Log($"Lobby repeater : {PhotonNetwork.CurrentLobby}", DebugColor.Orchid);

            if (PhotonNetwork.CurrentLobby == findPartnerLobby || PhotonNetwork.CurrentLobby == findPartnerBOTLobby)
            {
                JoinOrCreateRoom();
                return;
            }

            if (PhotonNetwork.CurrentLobby == findTeamLobby)
            {
                Debug.Log($"Joining Find Team Lobby {GameData.Instance.MatchRoomId}");

                if (!string.IsNullOrWhiteSpace(GameData.Instance.MatchRoomId))
                {
                    Debug.Log($"Joining Room (TEAM) : {GameData.Instance.MatchRoomId}");
                    JoinOrCreateRoom(GameData.Instance.MatchRoomId);

                    JoinFindTeamRoomRequestReceived?.Invoke(GameData.Instance.MatchRoomId);
                }
                else
                    FindFriend();

                return;
            }

            if (PhotonNetwork.CurrentLobby == customRoomLobby)
            {
                JoinOrCreateRoom(GameData.Instance.MatchRoomId);
            };

            NetworkTestDebugger.DisconnectBeforeJoiningRoom(currentLobby);
        }

        private bool IsConditionFulfilled()
        {
            // Your condition logic here
            //Debug.Log("Is Checking Condition : " + (PhotonNetwork.PlayerList.Length));
            if (!canToken.IsCancellationRequested && PhotonNetwork.InRoom && PhotonNetwork.PlayerList.Length > 1)
            {
                return true; // Example: stops immediately
            }
            else
            {
                return false;
            }
        }

        public override void OnLeftLobby()
        {
            Debug.Log($"Left Lobby : {PhotonNetwork.CurrentLobby}");
        }

        public override void OnCreatedRoom()
        {
            Debug.Log($"Room Created : {PhotonNetwork.CurrentRoom}");
        }

        public override void OnCreateRoomFailed(short returnCode, string message)
        {
            Debug.LogError($"Room Creation failed : {message}");
        }

        public override void OnJoinedRoom()
        {
            GameData.Instance.CurrentRoomId = PhotonNetwork.CurrentRoom.Name;
            Debug.Log($"Joined Room >>>>>>>> {PhotonNetwork.CurrentRoom} {Memory.isPlayWithBot}");

            Token?.Cancel();
            canToken?.Cancel();

            NetworkTestDebugger.DisconnectAfterJoiningRoom(currentLobby);
        }

        public override void OnJoinRandomFailed(short returnCode, string message)
        {
            Debug.LogError($"Join Random Room Failed : {message}");
        }

        public override void OnJoinRoomFailed(short returnCode, string message)
        {
            Debug.LogError($"Join Room Failed : {message}");

            if (currentLobby == findTeamLobby || currentLobby == findPartnerBOTLobby)
            {
                if (reconnectAndRejoinCalled)
                {
                    reconnectAndRejoinCalled = false;

                    if (GameData.Instance.IsMatchStarted)
                        GoToHome?.Invoke();
                    else if (GameData.Instance.IsInMatchRoom)
                        GoToHome?.Invoke();

                    return;
                }

                if (!GameData.Instance.IsInMatchRoom)
                    GoToHome?.Invoke();
            }
            else if(currentLobby == customRoomLobby)
            {
                CustomRoomNotFound?.Invoke(message);
                GoToHome?.Invoke();
            }
        }

        public override void OnLeftRoom()
        {
            Debug.Log($"Left Room : {PhotonNetwork.CurrentRoom}");
        }

        public static event Action<Player, TypedLobby> PlayerEnteredRoom;

        public override void OnPlayerEnteredRoom(Player newPlayer)
        {
            Debug.Log($"Player Entered {newPlayer.NickName}");
            PlayerEnteredRoom?.Invoke(newPlayer, currentLobby);
        }

        public override void OnPlayerLeftRoom(Player otherPlayer)
        {
            PlayerLeftRoom?.Invoke(otherPlayer, currentLobby);
        }

        public override void OnFriendListUpdate(List<FriendInfo> friendList)
        {
            var friend = friendList[0];

            Debug.Log($"Friend Room Name : {friend.Room}, friend is in room : {friend.IsInRoom}");
            if (friend.IsInRoom && friend.Room != GameData.Instance.CurrentRoomId)
            {
                GameData.Instance.MatchRoomId = friend.Room;
                PhotonNetwork.JoinRoom(friend.Room);
                friendFound = true;
                // findPartnerTimer.Stop();
            }
        }

        #endregion

        #region Junk

        public static Player GetPlayer(int index)
        {
            string userId = GameData.Instance.TurnSequence[index];
            return GetPlayer(userId);
        }

        public static Player GetPlayer(string userId)
        {
            return PhotonNetwork.PlayerList.First((p) => p.UserId == userId);
        }

        public static Player GetPlayerWithActorNo(int actor)
        {
            return PhotonNetwork.PlayerList.First((p) => p.ActorNumber == actor);
        }

        #endregion
    }
}