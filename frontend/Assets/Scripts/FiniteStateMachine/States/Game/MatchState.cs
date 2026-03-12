using System.Collections.Generic;
using System.Linq;
using BigJoker.Api;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.FiniteStateMachine.StateFactories;
using BigJoker.Gameplay;
using BigJoker.Networking;
using BigJoker.UI;
using BigJoker.UI.Popup;
using Photon.Pun;
using UnityEngine;
using Webmobril.Cards;
using WebSocketSharp;

namespace BigJoker.FiniteStateMachine.States
{
    public enum GameEndCondition : byte
    {
        NotDefined,
        ScoreAchieved,
        ATeamWon13Books,
        ATeamWon10BooksInFirstRound
    }

    public class MatchState : State, ISyncState
    {
        private readonly CardView cardView;
        private readonly MatchInfoPopup matchInfoPopup;
        private readonly GameplayUI gameplayUI;
        private readonly ScoreHandler scoreHandler;
        private GameStateFactory gameStateFactory;
        private TurnHandler turnHandler;

        private GameLogic gameLogic;

        public MatchState(GameStateController stateController, GameplayUI gameplayUI, GameLogic gameLogic)
            : base(stateController)
        {
            cardView = gameplayUI.CardView;
            matchInfoPopup = gameplayUI.MatchInfoPopup;
            this.gameplayUI = gameplayUI;
            scoreHandler = gameplayUI.ScoreHandler;
            this.gameLogic = gameLogic;
        }

        public override void Enter()
        {
            base.OnStateEnter(this);

            if (GameData.SyncingGameData)
            {
                GameData.SyncingGameData = false;
                OnGameDataReceived();
            }

            GameData.Instance.CurrentStateName = GetType().FullName;
            gameStateFactory ??= ((GameStateController)stateController).GameStateFactory;

            turnHandler = new TurnHandler(GameData.Instance.FirstPlayerIndex);
            turnHandler.ExecuteTurn += OnExecuteTurn;
            turnHandler.ForceTurn += OnForceTurn;
            turnHandler.RoundCompleted += OnRoundCompleted;
            turnHandler.MatchCompleted += OnMatchCompleted;
            turnHandler.TurnTimeout += OnTurnTimeout;

            cardView.CardClicked += OnCardClicked;
            cardView.PlayCardDone += OnPlayCardDone;
            // cardView.CardsCollected += OnCardsCollected;

            matchInfoPopup.HandInfoClosed += OnMatchInfoPopupHandInfoClosed;

            DataHandler.ClickedCardReceived += OnClickedCardReceived;
            DataHandler.BookCountReceived += OnBookCountReceived;
            DataHandler.TeamScoresReceived += OnTeamScoresReceived;

            DataHandler.CollectCardsRequestReceived += OnCollectCardsRequestReceived;
            DataHandler.GameDataReceived += OnGameDataReceived;
        }

        public void OnStateSynced()
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            turnHandler.InitiateTurn();
        }

        public override void Exit()
        {
            base.OnStateExit(this);

            turnHandler.ExecuteTurn -= OnExecuteTurn;
            turnHandler.ForceTurn -= OnForceTurn;
            turnHandler.RoundCompleted -= OnRoundCompleted;
            turnHandler.MatchCompleted -= OnMatchCompleted;
            turnHandler.TurnTimeout -= OnTurnTimeout;
            turnHandler.Dispose();

            cardView.CardClicked -= OnCardClicked;
            cardView.PlayCardDone -= OnPlayCardDone;
            // cardView.CardsCollected -= OnCardsCollected;
            cardView.CleanUp();

            matchInfoPopup.HandInfoClosed -= OnMatchInfoPopupHandInfoClosed;
            scoreHandler.ResetBidAndBook();

            DataHandler.ClickedCardReceived -= OnClickedCardReceived;
            DataHandler.BookCountReceived -= OnBookCountReceived;
            DataHandler.TeamScoresReceived -= OnTeamScoresReceived;

            DataHandler.CollectCardsRequestReceived -= OnCollectCardsRequestReceived;
            DataHandler.GameDataReceived -= OnGameDataReceived;
        }

        private void OnExecuteTurn(int currentPlayerIndex)
        {
            gameplayUI.ShowHighlight(currentPlayerIndex);

            if (GameData.Instance.MyIndex == currentPlayerIndex)
                cardView.IsInteractable = true;
        }

        private void OnTurnTimeout()
        {
            cardView.IsInteractable = false;
        }

