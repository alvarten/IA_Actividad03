using UnityEngine;

namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
        fileName = "MeleeAttackTask",
        menuName = "Decision/DecisionTree/Actions/MeleeAttack")]
    public class MeleeAttackTask : Task
    {
        public override bool Run()
        {
            Boss.Instance.MeleeAttack();
            return true;
        }
    }
}