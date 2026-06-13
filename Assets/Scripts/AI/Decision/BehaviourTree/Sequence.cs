using UnityEngine;

namespace IA26Online.Decision.BehaviourTree
{
    [CreateAssetMenu(fileName = "Sequence", menuName = "Decision/DecisionTree/Sequence")]
    public class Sequence : Task
    {
        [SerializeField]private Task[] children;

        public Sequence(Task[] children)
        {
            this.children = children;
        }

        public override bool Run()
        {
            foreach (Task child in children)
            {
                if (!child.Run())
                {
                    return false;

                }

            }
            return true;
        }
    }
}

