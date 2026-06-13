namespace IA26Online.Decision.StateMachine
{
    // public class FloatCondition extends Condition
    // -> Especialización de Condition para valores float

    public class FloatCondition : Condition
    {
        // valor_mínimo : float
        private float valor_minimo;

        // valor_máximo : float
        private float valor_maximo;

        // Función que devuelve el valor a comprobar (equivalente a TestValue())
        private System.Func<float> testValue;

        // Constructor para inyectar valores y fuente del dato
        public FloatCondition(float min, float max, System.Func<float> valueGetter)
        {
            valor_minimo = min;
            valor_maximo = max;
            testValue = valueGetter;
        }

        // float TestValue()
        // -> equivalente a obtener el valor dinámico del juego (vida, distancia, etc.)
        private float TestValue()
        {
            return testValue();
        }

        // bool Test()
        // {
        //     return valor_mínimo <= TestValue() <= valor_máximo
        // }

        public override bool Test()
        {
            float value = TestValue();

            return valor_minimo <= value && value <= valor_maximo;
        }
    }
}