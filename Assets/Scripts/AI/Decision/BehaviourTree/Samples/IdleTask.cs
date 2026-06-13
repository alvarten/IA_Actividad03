using UnityEngine;
namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
    fileName = "IdleTask",
    menuName = "Decision/DecisionTree/Actions/IdleTask")]
    public class IdleTask : Task
    {
        public override bool Run()
        {
            Boss.Instance.Idle();
            return true;
        }
    }
}
