using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class ForgotPasswordState : State
    {
        private readonly ForgotPasswordUI forgotPasswordUI;

        public ForgotPasswordState(UIStateController stateController, ForgotPasswordUI forgotPasswordUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.forgotPasswordUI = forgotPasswordUI;
            this.forgotPasswordUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            forgotPasswordUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            forgotPasswordUI.DeInitialize();
        }
    }
}