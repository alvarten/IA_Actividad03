using UnityEngine;

namespace IA26Online.Decision.BehaviourTree.Decorators
{
    [CreateAssetMenu(fileName = "Inverter", menuName = "Decision/DecisionTree/Samples/Decorators/Inverter")]
    public class Inverter : Decorator
    {
        public Inverter(Task task) : base(task)
        {
        }

        public override bool Run()
        {
            return !task.Run();
        }
    }
}

