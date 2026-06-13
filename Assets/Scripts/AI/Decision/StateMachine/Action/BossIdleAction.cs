using IA26Online.Decision.StateMachine;

public class BossIdleAction : IAction
{
    private readonly Boss boss;

    public BossIdleAction(Boss boss)
    {
        this.boss = boss;
    }

    public void Execute()
    {
        boss.Idle();
    }
}