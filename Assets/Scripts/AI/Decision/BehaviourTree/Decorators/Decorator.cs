using UnityEngine;

namespace IA26Online.Decision.BehaviourTree.Decorators
{
    public abstract class Decorator : Task
    {
        [SerializeField] protected Task task;

        public Decorator(Task task)
        {
            this.task = task;
        }
    }
}

