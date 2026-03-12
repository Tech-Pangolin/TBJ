using System;
using System.Collections.Generic;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateFactories;
using BigJoker.FiniteStateMachine.States;
using BigJoker.Networking;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace BigJoker.FiniteStateMachine.StateControllers
{
    public enum StateChangeMode : byte
    {
        Self,
        Other,
        All
    }

    public class StateController : IDisposable
    {
        private static class StateControllerEventSender
        {
            public static void InitiateStateChangeRaiseEvent(string stateName, string userIdToIgnore = "")
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others
                };

                object[] content = { stateName, userIdToIgnore };
                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.InitiateStateChangeEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void ChangeStateRaiseEvent(string stateName, string userIdToIgnore = "")
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others
                };

                object[] content = { stateName, userIdToIgnore };
                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.ChangeStateEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void InitiateStateSyncRaiseEvent(string stateControllerName, string playerUserId)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object content = new[] { stateControllerName, playerUserId };

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.InitiateStateSyncEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void SyncStateRaiseEvent(string stateControllerName, string playerUserId)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object content = new[] { stateControllerName, playerUserId };

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SyncStateEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void ForceStateSyncRaiseEvent(string stateControllerName, string playerUserId)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object content = new[] { stateControllerName, playerUserId };

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SyncStateEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }
        }

        private class StateControllerEventReceiver : EventReceiver
        {
            private StateController stateController;

            public StateControllerEventReceiver(StateController stateController)
            {
                this.stateController = stateController;
                StartReceivingEvents();
            }

            protected override void OnEvent(EventData photonEvent)
            {
                var eventCode = (RaiseEventCode)photonEvent.Code;

                switch (eventCode)
                {
                    case RaiseEventCode.InitiateStateChangeEventCode:
                    {
                        var data = (object[])photonEvent.CustomData;
                        var (stateName, userIdToIgnore) = ((string)data[0], (string)data[1]);
                        stateController.InitiateStateChange(stateName, userIdToIgnore);
                        break;
                    }

                    case RaiseEventCode.ChangeStateEventCode:
                    {
                        var data = (object[])photonEvent.CustomData;
                        var (stateName, userIdToIgnore) = ((string)data[0], (string)data[1]);
                        stateController.ChangeState(stateName, userIdToIgnore);
                        break;
                    }

                    case RaiseEventCode.InitiateStateSyncEventCode:
                    {
                        var data = Array.ConvertAll((object[])photonEvent.CustomData, Convert.ToString);
                        var (stateControllerName, playerUserId) = (data[0], data[1]);
                        stateController.InitiateStateSync(stateControllerName, playerUserId);
                        break;
                    }

                    case RaiseEventCode.SyncStateEventCode:
                    {
                        var data = Array.ConvertAll((object[])photonEvent.CustomData, Convert.ToString);
                        var (stateControllerName, playerUserId) = (data[0], data[1]);
                        stateController.SyncState(stateControllerName, playerUserId);
                        break;
                    }
                }
            }
        }

        /// <summary>Called before a state change occurs.</summary>
        /// <param name="currentState">The current state</param>
        /// <param name="nextState">The next state</param>
        public event Action<State, State> StateChange;

        /// <summary>Called after a state change occurs.</summary>
        /// <param name="previousState">The previous state</param>
        /// <param name="currentState">The current state</param>
        public event Action<State, State> StateChanged;

        private event Action OnStateSynced;

        protected StateFactory stateFactory;

        private readonly StateMachine stateMachine;
        private readonly StateControllerEventReceiver eventReceiver;

        private HashSet<string> syncedPlayers = new(4);
        private bool isDisposed = false;

        private readonly Timer syncTimer = new(15000);

        public static event Action<bool> OnOffHeaderFooter;

        protected StateController()
        {
            stateMachine = new StateMachine();
            stateMachine.StateChange += OnStateChange;
            stateMachine.StateChanged += OnStateChanged;

            syncTimer.Elapsed += () =>
            {
                Debug.Log("ForceSyncState");
                ForceSyncState();
            };

            eventReceiver = new StateControllerEventReceiver(this);
        }

        ~StateController()
        {
            Dispose(false);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (isDisposed)
                return;

            // If disposing equals true, dispose all managed
            // and unmanaged resources.
            // if (disposing)
            // {
            //     // Dispose managed resources if any.
            // }

            // Call the appropriate methods to clean up
            // unmanaged resources here.
            // If disposing is false,
            // only the following code is executed.
            eventReceiver.StopReceivingEvents();
            syncTimer.Dispose();

            isDisposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void OnStateChange(State currentState, State nextState)
        {
            StateChange?.Invoke(currentState, nextState);
        }

        private void OnStateChanged(State previousState, State currentState)
        {
            syncTimer.Stop();
            StateChanged?.Invoke(previousState, currentState);
            OnStateSynced = null;

            if (currentState is not ISyncState syncState)
                return;

            // if (prevTimeStamp = -1)
            //      syncTimer.Interval = 10000ms
            // else
            //      syncTimer.Interval = currentTimeStamp - prevTimeStamp

            syncTimer.Start();
            OnStateSynced = syncState.OnStateSynced;

            StateControllerEventSender.InitiateStateSyncRaiseEvent(GetType().FullName, PhotonNetwork.LocalPlayer.UserId);
            InitiateStateSync(GetType().FullName, PhotonNetwork.LocalPlayer.UserId);
        }

        public void ChangeState(State state, StateChangeMode mode = StateChangeMode.Self)
        {
            if (state.GetType().FullName == "BigJoker.FiniteStateMachine.States.HomeState")
            {
                OnOffHeaderFooter?.Invoke(true);
            }
            else
            {
                OnOffHeaderFooter?.Invoke(false);
            }
            if (mode is StateChangeMode.Self)
            {
                stateMachine.SetState(state);
                return;
            }

            var stateName = state.GetType().FullName;
            Debug.Log("uiStateFactory.Home.GetType().FullName: " + stateName);

            if (mode is StateChangeMode.Other)
            {
                StateControllerEventSender.InitiateStateChangeRaiseEvent(stateName, PhotonNetwork.NetworkingClient.UserId);
                InitiateStateChange(stateName, PhotonNetwork.NetworkingClient.UserId);
                return;
            }

            StateControllerEventSender.InitiateStateChangeRaiseEvent(stateName);
            InitiateStateChange(stateName);
        }

        private void InitiateStateChange(string stateName, string userIdToIgnore = "")
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            StateControllerEventSender.ChangeStateRaiseEvent(stateName, userIdToIgnore);
            PhotonNetwork.SendAllOutgoingCommands();
            ChangeState(stateName, userIdToIgnore);
        }

        private void ChangeState(string stateName, string userIdToIgnore = "")
        {
            // if(stateName == "")
            var state = stateFactory.GetState(stateName);

            if (state == null)
                return;

            var canChangeState = string.IsNullOrEmpty(userIdToIgnore) || PhotonNetwork.NetworkingClient.UserId != userIdToIgnore;

            if (canChangeState)
                ChangeState(state);
        }

        #region SyncState

        private void InitiateStateSync(string stateControllerName, string playerUserId)
        {
            if (!PhotonNetwork.IsMasterClient || GetType().FullName != stateControllerName)
                return;

            StateControllerEventSender.SyncStateRaiseEvent(stateControllerName, playerUserId);
            SyncState(stateControllerName, playerUserId);
        }

        private void SyncState(string stateControllerName, string playerUserId)
        {
            if (GetType().FullName != stateControllerName)
                return;

            syncedPlayers.Add(playerUserId);

            if (syncedPlayers.Count == GameData.Instance.Players.Count)
                ForceSyncState();
        }

        private void ForceSyncState()
        {
            syncTimer.Stop();
            OnStateSynced?.Invoke();
            syncedPlayers.Clear();
        }

        #endregion

        public void Back()
        {
            stateMachine.Back();
        }

        public void ExitCurrentState()
        {
            stateMachine.ExitCurrentState();
        }
    }
}