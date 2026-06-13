// LinePattern.cs
// Patrón de formación en línea horizontal escalable
// Los agentes se distribuyen equitativamente a ambos lados del ancla
// Implementa: FormationPattern

using UnityEngine;

public class LinePattern : FormationPattern
{
    // Separación entre agentes consecutivos
    private float separacion;

    // Total de slots activos (notificado por el FormationManager)
    private int totalSlots;

    // Posición ancla de la formación en el mundo
    private Vector3 ancla;

    public LinePattern(float separacion = 2f)
    {
        this.separacion = separacion;
    }

    // SetSlotCount(int)
    // El FormationManager notifica cuántos slots hay para que podamos centrar la línea
    public void SetSlotCount(int total)
    {
        totalSlots = total;
    }

    // GetAnchorPoint()
    // Devuelve la posición ancla actual de la formación
    public Vector3 GetAnchorPoint()
    {
        return ancla;
    }

    // SetAnchorPoint(Vector3)
    // Establece el ancla desde la que se calculan los slots
    public void SetAnchorPoint(Vector3 posicion)
    {
        ancla = posicion;
    }

    // GetSlotTransform(int indice)
    // Calcula la posición local del slot centrada respecto al ancla
    // Con 3 agentes y sep=2: slots en X = -2, 0, +2
    // Con 4 agentes y sep=2: slots en X = -3, -1, +1, +3
    public Vector3 GetSlotTransform(int indice)
    {
        // Centro de la línea: (totalSlots - 1) / 2.0
        float centro = (totalSlots - 1) / 2.0f;

        // Offset del slot respecto al centro en el eje X
        float offsetX = (indice - centro) * separacion;

        // Posición local del slot (eje X, sin desplazamiento en Y ni Z)
        return new Vector3(offsetX, 0f, 0f);
    }

    // GetDriftOffset(SlotAssignment)
    // La línea está centrada en el ancla > no hay deriva
    public Vector3 GetDriftOffset(SlotAssignment slot)
    {
        return Vector3.zero;
    }

    // SupportsSlots(int)
    // La línea es infinitamente escalable
    public bool SupportsSlots(int numSlots)
    {
        return numSlots >= 1;
    }
}