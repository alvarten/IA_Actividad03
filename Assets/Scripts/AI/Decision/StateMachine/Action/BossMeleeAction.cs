using IA26Online.Decision.StateMachine;

public class BossMeleeAction : IAction
{
    private readonly Boss boss;

    public BossMeleeAction(Boss boss)
    {
        this.boss = boss;
    }

    public void Execute()
    {
        boss.MeleeAttack();
    }
}