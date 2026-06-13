using UnityEngine;
namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
    fileName = "FleeTask",
    menuName = "Decision/DecisionTree/Actions/FleeTask")]
    public class FleeTask : Task
    {
        public override bool Run()
        {
            Boss.Instance.Flee();
            return true;
        }
    }
}
