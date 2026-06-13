using IA26Online.Decision.StateMachine;

public class BossAreaAction : IAction
{
    private readonly Boss boss;

    public BossAreaAction(Boss boss)
    {
        this.boss = boss;
    }

    public void Execute()
    {
        boss.AreaAttack();
    }
}