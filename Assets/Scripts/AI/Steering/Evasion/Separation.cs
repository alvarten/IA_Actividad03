// Separation.cs
// Behaviour dinámico: genera una fuerza de repulsión respecto a otros agentes cercanos
// Usa agentLayer (layer de agentes) separada de la layer de obstáculos del mundo
// Valores ajustados para esferas de escala 1 con separación de slots de 2 unidades

using IA26Online.Steering;
using UnityEngine;

namespace IA26Online.Steering.Dynamic
{
    public class Separation : SteeringBehaviour
    {
        // agente: Kinematic (en nuestro caso Rigidbody)
        private Rigidbody agent;

        // aceleración_máxima: float
        // Debe ser igual o mayor que max_lineal_Velocity del BlendedSteering
        // para que la separación pueda competir con el Arrive
        [SerializeField] private float maxAcceleration = 5f;

        // radio_de_satisfacción: float
        // 2.5 unidades cubre el espacio de un slot completo (separación=2)
        // y actúa antes de que las esferas (radio=0.5) se toquen
        [SerializeField] private float satisfactionRadius = 2.5f;

        // Layer específica de los agentes — distinta de la layer de obstáculos del mundo
        // Arrastra aquí la layer "Agents" (o como la hayas llamado) en el Inspector
        [SerializeField] private LayerMask agentLayer;

        private void Awake()
        {
            agent = GetComponent<Rigidbody>();
        }

        // SteeringOutput GetSteering()
        public override SteeringOutput GetSteering()
        {
            // se crea un objeto sOut = new SteeringOutput()
            SteeringOutput sOut = new SteeringOutput();

            // Detectamos todos los agentes dentro del radio de satisfacción
            // usando agentLayer para no detectar obstáculos del mundo
            Collider[] obstacles = Physics.OverlapSphere(
                agent.position, satisfactionRadius, agentLayer);

            // por cada obstáculo en la lista de obstáculos,
            foreach (Collider obstacle in obstacles)
            {
                // ignoramos al propio agente
                if (obstacle.attachedRigidbody == agent) continue;

                // el vector dirección es la resta de la posición del agente a la del obstáculo
                Vector3 direction = agent.position - obstacle.transform.position;

                // la distancia entre agentes es la longitud del vector dirección
                float distance = direction.magnitude;

                // si la distancia es menor que el radio_de_satisfacción,
                if (distance < satisfactionRadius)
                {
                    // calcular la fuerza de repulsión con caída cuadrática:
                    // más fuerte cuanto más cerca, casi nula en el borde del radio
                    // fuerza = maxAcceleration * (1 - distancia/radio)²
                    // La caída cuadrática es más suave que la lineal de los apuntes,
                    // evita empujones bruscos que desestabilizan la formación
                    float t = 1f - (distance / satisfactionRadius);
                    float repulsionForce = maxAcceleration * t * t;

                    // multiplicar por la dirección normalizada y sumar al resultado
                    sOut.linear += repulsionForce * direction.normalized;
                }
            }

            return sOut;
        }
    }
}