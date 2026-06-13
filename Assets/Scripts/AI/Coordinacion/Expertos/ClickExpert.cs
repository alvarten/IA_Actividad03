// ClickExpert.cs
// Experto que detecta si hay una posición de destino publicada en la pizarra (click del usuario)
// Cuando está activo, tiene alta insistencia para romper la formación y dirigir a todos los agentes
// hacia ese punto común
// Pseudocódigo base: public class CautionExpert : Expert

using UnityEngine;

public class ClickExpert : Expert
{
    // Clave con la que se publica la posición de click en la pizarra
    public const string CLAVE_DESTINO = "click_destino";

    // Insistencia alta cuando hay un destino en la pizarra: tiene prioridad sobre la formación
    private const float INSISTENCIA_ACTIVA = 0.9f;

    // Insistencia baja cuando no hay destino: deja paso al resto de expertos
    private const float INSISTENCIA_PASIVA = 0.0f;

    // float GetInsistence(Blackboard pizarra)
    // Si existe la clave de destino en la pizarra > alta insistencia
    public override float GetInsistence(Blackboard pizarra)
    {
        // salud_del_jugador = pizarra.GetDataByKey("salud")  >  aquí: destino = pizarra.GetDataByKey(clave)
        BlackboardData dato = pizarra.GetDataByKey(CLAVE_DESTINO);

        // si el dato existe y tiene un valor válido > insistencia alta
        if (dato != null && dato.valor != null)
            return INSISTENCIA_ACTIVA;

        // si no > insistencia baja
        return INSISTENCIA_PASIVA;
    }

    // void Run(Blackboard pizarra)
    // Publica la clave "formacion_rota" para que el AgentController sepa que debe
    // ignorar la formación y moverse al destino común
    public override void Run(Blackboard pizarra)
    {
        // Leemos el destino publicado por el click
        BlackboardData dato = pizarra.GetDataByKey(CLAVE_DESTINO);
        if (dato == null || dato.valor == null) return;

        Vector3 destino = (Vector3)dato.valor;

        // Publicamos en la pizarra que la formación está rota y el destino común
        // Los AgentControllers leerán estas claves en su Update
        pizarra.SetData("formacion_rota", true);
        pizarra.SetData("destino_comun", destino);
    }
}