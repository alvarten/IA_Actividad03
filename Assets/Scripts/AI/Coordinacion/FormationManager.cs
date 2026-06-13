// FormationManager.cs
// Gestor de formaciones de nivel dos: los agentes controlan su propio movimiento
// hacia las posiciones calculadas por el patrón activo
// Pseudocódigo: public class FormationManager | slots: SlotAssignment[] | patrón: FormationPattern | ajuste_de_formación: Static

using System.Collections.Generic;
using UnityEngine;

public class FormationManager
{
    // slots: SlotAssignment[]  >  List para gestión dinámica
    private List<SlotAssignment> slots = new List<SlotAssignment>();

    // patrón: FormationPattern
    private FormationPattern patron;

    // ajuste_de_formación: Static  >  Vector3 de desplazamiento global de la formación
    private Vector3 ajusteDeFormacion;

    public FormationManager(FormationPattern patron)
    {
        this.patron = patron;
    }

    // Cambia el patrón activo y recalcula los índices
    public void SetPatron(FormationPattern nuevoPatron)
    {
        patron = nuevoPatron;
        // Notificamos al nuevo patrón cuántos slots tenemos ahora mismo
        patron.SetSlotCount(slots.Count);
        UpdateSlotAssignments();
    }

    public FormationPattern GetPatron() => patron;

    // -------------------------------------------------------------------------
    // GESTIÓN DE SLOTS
    // -------------------------------------------------------------------------

    // Pseudocódigo: void UpdateSlotAssignments()
    // Recorre la lista de slots con un iterador y actualiza los índices
    public void UpdateSlotAssignments()
    {
        // Notificamos al patrón el total actual de slots antes de recalcular
        patron.SetSlotCount(slots.Count);

        // recorriendo la lista de slots haciendo uso de un iterador,
        for (int iterador = 0; iterador < slots.Count; iterador++)
        {
            // el índice de slots[iterador] = iterador
            slots[iterador].indice = iterador;
        }

        // ajuste_de_formación = patrón.GetDriftOffset(slots[0])
        if (slots.Count > 0)
            ajusteDeFormacion = patron.GetDriftOffset(slots[0]);
        else
            ajusteDeFormacion = Vector3.zero;
    }

    // Pseudocódigo: bool AddAgent(Static agente)
    public bool AddAgent(Rigidbody agente)
    {
        // si el patrón.SupportsSlots(tamaño de la lista de slots + 1),
        if (patron.SupportsSlots(slots.Count + 1))
        {
            // se crea un objeto slot = new SlotAssignment()
            // se relaciona el slot con el agente
            SlotAssignment slot = new SlotAssignment(agente);

            // se añade el slot a la lista de slots
            slots.Add(slot);

            UpdateSlotAssignments();
            // return true
            return true;
        }

        // return false
        return false;
    }

    // Pseudocódigo: bool RemoveAgent(Static agente)
    public bool RemoveAgent(Rigidbody agente)
    {
        // por cada slot en la lista de slots,
        foreach (SlotAssignment slot in slots)
        {
            // si el agente se encuentra en el slot,
            if (slot.agente == agente)
            {
                // eliminar el slot de la lista de slots
                slots.Remove(slot);
                UpdateSlotAssignments();
                // return true
                return true;
            }
        }

        // return false
        return false;
    }

    // Devuelve cuántos agentes hay en la formación actualmente
    public int GetSlotCount() => slots.Count;

    // Devuelve una copia de la lista de slots (lectura externa segura)
    public List<SlotAssignment> GetSlots() => new List<SlotAssignment>(slots);

    // -------------------------------------------------------------------------
    // UPDATE — Nivel 2: cada agente mueve hacia su slot calculado
    // -------------------------------------------------------------------------

    // Pseudocódigo: void Update()
    // Calcula la posición objetivo de cada slot y la asigna al agente correspondiente
    // Devuelve un diccionario agente>posición para que cada AgentController aplique su steering
    public Dictionary<Rigidbody, Vector3> Update()
    {
        Dictionary<Rigidbody, Vector3> objetivos = new Dictionary<Rigidbody, Vector3>();

        // Aseguramos que el patrón conoce el total actual antes de calcular
        patron.SetSlotCount(slots.Count);

        // por cada slot en la lista de slots,
        foreach (SlotAssignment slot in slots)
        {
            // se obtiene la transformación_en_patrón con patrón.GetSlotTransform(índice de slot)
            Vector3 transformacionEnPatron = patron.GetSlotTransform(slot.indice);

            // se crea un objeto localización = new Static()
            // la localización es la suma de la transformación_en_patrón y el patrón.GetAnchorPoint()
            Vector3 localizacion = transformacionEnPatron + patron.GetAnchorPoint();

            // se resta a la localización el ajuste_de_formación
            localizacion -= ajusteDeFormacion;

            // por último, se establece la localización como el objetivo del agente que se encuentra en slot
            objetivos[slot.agente] = localizacion;
        }

        return objetivos;
    }

    // -------------------------------------------------------------------------
    // VALIDACIÓN — El enunciado indica que no se considera formación con <=1 agente
    // -------------------------------------------------------------------------
    public bool EsFormacionValida() => slots.Count >= 2;
}