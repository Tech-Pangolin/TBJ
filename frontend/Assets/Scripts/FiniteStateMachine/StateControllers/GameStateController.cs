using BigJoker.FiniteStateMachine.StateFactories;
using BigJoker.Gameplay;
using BigJoker.UI;

namespace BigJoker.FiniteStateMachine.StateControllers
{
    public class GameStateController : StateController
    {
        public GameStateFactory GameStateFactory { get; }

        public GameStateController(GameplayUI gameplayUI, GameLogic gameLogic)
        {
            GameStateFactory = new GameStateFactory(this, gameplayUI, gameLogic);
            stateFactory = GameStateFactory;
        }
    }
}