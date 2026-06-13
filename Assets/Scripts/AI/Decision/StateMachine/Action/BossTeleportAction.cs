using IA26Online.Decision.StateMachine;

public class BossTeleportAction : IAction
{
    private readonly Boss boss;

    public BossTeleportAction(Boss boss)
    {
        this.boss = boss;
    }

    public void Execute()
    {
        boss.Teleport();
    }
}