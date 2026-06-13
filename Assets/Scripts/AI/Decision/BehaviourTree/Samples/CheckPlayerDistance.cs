using UnityEngine;

namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
        fileName = "CheckPlayerDistance",
        menuName = "Decision/DecisionTree/Conditions/CheckPlayerDistance")]
    public class CheckPlayerDistance : Task
    {
        [SerializeField]
        private float distance;

        public override bool Run()
        {
            return Boss.Instance.DistanceToPlayer() <= distance;
        }
    }
}