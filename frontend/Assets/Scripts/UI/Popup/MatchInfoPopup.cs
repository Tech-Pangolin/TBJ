using System;
using System.Collections;
using BigJoker.Data;
using BigJoker.FiniteStateMachine.States;
using BigJoker.Store;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI.Popup
{
    public class MatchInfoPopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text winLoseReasonLabel;

        [SerializeField] private TMP_Text myTeamLabel;
        [SerializeField] private TMP_Text myTeamScore;

        [SerializeField] private TMP_Text opponentTeamLabel;
        [SerializeField] private TMP_Text opponentTeamScore;

        [field: SerializeField] public Button homeButton;
        [field: SerializeField] public Button replayButton;

        public event Action HandInfoClosed;

        public void ShowHandInfo(int team02CurrentHandScore, int team13CurrentHandScore)
        {
            gameObject.SetActive(true);
            homeButton.transform.parent.gameObject.SetActive(false);
            SetData("Match Info", team02CurrentHandScore, team13CurrentHandScore);
            StartCoroutine(WaitBeforeHiding());
        }

        private IEnumerator WaitBeforeHiding()
        {
            yield return new WaitForSeconds(4f);
            gameObject.SetActive(false);
            HandInfoClosed?.Invoke();
        }

        public void ShowScoreInfo(int team02Score, int team13Score, GameEndCondition condition = GameEndCondition.NotDefined)
        {
            gameObject.SetActive(true);
            homeButton.transform.parent.gameObject.SetActive(true);
            replayButton.gameObject.SetActive(PhotonNetwork.IsMasterClient);

            SetData(null, team02Score, team13Score, condition);
        }

        private void SetData(string title, int team02Score, int team13Score, GameEndCondition condition = GameEndCondition.NotDefined)
        {
            int myScore;
            int opponentScore;

            if (GameData.Instance.MyIndex == 0 || GameData.Instance.MyIndex == 2)
            {
                myScore = team02Score;
                opponentScore = team13Score;
            }
            else
            {
                myScore = team13Score;
                opponentScore = team02Score;
            }

            if (title is null)
                switch (condition)
                {
                    case GameEndCondition.ScoreAchieved:
                    {
                        titleLabel.text = myScore > opponentScore ? "Your Team Won" : "Your Team Lost";
                        winLoseReasonLabel.gameObject.SetActive(false);
                        break;
                    }

                    case GameEndCondition.ATeamWon13Books:
                    {
                        var wonTeamIndex = GameData.Instance.IndexOfTeamThatWon13Books;
                        if (GameData.Instance.MyIndex == wonTeamIndex || GameData.Instance.PartnerIndex == wonTeamIndex)
                        {
                            titleLabel.text = "Your Team Won";
                            winLoseReasonLabel.text = "Your team won because your team won 13 consecutive books.";
                        }
                        else
                        {
                            titleLabel.text = "Your Team Lost";
                            winLoseReasonLabel.text = "Your team lost because other team won 13 consecutive books.";
                        }

                        winLoseReasonLabel.gameObject.SetActive(true);
                        break;
                    }

                    case GameEndCondition.ATeamWon10BooksInFirstRound:
                    {
                        var wonTeamIndex = GameData.Instance.IndexOfTeamThatBidAndWon10Books;
                        if (GameData.Instance.MyIndex == wonTeamIndex || GameData.Instance.PartnerIndex == wonTeamIndex)
                        {
                            titleLabel.text = "Your Team Won";
                            winLoseReasonLabel.text = "Your team won because your team bid and won 10 consecutive books in first hand.";
                        }
                        else
                        {
                            titleLabel.text = "Your Team Lost";
                            winLoseReasonLabel.text = "Your team lost because other team bid and won 10 consecutive books in first hand.";
                        }

                        winLoseReasonLabel.gameObject.SetActive(true);
                        break;
                    }
                    default:
                        winLoseReasonLabel.gameObject.SetActive(false);
                        break;
                }
            else
            {
                titleLabel.text = title;
                winLoseReasonLabel.gameObject.SetActive(false);
            }

            myTeamLabel.text = $"{GameData.Instance.MyPlayerData.Name} & {GameData.Instance.PartnerPlayerData.Name}";
            myTeamScore.text = myScore.ToString();
            var opponentIndex = (GameData.Instance.MyIndex + 1) % GameData.Instance.Players.Count;

            opponentTeamLabel.text = Memory.isPlayWithBot? $"BOT 1 & BOT 2" : $"{GameData.Instance.Players[opponentIndex].Name} & {GameData.Instance.Players[GameData.Instance.GetPartnerIndex(opponentIndex)].Name}";
            
            opponentTeamScore.text = opponentScore.ToString();
        }
    }
}