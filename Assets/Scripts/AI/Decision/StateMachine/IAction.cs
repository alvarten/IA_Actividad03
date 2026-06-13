namespace IA26Online.Decision.StateMachine
{
    // IAction
    // -> Equivalente a los "Action[]" de los apuntes
    // -> Permite ejecutar comportamientos de forma genérica

    public interface IAction
    {
        // Ejecuta la acción asociada al estado o transición
        void Execute();
    }
}