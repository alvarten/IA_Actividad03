// Blackboard.cs
// Arquitectura Blackboard: espacio compartido de información + árbitro que selecciona al experto de mayor insistencia
// Sin Singleton: la instancia se gestiona externamente y se pasa por referencia
// Pseudocódigo: public class Blackboard | entradas: BlackboardData[] | expertos: Expert[]

using System.Collections.Generic;

public class Blackboard
{
    // entradas: BlackboardData[]  >  List para facilitar añadir/eliminar entradas en runtime
    private List<BlackboardData> entradas = new List<BlackboardData>();

    // expertos: Expert[]  >  List por la misma razón
    private List<Expert> expertos = new List<Expert>();

    // -------------------------------------------------------------------------
    // GESTIÓN DE DATOS
    // -------------------------------------------------------------------------

    // Publica o actualiza un valor en la pizarra
    // Si la clave ya existe, sobreescribe el valor (comportamiento esperado en Blackboard)
    public void SetData(string clave, object valor)
    {
        // por cada entrada en la lista de entradas,
        foreach (BlackboardData entrada in entradas)
        {
            // si la clave de la entrada es igual a la clave > actualizar
            if (entrada.clave == clave)
            {
                entrada.valor = valor;
                entrada.tipo = valor?.GetType();
                return;
            }
        }

        // Si no existe, se crea una nueva entrada
        entradas.Add(new BlackboardData(clave, valor));
    }

    // Pseudocódigo: BlackboardData GetDataByKey(string clave)
    public BlackboardData GetDataByKey(string clave)
    {
        // por cada entrada en la lista de entradas,
        foreach (BlackboardData entrada in entradas)
        {
            // si la clave de la entrada es igual a la clave,
            if (entrada.clave == clave)
                // return entrada
                return entrada;
        }

        // Si no existe la clave, devuelve null (el experto debe comprobarlo)
        return null;
    }

    // Elimina una entrada de la pizarra por su clave
    public void RemoveData(string clave)
    {
        for (int i = 0; i < entradas.Count; i++)
        {
            if (entradas[i].clave == clave)
            {
                entradas.RemoveAt(i);
                return;
            }
        }
    }

    // Comprobación rápida de si una clave existe en la pizarra
    public bool ContainsKey(string clave)
    {
        return GetDataByKey(clave) != null;
    }

    // -------------------------------------------------------------------------
    // GESTIÓN DE EXPERTOS
    // -------------------------------------------------------------------------

    public void AddExperto(Expert experto)
    {
        if (!expertos.Contains(experto))
            expertos.Add(experto);
    }

    public void RemoveExperto(Expert experto)
    {
        expertos.Remove(experto);
    }

    // -------------------------------------------------------------------------
    // ÁRBITRO — Update
    // -------------------------------------------------------------------------

    // Pseudocódigo: Action[] Update()
    // Evalúa todos los expertos, selecciona el de mayor insistencia y ejecuta su lógica
    public void Update()
    {
        Expert mejorExperto = null;
        float mayorInsistencia = float.MinValue;

        // por cada experto en la lista de expertos,
        foreach (Expert experto in expertos)
        {
            float insistencia = experto.GetInsistence(this);

            // si la insistencia del experto es el mayor valor en la lista de expertos,
            if (insistencia > mayorInsistencia)
            {
                mayorInsistencia = insistencia;
                // mejor_experto = experto
                mejorExperto = experto;
            }
        }

        // Si no hay expertos registrados, no se hace nada
        if (mejorExperto == null) return;

        // return la ejecución del mejor_experto
        mejorExperto.Run(this);
    }
}