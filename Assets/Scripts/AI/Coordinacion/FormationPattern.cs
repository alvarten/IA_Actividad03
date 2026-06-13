// FormationPattern.cs
// Interfaz que todos los patrones de formación deben implementar
// Pseudocódigo: public interface FormationPattern
//   Static GetDriftOffset(SlotAssignment)
//   Static GetAnchorPoint()
//   Static GetSlotTransform(int)
//   bool SupportsSlots(int)

// Nota: "Static" en los apuntes equivale a posición+orientación. En Unity usamos Vector3
// para posición ya que el enunciado indica explícitamente que no es obligatorio gestionar orientación

using UnityEngine;

public interface FormationPattern
{
    // GetDriftOffset(SlotAssignment)
    // Devuelve el desplazamiento de deriva de la formación respecto al ancla
    Vector3 GetDriftOffset(SlotAssignment slot);

    // GetAnchorPoint()
    // Devuelve la posición ancla actual de la formación (el "cero" de referencia)
    Vector3 GetAnchorPoint();

    // Establece el ancla de la formación (posición en el mundo desde la que se calculan los slots)
    void SetAnchorPoint(Vector3 posicion);

    // GetSlotTransform(int)
    // Devuelve la posición local del slot con ese índice dentro de la formación
    Vector3 GetSlotTransform(int indice);

    // SupportsSlots(int)
    // Devuelve true si la formación puede albergar ese número de agentes
    bool SupportsSlots(int numSlots);

    // SetSlotCount(int)
    // Notifica al patrón cuántos slots están activos para que pueda recalcular geometría
    // (necesario para patrones que centran o redistribuyen posiciones según el total)
    void SetSlotCount(int total);
}