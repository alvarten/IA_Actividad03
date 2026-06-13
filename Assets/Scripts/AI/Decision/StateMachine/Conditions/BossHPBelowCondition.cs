using IA26Online.Decision.StateMachine;

public class BossHPBelowCondition : Condition
{
    private readonly float percentage;

    public BossHPBelowCondition(float percentage)
    {
        this.percentage = percentage;
    }

    public override bool Test()
    {
        return Boss.Instance.IsHealthBelow(percentage);
    }
}