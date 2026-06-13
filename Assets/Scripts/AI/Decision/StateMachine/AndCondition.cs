namespace IA26Online.Decision.StateMachine
{
    // public class AndCondition extends Condition
    // -> Nexo lógico AND entre dos condiciones

    public class AndCondition : Condition
    {
        // condición_A : Condition
        private Condition condicion_A;

        // condición_B : Condition
        private Condition condicion_B;

        public AndCondition(Condition a, Condition b)
        {
            condicion_A = a;
            condicion_B = b;
        }

        // bool Test()
        // {
        //     return condición_A.Test() & condición_B.Test()
        // }

        public override bool Test()
        {
            return condicion_A.Test() && condicion_B.Test();
        }
    }
}