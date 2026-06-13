
using IA26Online.Decision.StateMachine;

public class PlayerDetectedCondition : Condition
{
    public override bool Test()
    {
        return Boss.Instance.CanSeePlayer();
    }
}