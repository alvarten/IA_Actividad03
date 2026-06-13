using UnityEngine;

namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(
        fileName = "TeleportTask",
        menuName = "Decision/DecisionTree/Actions/Teleport")]
    public class TeleportTask : Task
    {
        public override bool Run()
        {
            Boss.Instance.Teleport();
            return true;
        }
    }
}