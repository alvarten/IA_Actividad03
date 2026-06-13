using System.Collections.Generic;
using UnityEngine;
using IA26Online.Decision.StateMachine;

public class BossHFSMController : MonoBehaviour
{
    private Boss boss;

    private HierarchicalStateMachine stateMachine;

    private void Awake()
    {
        boss = GetComponent<Boss>();
    }

    private void Start()
    {
        if (boss == null)
        {
            Debug.LogError("BossHFSMController -> Boss component not found.");
            enabled = false;
            return;
        }

        stateMachine = BossStateMachineBuilder.Build(boss);
    }

    private void Update()
    {
        if (stateMachine == null)
            return;

        List<IAction> actions = stateMachine.Update();

        if (actions == null)
            return;

        foreach (IAction action in actions)
        {
            action.Execute();
        }
    }
}