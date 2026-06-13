using UnityEngine;

public class Boss : MonoBehaviour
{
    public static Boss Instance { get; private set; }

    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Movement")]
    [SerializeField] private float chaseSpeed = 5f;
    [SerializeField] private float fleeSpeed = 7f;
    [SerializeField] private float teleportDistance = 10f;

    [Header("Cooldowns")]
    [SerializeField] private float recoverDuration = 2f;
    [SerializeField] private float meleeCooldown = 3f;
    [SerializeField] private float rangedCooldown = 3f;
    [SerializeField] private float areaCooldown = 5f;

    private float nextMeleeTime;
    private float nextRangedTime;
    private float nextAreaTime;

    private bool isRecovering;
    private float recoverEndTime;

    private bool teleportCompleted;
    private bool areaAttackCompleted;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsRecovering => isRecovering;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        HandleDebugHealthInput();

        if (isRecovering && Time.time >= recoverEndTime)
        {
            isRecovering = false;
            Debug.Log("Boss -> Recovery finished");
        }
    }

    //Metodo para debuguear y poder cambiar la vida del boss pulsando w y s 
    private void HandleDebugHealthInput()
    {
        // Al pulsar W se recuperan 15 puntos de vida
        if (Input.GetKeyDown(KeyCode.W))
        {
            currentHealth += 15f;

            // Evitar superar la vida máxima
            currentHealth = Mathf.Min(currentHealth, maxHealth);

            Debug.Log($"Boss -> Health increased to {currentHealth}");
        }

        // Al pulsar S se pierden 15 puntos de vida
        if (Input.GetKeyDown(KeyCode.S))
        {
            currentHealth -= 15f;

            // Evitar vida negativa
            currentHealth = Mathf.Max(currentHealth, 0f);

            Debug.Log($"Boss -> Health decreased to {currentHealth}");
        }
    }

    #region Conditions

    public bool IsHealthBelow(float percentage)
    {
        return currentHealth <= maxHealth * (percentage / 100f);
    }

    public float DistanceToPlayer()
    {
        if (player == null)
            return Mathf.Infinity;

        return Vector3.Distance(transform.position, player.position);
    }

    public bool CanSeePlayer()
    {
        return DistanceToPlayer() <= 15f;
    }

    public bool HasLostPlayer()
    {
        return DistanceToPlayer() > 15f;
    }

    public bool RecoveryFinished()
    {
        return !isRecovering;
    }

    public bool TeleportFinished()
    {
        return teleportCompleted;
    }

    public bool AreaAttackFinished()
    {
        return areaAttackCompleted;
    }
    public void ResetTeleportFinished()
    {
        teleportCompleted = false;
    }

    public void ResetAreaAttackFinished()
    {
        areaAttackCompleted = false;
    }

    #endregion

    #region Actions

    //El boss muere, haciendo que su color cambie durante un brebe periodo parpadeando y luego desaparezca
    public void Die()
    {
        Debug.Log("Boss -> Die()");
    }

    //El boss se teletransporta a una distnacia x del jugador y de manera random
    public void Teleport()
    {
        if (player == null || isRecovering)
            return;

        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        Vector3 targetPosition =
            player.position +
            new Vector3(randomDirection.x, 0f, randomDirection.y) * teleportDistance;

        transform.position = targetPosition;

        teleportCompleted = true;

        Debug.Log("Boss -> Teleport()");
    }

    //Despues de teleportarse, tiene un tiempo de recuperacion a modo de cooldown
    public void Recover()
    {
        if (isRecovering)
            return;

        isRecovering = true;
        recoverEndTime = Time.time + recoverDuration;

        Debug.Log("Boss -> Recover()");
    }

    //El boss genera un ataque de area alrededor suya y espera x segundos
    public void AreaAttack()
    {
        if (Time.time < nextAreaTime)
            return;

        nextAreaTime = Time.time + areaCooldown;

        areaAttackCompleted = true;

        Debug.Log("Boss -> AreaAttack()");
    }

    //El boss genera un ataque delante suya, en forma de cono y espera x segundos
    public void MeleeAttack()
    {
        if (Time.time < nextMeleeTime)
            return;

        nextMeleeTime = Time.time + meleeCooldown;

        Debug.Log("Boss -> MeleeAttack()");
    }

    //El boss genera un ataque en forma de linea recta hacia el jugador y espera x segundos
    public void RangedAttack()
    {
        if (Time.time < nextRangedTime)
            return;

        nextRangedTime = Time.time + rangedCooldown;

        Debug.Log("Boss -> RangedAttack()");
    }

    //El boss se acerca al jugador a x velocidad
    public void ChasePlayer()
    {
        if (player == null)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            player.position,
            chaseSpeed * Time.deltaTime);

        Debug.Log("Boss -> ChasePlayer()");
    }

    //El boss se aleja del jugador a x velocidad
    public void Flee()
    {
        if (player == null)
            return;

        Vector3 direction = (transform.position - player.position).normalized;

        transform.position += direction * fleeSpeed * Time.deltaTime;

        Debug.Log("Boss -> Flee()");
    }

    //El boss se queda en el sitio sin hacer nada
    public void Idle()
    {
        Debug.Log("Boss -> Idle()");
    }

    #endregion
}