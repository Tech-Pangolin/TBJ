using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class MatchFoundUI : UIBase
    {
        [SerializeField] private TMP_Text player1;
        [SerializeField] private TMP_Text player2;
        [SerializeField] private TMP_Text player3;
        [SerializeField] private TMP_Text player4;

        [SerializeField] private Button continueButton;

        private void OnEnable()
        {
            continueButton.onClick.AddListener(OnContinueButtonClick);
        }

        private void OnDisable()
        {
            continueButton.onClick.RemoveListener(OnContinueButtonClick);
        }

        public override void Initialize()
        {
            base.Initialize();

            if (PhotonNetwork.IsMasterClient)
                continueButton.interactable = true;
            else
                continueButton.interactable = false;

            SetTeamNames();
        }

        private void SetTeamNames()
        {
            player1.text = GameData.Instance.MyPlayerData.Name;
            player2.text = GameData.Instance.PartnerPlayerData.Name;

            var opponentIndex = (GameData.Instance.MyIndex + 1) % GameData.Instance.Players.Count;
            player3.text = GameData.Instance.Players[opponentIndex].Name;
            player4.text = GameData.Instance.Players[GameData.Instance.GetPartnerIndex(opponentIndex)].Name;
        }

        private void OnContinueButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.GameplayInfo, StateChangeMode.All);
        }
    }
}