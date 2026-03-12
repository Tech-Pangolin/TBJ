using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;
using BigJoker.Video;
using Photon.Pun;

namespace BigJoker.FiniteStateMachine.States
{
    public class HomeState : State
    {
        private readonly HomeUI homeUI;

        public HomeState(UIStateController stateController, HomeUI homeUI, LoadingPopup loadingPopup, ErrorPopup errorPopup, PermissionPopup permissionPopup)
            : base(stateController)
        {
            this.homeUI = homeUI;
            this.homeUI.Configure(stateController, loadingPopup, errorPopup, permissionPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            VideoHandler.Leave();
            homeUI.Initialize();
            PhotonNetwork.Disconnect();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            homeUI.DeInitialize();
        }
    }
}