using UnityEngine;
namespace IA26Online.Steering.Dynamic
{
    // Extiende directamente de Align
    // El algoritmo iguala la orientación del agente con la dirección de movimiento del mismo
    // se extrae según su velocidad actual
    // public class LookingWhereYoureGoing extends Align
    public class LookingWhereYoureGoing : Align
    {
        public override SteeringOutput GetSteering()
        {
            // si la velocidad del agente es igual a cero, no devolver nada
            if (agent.linearVelocity == Vector3.zero)
                return new SteeringOutput();

            // la orientación_objetivo del agente es el arco tangente de la velocidad del agente; un ángulo
            float orientacion_objetivo = Mathf.Atan2(agent.linearVelocity.x, agent.linearVelocity.z);

            // Align.objetivo.orientación = orientacion_objetivo
            overrideTargetOrientation = orientacion_objetivo;

            // return Align.getSteering()
            return base.GetSteering();
        }
    }
}