using UnityEngine;
namespace IA26Online.Steering.Kynematic
{
    public class KSeek : SteeringBehaviour
    {
        protected Rigidbody agent;
        [SerializeField] protected Rigidbody target;
        [SerializeField] private float max_speed;
        protected Vector3? overrideTargetPosition = null;

        private void Awake()
        {
            agent = GetComponent<Rigidbody>();
        }

        public override SteeringOutput GetSteering()
        {
            SteeringOutput sOut = new SteeringOutput();
            Vector3 targetPos = overrideTargetPosition ?? target.position;
            sOut.linear = targetPos - agent.position;
            sOut.linear = sOut.linear.normalized * max_speed;
            return sOut;
        }
    }
}