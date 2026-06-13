using IA26Online.Steering.Kynematic;
using UnityEngine;

namespace IA26Online.Steering.Delegated
{
    // Extiende directamente de Seek; busca una ruta eficiente hacia un objetivo móvil
    // Se asume que el objetivo seguirá moviéndose
    // Además, usa la distancia y la velocidad del objetivo para mejorar su predicción
    // Al heredar de Seek, tenemos acceso a sus atributos de clase y sus métodos
    // public class Pursue extends Seek
    public class Pursue : KSeek
    {
        // límite_predicción: float
        [SerializeField] private float predictionLimit;
        // objetivo: Kinematic (en nuestro caso Rigidbody, que ya tenemos en KSeek como target)

        public override SteeringOutput GetSteering()
        {
            // el vector dirección es la resta de la posición del agente a la posición del Pursue.objetivo
            Vector3 direction = target.position - agent.position;
            // la distancia entre agentes es la longitud del vector dirección
            float distance = direction.magnitude;
            // el modulo_de_velocidad es la longitud de la velocidad actual del agente
            float speedModule = agent.linearVelocity.magnitude;

            float predictionTime;

            // si el modulo_de_velocidad es un valor por encima de cero,
            if (speedModule > 0)
            {
                // el tiempo_de_predicción debe ser la proporción de distancia sobre el modulo_de_velocidad
                predictionTime = distance / speedModule;
                // y en caso de que el tiempo_de_predicción sea superior al límite_predicción, restringirlo
                if (predictionTime > predictionLimit)
                    predictionTime = predictionLimit;
            }
            // si no,
            else
            {
                // el tiempo_de_predicción será exactamente igual que el límite_predicción
                predictionTime = predictionLimit;
            }

            // El punto de predicción es la futura posición del objetivo en base a su velocidad en un tiempo concreto
            // Seek.objetivo.posición = la posición del Pursue.objetivo + la velocidad del Pursue.objetivo × tiempo_de_predicción
            overrideTargetPosition = target.position + target.linearVelocity * predictionTime;

            // Una vez se ha obtenido ese punto de predicción, se aplica Seek en esa dirección
            // return Seek.getSteering()
            return base.GetSteering();
        }
    }
}