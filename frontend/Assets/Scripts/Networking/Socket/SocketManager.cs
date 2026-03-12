using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using SocketIOClient;
using SocketIOClient.Newtonsoft.Json;
using SocketIOClient.Transport;
using UnityEngine;

namespace BigJoker.Networking.Socket
{
    public class SocketListenerEvent
    {
        public static SocketListenerEvent ConnectError = new("connect_error");
        public static SocketListenerEvent Disconnect = new("disconnect");
        public static SocketListenerEvent UserStatus = new("user_status");
        public static SocketListenerEvent FriendList = new("friendlist");
        public static SocketListenerEvent InvitationSent = new("invitation_sent");
        public static SocketListenerEvent InvitationError = new("invitation_error");
        public static SocketListenerEvent ReceiveInvitation = new("receive_invitation");

        public readonly string eventName;

        private SocketListenerEvent(string eventName)
        {
            this.eventName = eventName;
        }
    }

    public class SocketManager
    {
        private const string GetFriendList = "getFriendList";
        private const string InviteFriend = "invite_friend";
        private const string JoinRoom = "join_room";
        private const string ExitRoom = "exit_room";

        private SocketIOClient.SocketIO client;

        private SocketIOUnity socket;

        public async void Init(string token)
        {
            //TODO: check the Uri if Valid.
            var uri = new Uri("https://bigjokerapp.com:10033");
            // var uri = new Uri("http://192.168.29.234:11100");

            // socket = new SocketIOUnity(uri, new SocketIOOptions
            //       {
            //           AutoUpgrade = false, EIO = 4 , Transport = SocketIOClient.Transport.TransportProtocol.Polling
            //       }
            //   ) 
            //   
            //   { JsonSerializer = new NewtonsoftJsonSerializer() };

            socket = new SocketIOUnity(uri, new SocketIOOptions
            {
                Query = new Dictionary<string, string>
                    {
                        { "token", token }
                    },
                EIO = 4,
                Transport = TransportProtocol.Polling,
                AutoUpgrade = true
            });


            socket.JsonSerializer = new NewtonsoftJsonSerializer();

            Debug.Log($"SocketManager Initialized : {token}");

            ///// reserved socketio events
            socket.OnConnected += (sender, e) => { Debug.Log("socket.OnConnected"); };

            // socket.OnPing += (sender, e) => { Debug.Log("Ping"); };
            //
            // socket.OnPong += (sender, e) => { Debug.Log("Pong: " + e.TotalMilliseconds); };
            socket.OnDisconnected += (sender, e) => { Debug.Log("disconnect: " + e); };
            socket.OnReconnectAttempt += (sender, e) => { /*Debug.Log($"{DateTime.Now} Reconnecting: attempt = {e}");*/ };

            socket.On("Disconnect", (response) => { Debug.Log($"Disconnect"); });

            await  socket.ConnectAsync();

            // Listening to hell
            // socket.On(UserStatus, (response) => { Debug.Log($"UserStatus {response}"); });
            // socket.On(FriendList, (response) => { Debug.Log($"Received Friend List {response}"); });
            // socket.On(ReceiveInvitation, (response) => { Debug.Log($"Invitation Received From {response}"); });
            // socket.On(InvitationSent, (response) => { Debug.Log($"Invitation Sent {response}"); });
            // socket.On(InvitationError, (response) => { Debug.Log($"Invitation Error {response}"); });
            //
            // socket.On(ConnectError, (response) => { Debug.Log($"Error : {response}"); });


            // socket.On("disconnection", (s) => { Debug.Log($"Client disconnected from server"); });
            //
            // socket.OnUnityThread("spin", (data) =>
            // {
            //     Debug.Log("Spin C#");
            //     rotateAngle = 0;
            // });
            //
            // ReceivedText.text = "";
            // socket.OnAnyInUnityThread((name, response) => { response.GetValue().GetRawText() + "\n"; });
        }

        public void DeInit()
        {
            Debug.Log("Destroying");
            socket.Emit(SocketListenerEvent.Disconnect.eventName);
            socket.Dispose();
        }

        #region ListenFunctions

        public void AddSocketEventListener(SocketListenerEvent e, Action<SocketIOResponse> onEvent)
        {
            Debug.Log($"Listening for {e.eventName} {socket == null}");
            socket.OnUnityThread(e.eventName, onEvent);
        }

        public void RemoveSocketEventListener(SocketListenerEvent e)
        {
            socket.Off(e.eventName);
        }

        #endregion

        #region EmitFunctions

        public void EmitGetFriendList(string userId)
        {
            Debug.Log("Getting Friend List");
            socket.Emit(GetFriendList, userId);
        }

        public void EmitInviteFriend(string friendUserId, string roomName)
        {
            socket.Emit(InviteFriend, new InviteData(friendUserId, roomName));
        }

        public void EmitJoinRoom()
        {
            socket.Emit(JoinRoom);
        }

        public void EmitExitRoom()
        {
            socket.Emit(ExitRoom);
        }

        #endregion

        public void EmitMessage()
        {
            socket.Emit("message", "Message from client");
        }

        public static bool IsJSON(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;
            str = str.Trim();
            if ((str.StartsWith("{") && str.EndsWith("}")) || //For object
                (str.StartsWith("[") && str.EndsWith("]"))) //For array
                try
                {
                    var obj = JToken.Parse(str);
                    return true;
                }
                catch (Exception ex) //some other exception
                {
                    Console.WriteLine(ex.ToString());
                    return false;
                }
            else
                return false;
        }
    }

    class InviteData
    {
        public string receiverId;
        public string roomName;

        public InviteData(string receiverId, string roomName)
        {
            this.receiverId = receiverId;
            this.roomName = roomName;
        }
    }
}