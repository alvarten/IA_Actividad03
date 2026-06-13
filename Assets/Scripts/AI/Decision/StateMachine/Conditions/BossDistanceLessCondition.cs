using IA26Online.Decision.StateMachine;

public class BossDistanceLessCondition : Condition
{
    private readonly float distance;

    public BossDistanceLessCondition(float distance)
    {
        this.distance = distance;
    }

    public override bool Test()
    {
        return Boss.Instance.DistanceToPlayer() < distance;
    }
}