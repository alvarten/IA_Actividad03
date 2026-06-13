using IA26Online.Decision.StateMachine;

public class AreaAttackFinishedCondition : Condition
{
    public override bool Test()
    {
        if (!Boss.Instance.AreaAttackFinished())
            return false;

        Boss.Instance.ResetAreaAttackFinished();

        return true;
    }
}