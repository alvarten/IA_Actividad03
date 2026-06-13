using IA26Online.Decision.StateMachine;

public class BossDeadCondition : Condition
{
    public override bool Test()
    {
        return Boss.Instance.CurrentHealth <= 0f;
    }
}