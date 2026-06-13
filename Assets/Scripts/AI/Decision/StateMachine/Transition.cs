using System.Collections.Generic;

namespace IA26Online.Decision.StateMachine
{
    // public class Transition
    // -> Representa un cambio de estado

    public class Transition
    {
        // acciones : Action[]
        public List<IAction> acciones = new List<IAction>();

        // estado_objetivo : State
        public State estado_objetivo;

        // condición : Condition
        public Condition condicion;

        // bool IsTriggered()
        // {
        //     return condición.Test()
        // }

        public bool IsTriggered()
        {
            return condicion != null && condicion.Test();
        }
    }
}