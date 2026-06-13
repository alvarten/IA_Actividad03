// Expert.cs
// Clase abstracta base que deben implementar todos los expertos de la pizarra
// Pseudocódigo: public abstract class Expert | abstract float GetInsistence(Blackboard) | abstract Action[] Run(Blackboard)

public abstract class Expert
{
    // abstract float GetInsistence(Blackboard)
    // Evalúa el estado de la pizarra y devuelve un nivel de insistencia (normalmente entre 0 y 1)
    public abstract float GetInsistence(Blackboard pizarra);

    // abstract void Run(Blackboard)
    // Ejecuta la lógica del experto — puede leer y escribir en la pizarra
    // No devuelve acciones directamente: los agentes leen el resultado de la pizarra
    public abstract void Run(Blackboard pizarra);
}