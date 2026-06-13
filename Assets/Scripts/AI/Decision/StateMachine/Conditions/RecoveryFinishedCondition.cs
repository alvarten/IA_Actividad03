using IA26Online.Decision.StateMachine;

public class RecoveryFinishedCondition : Condition
{
    public override bool Test()
    {
        return Boss.Instance.RecoveryFinished();
    }
}