using IA26Online.Decision.StateMachine;

public class BossFleeAction : IAction
{
    private readonly Boss boss;

    public BossFleeAction(Boss boss)
    {
        this.boss = boss;
    }

    public void Execute()
    {
        boss.Flee();
    }
}