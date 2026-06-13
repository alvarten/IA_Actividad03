using UnityEngine;

namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(fileName = "Selector", menuName = "Decision/DecisionTree/Selector")]

    public class Selector : Task
    {
        [SerializeField] private Task[] children;

        public Selector(Task[] children)
        {
            this.children = children;
        }

        public override bool Run()
        {
            foreach (Task child in children)
            {
                if (child.Run())
                {
                    return true;

                }
                
            }
            return false;
        }
    }
}

