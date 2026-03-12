using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.FiniteStateMachine.StateFactories;
using BigJoker.UI;

namespace BigJoker.FiniteStateMachine.States
{
    public class WaitState : State, ISyncState
    {
        private GameStateFactory gameStateFactory;

        public WaitState(GameStateController stateController, GameplayUI gameplayUI)
            : base(stateController)
        {
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            gameStateFactory ??= ((GameStateController)stateController).GameStateFactory;
        }

        public void OnStateSynced()
        {
            stateController.ChangeState(gameStateFactory.Initialization);
        }

        public override void Exit()
        {
            base.OnStateExit(this);
        }
    }
}