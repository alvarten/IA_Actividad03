using IA26Online.Decision.StateMachine;
using System.Collections.Generic;

namespace IA26Online.Decision.StateMachine
{
    /// <summary>
    /// Estado genérico de una máquina de estados jerárquica.
    /// </summary>
    public class State
    {
        // acciones_estado : Action[]
        public List<IAction> acciones_estado = new();

        // acciones_entrada : Action[]
        public List<IAction> acciones_entrada = new();

        // acciones_salida : Action[]
        public List<IAction> acciones_salida = new();

        // transiciones : Transition[]
        public List<Transition> transiciones = new();

        // estado_padre : State
        public State estado_padre;

        /// <summary>
        /// State[] GetHierarchy()
        ///
        /// el estado_actual es este mismo estado
        /// mientras el estado_actual sea distinto de nulo,
        ///     agregar el estado_actual a la lista
        ///     sustituir el estado_actual por el padre del estado_actual
        /// devolver la lista, invirtiendo el orden
        /// </summary>
        public List<State> GetHierarchy()
        {
            List<State> hierarchy = new();

            State estado_actual = this;

            while (estado_actual != null)
            {
                hierarchy.Add(estado_actual);

                estado_actual = estado_actual.estado_padre;
            }

            hierarchy.Reverse();

            return hierarchy;
        }

        /// <summary>
        /// int GetLevel()
        ///
        /// el estado_actual es este mismo estado
        /// mientras el estado_actual sea distinto de nulo,
        ///     contador += 1
        ///     sustituir el estado_actual por el padre del estado_actual
        /// devolver el contador
        /// </summary>
        public int GetLevel()
        {
            int contador = 0;

            State estado_actual = this;

            while (estado_actual != null)
            {
                contador++;

                estado_actual = estado_actual.estado_padre;
            }

            return contador;
        }
    }
}