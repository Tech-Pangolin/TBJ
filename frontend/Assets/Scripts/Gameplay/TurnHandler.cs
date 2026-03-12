using System;
using BigJoker.Data;
using BigJoker.DebugUtils;
using BigJoker.Networking;
using BigJoker.Store;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace BigJoker.Gameplay
{
    public class TurnHandler : IDisposable
    {
        private static class TurnEventSender
        {
            public static void InitiateTurnRaiseEvent()
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.InitiateTurnEventCode, null, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void ChangeTurnRaiseEvent(int currentPlayerIndex)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.All,
                };

                object content = currentPlayerIndex;

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.ChangeTurnEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void ForceTurnRaiseEvent(int currentPlayerIndex)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.All,
                };

                object content = currentPlayerIndex;

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.ForceTurnEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void RoundCompletedRaiseEvent(int roundCount)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.All,
                };

                object content = roundCount;

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.RoundCompletedEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void MatchCompletedRaiseEvent(int matchCount)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.All,
                };

                object content = matchCount;

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.MatchCompletedEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }
        }

        private class TurnEventReceiver : EventReceiver
        {
            private static TurnHandler turnHandler;

            public TurnEventReceiver(TurnHandler turnHandler)
            {
                TurnEventReceiver.turnHandler = turnHandler;
                StartReceivingEvents();
            }

            protected override void OnEvent(EventData photonEvent)
            {
                var eventCode = (RaiseEventCode)photonEvent.Code;

                switch (eventCode)
                {
                    case RaiseEventCode.InitiateTurnEventCode:
                    {
                        turnHandler?.OnInitiateTurnRequestReceived();
                        break;
                    }

                    case RaiseEventCode.ChangeTurnEventCode:
                    {
                        var currentPlayerIndex = (int)photonEvent.CustomData;
                        turnHandler?.OnExecuteTurn(currentPlayerIndex);
                        break;
                    }

                    case RaiseEventCode.ForceTurnEventCode:
                    {
                        var currentPlayerIndex = (int)photonEvent.CustomData;
                        turnHandler?.OnForceTurn(currentPlayerIndex);
                        break;
                    }

                    case RaiseEventCode.RoundCompletedEventCode:
                    {
                        var roundCount = (int)photonEvent.CustomData;
                        turnHandler?.OnRoundCompleted(roundCount);
                        break;
                    }

                    case RaiseEventCode.MatchCompletedEventCode:
                    {
                        var matchCount = (int)photonEvent.CustomData;
                        Debug.Log($"MatchCount Received : {matchCount}");
                        turnHandler?.OnMatchCompleted(matchCount);
                        break;
                    }
                }
            }
        }

        public event Action<int> ExecuteTurn;
        public event Action ForceTurn;

        public event Action<int> RoundCompleted;
        public event Action<int> MatchCompleted;

        public const int TotalRoundsInAMatch = CardCount / PlayerCount;

        private const int PlayerCount = 4;
        private const int CardCount = 52;

        private int RoundCount => turnCount / PlayerCount;
        private int MatchCount => RoundCount / TotalRoundsInAMatch;

        private int currentPlayerIndex;

        private int turnCount;

        private bool IsRoundCompleted => (turnCount != 0) && ((turnCount % PlayerCount) == 0);
        private bool IsMatchCompleted => (RoundCount != 0) && ((RoundCount % TotalRoundsInAMatch) == 0);
        private bool roundCompletedEventRaised = false;

        private TurnEventReceiver eventReceiver;

        private bool isDisposed = false;

        private Timer timer;
        private Timer botTimer;

        private bool canCallTimeout;
        public event Action TurnTimeout;

        public TurnHandler(int firstPlayerIndex)
        {
            eventReceiver = new TurnEventReceiver(this);
            timer = new Timer(30000);
            botTimer = new Timer(10000);

            botTimer.Elapsed += () =>
            {
                if (Memory.botIndexList.Find(x => x == currentPlayerIndex) != null
                  && PhotonNetwork.IsMasterClient
                  && currentPlayerIndex > 0)
                {
                    DevDebug.Log($"BOT INITIATED !!", DebugColor.Lime);
                    OnForceTurn(currentPlayerIndex);

                    TurnTimeout?.Invoke();
                }
            };

            timer.Elapsed += () =>
            {
                if (!canCallTimeout)
                    return;

                // if (NetworkManager.IsMasterClient)
                //     TurnEventSender.ForceTurnRaiseEvent(currentPlayerIndex);

                // todo: solve for the edge case when the current player took its turn but the timer run out.
                if (PhotonNetwork.IsMasterClient)
                {
                    DevDebug.Log("Forcing the player to play !!", DebugColor.Cyan);
                    OnForceTurn(currentPlayerIndex);
                }

                TurnTimeout?.Invoke();
            };

            SetFirstPlayerIndex(firstPlayerIndex);
        }

        ~TurnHandler()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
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
            isDisposed = true;
        }

        public void SetFirstPlayerIndex(int firstPlayerIndex)
        {
            currentPlayerIndex = (firstPlayerIndex - 1) % PlayerCount;
            GameData.Instance.CurrentPlayerTurnIndex = currentPlayerIndex;
        }

        public void InitiateTurn()
        {
            TurnEventSender.InitiateTurnRaiseEvent();
            OnInitiateTurnRequestReceived();
        }

        private void OnInitiateTurnRequestReceived()
        {
            canCallTimeout = false;
            timer.Stop();
            botTimer.Stop();

            if (!PhotonNetwork.IsMasterClient)
                return;

            if (IsRoundCompleted && !roundCompletedEventRaised)
            {
                TurnEventSender.RoundCompletedRaiseEvent(RoundCount);

                if (IsMatchCompleted)
                    TurnEventSender.MatchCompletedRaiseEvent(MatchCount);

                currentPlayerIndex = -1;
                GameData.Instance.CurrentPlayerTurnIndex = currentPlayerIndex;
                return;
            }

            currentPlayerIndex = (currentPlayerIndex + 1) % PlayerCount;
            GameData.Instance.CurrentPlayerTurnIndex = currentPlayerIndex;
            TurnEventSender.ChangeTurnRaiseEvent(currentPlayerIndex);
        }

        private void OnExecuteTurn(int currentPlayerIndex)
        {
            canCallTimeout = true;
            timer.Start();
            botTimer.Start();

            this.currentPlayerIndex = currentPlayerIndex;
            GameData.Instance.CurrentPlayerTurnIndex = currentPlayerIndex;
            turnCount++;

            ExecuteTurn?.Invoke(currentPlayerIndex);
        }

        private void OnForceTurn(int currentPlayerIndex)
        {
            // Ignore remote players attempt to execute turn after timer runs out
            // master client picks a card from current players deck
            // remove the card from players deck and send to all players

            // this.currentPlayerIndex = currentPlayerIndex;
            GameData.Instance.CurrentPlayerTurnIndex = currentPlayerIndex;

            // if (GameData.Instance.MyIndex == this.currentPlayerIndex)
            ForceTurn?.Invoke();
            // InitiateTurn();
        }


        private void OnRoundCompleted(int roundCount)
        {
            roundCompletedEventRaised = true;

            RoundCompleted?.Invoke(roundCount);

            roundCompletedEventRaised = false;
        }

        private void OnMatchCompleted(int matchCount)
        {
            MatchCompleted?.Invoke(matchCount);
        }
    }
}