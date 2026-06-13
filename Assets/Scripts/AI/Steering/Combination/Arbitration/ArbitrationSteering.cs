using IA26Online.Steering;
using IA26Online.Steering.Kynematic;
using IA26Online.Steering.Dynamic;
using UnityEngine;

public class ArbitrationSteering : MonoBehaviour
{
    [SerializeField] private KSeek seek;
    [SerializeField] private Separation separation;

    [SerializeField] private float maxLinearVelocity;
    [SerializeField] private float maxAngularVelocity;

    [SerializeField] private float detectionRadius;        // empieza a influir separation
    [SerializeField] private float fullSeparationRadius;   // separation = 100%

    [SerializeField] private LayerMask obstacleLayer;

    private Rigidbody agent;

    private void Awake()
    {
        agent = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        SteeringOutput sOut = GetSteering();

        // Suavizado para evitar parones bruscos
        agent.linearVelocity = Vector3.Lerp(agent.linearVelocity, sOut.linear, Time.deltaTime * 5f);
        agent.angularVelocity = Vector3.Lerp(agent.angularVelocity, sOut.angular, Time.deltaTime * 5f);
    }

    public SteeringOutput GetSteering()
    {
        SteeringOutput result = new SteeringOutput();

        float distance = GetClosestObstacleDistance();

        float t = 0f;

        // cálculo correcto de influencia
        if (distance < detectionRadius)
        {
            t = Mathf.InverseLerp(detectionRadius, fullSeparationRadius, distance);
        }

        // suaviza la transición
        t = Mathf.SmoothStep(0f, 1f, t);

        // outputs individuales
        SteeringOutput seekOutput = seek.GetSteering();
        SteeringOutput separationOutput = separation.GetSteering();

        // pesos (evitamos que seek desaparezca del todo)
        float seekWeight = Mathf.Lerp(1f, 0.2f, t);
        float separationWeight = t;

        result.linear = seekOutput.linear * seekWeight + separationOutput.linear * separationWeight;
        result.angular = seekOutput.angular * seekWeight + separationOutput.angular * separationWeight;

        result.linear = Vector3.ClampMagnitude(result.linear, maxLinearVelocity);
        result.angular = Vector3.ClampMagnitude(result.angular, maxAngularVelocity);

        return result;
    }

    private float GetClosestObstacleDistance()
    {
        Collider[] obstacles = Physics.OverlapSphere(agent.position, detectionRadius, obstacleLayer);

        float minDistance = Mathf.Infinity;

        foreach (Collider obs in obstacles)
        {
            if (obs.attachedRigidbody == agent) continue;

            float dist = Vector3.Distance(agent.position, obs.transform.position);

            if (dist < minDistance)
                minDistance = dist;
        }

        return minDistance;
    }
}