        private void OnForceTurn()
        {
            SortedDictionary<Card, int> cardsToCompare = null;
            Debug.Log($"Forcing Player with {GameData.Instance.CurrentPlayerTurnIndex} to take its turn.");
            var cards = GameData.Instance.Players[GameData.Instance.CurrentPlayerTurnIndex].cards;
            int index = Random.Range(0, cards.Count);
            // LogSystem.LogColorEvent(LogColor.yellow, "{0} of {1}", cards[index].Value, cards[index].Suit);
            
            index = SelectCardIndexForAI(cards, cardsToCompare, index);

            DataHandler.SendClickedCardRaiseEvent(GameData.Instance.CurrentPlayerTurnIndex, cards[index]);
            turnHandler.InitiateTurn();
        }

        private int SelectCardIndexForAI(List<Card> cards, SortedDictionary<Card, int> cardsToCompare, int index)
        {
            for(int i = 0; i < cards.Count; i++)
            {
                // LogSystem.LogColorEvent(LogColor.yellow, "{0} of {1}", cards[i].Value, cards[i].Suit);

                if (gameLogic.IsPreferredSuitTypePublic(cards[i]))
                {
                    cardsToCompare = gameLogic.GetCardsToCompare();
                    break;
                }
            }

            if (cardsToCompare != null && cardsToCompare.Count > 0)
            {
                var temp = cardsToCompare.First().Key;
                bool cardIndexSelected = false;

                for (int i = (cards.Count - 1); i > -1; i--)
                {
                    // LogSystem.LogColorEvent(LogColor.red, "{0} of {1} ({2})", cards[i].Value, cards[i].Suit, (int)cards[i].Value);
                    if (gameLogic.IsPreferredSuitTypePublic(cards[i]))
                    {
                        // LogSystem.LogColorEvent(LogColor.green, "{0} of {1} ({2})", cards[i].Value, cards[i].Suit, (int)cards[i].Value);
                        // LogSystem.LogColorEvent(LogColor.green, "{0} of {1} ({2})", temp.Value, temp.Suit, (int)temp.Value);
                        if (cards[i].Value > temp.Value)
                        {
                            index = i;
                            break;
                        }
                        else if (!gameLogic.IsReneging(GameData.Instance.CurrentPlayerTurnIndex, cards[i]))
                        {
                            if(!cardIndexSelected)
                            {
                                cardIndexSelected = true;
                                index = i;
                            }
                        }
                    }
                }
            }

            return index;
        }

        private void OnRoundCompleted(int roundCount)
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            var winnerIndex = gameLogic.GetWinnerIndex();

            DataHandler.SendBookCountRaiseEvent(winnerIndex, 1);
            DataHandler.CollectCardRaiseEvent(winnerIndex);

