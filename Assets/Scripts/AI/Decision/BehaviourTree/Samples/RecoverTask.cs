using UnityEngine;
namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
    fileName = "RecoverTask",
    menuName = "Decision/DecisionTree/Actions/RecoverTask")]
    public class RecoverTask : Task
    {
        public override bool Run()
        {
            Boss.Instance.Recover();
            return true;
        }
    }
}
