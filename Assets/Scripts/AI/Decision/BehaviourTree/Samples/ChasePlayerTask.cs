using UnityEngine;

namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
        fileName = "ChasePlayerTask",
        menuName = "Decision/DecisionTree/Actions/ChasePlayer")]
    public class ChasePlayerTask : Task
    {
        public override bool Run()
        {
            Boss.Instance.ChasePlayer();
            return true;
        }
    }
}