using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace BigJoker
{
    public class NetworkTestDebugger : MonoBehaviour
    {
        public bool visible = true;

        private static Vector2 baseResolution = new(375, 812);
        private static Vector3 scale = (Vector3.one - Vector3.forward) * Mathf.Lerp(Screen.width / baseResolution.x, Screen.height / baseResolution.y, 0.8f) + Vector3.forward;
        private Matrix4x4 originalMatrix;
        private static Matrix4x4 scaleMatrix = Matrix4x4.Scale(scale);

        private static Vector2 windowSize = new(50, 50);
        private Rect windowRect = new(Vector2.zero, windowSize);
        private int windowId = 0;

        private const string FindPartner = "FindPartner";
        private const string FindTeam = "FindTeam";
        private string windowName = "";


        #region TestingVariables

        private bool showDebugger = false;

        private static readonly Dictionary<string, Action> actions = new();

        private static bool disconnectBeforeJoiningFindPartnerLobby;
        private static bool disconnectBeforeJoiningFindPartnerRoom;
        private static bool disconnectAfterJoiningFindPartnerRoom;

        private static bool disconnectBeforeJoiningFindTeamLobby;
        private static bool disconnectBeforeJoiningFindTeamRoom;
        private static bool disconnectAfterJoiningFindTeamRoom;

        private static bool disconnectOnPlayerEnteredFindPartnerRoom;

        private static bool disconnectBeforeSendingJoinFindTeamRoomAck;

        #endregion

        private void Start()
        {
            originalMatrix = GUI.matrix;
        }

        public void OnGUI()
        {
            if (!this.visible)
                return;

            GUI.matrix *= scaleMatrix;
            windowRect = GUILayout.Window(this.windowId, windowRect, this.DoWindow, windowName);
            GUI.matrix = originalMatrix;
        }

        private void DoWindow(int windowId)
        {
            if (GUILayout.Button("Debug"))
            {
                showDebugger = !showDebugger;
                if (string.IsNullOrEmpty(windowName))
                    windowName = "Network Test Debugger";
                else
                    windowName = "";

                windowRect.size = windowSize;
            }

            if (showDebugger)
            {
                GUILayout.Label("Buttons");

                if (GUILayout.Button("Disconnect"))
                    actions["Disconnect"].Invoke();

                if (GUILayout.Button("HandleFindTeamLobbyReconnection"))
                    actions["HandleFindTeamLobbyReconnection"].Invoke();

                if (GUILayout.Button("ConnectToPartnerLobby"))
                    actions["ConnectPartnerLobby"].Invoke();

                if (GUILayout.Button("ConnectTeamLobby"))
                    actions["ConnectTeamLobby"].Invoke();

                if (GUILayout.Button("Find Friend"))
                    actions["FindFriend"].Invoke();

                GUILayout.Label("Find Partner");
                disconnectBeforeJoiningFindPartnerLobby = GUILayout.Toggle(disconnectBeforeJoiningFindPartnerLobby, "Disconnect Before Joining Find Partner Lobby");
                disconnectBeforeJoiningFindPartnerRoom = GUILayout.Toggle(disconnectBeforeJoiningFindPartnerRoom, "Disconnect Before Joining Find Partner Room");
                disconnectAfterJoiningFindPartnerRoom = GUILayout.Toggle(disconnectAfterJoiningFindPartnerRoom, "Disconnect After Joining Find Partner Room");

                GUILayout.Label("Find Team");
                disconnectBeforeJoiningFindTeamLobby = GUILayout.Toggle(disconnectBeforeJoiningFindTeamLobby, "Disconnect Before Joining Find Team Lobby");
                disconnectBeforeJoiningFindTeamRoom = GUILayout.Toggle(disconnectBeforeJoiningFindTeamRoom, "Disconnect Before Joining Find Team Room");
                disconnectAfterJoiningFindTeamRoom = GUILayout.Toggle(disconnectAfterJoiningFindTeamRoom, "Disconnect After Joining Find Team Room");
                disconnectBeforeSendingJoinFindTeamRoomAck = GUILayout.Toggle(disconnectBeforeSendingJoinFindTeamRoomAck, "Disconnect Before Sending JoinFindTeam Room Ack");
            }

            GUI.DragWindow();
        }

        #region Register

        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void RegisterAction(string name, Action action)
        {
            actions.Add(name, action);
        }

        #endregion


        #region Disconnection

        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void DisconnectBeforeJoiningLobby(TypedLobby lobby)
        {
            if (lobby == null)
                return;

            if (lobby.Name == FindPartner)
                DisconnectBeforeJoiningFindPartnerLobby();
            else
                DisconnectBeforeJoiningFindTeamLobby();
        }

        private static void DisconnectBeforeJoiningFindPartnerLobby()
        {
            if (disconnectBeforeJoiningFindPartnerLobby)
            {
                PhotonNetwork.Disconnect();
                Debug.Log("Disconnected Before Joining Find Partner Lobby");
            }
        }

        private static void DisconnectBeforeJoiningFindTeamLobby()
        {
            if (disconnectBeforeJoiningFindTeamLobby)
            {
                PhotonNetwork.Disconnect();
                Debug.Log("Disconnected Before Joining Find Team Lobby");
            }
        }

        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void DisconnectBeforeJoiningRoom(TypedLobby lobby)
        {
            if (lobby == null)
                return;

            if (lobby.Name == FindPartner)
                DisconnectBeforeJoiningFindPartnerRoom();
            else
                DisconnectBeforeJoiningFindTeamRoom();
        }

        private static void DisconnectBeforeJoiningFindPartnerRoom()
        {
            if (disconnectBeforeJoiningFindPartnerRoom)
            {
                PhotonNetwork.Disconnect();
                Debug.Log("Disconnected Before Joining Find Partner Room");
            }
        }

        private static void DisconnectBeforeJoiningFindTeamRoom()
        {
            if (disconnectBeforeJoiningFindTeamRoom)
            {
                PhotonNetwork.Disconnect();
                Debug.Log("Disconnected Before Joining Find Team Room");
            }
        }


        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void DisconnectAfterJoiningRoom(TypedLobby lobby)
        {
            if (lobby == null)
                return;

            if (lobby.Name == FindPartner)
                DisconnectAfterJoiningFindPartnerRoom();
            else
                DisconnectAfterJoiningFindTeamRoom();
        }

        private static void DisconnectAfterJoiningFindPartnerRoom()
        {
            if (disconnectAfterJoiningFindPartnerRoom)
            {
                PhotonNetwork.Disconnect();
                Debug.Log("Disconnected After Joining Find Partner Room");
            }
        }

        private static void DisconnectAfterJoiningFindTeamRoom()
        {
            if (disconnectAfterJoiningFindTeamRoom)
            {
                PhotonNetwork.Disconnect();
                Debug.Log("Disconnected After Joining Find Team Room");
            }
        }

        #endregion

        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void CallFunction([NotNull] Action function)
        {
            function?.Invoke();
        }

        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        public static void DisconnectBeforeSendingJoinFindTeamRoomAck()
        {
            Debug.Log("About to Disconnect");
            if (disconnectBeforeSendingJoinFindTeamRoomAck)
            {
                PhotonNetwork.Disconnect();
                Debug.Log("Disconnected Before Sending JoinFindTeam Room Ack");
            }
        }
    }
}