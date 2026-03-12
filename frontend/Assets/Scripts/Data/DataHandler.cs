using System;
using System.Collections.Generic;
using System.Linq;
using BigJoker.Actions;
using BigJoker.DebugUtils;
using BigJoker.Networking;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Webmobril.Cards;

namespace BigJoker.Data
{
    public static class DataHandler
    {
        private static class DataValidationHandler
        {
            private static class DataValidationEventSender
            {
                public static void SendSeatTakenForValidation(string userId, int seatIndex)
                {
                    RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                    {
                        Receivers = ReceiverGroup.Others,
                    };

                    object[] content = { userId, seatIndex };

                    PhotonNetwork.RaiseEvent((byte)RaiseEventCode.ValidateSeatTakenEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                    ValidateSeatTaken(userId, seatIndex);
                }

                public static void SendBidCountForValidation(int playerIndex, int bidCount)
                {
                    RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                    {
                        Receivers = ReceiverGroup.Others,
                    };

                    object[] content = { playerIndex, bidCount };

                    PhotonNetwork.RaiseEvent((byte)RaiseEventCode.ValidateBidCountEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                    ValidateBidCount(playerIndex, bidCount);
                }

                public static void SendClickedCardForValidation(int playerIndex, Card card)
                {
                    RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                    {
                        Receivers = ReceiverGroup.Others,
                    };

                    object[] content = { playerIndex, Card.ToSerializedJson(card) };

                    PhotonNetwork.RaiseEvent((byte)RaiseEventCode.ValidateClickedCardEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                    ValidateClickedCard(playerIndex, card);
                }
            }

            private class DataValidationEventReceiver : EventReceiver
            {
                protected override void OnEvent(EventData photonEvent)
                {
                    var eventCode = (RaiseEventCode)photonEvent.Code;

                    object[] data;

                    switch (eventCode)
                    {
                        case RaiseEventCode.ValidateSeatTakenEventCode:
                            data = (object[])photonEvent.CustomData;
                            ValidateSeatTaken((string)data[0], (int)data[1]);
                            break;
                        case RaiseEventCode.ValidateBidCountEventCode:
                            data = (object[])photonEvent.CustomData;
                            ValidateBidCount((int)data[0], (int)data[1]);
                            break;

                        case RaiseEventCode.ValidateClickedCardEventCode:
                            data = (object[])photonEvent.CustomData;
                            ValidateClickedCard((int)data[0], Card.FromJson(data[1].ToString()));
                            break;

                        case RaiseEventCode.AcknowlegeBotGamePlay:

                            if (PhotonNetwork.IsMasterClient)
                                return;

                            DevDebug.Log("Bot game start Called", DebugColor.Salmon);

                            Act.BotPlayAction();
                            break;
                    }
                }
            }

            private static DataValidationEventReceiver eventReceiver;

            public static void StartReceivingEvents()
            {
                eventReceiver ??= new DataValidationEventReceiver();
                eventReceiver.StartReceivingEvents();
            }

            public static void StopReceivingEvents()
            {
                eventReceiver.StopReceivingEvents();
            }

            public static void SendSeatTakenForValidation(string userId, int seatIndex)
            {
                DataValidationEventSender.SendSeatTakenForValidation(userId, seatIndex);
            }

            public static void SendBidCountForValidation(int playerIndex, int bidCount)
            {
                DataValidationEventSender.SendBidCountForValidation(playerIndex, bidCount);
            }

            public static void SendClickedCardRaiseEvent(int playerIndex, Card card)
            {
                DataValidationEventSender.SendClickedCardForValidation(playerIndex, card);
            }

            private static void ValidateSeatTaken(string userId, int seatIndex)
            {
                if (!PhotonNetwork.IsMasterClient)
                    return;

                Debug.Log("Checking if Seat Available");

                bool seatAvailable = GameData.Instance.IsSeatAvailable(seatIndex);

                if (!seatAvailable)
                {
                    Debug.Log($"Seat {seatIndex} is occupied by {NetworkManager.GetPlayer(GameData.Instance.TurnSequence[seatIndex])}");
                    seatIndex = -1;
                }

                DataEventSender.SendSeatTakenRaiseEvent(userId, seatIndex);
            }

            private static void ValidateBidCount(int playerIndex, int bidCount)
            {
                if (!PhotonNetwork.IsMasterClient)
                    return;

                Debug.Log($"BidCountValidated : Clamped between 0 and 13");

                var bid = Mathf.Clamp(bidCount, 0, 13 - GameData.Instance.Players[(playerIndex + 2) % GameData.Instance.Players.Count].BidCount);
                DataEventSender.SendBidCountRaiseEvent(playerIndex, bid);
            }

            private static void ValidateClickedCard(int playerIndex, Card card)
            {
                if (!PhotonNetwork.IsMasterClient)
                    return;

                // check if it is players turn
                // if not then throw exception Your time ran out. Master Client has forced your turn.

                if (playerIndex != GameData.Instance.CurrentPlayerTurnIndex)
                {
                    Debug.LogError($"Master Client forced Player {NetworkManager.GetPlayer(playerIndex).NickName} turn.");
                    SendGameDataRaiseEvent(NetworkManager.GetPlayer(playerIndex).ActorNumber);
                    return;
                }

                Debug.Log($"Card {card} is being validated");

                var otherCard = GameData.Instance.Players[playerIndex].cards.Find(c => c == card);

                if (otherCard is null)
                    throw new Exception($"Card validation failed, Specified Card {card} is not held by player : {NetworkManager.GetPlayer(playerIndex).NickName}");

                // check for Renegging
                // if not

                DataEventSender.SendClickedCardRaiseEvent(playerIndex, card);
            }
        }

        private static class DataEventSender
        {
            public static void SendGameDataRaiseEvent(int actor)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    TargetActors = new[] { actor },
                };

                object content = GameData.Instance;
                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendGameDataEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void SendTurnSequenceRaiseEvent(string[] turnSequence, bool receiveAcknowledgement, Action<RaiseEventCode> acknowledgementReceived = null, Action<RaiseEventCode> acknowledgementTimeout = null)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                if (receiveAcknowledgement)
                {
                    var ackHandler = new AcknowledgementHandler(RaiseEventCode.SendTurnSequenceEventCode);
                    ackHandler.AcknowledgementReceived += acknowledgementReceived;
                    ackHandler.AcknowledgementTimeout += acknowledgementTimeout;
                }

                object[] content = { receiveAcknowledgement, turnSequence[0], turnSequence[1], turnSequence[2], turnSequence[3] };
                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendTurnSequenceEventCode, content, raiseEventOptions, SendOptions.SendReliable);
            }

