using System.Collections.Generic;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.FiniteStateMachine.StateFactories;
using BigJoker.Gameplay;
using BigJoker.UI;
using Photon.Pun;
using Webmobril.Cards;

namespace BigJoker.FiniteStateMachine.States
{
    public class SortingComparer : IComparer<Card>
    {
        private IComparer<Card> comparer;

        public SortingComparer(IComparer<Card> comparer)
        {
            this.comparer = comparer;
        }

        public int Compare(Card x, Card y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (ReferenceEquals(null, y)) return 1;
            if (ReferenceEquals(null, x)) return -1;

            int c = comparer.Compare(x, y);

            if ((x.Suit is SuitType.Diamond && y.Suit is SuitType.Club) || (x.Suit is SuitType.Club && y.Suit is SuitType.Diamond))
                c *= -1;

            return c;
        }
    }

    public class InitializationState : State, ISyncState
    {
        private readonly CardView cardView;
        private GameStateFactory gameStateFactory;
        private GameLogic gameLogic;

        public InitializationState(GameStateController stateController, GameplayUI gameplayUI, GameLogic gameLogic)
            : base(stateController)
        {
            cardView = gameplayUI.CardView;
            this.gameLogic = gameLogic;
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            gameStateFactory ??= ((GameStateController)stateController).GameStateFactory;
            DataHandler.CardsReceived += OnCardsReceived;
            DataHandler.CardsDealt += OnCardsDealt;
            DataHandler.GameDataReceived += OnGameDataReceived;

            if (GameData.SyncingGameData)
            {
                GameData.SyncingGameData = false;
                OnGameDataReceived();
            }
            else
            {
                GameData.Instance.CurrentStateName = GetType().FullName;
                GameData.Instance.FirstPlayerIndex++;

                #region todo: remove when Card autoplaying is implemented

                foreach (var player in GameData.Instance.Players)
                    player.cards.Clear();

                #endregion
            }
        }

        public void OnStateSynced()
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            GenerateCards();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            DataHandler.CardsReceived -= OnCardsReceived;
            DataHandler.CardsDealt -= OnCardsDealt;
            DataHandler.GameDataReceived -= OnGameDataReceived;
        }

        private void GenerateCards()
        {
            // using faceJoker as Little Joker and wildCard as Big Joker
            // May remove the Card system in future.
            var cards = Card.CardFactory.GetDeckOfCards(1, 1, 1);

            switch (GameData.Instance.GameplayType)
            {
                case GameplayType.JokerJokerDeuce:
                    cards.RemoveAll(card =>
                        card.Value is CardValueType.Two && card.Suit is SuitType.Heart or SuitType.Diamond);
                    break;

                case GameplayType.JokerJokerAce:
                    cards.RemoveAll(card =>
                        card.Value is CardValueType.Two && card.Suit is SuitType.Heart or SuitType.Spade);
                    break;

                case GameplayType.AceHigh:
                    cards.RemoveAll(card => card.Value is CardValueType.Face or CardValueType.WildCard);
                    break;
            }

            var deck = new Deck(cards);
            deck.Shuffle();

            DataHandler.SendCardsGeneratedRaiseEvent(deck.GetCards);
        }

        private void OnCardsReceived(List<Card> cards)
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            DealCards();
        }

        private static void DealCards()
        {
            var i = 0;

            List<List<Card>> dealtCards = new()
            {
                new List<Card>(13),
                new List<Card>(13),
                new List<Card>(13),
                new List<Card>(13)
            };

            foreach (var card in GameData.Instance.AllCards)
            {
                var cardList = dealtCards[i++ % GameData.Instance.Players.Count];
                cardList.Add(card);
            }

            DataHandler.SendCardsDealtRaiseEvent(dealtCards);
        }

        private void OnCardsDealt()
        {
            gameLogic.comparer.PreferredSuitType = SuitType.DEFAULT;
            SortingComparer sortingComparer = new(gameLogic.comparer);
            GameData.Instance.MyPlayerData.cards.Sort(sortingComparer);

            cardView.StartCardsAnimation(GameData.Instance.FirstPlayerIndex, GameData.Instance.MyPlayerData.cards, () =>
                stateController.ChangeState(gameStateFactory.Bidding));
        }

        private void OnGameDataReceived()
        {
            if (GameData.Instance.CurrentStateName == GetType().FullName)
            {
                // todo: check if necessary since we are populating cards in GameplayState maybe not needed just goto Bidding and then return; here
                if (GameData.Instance.MyPlayerData.cards.Count > 0)
                    OnCardsDealt();
            }
            else if (GameData.Instance.CurrentStateName == typeof(BiddingState).FullName)
            {
                GameData.SyncingGameData = true;
                stateController.ChangeState(gameStateFactory.Bidding);
            }
            else if (GameData.Instance.CurrentStateName == typeof(MatchState).FullName)
            {
                GameData.SyncingGameData = true;
                stateController.ChangeState(gameStateFactory.Match);
            }
        }
    }
}