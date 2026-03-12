using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class FriendRequestState : State
    {
        private readonly FriendRequestUI friendRequestUI;

        public FriendRequestState(UIStateController stateController, FriendRequestUI friendRequestUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.friendRequestUI = friendRequestUI;
            this.friendRequestUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            friendRequestUI.Initialize();
        }


        public override void Exit()
        {
            base.OnStateExit(this);
            friendRequestUI.DeInitialize();
        }
    }
}