using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class AccountState : State
    {
        private readonly AccountUI accountUI;

        public AccountState(UIStateController stateController, AccountUI accountUI, LoadingPopup loadingPopup, ErrorPopup errorPopup, PermissionPopup permissionPopup, SelectAvatarPopup selectAvatarPopup)
            : base(stateController)
        {
            this.accountUI = accountUI;
            this.accountUI.Configure(stateController, loadingPopup, errorPopup, permissionPopup, selectAvatarPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            accountUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            accountUI.DeInitialize();
        }
    }
}