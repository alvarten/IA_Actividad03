
using IA26Online.Decision.StateMachine;

public class TeleportFinishedCondition : Condition
{
    public override bool Test()
    {
        if (!Boss.Instance.TeleportFinished())
            return false;

        Boss.Instance.ResetTeleportFinished();

        return true;
    }
}