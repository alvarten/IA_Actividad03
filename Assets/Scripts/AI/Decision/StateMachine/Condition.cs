using System;

namespace IA26Online.Decision.StateMachine
{
    // public class abstract Condition
    // -> Clase abstracta base para todas las condiciones
    public abstract class Condition
    {
        // bool Test()
        // -> Método obligatorio que evalúa si la condición se cumple
        public abstract bool Test();
    }
}