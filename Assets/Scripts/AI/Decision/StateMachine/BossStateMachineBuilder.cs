using IA26Online.Decision.StateMachine;

public static class BossStateMachineBuilder
{
    public static HierarchicalStateMachine Build(Boss boss)
    {
        //--------------------------------------------------
        // ROOT
        //--------------------------------------------------

        State bossRoot = new();

        //--------------------------------------------------
        // FASES
        //--------------------------------------------------

        State fase1 = new()
        {
            estado_padre = bossRoot
        };

        State fase2 = new()
        {
            estado_padre = bossRoot
        };

        State fase3 = new()
        {
            estado_padre = bossRoot
        };

        State death = new()
        {
            estado_padre = bossRoot
        };

        //--------------------------------------------------
        // FASE 1
        //--------------------------------------------------

        State idle = new()
        {
            estado_padre = fase1
        };

        State chase = new()
        {
            estado_padre = fase1
        };

        State melee = new()
        {
            estado_padre = fase1
        };

        //--------------------------------------------------
        // FASE 2
        //--------------------------------------------------

        State flee = new()
        {
            estado_padre = fase2
        };

        State ranged = new()
        {
            estado_padre = fase2
        };

        //--------------------------------------------------
        // FASE 3
        //--------------------------------------------------

        State teleport = new()
        {
            estado_padre = fase3
        };

        State recover = new()
        {
            estado_padre = fase3
        };

        State areaAttack = new()
        {
            estado_padre = fase3
        };

        //--------------------------------------------------
        // ACCIONES DE ESTADO
        //--------------------------------------------------

        idle.acciones_estado.Add(
            new BossIdleAction(boss));

        chase.acciones_estado.Add(
            new BossChaseAction(boss));

        melee.acciones_estado.Add(
            new BossMeleeAction(boss));

        flee.acciones_estado.Add(
            new BossFleeAction(boss));

        ranged.acciones_estado.Add(
            new BossRangedAction(boss));

        areaAttack.acciones_estado.Add(
            new BossAreaAction(boss));

        //--------------------------------------------------
        // ACCIONES DE ENTRADA
        //--------------------------------------------------

        teleport.acciones_entrada.Add(
            new BossTeleportAction(boss));

        recover.acciones_entrada.Add(
            new BossRecoverAction(boss));

        death.acciones_entrada.Add(
            new BossDieAction(boss));

        //--------------------------------------------------
        // TRANSICIONES GLOBALES
        //--------------------------------------------------

        Transition deathTransition = new()
        {
            condicion = new BossDeadCondition(),
            estado_objetivo = death
        };

        bossRoot.transiciones.Add(deathTransition);

        //--------------------------------------------------
        // CAMBIO DE FASE 1 -> FASE 2
        //--------------------------------------------------

        Transition phase1ToPhase2 = new()
        {
            condicion = new BossHPBelowCondition(50f),
            estado_objetivo = flee
        };

        fase1.transiciones.Add(phase1ToPhase2);

        //--------------------------------------------------
        // CAMBIO DE FASE 2 -> FASE 3
        //--------------------------------------------------

        Transition phase2ToPhase3 = new()
        {
            condicion = new BossHPBelowCondition(25f),
            estado_objetivo = teleport
        };

        fase2.transiciones.Add(phase2ToPhase3);

        //--------------------------------------------------
        // FASE 1
        //--------------------------------------------------

        Transition idleToChase = new()
        {
            condicion = new PlayerDetectedCondition(),
            estado_objetivo = chase
        };

        idle.transiciones.Add(idleToChase);

        Transition chaseToIdle = new()
        {
            condicion = new PlayerLostCondition(),
            estado_objetivo = idle
        };

        chase.transiciones.Add(chaseToIdle);

        Transition chaseToMelee = new()
        {
            condicion = new BossDistanceLessCondition(2f),
            estado_objetivo = melee
        };

        chase.transiciones.Add(chaseToMelee);

        Transition meleeToChase = new()
        {
            condicion = new BossDistanceGreaterCondition(2.5f),
            estado_objetivo = chase
        };

        melee.transiciones.Add(meleeToChase);

        //--------------------------------------------------
        // FASE 2
        //--------------------------------------------------

        Transition fleeToRanged = new()
        {
            condicion = new BossDistanceGreaterCondition(8f),
            estado_objetivo = ranged
        };

        flee.transiciones.Add(fleeToRanged);

        Transition rangedToFlee = new()
        {
            condicion = new BossDistanceLessCondition(5f),
            estado_objetivo = flee
        };

        ranged.transiciones.Add(rangedToFlee);

        //--------------------------------------------------
        // FASE 3
        //--------------------------------------------------

        Transition teleportToRecover = new()
        {
            condicion = new TeleportFinishedCondition(),
            estado_objetivo = recover
        };

        teleport.transiciones.Add(teleportToRecover);

        Transition recoverToArea = new()
        {
            condicion = new RecoveryFinishedCondition(),
            estado_objetivo = areaAttack
        };

        recover.transiciones.Add(recoverToArea);

        Transition areaToTeleport = new()
        {
            condicion = new AreaAttackFinishedCondition(),
            estado_objetivo = teleport
        };

        areaAttack.transiciones.Add(areaToTeleport);

        //--------------------------------------------------
        // ESTADO INICIAL
        //--------------------------------------------------

        return new HierarchicalStateMachine(idle);
    }
}