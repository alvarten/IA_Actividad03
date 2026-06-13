// SlotAssignment.cs
// Representa la asociación entre un agente y su posición (slot) dentro de la formación
// Pseudocódigo: public class SlotAssignment | agente: Static | índice: int

using UnityEngine;

public class SlotAssignment
{
    // agente: Static  >  en Unity usamos Rigidbody como representación del agente
    public Rigidbody agente;

    // índice: int  >  posición del slot dentro de la formación
    public int indice;

    public SlotAssignment(Rigidbody agente, int indice = 0)
    {
        this.agente = agente;
        this.indice = indice;
    }
}