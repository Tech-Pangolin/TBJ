using BigJoker.FiniteStateMachine.StateFactories;

namespace BigJoker.FiniteStateMachine.StateControllers
{
    public class  UIStateController : StateController
    {
        public UIStateFactory UIStateFactory { get; }

        public UIStateController(UIReference uiReference)
        {
            UIStateFactory = new UIStateFactory(this, uiReference);
            stateFactory = UIStateFactory;
        }
    }
}