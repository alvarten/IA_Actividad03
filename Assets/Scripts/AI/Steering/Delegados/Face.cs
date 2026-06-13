using UnityEngine;
namespace IA26Online.Steering.Dynamic
{
    // Extiende directamente de Align
    // Delega la rotación, pero se encarga de calcular la orientación objetivo
    // se obtiene mediante trigonometría gracias a la posición del objetivo
    // public class Face extends Align
    public class Face : Align
    {
        // objetivo: Kinematic (Rigidbody, ya heredado de Align como target)

        public override SteeringOutput GetSteering()
        {
            // el vector dirección es la resta de la posición del agente a la posición del Face.objetivo
            Vector3 direction = target.position - agent.position;

            // la distancia entre agentes es la longitud del vector dirección
            float distance = direction.magnitude;

            // si la distancia es igual a cero, no devolver nada
            // Para evitar rotaciones exageradas cuando están solapados
            if (distance == 0f)
                return new SteeringOutput();

            // la orientación_objetivo del agente es el arco tangente del vector dirección; un ángulo
            float orientacion_objetivo = Mathf.Atan2(direction.x, direction.z);

            // Align.objetivo.orientación = orientación_objetivo
            overrideTargetOrientation = orientacion_objetivo;

            // return Align.getSteering()
            return base.GetSteering();
        }
    }
}