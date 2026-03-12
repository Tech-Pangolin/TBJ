using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class ChangePasswordState : State
    {
        private readonly ChangePasswordUI _changePasswordUI;
        public ChangePasswordState(UIStateController stateController, ChangePasswordUI changePasswordUI,
            LoadingPopup loadingPopup, ErrorPopup errorPopup) : base(stateController)
        {
            this._changePasswordUI = changePasswordUI;
            this._changePasswordUI.Configure(stateController, loadingPopup, errorPopup);
        }
        
        public override void Enter()
        {
            base.OnStateEnter(this);
            _changePasswordUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            _changePasswordUI.DeInitialize();
        }
        
    }
}