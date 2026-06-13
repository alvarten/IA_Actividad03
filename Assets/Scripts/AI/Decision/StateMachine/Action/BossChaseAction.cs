using IA26Online.Decision.StateMachine;

public class BossChaseAction : IAction
{
    private readonly Boss boss;

    public BossChaseAction(Boss boss)
    {
        this.boss = boss;
    }

    public void Execute()
    {
        boss.ChasePlayer();
    }
}