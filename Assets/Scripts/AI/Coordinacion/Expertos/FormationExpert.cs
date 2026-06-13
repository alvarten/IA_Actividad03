// FormationExpert.cs
// Experto por defecto: mantiene la formación activa cuando no hay eventos más urgentes
// Tiene la insistencia más baja de todos los expertos, así que solo actúa
// cuando ClickExpert y ObstacleExpert no tienen nada que reportar
// Su responsabilidad es limpiar las señales de "formacion_rota" y "evasion_activa"
// cuando ya no son necesarias, devolviendo el sistema al estado de formación normal

using UnityEngine;

public class FormationExpert : Expert
{
    // Clave que indica que los agentes han llegado al destino común
    public const string CLAVE_AGENTES_EN_DESTINO = "agentes_en_destino";

    // Insistencia base: siempre activo, pero con menor prioridad que los otros expertos
    private const float INSISTENCIA_BASE = 0.1f;

    // float GetInsistence(Blackboard pizarra)
    // Siempre devuelve insistencia baja: es el comportamiento por defecto
    public override float GetInsistence(Blackboard pizarra)
    {
        return INSISTENCIA_BASE;
    }

    // void Run(Blackboard pizarra)
    // Limpia las señales reactivas cuando ya no son necesarias
    // y confirma que la formación está activa
    public override void Run(Blackboard pizarra)
    {
        // Si los agentes han llegado al destino común, limpiamos el click y retomamos formación
        BlackboardData enDestino = pizarra.GetDataByKey(CLAVE_AGENTES_EN_DESTINO);
        if (enDestino != null && enDestino.valor is bool valor && valor)
        {
            // Eliminamos el destino de click y la señal de formación rota
            pizarra.RemoveData(ClickExpert.CLAVE_DESTINO);
            pizarra.RemoveData("formacion_rota");
            pizarra.RemoveData("destino_comun");
            pizarra.RemoveData(CLAVE_AGENTES_EN_DESTINO);
        }

        // Si no hay obstáculos activos, limpiamos la señal de evasión
        BlackboardData obstaculos = pizarra.GetDataByKey(ObstacleExpert.CLAVE_OBSTACULOS);
        if (obstaculos == null || obstaculos.valor is Vector3[] obs && obs.Length == 0)
        {
            pizarra.RemoveData(ObstacleExpert.CLAVE_EVASION_ACTIVA);
            pizarra.RemoveData(ObstacleExpert.CLAVE_OBSTACULOS);
        }

        // Publicamos que la formación está activa (los AgentControllers lo leen)
        pizarra.SetData("formacion_activa", true);
    }
}