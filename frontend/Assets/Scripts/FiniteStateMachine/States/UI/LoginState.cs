using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class LoginState : State
    {
        private readonly LoginUI loginUI;

        public LoginState(UIStateController stateController, LoginUI loginUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.loginUI = loginUI;
            this.loginUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            loginUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            loginUI.DeInitialize();
        }
    }
}