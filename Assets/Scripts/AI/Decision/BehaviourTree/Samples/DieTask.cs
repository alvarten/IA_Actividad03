using UnityEngine;
namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
    fileName = "DieTask",
    menuName = "Decision/DecisionTree/Actions/DieTask")]
    public class DieTask : Task
    {
        public override bool Run()
        {
            Boss.Instance.Die();
            return true;
        }
    }
}
