using UnityEngine;
using System;

namespace IA26Online.Steering.Combination.Blending
{
    [Serializable]
    public struct BehaviorAndWeight
    {
        public SteeringBehaviour behaviour;
        [Range(0, 1)]public float weight;

        public BehaviorAndWeight( SteeringBehaviour behaviour, float weight)
        {
            this.behaviour = behaviour;
            this.weight = weight;
        }
    }
}

