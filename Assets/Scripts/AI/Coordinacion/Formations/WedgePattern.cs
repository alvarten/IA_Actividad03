// WedgePattern.cs
// Patrón de formación en cuña (V) escalable
// El slot 0 es la punta delantera; el resto se distribuyen en dos alas simétricas hacia atrás
// Implementa: FormationPattern

using UnityEngine;

public class WedgePattern : FormationPattern
{
    // Separación horizontal entre agentes de la misma ala
    private float separacionX;

    // Separación en profundidad (eje Z) entre filas
    private float separacionZ;

    // Total de slots activos
    private int totalSlots;

    // Posición ancla de la formación en el mundo
    private Vector3 ancla;

    public WedgePattern(float separacionX = 2f, float separacionZ = 2f)
    {
        this.separacionX = separacionX;
        this.separacionZ = separacionZ;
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
    // Slot 0  > punta de la cuña (frente, centro)
    // Slot 1  > ala izquierda, fila 1
    // Slot 2  > ala derecha,   fila 1
    // Slot 3  > ala izquierda, fila 2
    // Slot 4  > ala derecha,   fila 2  ... y así sucesivamente
    public Vector3 GetSlotTransform(int indice)
    {
        // El slot 0 es la punta: posición (0, 0, 0) relativa al ancla
        if (indice == 0)
            return Vector3.zero;

        // Para el resto calculamos la fila y el lado
        // fila: cuántos pasos atrás está este slot (1, 2, 3...)
        // Los slots se reparten de dos en dos: pares>izquierda, impares>derecha
        int posicionEnAla = (indice + 1) / 2;   // fila dentro del ala (1, 1, 2, 2, 3, 3...)
        bool esIzquierda = (indice % 2 == 1);   // índices impares > izquierda

        // Desplazamiento lateral
        float offsetX = esIzquierda ? -posicionEnAla * separacionX
                                    : posicionEnAla * separacionX;

        // Desplazamiento hacia atrás (eje Z negativo = detrás de la punta)
        float offsetZ = -posicionEnAla * separacionZ;

        return new Vector3(offsetX, 0f, offsetZ);
    }

    // GetDriftOffset(SlotAssignment)
    // La punta (slot 0) está en el ancla > no hay deriva
    public Vector3 GetDriftOffset(SlotAssignment slot)
    {
        return Vector3.zero;
    }

    // SupportsSlots(int)
    // La cuña es escalable sin límite fijo
    public bool SupportsSlots(int numSlots)
    {
        return numSlots >= 1;
    }
}