            if (roundCount < TurnHandler.TotalRoundsInAMatch)
            {
                // if (gameLogic.RenegerIndex >= 0)
                //     turnHandler.SetFirstPlayerIndex((gameLogic.RenegerIndex + 1) % 4);
                // else
                turnHandler.SetFirstPlayerIndex(winnerIndex);
                turnHandler.InitiateTurn();
            }
        }

        private int currentMatchCount;

        private void OnMatchCompleted(int matchCount)
        {
            currentMatchCount = matchCount;
            if (!PhotonNetwork.IsMasterClient)
                return;
            // show a popup to give choice of playing a hand.

            CalculateScore();

            // DataHandler.SendBagsRaiseEvent(team02Score, team13Score);
        }

        private void CalculateScore()
        {
            var team02Bid = GameData.Instance.Players[0].BidCount + GameData.Instance.Players[2].BidCount;
            var team02Book = GameData.Instance.Players[0].BookCount + GameData.Instance.Players[2].BookCount;
            var team02Bag = team02Book - team02Bid;

            var team02Score = 0;

            if (team02Bag >= 0)
                team02Score += team02Bid * 10 + team02Book - team02Bid;
            else
                team02Score -= team02Bid * 10;

            var team13Bid = GameData.Instance.Players[1].BidCount + GameData.Instance.Players[3].BidCount;
            var team13Book = GameData.Instance.Players[1].BookCount + GameData.Instance.Players[3].BookCount;
            var team13Bag = team13Book - team13Bid;

            var team13Score = 0;

            if (team13Bag >= 0)
                team13Score += team13Bid * 10 + team13Book - team13Bid;
            else
                team13Score -= team13Bid * 10;

            DataHandler.SendTeamScoresRaiseEvent(team02Score, team13Score);
        }

        private void OnCardClicked(Card card)
        {
            DataHandler.SendClickedCardRaiseEvent(GameData.Instance.MyIndex, card);
        }

        private void OnClickedCardReceived(int playerIndex, Card card)
        {
            cardView.StartPlayingCard(playerIndex, card);

            if (PhotonNetwork.IsMasterClient && gameLogic.IsReneging(playerIndex, card))
            {
                DataHandler.PlayerRenegedRaiseEvent(playerIndex);
                DataHandler.SendBookCountRaiseEvent(playerIndex, -4);
                DataHandler.SendBookCountRaiseEvent((playerIndex + 1) % GameData.Instance.Players.Count, 4);
            }

            gameLogic.AddCardForComparison(playerIndex, card);
        }

        private void OnPlayCardDone()
        {
            turnHandler.InitiateTurn();
        }

        // private void OnCardsCollected()
        // {
        //     Debug.Log($"Cards Collected");
        //     turnHandler.InitiateTurn();
        // }

        private void OnBookCountReceived(int playerIndex, int bookCount)
        {
            Debug.Log($"Book Count Received: {bookCount}");
            scoreHandler.UpdateBookCount(playerIndex, bookCount);
        }

        private void OnTeamScoresReceived(int team02Score, int team13Score)
        {
            scoreHandler.UpdateScoreCount(0, team02Score);
            scoreHandler.UpdateScoreCount(1, team13Score);

            Debug.Log($"TEAM02 SCORE {team02Score}, TEAM13SCORE {team13Score}");

            // if()GameData.Instance.MyPlayerData.bo

            foreach (var player in GameData.Instance.Players)
                Debug.Log($"{player.Name} Bid: {player.BidCount}, Book: {player.BookCount}");

            if (HasGameEnded(out var condition))
            {
                if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentLobby != NetworkManager.customRoomLobby)
                    CallEndGameApi();

                // scoreHandler.DisplayScores();
                matchInfoPopup.ShowScoreInfo(GameData.Instance.Team02Score, GameData.Instance.Team13Score, condition);
            }

            // if (GameData.Instance.Team02Score >= GameData.Instance.Score || GameData.Instance.Team13Score >= GameData.Instance.Score)
            // {
            //     // game ended
            //     if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentLobby != NetworkManager.customRoomLobby)
            //         CallEndGameApi();
            //
            //     // scoreHandler.DisplayScores();
            //     matchInfoPopup.ShowScoreInfo(GameData.Instance.Team02Score, GameData.Instance.Team13Score);
            // }
            else
                matchInfoPopup.ShowHandInfo(team02Score, team13Score);

            Debug.Log($"WinCondition : {condition}");
        }

        private bool HasGameEnded(out GameEndCondition condition)
        {
            if (GameData.Instance.Team02Score >= GameData.Instance.Score || GameData.Instance.Team13Score >= GameData.Instance.Score)
            {
                condition = GameEndCondition.ScoreAchieved;
                return true;
            }

            // team has won 13 book
            if (GameData.Instance.IndexOfTeamThatWon13Books != -1)
            {
                condition = GameEndCondition.ATeamWon13Books;
                return true;
            }

            // a team has bid 10 and won 10 books in the first round

            Debug.Log($"IndexOfTeamThatBidAndWon10Books : {GameData.Instance.IndexOfTeamThatBidAndWon10Books}");
            Debug.Log($"currentMatchCount : {currentMatchCount}");
            if (GameData.Instance.IndexOfTeamThatBidAndWon10Books != -1 && currentMatchCount == 1)
            {
                condition = GameEndCondition.ATeamWon10BooksInFirstRound;
                return true;
            }

            condition = GameEndCondition.NotDefined;
            return false;
        }

        private void OnMatchInfoPopupHandInfoClosed()
        {
            stateController.ChangeState(gameStateFactory.Initialization);
        }

        private static void CallEndGameApi()
        {
            string winnerId;
            if (GameData.Instance.Team02Score > GameData.Instance.Team13Score)
                winnerId = GameData.Instance.TurnSequence[0];
            else
                winnerId = GameData.Instance.TurnSequence[1];

            GameApi.EndGame(new(GameData.Instance.CurrentRoomId, "0", winnerId), null);
        }

        private void OnCollectCardsRequestReceived(int winnerIndex)
        {
            cardView.CollectCards(winnerIndex);
            gameLogic.ClearComparison();
        }

        private void OnGameDataReceived()
        {
            Debug.Log($"State Name : {GameData.Instance.CurrentStateName}, full name {GetType().FullName}");
            Debug.Log($"Current Player Turn Index {GameData.Instance.CurrentPlayerTurnIndex}, My Index : {GameData.Instance.MyIndex}");

            if (GameData.Instance.CurrentStateName == GetType().FullName)
                OnExecuteTurn(GameData.Instance.CurrentPlayerTurnIndex);
            else if (GameData.Instance.CurrentStateName == typeof(InitializationState).FullName)
            {
                GameData.SyncingGameData = true;
                stateController.ChangeState(gameStateFactory.Initialization);
            }
            else if (GameData.Instance.CurrentStateName == typeof(BiddingState).FullName)
            {
                GameData.SyncingGameData = true;
                stateController.ChangeState(gameStateFactory.Bidding);
            }
        }
    }
}