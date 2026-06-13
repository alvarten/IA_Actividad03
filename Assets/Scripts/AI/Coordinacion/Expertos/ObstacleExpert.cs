// ObstacleExpert.cs
// Experto que detecta si hay obstáculos publicados en la pizarra por cualquier agente
// Cuando está activo, publica la señal de evasión para que todos los agentes
// activen su ObstacleAndWallAvoidance solo cuando sea necesario
// Pseudocódigo base: public class CautionExpert : Expert

using UnityEngine;

public class ObstacleExpert : Expert
{
    // Clave con la que los agentes publican obstáculos detectados en la pizarra
    public const string CLAVE_OBSTACULOS = "obstaculos_detectados";

    // Clave que este experto publica para activar la evasión en todos los agentes
    public const string CLAVE_EVASION_ACTIVA = "evasion_activa";

    // Insistencia media: la formación sigue activa, pero los agentes esquivan
    // Menor que ClickExpert (0.9) para que el click tenga siempre prioridad
    private const float INSISTENCIA_ACTIVA = 0.6f;
    private const float INSISTENCIA_PASIVA = 0.0f;

    // float GetInsistence(Blackboard pizarra)
    // Si hay obstáculos publicados en la pizarra > insistencia media
    public override float GetInsistence(Blackboard pizarra)
    {
        // dato = pizarra.GetDataByKey(clave_obstáculos)
        BlackboardData dato = pizarra.GetDataByKey(CLAVE_OBSTACULOS);

        // si el dato existe, no es null y contiene al menos un obstáculo > insistencia activa
        if (dato != null && dato.valor is Vector3[] obstaculos && obstaculos.Length > 0)
            return INSISTENCIA_ACTIVA;

        return INSISTENCIA_PASIVA;
    }

    // void Run(Blackboard pizarra)
    // Publica la señal de evasión activa para que los AgentControllers
    // activen su ObstacleAndWallAvoidance este frame
    public override void Run(Blackboard pizarra)
    {
        BlackboardData dato = pizarra.GetDataByKey(CLAVE_OBSTACULOS);
        if (dato == null || dato.valor == null) return;

        // Publicamos que la evasión está activa
        // El AgentController leerá esta clave y activará su behaviour de evasión
        pizarra.SetData(CLAVE_EVASION_ACTIVA, true);
    }
}