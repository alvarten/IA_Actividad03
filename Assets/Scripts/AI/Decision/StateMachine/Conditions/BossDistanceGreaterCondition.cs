using IA26Online.Decision.StateMachine;

public class BossDistanceGreaterCondition : Condition
{
    private readonly float distance;

    public BossDistanceGreaterCondition(float distance)
    {
        this.distance = distance;
    }

    public override bool Test()
    {
        return Boss.Instance.DistanceToPlayer() > distance;
    }
}