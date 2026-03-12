using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI.Popup;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker.UI
{
    public class GameRuleUI : UIBase
    {
        [SerializeField] private Button jokerJokerDeuceButton;
        [SerializeField] private Button jokerJokerAceButton;
        [SerializeField] private Button aceHighButton;
        [SerializeField] private Button returnToLobbyButton;

        private GameInfoPopup gameInfoPopup;

        private void OnEnable()
        {
            jokerJokerDeuceButton.onClick.AddListener(OnJokerJokerDeuceButtonClick);
            jokerJokerAceButton.onClick.AddListener(OnJokerJokerAceButtonClick);
            aceHighButton.onClick.AddListener(OnAceHighButtonClick);
            returnToLobbyButton.onClick.AddListener(OnReturnToLobbyButtonClick);
        }

        private void OnDisable()
        {
            jokerJokerDeuceButton.onClick.RemoveListener(OnJokerJokerDeuceButtonClick);
            jokerJokerAceButton.onClick.RemoveListener(OnJokerJokerAceButtonClick);
            aceHighButton.onClick.RemoveListener(OnAceHighButtonClick);
            returnToLobbyButton.onClick.RemoveListener(OnReturnToLobbyButtonClick);
        }

        public void Configure(UIStateController uiStateController, LoadingPopup loadingPopup, ErrorPopup errorPopup, GameInfoPopup gameInfoPopup)
        {
            Configure(uiStateController, loadingPopup, errorPopup);
            this.gameInfoPopup = gameInfoPopup;
        }

        public override void DeInitialize()
        {
            base.DeInitialize();
            gameInfoPopup.Disable();
        }

        private void OnJokerJokerDeuceButtonClick()
        {
            gameInfoPopup.ShowGameplayInfo(GameplayType.JokerJokerDeuce, null);
        }

        private void OnJokerJokerAceButtonClick()
        {
            gameInfoPopup.ShowGameplayInfo(GameplayType.JokerJokerAce, null);
        }

        private void OnAceHighButtonClick()
        {
            gameInfoPopup.ShowGameplayInfo(GameplayType.AceHigh, null);
        }

        private void OnReturnToLobbyButtonClick()
        {
            uiStateController.ChangeState(uiStateFactory.Home);
        }
    }
}