using VectorAI = UnityEngine.Vector3;

namespace IA26Online.Steering
{
    public struct SteeringOutput
    {
        public VectorAI linear;
        public VectorAI angular;

        public SteeringOutput(VectorAI linear, VectorAI angular)
        {
            this.linear = linear;
            this.angular = angular;
        }

        public static SteeringOutput operator +(SteeringOutput a, SteeringOutput b)
        {
            return new SteeringOutput(a.linear + b.linear, a.angular + b.angular);
        }

        public static SteeringOutput operator *(SteeringOutput a, float value)
        {
            return new SteeringOutput(a.linear * value, a.angular * value);
        }
    }
}