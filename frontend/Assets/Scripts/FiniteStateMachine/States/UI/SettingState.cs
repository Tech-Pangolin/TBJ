using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class SettingState : State
    {
        private readonly SettingUI settingUI;

        public SettingState(UIStateController stateController, SettingUI settingUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.settingUI = settingUI;
            this.settingUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            settingUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            settingUI.DeInitialize();
        }
    }
}