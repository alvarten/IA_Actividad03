using UnityEngine;
namespace IA26Online.Steering.Dynamic
{
    // Su objetivo es igualar la orientación del agente a la del objetivo
    // Presenta gran complejidad a la hora de formular rotaciones; radianes y ángulos
    // public class Align
    public class Align : SteeringBehaviour
    {
        protected Rigidbody agent;
        [SerializeField] protected Rigidbody target;
        [SerializeField] private float rotacion_maxima;
        [SerializeField] private float aceleracion_angular_maxima;
        [SerializeField] private float margen_de_entrada;
        [SerializeField] private float margen_de_desaceleracion;
        [SerializeField] private float tiempo_al_objetivo;

        // Punto objetivo que se puede sobreescribir desde clases hijas
        protected float? overrideTargetOrientation = null;

        private void Awake()
        {
            agent = GetComponent<Rigidbody>();
        }

        public override SteeringOutput GetSteering()
        {
            SteeringOutput sOut = new SteeringOutput();

            float targetOrientation = overrideTargetOrientation ?? target.rotation.eulerAngles.y * Mathf.Deg2Rad;

            // el error_angular es la resta de la orientación del agente a la orientación del objetivo
            float error_angular = targetOrientation - agent.rotation.eulerAngles.y * Mathf.Deg2Rad;

            // se mapea el error_angular a un rango entre -180º y 180º (-pi y pi)
            error_angular = MapToRange(error_angular);

            // el valor absoluto del error_angular será la magnitud_de_rotacion
            float magnitud_de_rotacion = Mathf.Abs(error_angular);

            // si la magnitud_de_rotacion es menor que el margen_de_entrada, no devolver nada
            if (magnitud_de_rotacion < margen_de_entrada)
                return sOut;

            float rotacion_objetivo;

            // si la magnitud_de_rotacion es menor que el margen_de_desaceleracion,
            if (magnitud_de_rotacion < margen_de_desaceleracion)
                // la rotacion_objetivo es proporcional a la magnitud_de_rotacion
                rotacion_objetivo = rotacion_maxima * (magnitud_de_rotacion / margen_de_desaceleracion);
            // si no,
            else
                // la rotacion_objetivo sera igual a la rotacion_maxima
                rotacion_objetivo = rotacion_maxima;

            // aplicar a la rotacion_objetivo el mismo símbolo (positivo o negativo) que el error_angular
            rotacion_objetivo *= Mathf.Sign(error_angular);

            // sOut.angular: diferencia con la rotación del agente, ajustada para llegar en el tiempo_al_objetivo
            sOut.angular = Vector3.up * ((rotacion_objetivo - agent.angularVelocity.y) / tiempo_al_objetivo);

            // si la magnitud de la aceleración ideal es mayor que la aceleración_angular_maxima,
            if (Mathf.Abs(sOut.angular.y) > aceleracion_angular_maxima)
                // mantengo el símbolo de la rotación y luego se multiplica por la aceleración_angular_maxima
                sOut.angular = Vector3.up * (Mathf.Sign(sOut.angular.y) * aceleracion_angular_maxima);

            return sOut;
        }

        // Mapea un ángulo al rango [-pi, pi]
        private float MapToRange(float angle)
        {
            while (angle > Mathf.PI) angle -= 2 * Mathf.PI;
            while (angle < -Mathf.PI) angle += 2 * Mathf.PI;
            return angle;
        }
    }
}