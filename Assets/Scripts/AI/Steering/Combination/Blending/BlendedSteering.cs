using IA26Online.Steering;
using IA26Online.Steering.Combination.Blending;
using IA26Online.Steering.Kynematic;
using System.Collections.Generic;
using UnityEngine;

public class BlendedSteering : MonoBehaviour
{
    [SerializeField] private BehaviorAndWeight[] behaviors;
    [SerializeField] private float max_lineal_Velocity;
    [SerializeField] private float max_angular_Velocity;
    private Rigidbody agent;

    private void Awake()
    {
        agent = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        SteeringOutput sOut = GetSteering();
        agent.linearVelocity = sOut.linear;
        agent.angularVelocity = sOut.angular;
    }

    public SteeringOutput GetSteering()
    {
        SteeringOutput sOut = new SteeringOutput();
        foreach (BehaviorAndWeight baw in behaviors)
        {
            sOut += baw.behaviour.GetSteering() * baw.weight;
        }
        sOut.linear = Vector3.ClampMagnitude(sOut.linear, max_lineal_Velocity);
        sOut.angular = Vector3.ClampMagnitude(sOut.angular, max_angular_Velocity);
        return sOut;
    }

    public void SetWeight<T>(float weight) where T : SteeringBehaviour
    {
        for (int i = 0; i < behaviors.Length; i++)
        {
            if (behaviors[i].behaviour.GetType() == typeof(T))
            {
                behaviors[i].weight = weight;
                return;
            }
        }
    }
}