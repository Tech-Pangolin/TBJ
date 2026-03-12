using System;
using BigJoker.FiniteStateMachine.StateControllers;

namespace BigJoker.FiniteStateMachine.States
{
    public interface ISyncState
    {
        public void OnStateSynced();
    }

    public abstract class State
    {
        protected StateController stateController;

        protected State(StateController stateController)
        {
            this.stateController = stateController;
        }

        public static event Action<State> StateEnter;
        public static event Action<State> StateExit;

        protected virtual void OnStateEnter(State state)
        {
            StateEnter?.Invoke(state);
        }

        protected virtual void OnStateExit(State state)
        {
            StateExit?.Invoke(state);
        }

        public virtual void Enter()
        {
        }

        public virtual void Update()
        {
        }

        public virtual void Exit()
        {
        }
    }
}