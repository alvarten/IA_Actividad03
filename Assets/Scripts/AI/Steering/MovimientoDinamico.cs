using IA26Online.Steering;
using UnityEngine;

// Control de ejecución para algoritmos dinámicos:
// A diferencia del movimiento cinemático, los algoritmos dinámicos devuelven una aceleración,
// no una velocidad directa. Por eso se acumula sobre la velocidad actual del Rigidbody.
public class MovimientoDinamico : MonoBehaviour
{
    // Control de ejecución: mecanismo general para manejar el comportamiento del agente
    [SerializeField] private SteeringBehaviour behaviour;
    [SerializeField] private float maxLinealVelocity;
    [SerializeField] private float maxAngularVelocity;

    private Rigidbody agent;

    private void Awake()
    {
        agent = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // Obtener la salida del algoritmo de steering 
        SteeringOutput sOut = behaviour.GetSteering();

        // Acumular la aceleración sobre la velocidad actual del Rigidbody
        // velocidad_nueva = velocidad_actual + aceleración * tiempo
        agent.linearVelocity += sOut.linear * Time.deltaTime;
        agent.angularVelocity += sOut.angular * Time.deltaTime;

        // Limitar la velocidad resultante a los máximos definidos
        agent.linearVelocity = Vector3.ClampMagnitude(agent.linearVelocity, maxLinealVelocity);
        agent.angularVelocity = Vector3.ClampMagnitude(agent.angularVelocity, maxAngularVelocity);
    }
}