using System;
using BigJoker.FiniteStateMachine.States;
using UnityEngine;

namespace BigJoker.FiniteStateMachine
{
    public class StateMachine
    {
        private State currentState;
        private State previousState;

        public event Action<State, State> StateChange;
        public event Action<State, State> StateChanged;

        public void SetState(State nextState)
        {
            if (nextState == null)
            {
                Debug.LogError("Set state is null. Please make sure you have initialized States properly.");
                return;
            }

            StateChange?.Invoke(currentState, nextState);

            currentState?.Exit();
            nextState?.Enter();

            previousState = currentState;
            currentState = nextState;

            StateChanged?.Invoke(previousState, currentState);
        }

        public void Back()
        {
            if (previousState == null)
                return;

            SetState(previousState);
        }

        public void ExitCurrentState()
        {
            currentState?.Exit();
        }
    }
}