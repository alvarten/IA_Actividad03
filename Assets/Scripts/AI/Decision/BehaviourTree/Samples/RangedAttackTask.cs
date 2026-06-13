using UnityEngine;
namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
    fileName = "RangedAttackTask",
    menuName = "Decision/DecisionTree/Actions/RangedAttackTask")]
    public class RangedAttackTask : Task
    {
        public override bool Run()
        {
            Boss.Instance.RangedAttack();
            return true;
        }
    }
}
