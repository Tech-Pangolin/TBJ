using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class SearchUserState : State
    {
        private readonly SearchUserUI searchUserUI;

        public SearchUserState(UIStateController stateController, SearchUserUI searchUserUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.searchUserUI = searchUserUI;
            this.searchUserUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            searchUserUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            searchUserUI.DeInitialize();
        }
    }
}