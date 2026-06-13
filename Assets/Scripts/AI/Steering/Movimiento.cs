using IA26Online.Steering;
using UnityEngine;

public class Movimiento : MonoBehaviour
{
    // Mecanismo general para manejar el comportamiento del agente
    [SerializeField] private SteeringBehaviour behaviour;
    [SerializeField] private float max_lineal_Velocity;
    [SerializeField] private float max_angular_Velocity;

    private Rigidbody agent;

    private void Awake()
    {
        agent = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // Obtener la salida del algoritmo de steering
        SteeringOutput sOut = behaviour.GetSteering();

        // Aplicar velocidad lineal y angular al Rigidbody
        agent.linearVelocity = Vector3.ClampMagnitude(sOut.linear, max_lineal_Velocity);
        agent.angularVelocity = Vector3.ClampMagnitude(sOut.angular, max_angular_Velocity);
    }
}