using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class VerifyOtpState : State
    {
        private readonly VerifyOtpUI verifyOtpUI;

        public VerifyOtpState(UIStateController stateController, VerifyOtpUI verifyOtpUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.verifyOtpUI = verifyOtpUI;
            this.verifyOtpUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            verifyOtpUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            verifyOtpUI.DeInitialize();
        }
    }
}