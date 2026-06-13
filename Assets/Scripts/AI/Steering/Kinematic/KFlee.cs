using static UnityEngine.GraphicsBuffer;
using UnityEngine;

namespace IA26Online.Steering.Kynematic
{
    public class KFlee : KSeek
    {
        
        public override SteeringOutput GetSteering()
        {
            SteeringOutput sOut = base.GetSteering();

            sOut.linear *= -1;

            return sOut;
        }
    }
}

