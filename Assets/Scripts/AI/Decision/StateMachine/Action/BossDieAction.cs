using IA26Online.Decision.StateMachine;

public class BossDieAction : IAction
{
    private readonly Boss boss;

    public BossDieAction(Boss boss)
    {
        this.boss = boss;
    }

    public void Execute()
    {
        boss.Die();
    }
}