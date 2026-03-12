using BigJoker.Data;
using BigJoker.FiniteStateMachine.StateControllers;
using BigJoker.FiniteStateMachine.StateFactories;
using BigJoker.Gameplay;
using BigJoker.UI;
using BigJoker.UI.Popup;
using Photon.Pun;

using BigJoker.DebugUtils;
using BigJoker.Actions;

namespace BigJoker.FiniteStateMachine.States
{
    public class BiddingState : State, ISyncState
    {
        private readonly BidPopup bidPopup;
        private readonly GameplayUI gameplayUI;
        private readonly ScoreHandler scoreHandler;
        private GameStateFactory gameStateFactory;
        private TurnHandler turnHandler;

        public BiddingState(GameStateController stateController, GameplayUI gameplayUI)
            : base(stateController)
        {
            bidPopup = gameplayUI.BidPopup;
            this.gameplayUI = gameplayUI;
            scoreHandler = gameplayUI.ScoreHandler;
        }

        public override void Enter()
        {
            base.OnStateEnter(this);
            if (GameData.SyncingGameData)
            {
                GameData.SyncingGameData = false;
                OnGameDataReceived();
            }

            GameData.Instance.CurrentStateName = GetType().FullName;
            gameStateFactory ??= ((GameStateController)stateController).GameStateFactory;

            turnHandler = new TurnHandler(GameData.Instance.FirstPlayerIndex);
            turnHandler.ExecuteTurn += OnExecuteTurn;
            turnHandler.RoundCompleted += OnRoundCompleted;

            bidPopup.BidSet += OnBidSet;
            Act.BotBetAction += OnBidSet;

            DataHandler.BidCountReceived += OnBidCountReceived;
            DataHandler.GameDataReceived += OnGameDataReceived;
        }

        public void OnStateSynced()
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            turnHandler.InitiateTurn();
        }

        public override void Exit()
        {
            base.OnStateExit(this);

            turnHandler.ExecuteTurn -= OnExecuteTurn;
            turnHandler.RoundCompleted -= OnRoundCompleted;
            turnHandler.Dispose();

            bidPopup.BidSet -= OnBidSet;
            Act.BotBetAction -= OnBidSet;

            DataHandler.BidCountReceived -= OnBidCountReceived;
            DataHandler.GameDataReceived -= OnGameDataReceived;
        }

        private void OnExecuteTurn(int currentPlayerIndex)
        {
            DevDebug.Log($"Turn >> {currentPlayerIndex}", DebugColor.Coral);

            gameplayUI.ShowHighlight(currentPlayerIndex);

            if (GameData.Instance.MyIndex == currentPlayerIndex)
                bidPopup.gameObject.SetActive(true);
        }

        private void OnRoundCompleted(int roundCount)
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            stateController.ChangeState(gameStateFactory.Match, StateChangeMode.All);
        }

        private void OnBidSet(int bidCount)
        {
            DataHandler.SendBidCountRaiseEvent(GameData.Instance.MyIndex, bidCount);
            turnHandler.InitiateTurn();
            bidPopup.gameObject.SetActive(false);
        }

        private void OnBidCountReceived(int playerIndex, int bidCount)
        {
            scoreHandler.UpdateBidCount(playerIndex, bidCount);
        }

        private void OnGameDataReceived()
        {
            if (GameData.Instance.CurrentStateName == GetType().FullName)
                OnExecuteTurn(GameData.Instance.CurrentPlayerTurnIndex);
            else if (GameData.Instance.CurrentStateName == typeof(MatchState).FullName)
            {
                GameData.SyncingGameData = true;
                stateController.ChangeState(gameStateFactory.Match);
            }
        }
    }
}