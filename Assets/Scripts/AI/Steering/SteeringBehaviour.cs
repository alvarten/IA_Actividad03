using UnityEngine;

namespace IA26Online.Steering
{
    public abstract class SteeringBehaviour : MonoBehaviour
    {
        public abstract SteeringOutput GetSteering();
    }
}

