using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.FiniteStateMachine.States;
using BigJoker.Gameplay;
using BigJoker.UI;

namespace BigJoker.FiniteStateMachine.StateFactories
{
    public class GameStateFactory : StateFactory
    {
        public GameStateFactory(GameStateController controller, GameplayUI gamePlayUI, GameLogic gameLogic)
        {
            // Wait = new WaitState(controller, gamePlayUI);
            Initialization = new InitializationState(controller, gamePlayUI, gameLogic);
            Bidding = new BiddingState(controller, gamePlayUI);
            Match = new MatchState(controller, gamePlayUI, gameLogic);
        }

        // public WaitState Wait { get; private set; }
        public InitializationState Initialization { get; private set; }
        public BiddingState Bidding { get; private set; }
        public MatchState Match { get; private set; }
    }
}