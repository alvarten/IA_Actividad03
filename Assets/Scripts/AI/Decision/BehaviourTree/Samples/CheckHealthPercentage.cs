using UnityEngine;

namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
        fileName = "CheckHealthPercentage",
        menuName = "Decision/DecisionTree/Conditions/CheckHealthPercentage")]
    public class CheckHealthPercentage : Task
    {
        [SerializeField]
        [Range(0f, 100f)]
        private float percentage;

        public override bool Run()
        {
            bool result = Boss.Instance.IsHealthBelow(percentage);

            return result;
        }
    }
}