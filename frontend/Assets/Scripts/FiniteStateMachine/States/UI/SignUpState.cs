using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class SignUpState : State
    {
        private readonly SignUpUI signUpUI;

        public SignUpState(UIStateController stateController, SignUpUI signUpUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.signUpUI = signUpUI;
            this.signUpUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            signUpUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            signUpUI.DeInitialize();
        }
    }
}