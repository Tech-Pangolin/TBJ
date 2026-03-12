using System;
using BigJoker.FiniteStateMachine.States;

namespace BigJoker.FiniteStateMachine.StateFactories
{
    public class StateFactory
    {
        public State GetState(string name)
        {
            var t = Type.GetType($"{name}");
            var properties = GetType().GetProperties();

            foreach (var property in properties)
                if (t == property.PropertyType)
                    return (State)property.GetValue(this);

            return null;
        }
    }
}