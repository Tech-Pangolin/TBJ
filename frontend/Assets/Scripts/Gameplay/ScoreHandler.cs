using System;
using BigJoker.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.Gameplay
{
    public class ScoreHandler : MonoBehaviour
    {
        [SerializeField] private TMP_Text teamBookLabel;
        [SerializeField] private TMP_Text teamBook;
        [SerializeField] private TMP_Text opposingTeamBookLabel;
        [SerializeField] private TMP_Text opposingTeamBook;
        [SerializeField] private TMP_Text gameplayTypeLabel;

        [SerializeField] private TMP_Text teamScoreLabel;
        [SerializeField] private TMP_Text teamScore;
        [SerializeField] private TMP_Text opposingTeamScoreLabel;
        [SerializeField] private TMP_Text opposingTeamScore;
        [SerializeField] private TMP_Text score;

        #region Details

        [SerializeField] private GameObject scoreScreen;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text bidsDisplay;

        [SerializeField] private TMP_Text booksDisplay;

        // [SerializeField] private TMP_Text bagsDisplay;
        [SerializeField] private TMP_Text teamScoreDisplay;
        [SerializeField] private TMP_Text opponentTeamScoreDisplay;

        [field: SerializeField] public Button PlayAgainButton { get; private set; }

        #endregion

        private int teamBookCount; // won bids
        private int teamBidCount; // amount you think you can win

        private int opposingTeamBookCount;
        private int opposingTeamBidCount;

        private int teamScoreCount;
        private int opposingTeamScoreCount;

        private int scoreCount;


        private void OnEnable()
        {
            Reset();

            var myPlayerName = GetShowName(GameData.Instance.MyPlayerData.Name);
            var partnerName = GetShowName(GameData.Instance.PartnerPlayerData.Name);

            var opponentIndex = (GameData.Instance.MyIndex + 1) % GameData.Instance.Players.Count;
            var opponent1Name = GetShowName(GameData.Instance.Players[opponentIndex].Name);
            var opponent2Name = GetShowName(GameData.Instance.Players[GameData.Instance.GetPartnerIndex(opponentIndex)].Name);

            teamBookLabel.text = $"<font-weight=400>{myPlayerName} + {partnerName} :</font-weight>";
            teamScoreLabel.text = $"<font-weight=400>{myPlayerName} + {partnerName} :</font-weight>";

            opposingTeamBookLabel.text = $"<font-weight=400>{opponent1Name} + {opponent2Name} :</font-weight>";
            opposingTeamScoreLabel.text = $"<font-weight=400>{opponent1Name} + {opponent2Name} :</font-weight>";

            gameplayTypeLabel.text = $"<font-weight=400>Game Type : {GetGamePlayTypeName(GameData.Instance.GameplayType)}</font-weight>";

            scoreCount = GameData.Instance.Score;
            score.text = $"<font-weight=400>Playing to {scoreCount}</font-weight>";
        }

        private static string GetGamePlayTypeName(GameplayType gameplayType)
        {
            return gameplayType switch
            {
                GameplayType.JokerJokerDeuce => "JJD",
                GameplayType.JokerJokerAce => "JJA",
                GameplayType.AceHigh => "AH",
                _ => throw new ArgumentOutOfRangeException(nameof(gameplayType), gameplayType, null)
            };
        }

        private static string GetShowName(string name)
        {
            return name.Substring(0, Mathf.Min(name.Length, 10));
        }

        private void Reset()
        {
            ResetBidAndBook();
            ResetScore();
        }

        public void ResetBidAndBook()
        {
            teamBidCount = 0;
            teamBookCount = 0;
            opposingTeamBidCount = 0;
            opposingTeamBookCount = 0;

            for (int i = 0; i < GameData.Instance.Players.Count; i++)
            {
                GameData.Instance.Players[i].BookCount = 0;
            }
            
            teamBook.text = $" {teamBookCount}/{teamBidCount}";
            opposingTeamBook.text = $" {opposingTeamBookCount}/{opposingTeamBidCount}";
        }

        private void ResetScore()
        {
            teamScoreCount = 0;
            opposingTeamScoreCount = 0;


            teamScore.text = $" {teamScoreCount.ToString()}";
            opposingTeamScore.text = $" {opposingTeamScoreCount.ToString()}";
        }

        private void OnDisable()
        {
            scoreScreen.SetActive(false);
        }

        public void UpdateBidCount(int playerIndex, int bid)
        {
            if (playerIndex == GameData.Instance.MyIndex || playerIndex == GameData.Instance.PartnerIndex)
            {
                teamBidCount += bid;
                teamBook.text = $" {teamBookCount}/{teamBidCount}";
            }
            else
            {
                opposingTeamBidCount += bid;
                opposingTeamBook.text = $" {opposingTeamBookCount}/{opposingTeamBidCount}";
            }
        }

        public void UpdateBookCount(int playerIndex, int book)
        {
            Debug.Log($"Updating Book for playerIndex : {playerIndex}, book : {teamBookCount}");

            if (playerIndex == GameData.Instance.MyIndex || playerIndex == GameData.Instance.PartnerIndex)
            {
                teamBookCount += book;
                teamBook.text = $" {teamBookCount}/{teamBidCount}";
            }
            else
            {
                opposingTeamBookCount += book;
                opposingTeamBook.text = $" {opposingTeamBookCount}/{opposingTeamBidCount}";
            }
        }

        public void UpdateScoreCount(int playerIndex, int score)
        {
            if (playerIndex == GameData.Instance.MyIndex || playerIndex == GameData.Instance.PartnerIndex)
            {
                teamScoreCount += score;
                teamScore.text = $" {teamScoreCount.ToString()}";
            }
            else
            {
                opposingTeamScoreCount += score;
                opposingTeamScore.text = $" {opposingTeamScoreCount.ToString()}";
            }
        }

        public void DisplayScores()
        {
            scoreScreen.SetActive(true);

            if (teamScoreCount > GameData.Instance.Score && opposingTeamScoreCount > GameData.Instance.Score)
            {
                if (teamScoreCount > opposingTeamScoreCount)
                    title.text = $"Your Team Won";
                else
                    title.text = $"Your Team Lost";
            }
            else if (teamScoreCount > GameData.Instance.Score)
                title.text = $"Your Team Won";
            else
                title.text = $"Your Team Lost";

            bidsDisplay.text = teamBidCount.ToString();
            booksDisplay.text = teamBookCount.ToString();
            teamScoreDisplay.text = teamScoreCount.ToString();
            opponentTeamScoreDisplay.text = opposingTeamScoreCount.ToString();
        }

        public void Refresh()
        {
            Reset();
            for (int i = 0; i < GameData.Instance.Players.Count; i++)
            {
                var player = GameData.Instance.Players[i];
                UpdateBidCount(i, player.BidCount);
                UpdateBookCount(i, player.BookCount);
            }

            UpdateScoreCount(0, GameData.Instance.Team02Score);
            UpdateScoreCount(1, GameData.Instance.Team13Score);
            // if (GameData.Instance.Team02Score >= GameData.Instance.Score || GameData.Instance.Team13Score >= GameData.Instance.Score)
            //     DisplayScores();
        }
    }
}