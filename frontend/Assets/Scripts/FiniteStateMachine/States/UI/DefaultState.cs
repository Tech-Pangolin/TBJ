using BigJoker.FiniteStateMachine.StateControllers;
using UnityEngine;

namespace BigJoker.FiniteStateMachine.States
{
    public class DefaultState : State
    {
        public DefaultState(StateController stateController)
            : base(stateController)
        {
        }

        public override void Enter()
        {
            base.OnStateExit(this);
            Debug.LogError("Entering Default State. Please implement the required State");
        }
    }
}