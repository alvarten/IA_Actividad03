// CirclePattern.cs
// Patrón de formación en círculo escalable
// Los agentes se distribuyen equitativamente sobre la circunferencia
// El radio crece automáticamente con el número de agentes para mantener la separación mínima
// Implementa: FormationPattern

using UnityEngine;

public class CirclePattern : FormationPattern
{
    // Separación mínima deseada entre agentes adyacentes sobre la circunferencia
    private float separacionMinima;

    // Total de slots activos
    private int totalSlots;

    // Posición ancla de la formación (centro del círculo)
    private Vector3 ancla;

    public CirclePattern(float separacionMinima = 2f)
    {
        this.separacionMinima = separacionMinima;
    }

    // SetSlotCount(int)
    public void SetSlotCount(int total)
    {
        totalSlots = total;
    }

    // GetAnchorPoint()
    public Vector3 GetAnchorPoint()
    {
        return ancla;
    }

    // SetAnchorPoint(Vector3)
    public void SetAnchorPoint(Vector3 posicion)
    {
        ancla = posicion;
    }

    // GetSlotTransform(int indice)
    // Distribuye los slots equitativamente sobre una circunferencia
    // El radio se ajusta para que la cuerda entre agentes adyacentes sea >= separacionMinima
    public Vector3 GetSlotTransform(int indice)
    {
        if (totalSlots <= 0) return Vector3.zero;

        // Radio mínimo para que quepan todos los agentes con la separación deseada
        // Cuerda = 2 * r * sin(PI / n)  >  r = separacion / (2 * sin(PI / n))
        float radio = (totalSlots == 1)
            ? separacionMinima
            : separacionMinima / (2f * Mathf.Sin(Mathf.PI / totalSlots));

        // Ángulo de este slot dentro del círculo (en radianes)
        // Empezamos desde el frente (eje Z positivo) y repartimos equitativamente
        float angulo = (2f * Mathf.PI / totalSlots) * indice;

        // Posición local sobre la circunferencia (plano XZ)
        float offsetX = Mathf.Sin(angulo) * radio;
        float offsetZ = Mathf.Cos(angulo) * radio;

        return new Vector3(offsetX, 0f, offsetZ);
    }

    // GetDriftOffset(SlotAssignment)
    // El círculo está centrado en el ancla > no hay deriva
    public Vector3 GetDriftOffset(SlotAssignment slot)
    {
        return Vector3.zero;
    }

    // SupportsSlots(int)
    // El círculo es escalable sin límite fijo
    public bool SupportsSlots(int numSlots)
    {
        return numSlots >= 1;
    }
}