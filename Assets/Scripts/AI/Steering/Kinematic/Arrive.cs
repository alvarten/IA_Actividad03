// Arrive.cs
// VERSION DE DIAGNÓSTICO

using UnityEngine;

namespace IA26Online.Steering.Dynamic
{
    public class Arrive : SteeringBehaviour
    {
        private Rigidbody agent;

        [SerializeField] private float maxAcceleration = 10f;
        [SerializeField] private float maxSpeed = 5f;
        [SerializeField] private float arrivalRadius = 0.5f;
        [SerializeField] private float slowRadius = 3f;
        [SerializeField] private float timeToTarget = 3f;

        private Vector3? overrideTargetPosition = null;

        // LOG A: diagnóstico
        private int frameCounter = 0;
        private const int LOG_INTERVAL = 120;

        private void Awake()
        {
            agent = GetComponent<Rigidbody>();
        }

        public void SetTarget(Vector3 posicion)
        {
            overrideTargetPosition = posicion;
        }

        public void ClearTarget()
        {
            overrideTargetPosition = null;
        }

        public override SteeringOutput GetSteering()
        {
            frameCounter++;
            SteeringOutput sOut = new SteeringOutput();

            if (overrideTargetPosition == null) return sOut;

            Vector3 direccion = overrideTargetPosition.Value - agent.position;
            float distancia = direccion.magnitude;



            if (distancia < arrivalRadius)
                return sOut;

            float velocidadObjetivo;
            if (distancia > slowRadius)
                velocidadObjetivo = maxSpeed;
            else
                velocidadObjetivo = maxSpeed * (distancia / slowRadius);

            Vector3 velocidadDeseada = direccion.normalized * velocidadObjetivo;
            sOut.linear = (velocidadDeseada - agent.linearVelocity) / timeToTarget;

            if (sOut.linear.magnitude > maxAcceleration)
                sOut.linear = sOut.linear.normalized * maxAcceleration;

            return sOut;
        }
    }
}