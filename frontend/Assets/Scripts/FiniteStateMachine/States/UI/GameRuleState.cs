using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class GameRuleState : State
    {
        private readonly GameRuleUI gameRuleUI;

        public GameRuleState(UIStateController stateController, GameRuleUI gameRuleUI, LoadingPopup loadingPopup, ErrorPopup errorPopup, GameInfoPopup gameInfoPopup)
            : base(stateController)
        {
            this.gameRuleUI = gameRuleUI;
            this.gameRuleUI.Configure(stateController, loadingPopup, errorPopup, gameInfoPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            gameRuleUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            gameRuleUI.DeInitialize();
        }
    }
}