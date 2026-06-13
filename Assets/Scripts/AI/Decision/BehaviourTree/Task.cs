using UnityEngine;
namespace IA26Online.Decision.BehaviourTree
{
    public abstract class Task : ScriptableObject
    {
        public abstract bool Run();
    }

}


