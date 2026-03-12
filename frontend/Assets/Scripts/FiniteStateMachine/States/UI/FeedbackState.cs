using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.UI;
using BigJoker.UI.Popup;

namespace BigJoker.FiniteStateMachine.States
{
    public class FeedbackState : State
    {
        private readonly FeedbackUI feedbackUI;

        public FeedbackState(UIStateController stateController, FeedbackUI feedbackUI, LoadingPopup loadingPopup, ErrorPopup errorPopup)
            : base(stateController)
        {
            this.feedbackUI = feedbackUI;
            this.feedbackUI.Configure(stateController, loadingPopup, errorPopup);
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            feedbackUI.Initialize();
        }

        public override void Exit()
        {
            base.OnStateExit(this);
            feedbackUI.DeInitialize();
        }
    }
}