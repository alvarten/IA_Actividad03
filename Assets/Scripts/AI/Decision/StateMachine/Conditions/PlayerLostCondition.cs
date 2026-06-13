
using IA26Online.Decision.StateMachine;

public class PlayerLostCondition : Condition
{
    public override bool Test()
    {
        return Boss.Instance.HasLostPlayer();
    }
}