using IA26Online.Decision.StateMachine;

public class BossRecoverAction : IAction
{
    private readonly Boss boss;

    public BossRecoverAction(Boss boss)
    {
        this.boss = boss;
    }

    public void Execute()
    {
        boss.Recover();
    }
}