using UnityEngine;

namespace IA26Online.Decision.BehaviourTree.Samples
{
    [CreateAssetMenu(fileName = "DebugAction", menuName = "Decision/DecisionTree/Samples/DebugAction")]
    public class DebugAction : Task
    {
        [SerializeField]private string message;

        public DebugAction(string message)
        {
            this.message = message;
        }
        public override bool Run()
        {
            Debug.Log(message);
            return true;
        }
    }
}

