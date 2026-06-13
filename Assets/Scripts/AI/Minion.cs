using IA26Online.Decision.BehaviourTree;
using IA26Online.Decision.BehaviourTree.Samples;
using UnityEngine;

public class Minion : MonoBehaviour
{
    [SerializeField]private Task root;

   
    private void Update()
    {
        root.Run();
    }

}
