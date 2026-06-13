// ObstacleAndWallAvoidance.cs
// Añadimos EstaEsquivando() para que el AgentController pueda saber si este
// frame hay colisión activa y ajustar los pesos del BlendedSteering en consecuencia

using IA26Online.Steering;
using UnityEngine;

namespace IA26Online.Steering.Dynamic
{
    public class ObstacleAndWallAvoidance : SteeringBehaviour
    {
        // agente: Kinematic (en nuestro caso Rigidbody)
        private Rigidbody agent;

        // distancia_de_evasión: float
        [SerializeField] private float avoidDistance = 2f;

        // longitud_de_raycast: float
        [SerializeField] private float raycastLength = 4f;

        // Ángulo de los whiskers laterales respecto al rayo central
        [SerializeField] private float whiskerAngle = 30f;

        // Layer a la que pertenecen los obstáculos del mundo
        [SerializeField] private LayerMask obstacleLayer;

        // true si este frame hay una colisión activa detectada
        // El AgentController lo lee para ajustar los pesos del BlendedSteering
        private bool estaEsquivando = false;

        private void Awake()
        {
            agent = GetComponent<Rigidbody>();
        }

        // El AgentController llama a esto cada frame para saber si hay evasión activa
        public bool EstaEsquivando() => estaEsquivando;

        private struct CollisionData
        {
            public Vector3 position;
            public Vector3 normal;
        }

        // Collision GetCollision(Vector3 origen, Vector3 dirección)
        private bool GetCollision(Vector3 origin, Vector3 direction, out CollisionData collisionData)
        {
            collisionData = new CollisionData();
            Debug.DrawRay(origin, direction, Color.red);

            if (Physics.Raycast(origin, direction, out RaycastHit hit,
                                direction.magnitude, obstacleLayer))
            {
                // collisionOut.posición = raycast.hit.point
                collisionData.position = hit.point;
                // collisionOut.normal = raycast.hit.normal
                collisionData.normal = hit.normal;
                Debug.DrawRay(hit.point, hit.normal * avoidDistance, Color.green);
                return true;
            }

            return false;
        }

        // SteeringOutput GetSteering()
        public override SteeringOutput GetSteering()
        {
            // el raycast usa el vector velocidad del agente como dirección
            // Si el agente no tiene velocidad, usamos su forward para evitar raycast de longitud cero
            Vector3 rayDirection = agent.linearVelocity.magnitude > 0.01f
                ? agent.linearVelocity.normalized
                : agent.transform.forward;

            Vector3 raycastDirection = rayDirection * raycastLength;

            // Whiskers laterales
            Vector3 leftWhisker = Quaternion.Euler(0, whiskerAngle, 0) * raycastDirection;
            Vector3 rightWhisker = Quaternion.Euler(0, -whiskerAngle, 0) * raycastDirection;

            CollisionData collision;

            // Se comprueba primero el rayo central, luego los whiskers
            bool hit = GetCollision(agent.position, raycastDirection, out collision)
                    || GetCollision(agent.position, leftWhisker, out collision)
                    || GetCollision(agent.position, rightWhisker, out collision);

            // Actualizamos el estado de evasión para que el AgentController lo lea
            estaEsquivando = hit;

            // si no hay colisión, devolver vacío
            if (!hit) return new SteeringOutput();

            // Seek.objetivo.posición = posición_colisión + normal * avoidDistance + dirección * avoidDistance
            // El término rayDirection desplaza el objetivo hacia adelante para que el agente rodee el obstáculo
            Vector3 targetPosition = collision.position
                                   + collision.normal * avoidDistance
                                   + rayDirection * avoidDistance;

            SteeringOutput sOut = new SteeringOutput();
            sOut.linear = (targetPosition - agent.position).normalized;
            return sOut;
        }
    }
}