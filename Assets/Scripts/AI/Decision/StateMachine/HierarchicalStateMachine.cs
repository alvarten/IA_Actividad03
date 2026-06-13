using IA26Online.Decision.StateMachine;
using System.Collections.Generic;

namespace IA26Online.Decision.StateMachine
{
    /// <summary>
    /// Máquina de estados jerárquica.
    /// </summary>
    public class HierarchicalStateMachine : StateMachine
    {
        public HierarchicalStateMachine(State initialState)
            : base(initialState)
        {
        }

        /// <summary>
        /// Action[] Update()
        /// </summary>
        public override List<IAction> Update()
        {
            // si el estado_actual es nulo, no devolver nada
            if (estado_actual == null)
                return null;

            // la jerarquía es una lista de estados = estado_actual.GetHierarchy()
            List<State> jerarquia = estado_actual.GetHierarchy();

            // se crea un objeto mejor_transición = new Transition()
            Transition mejor_transicion = null;

            // también se necesita un número entero mejor_nivel = infinito
            int mejor_nivel = int.MaxValue;

            // por cada estado en la jerarquía
            foreach (State estado in jerarquia)
            {
                // por cada transición en la lista de transiciones del estado
                foreach (Transition transicion in estado.transiciones)
                {
                    // si la transición ha sido provocada
                    if (transicion.IsTriggered())
                    {
                        // si el nivel del estado es menor que el mejor_nivel
                        if (estado.GetLevel() < mejor_nivel)
                        {
                            // sustituir el valor del mejor_nivel por el nivel del estado
                            mejor_nivel = estado.GetLevel();

                            // guardar la transición como la mejor_transición
                            mejor_transicion = transicion;
                        }
                    }
                }
            }

            // si la mejor_transición no es nula
            if (mejor_transicion != null)
            {
                return ApplyTransition(mejor_transicion);
            }

            // si no existe transición, ejecutar acciones del estado actual
            return estado_actual.acciones_estado;
        }

        /// <summary>
        /// Action[] ApplyTransition(mejor_transición)
        /// </summary>
        protected virtual List<IAction> ApplyTransition(Transition mejor_transicion)
        {
            // la jerarquía_origen es una lista de estados = estado_actual.GetHierarchy()
            List<State> jerarquia_origen = estado_actual.GetHierarchy();

            // la jerarquía_destino es una lista de estados =
            // mejor_transición.estado_objetivo.GetHierarchy()
            List<State> jerarquia_destino =
                mejor_transicion.estado_objetivo.GetHierarchy();

            // recorrer ambas jerarquías simultáneamente
            // para encontrar el ancestro_común

            int indiceAncestro = -1;

            int minLength = System.Math.Min(
                jerarquia_origen.Count,
                jerarquia_destino.Count);

            for (int i = 0; i < minLength; i++)
            {
                if (jerarquia_origen[i] == jerarquia_destino[i])
                {
                    indiceAncestro = i;
                }
                else
                {
                    break;
                }
            }

            // las acciones son una lista de objetos del tipo Action
            List<IAction> acciones = new();

            // desde el final de la jerarquía_origen hasta alcanzar
            // el ancestro_común, por cada estado
            for (int i = jerarquia_origen.Count - 1; i > indiceAncestro; i--)
            {
                acciones.AddRange(jerarquia_origen[i].acciones_salida);
            }

            // acciones += acciones de la mejor_transición
            acciones.AddRange(mejor_transicion.acciones);

            // desde el ancestro_común hasta el final
            // de la jerarquía_destino, por cada estado
            for (int i = indiceAncestro + 1; i < jerarquia_destino.Count; i++)
            {
                acciones.AddRange(jerarquia_destino[i].acciones_entrada);
            }

            // estado_actual = estado objetivo de la mejor_transición
            estado_actual = mejor_transicion.estado_objetivo;

            // devolver las acciones
            return acciones;
        }
    }
}