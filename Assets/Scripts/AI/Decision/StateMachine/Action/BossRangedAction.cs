using IA26Online.Decision.StateMachine;

public class BossRangedAction : IAction
{
    private readonly Boss boss;

    public BossRangedAction(Boss boss)
    {
        this.boss = boss;
    }

    public void Execute()
    {
        boss.RangedAttack();
    }
}