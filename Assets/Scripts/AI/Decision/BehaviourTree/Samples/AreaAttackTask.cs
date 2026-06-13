using UnityEngine;
namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
    fileName = "AreaAttackTask",
    menuName = "Decision/DecisionTree/Actions/AreaAttackTask")]
    public class AreaAttackTask : Task
    {
        public override bool Run()
        {
            Boss.Instance.AreaAttack();
            return true;
        }
    }
}



