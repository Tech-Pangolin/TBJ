using System.Collections.Generic;
using System.Linq;
using BigJoker.Data;
using Webmobril.Cards;

namespace BigJoker.Gameplay
{
    public class GameLogic
    {
        public abstract class CardComparer : IComparer<Card>
        {
            public SuitType PreferredSuitType { get; set; }
            public abstract int Compare(Card x, Card y);
        }

        private sealed class JokerJokerDeuceComparer : CardComparer
        {
            public override int Compare(Card x, Card y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (ReferenceEquals(null, y)) return 1;
                if (ReferenceEquals(null, x)) return -1;

                int suitComparison = y.Suit.CompareTo(x.Suit);
                int valueComparison = y.Value.CompareTo(x.Value);

                if (x.Suit is SuitType.Spade && suitComparison == 0)
                {
                    if (x.Value == CardValueType.Two)
                        return -1;
                    if (y.Value == CardValueType.Two)
                        return 1;

                    return valueComparison;
                }

                if (suitComparison == 0)
                    return valueComparison;
                if (x.Suit is SuitType.Joker or SuitType.Spade || y.Suit is SuitType.Joker or SuitType.Spade)
                    return suitComparison;
                if (x.Suit == PreferredSuitType)
                    return -1;
                if (y.Suit == PreferredSuitType)
                    return 1;

                return suitComparison;
            }
        }

        private sealed class JokerJokerAceComparer : CardComparer
        {
            public override int Compare(Card x, Card y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (ReferenceEquals(null, y)) return 1;
                if (ReferenceEquals(null, x)) return -1;

                int suitComparison = y.Suit.CompareTo(x.Suit);
                int valueComparison = y.Value.CompareTo(x.Value);

                if (suitComparison == 0)
                    return valueComparison;

                if (x.Suit is SuitType.Joker or SuitType.Spade || y.Suit is SuitType.Joker or SuitType.Spade)
                    return suitComparison;
                if (x.Suit == PreferredSuitType)
                    return -1;
                if (y.Suit == PreferredSuitType)
                    return 1;

                return suitComparison;
            }
        }

        private sealed class AceHighComparer : CardComparer
        {
            public override int Compare(Card x, Card y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (ReferenceEquals(null, y)) return 1;
                if (ReferenceEquals(null, x)) return -1;

                int suitComparison = y.Suit.CompareTo(x.Suit);
                int valueComparison = y.Value.CompareTo(x.Value);

                if (suitComparison == 0)
                    return valueComparison;

                if (x.Suit is SuitType.Spade || y.Suit is SuitType.Spade)
                    return suitComparison;

                if (x.Suit == PreferredSuitType)
                    return -1;
                if (y.Suit == PreferredSuitType)
                    return 1;

                return suitComparison;
            }
        }

        public int RenegerIndex { get; private set; }

        private SortedDictionary<Card, int> comparison;
        public readonly CardComparer comparer;
        private readonly JokerJokerDeuceComparer jokerJokerDeuceComparer = new();
        private readonly JokerJokerAceComparer jokerJokerAceComparer = new();
        private readonly AceHighComparer aceHighComparer = new();


        public GameLogic(GameplayType gameplayType)
        {
            switch (gameplayType)
            {
                case GameplayType.JokerJokerDeuce:
                    comparer = jokerJokerDeuceComparer;
                    break;

                case GameplayType.JokerJokerAce:
                    comparer = jokerJokerAceComparer;
                    break;

                case GameplayType.AceHigh:
                    comparer = aceHighComparer;
                    break;
            }

            comparison = new SortedDictionary<Card, int>(comparer);
        }

        public int GetWinnerIndex()
        {
            return comparison.First().Value;
        }

        public void AddCardForComparison(int playerIndex, Card card)
        {
            if (comparison.Count == 0)
                comparer.PreferredSuitType = card.Suit;

            if (!IsReneging(playerIndex, card))
                comparison.Add(card, playerIndex);
        }

        public SortedDictionary<Card, int> GetCardsToCompare()
        {
            return comparison;
        }

        private bool IsPreferredSuitType(Card card)
        {
            return comparison.Count == 0
                   || (card.Suit is SuitType.Joker or SuitType.Spade && comparer.PreferredSuitType is SuitType.Joker or SuitType.Spade)
                   || (card.Suit == comparer.PreferredSuitType);
        }

        public bool IsPreferredSuitTypePublic(Card card)
        {
            return IsPreferredSuitType(card);
        }

        public bool IsReneging(int playerIndex, Card card)
        {
            if (IsPreferredSuitType(card))
                return false;

            var havePreferredSuitCard = HavePreferredSuitCard(playerIndex);

            if (havePreferredSuitCard)
                RenegerIndex = playerIndex;

            return havePreferredSuitCard;
        }

        private bool HavePreferredSuitCard(int playerIndex)
        {
            Card cardWithPreferredSuit = null;

            if (comparer.PreferredSuitType is SuitType.Joker or SuitType.Spade)
            {
                cardWithPreferredSuit = GameData.Instance.Players[playerIndex].cards.Find(c => c.Suit == SuitType.Spade);
                cardWithPreferredSuit ??= GameData.Instance.Players[playerIndex].cards.Find(c => c.Suit == SuitType.Joker);
            }
            else
                cardWithPreferredSuit = GameData.Instance.Players[playerIndex].cards.Find(c => c.Suit == comparer.PreferredSuitType);

            return cardWithPreferredSuit != null;
        }

        public void ClearComparison()
        {
            RenegerIndex = -1;
            comparison.Clear();
        }
    }
}