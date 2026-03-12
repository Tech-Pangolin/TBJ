using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class ResetPasswordState : State
    {
        private readonly ResetPasswordUI _resetPasswordUI;

        public ResetPasswordState(UIStateController stateController, ResetPasswordUI resetPasswordUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this._resetPasswordUI = resetPasswordUI;
            this._resetPasswordUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            _resetPasswordUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            _resetPasswordUI.DeInitialize();
        }
    }
}