            public static void SendSeatTakenRaiseEvent(string userId, int seatIndex)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object[] content = { userId, seatIndex };
                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendSeatTakenEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                SetSeatTaken(userId, seatIndex);
            }

            public static void SendCardsGeneratedRaiseEvent(List<Card> cards)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others
                };

                object content = Card.ToSerializedJson(cards.ToArray());

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendCardsGeneratedEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                SetGeneratedCardData(cards);
            }

            public static void SendCardsDealtRaiseEvent(List<List<Card>> dealtCards)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others
                };

                object[] content = new object[dealtCards.Count];

                for (int i = 0; i < dealtCards.Count; i++)
                    content[i] = Card.ToSerializedJson(dealtCards[i].ToArray());

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendCardsDealtEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                SetDealtCardsData(dealtCards);
            }

            public static void SendBidCountRaiseEvent(int playerIndex, int bidCount)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object[] content = { playerIndex, bidCount };

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendBidCountEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                SetBidCount(playerIndex, bidCount);
            }

            public static void SendBookCountRaiseEvent(int playerIndex, int bookCount)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object[] content = { playerIndex, bookCount };

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendBookCountEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                SetBookCount(playerIndex, bookCount);
            }

            public static void SendClickedCardRaiseEvent(int playerIndex, Card card)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object[] content = { playerIndex, Card.ToSerializedJson(card) };

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendClickedCardEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                SetClickedCardData(playerIndex, card);
            }

            public static void CollectCardRaiseEvent(int winnerIndex)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object content = winnerIndex;

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.CollectCardsEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                CollectCards(winnerIndex);
            }

            public static void PlayerRenegedRaiseEvent(int playerIndex)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object content = playerIndex;

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.PlayerRenegedEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                PlayerRenegged(playerIndex);
            }

            public static void SendTeamScoresRaiseEvent(int team02Score, int team13Score)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object[] content = { team02Score, team13Score };

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendTeamScoresEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                SetTeamScores(team02Score, team13Score);
            }

            public static void SendScoreRaiseEvent(int score)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object content = score;

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendScoreEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                SetScore(score);
            }

            public static void SendGameplayTypeRaiseEvent(GameplayType gameplayType)
            {
                RaiseEventOptions raiseEventOptions = new RaiseEventOptions
                {
                    Receivers = ReceiverGroup.Others,
                };

                object content = (int)gameplayType;

                PhotonNetwork.RaiseEvent((byte)RaiseEventCode.SendGameplayTypeEventCode, content, raiseEventOptions, SendOptions.SendReliable);
                SetGameplayType(gameplayType);
            }
        }

        private class DataEventReceiver : EventReceiver
        {
            protected override void OnEvent(EventData photonEvent)
            {
                var eventCode = (RaiseEventCode)photonEvent.Code;

                switch (eventCode)
                {
                    case RaiseEventCode.SendGameDataEventCode:
                    {
                        SetGameData((GameData)photonEvent.CustomData);
                        break;
                    }

                    case RaiseEventCode.SendSeatTakenEventCode:
                    {
                        var data = (object[])photonEvent.CustomData;
                        SetSeatTaken((string)data[0], (int)data[1]);
                        break;
                    }

                    case RaiseEventCode.SendTurnSequenceEventCode:
                    {
                        var data = (object[])photonEvent.CustomData;
                        var receiveAcknowledgement = (bool)data[0];
                        var turnSequence = new string[4];

                        if (receiveAcknowledgement)
                            AcknowledgementHandler.SendAcknowledgementRaiseEvent(RaiseEventCode.SendTurnSequenceEventCode, photonEvent.Sender);

                        for (int i = 1; i < data.Length; i++)
                            turnSequence[i - 1] = (string)data[i];

                        SetTurnSequence(turnSequence);
                        break;
                    }

                    case RaiseEventCode.SendCardsGeneratedEventCode:
                    {
                        var cards = (string)photonEvent.CustomData;
                        SetGeneratedCardData(Card.FromJsonToArray(cards).ToList());
                        break;
                    }

                    case RaiseEventCode.SendCardsDealtEventCode:
                    {
                        var c = (object[])photonEvent.CustomData;

                        List<List<Card>> dealtCards = new();

                        for (int i = 0; i < c.Length; i++)
                            dealtCards.Add(Card.FromJsonToArray(c[i].ToString()).ToList());

                        SetDealtCardsData(dealtCards);
                        break;
                    }

                    case RaiseEventCode.SendBidCountEventCode:
                    {
                        var data = Array.ConvertAll((object[])photonEvent.CustomData, Convert.ToInt32);
                        SetBidCount(data[0], data[1]);
                        break;
                    }

                    case RaiseEventCode.SendBookCountEventCode:
                    {
                        var data = Array.ConvertAll((object[])photonEvent.CustomData, Convert.ToInt32);
                        SetBookCount(data[0], data[1]);
                        break;
                    }
                    case RaiseEventCode.SendScoreEventCode:
                    {
                        var score = (int)photonEvent.CustomData;
                        SetScore(score);
                        break;
                    }

                    case RaiseEventCode.SendGameplayTypeEventCode:
                    {
                        var gameplayType = (GameplayType)(int)photonEvent.CustomData;
                        SetGameplayType(gameplayType);
                        break;
                    }

                    case RaiseEventCode.SendTeamScoresEventCode:
                    {
                        var scores = (object[])photonEvent.CustomData;
                        SetTeamScores((int)scores[0], (int)scores[1]);
                        break;
                    }

                    case RaiseEventCode.SendClickedCardEventCode:
                    {
                        var d = (object[])photonEvent.CustomData;
                        var playerIndex = (int)d[0];
                        var card = Card.FromJson(d[1].ToString());
                        SetClickedCardData(playerIndex, card);
                        break;
                    }

                    case RaiseEventCode.CollectCardsEventCode:
                    {
                        var winnerIndex = (int)photonEvent.CustomData;
                        CollectCards(winnerIndex);
                        break;
                    }

                    case RaiseEventCode.PlayerRenegedEventCode:
                    {
                        var playerIndex = (int)photonEvent.CustomData;
                        PlayerRenegged(playerIndex);
                        break;
                    }
                }
            }
        }

        public static event Action GameDataReceived;
        public static event Action<string, int> SeatTaken;
        public static event Action<List<Card>> CardsReceived;
        public static event Action CardsDealt;
        public static event Action<int, int> BidCountReceived;
        public static event Action<int, int> BookCountReceived;
        public static event Action<int> ScoreReceived;
        public static event Action<GameplayType> GameplayTypeReceived;
        public static event Action<int, int> TeamScoresReceived;

        public static event Action<int, Card> ClickedCardReceived;
        public static event Action<int> CollectCardsRequestReceived;

        public static event Action<int> PlayerReneggedRequestReceived;


        private static DataEventReceiver eventReceiver;

        public static void StartReceivingEvents()
        {
            DataValidationHandler.StartReceivingEvents();
            eventReceiver ??= new DataEventReceiver();
            eventReceiver.StartReceivingEvents();
        }

        public static void StopReceivingEvents()
        {
            DataValidationHandler.StopReceivingEvents();
            eventReceiver.StopReceivingEvents();
        }

        #region SendData

        public static void SendGameDataRaiseEvent(int actor) => DataEventSender.SendGameDataRaiseEvent(actor);
        public static void SendTurnSequenceRaiseEvent(string[] turnSequence, bool receiveAcknowledgement = false, Action<RaiseEventCode> acknowledgementReceived = null, Action<RaiseEventCode> acknowledgementTimeout = null) => DataEventSender.SendTurnSequenceRaiseEvent(turnSequence, receiveAcknowledgement, acknowledgementReceived, acknowledgementTimeout);
        public static void SendSeatTakenRaiseEvent(string userId, int seatIndex) => DataValidationHandler.SendSeatTakenForValidation(userId, seatIndex);
        public static void SendCardsGeneratedRaiseEvent(List<Card> cards) => DataEventSender.SendCardsGeneratedRaiseEvent(cards);
        public static void SendCardsDealtRaiseEvent(List<List<Card>> dealtCards) => DataEventSender.SendCardsDealtRaiseEvent(dealtCards);
        public static void SendBidCountRaiseEvent(int playerIndex, int bidCount) => DataValidationHandler.SendBidCountForValidation(playerIndex, bidCount);
        public static void SendBookCountRaiseEvent(int playerIndex, int bookCount) => DataEventSender.SendBookCountRaiseEvent(playerIndex, bookCount);
        public static void SendClickedCardRaiseEvent(int playerIndex, Card card) => DataValidationHandler.SendClickedCardRaiseEvent(playerIndex, card);
        public static void CollectCardRaiseEvent(int winnerIndex) => DataEventSender.CollectCardRaiseEvent(winnerIndex);
        public static void PlayerRenegedRaiseEvent(int playerIndex) => DataEventSender.PlayerRenegedRaiseEvent(playerIndex);
        public static void SendScoreRaiseEvent(int score) => DataEventSender.SendScoreRaiseEvent(score);
        public static void SendGameplayTypeRaiseEvent(GameplayType gameplayType) => DataEventSender.SendGameplayTypeRaiseEvent(gameplayType);
        public static void SendTeamScoresRaiseEvent(int team02Score, int team13Score) => DataEventSender.SendTeamScoresRaiseEvent(team02Score, team13Score);

        #endregion

        #region SetData

        private static void SetGameData(GameData gameData)
        {
            GameData.Overwrite(gameData);
            GameDataReceived?.Invoke();
        }

        private static void SetTurnSequence(string[] turnSequence)
        {
            GameData.Instance.TurnSequence = turnSequence;
        }

        private static void SetSeatTaken(string userId, int seatIndex)
        {
            if (seatIndex != -1)
            {
                GameData.Instance.TurnSequence[seatIndex] = userId;
                GameData.Instance.Players[seatIndex].Name = NetworkManager.GetPlayer(userId).NickName;
                GameData.Instance.seatAvailable[seatIndex] = false;
            }

            SeatTaken?.Invoke(userId, seatIndex);
        }

        private static void SetGeneratedCardData(List<Card> cards)
        {
            GameData.Instance.AllCards = cards;
            CardsReceived?.Invoke(cards);
        }

        private static void SetDealtCardsData(List<List<Card>> dealtCards)
        {
            for (int i = 0; i < dealtCards.Count; i++)
            {
                var player = GameData.Instance.Players[i];
                var cards = dealtCards[i];

                player.SetCards(cards);
            }

            CardsDealt?.Invoke();
        }

        private static void SetBidCount(int playerIndex, int bidCount)
        {
            GameData.Instance.Players[playerIndex].BidCount = bidCount;
            BidCountReceived?.Invoke(playerIndex, bidCount);
        }

        private static void SetBookCount(int playerIndex, int bookCount)
        {
            GameData.Instance.Players[playerIndex].BookCount += bookCount;
            BookCountReceived?.Invoke(playerIndex, bookCount);
        }

        private static void SetTeamScores(int team02Score, int team13Score)
        {
            GameData.Instance.Team02Score += team02Score;
            GameData.Instance.Team13Score += team13Score;

            TeamScoresReceived?.Invoke(team02Score, team13Score);
        }

        private static void SetClickedCardData(int playerIndex, Card card)
        {
            GameData.Instance.Players[playerIndex].RemoveCard(card);
            ClickedCardReceived?.Invoke(playerIndex, card);
        }

        private static void SetScore(int score)
        {
            GameData.Instance.Score = score;
            ScoreReceived?.Invoke(score);
        }

        private static void SetGameplayType(GameplayType gameplayType)
        {
            GameData.Instance.GameplayType = gameplayType;
            Debug.Log($"Gameplay Type Updated : {gameplayType}");
            GameplayTypeReceived?.Invoke(gameplayType);
        }

        #endregion

        private static void CollectCards(int winnerIndex)
        {
            CollectCardsRequestReceived?.Invoke(winnerIndex);
        }

        private static void PlayerRenegged(int playerIndex)
        {
            PlayerReneggedRequestReceived?.Invoke(playerIndex);
        }
    }
}