using IA26Online.Decision.StateMachine;
using System.Collections.Generic;

namespace IA26Online.Decision.StateMachine
{
    /// <summary>
    /// Máquina de estados generalista.
    /// </summary>
    public class StateMachine
    {
        // estado_inicial : State
        protected State estado_inicial;

        // estado_actual : State = estado_inicial
        protected State estado_actual;

        public State CurrentState => estado_actual;

        public StateMachine(State initialState)
        {
            estado_inicial = initialState;
            estado_actual = initialState;
        }

        /// <summary>
        /// Action[] Update()
        /// </summary>
        public virtual List<IAction> Update()
        {
            // se crea un objeto triggered = new Transition()
            Transition triggered = null;

            // por cada transición en la lista de transiciones del estado_actual
            foreach (Transition transition in estado_actual.transiciones)
            {
                // si la transición ha sido provocada
                if (transition.IsTriggered())
                {
                    // triggered = transición
                    triggered = transition;

                    // fin del bucle
                    break;
                }
            }

            // si la transición triggered se trata de un objeto nulo
            if (triggered == null)
            {
                // devolver las acciones de estado del estado_actual
                return estado_actual.acciones_estado;
            }

            // estado_futuro es el estado objetivo de triggered
            State estado_futuro = triggered.estado_objetivo;

            // las acciones son una lista de objetos del tipo Action
            List<IAction> acciones = new();

            // acciones = acciones de salida del estado_actual
            acciones.AddRange(estado_actual.acciones_salida);

            // acciones += acciones de la transición triggered
            acciones.AddRange(triggered.acciones);

            // acciones += acciones de entrada del estado_futuro
            acciones.AddRange(estado_futuro.acciones_entrada);

            // estado_actual = estado_futuro
            estado_actual = estado_futuro;

            // devolver las acciones
            return acciones;
        }
    }
}