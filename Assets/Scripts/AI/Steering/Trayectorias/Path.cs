using UnityEngine;

namespace IA26Online.Steering
{
    public class Path : MonoBehaviour
    {
        // vértices: Transform[]
        // Se usan Transform en vez de Vector3 para poder definirlos desde el Inspector
        [SerializeField] private Transform[] vertices;

        // Pintar el camino en la escena para poder visualizarlo en tiempo real
        private void OnDrawGizmos()
        {
            if (vertices == null || vertices.Length < 2) return;

            Gizmos.color = Color.cyan;
            for (int i = 0; i < vertices.Length - 1; i++)
            {
                if (vertices[i] != null && vertices[i + 1] != null)
                    Gizmos.DrawLine(vertices[i].position, vertices[i + 1].position);
            }
        }

        // En vez de iterar todos los vértices desde el principio,
        // se empieza por el último parámetro registrado
        // float GetParam(Vector2 posición_del_agente, float último_parámetro)
        public float GetParam(Vector3 agentPosition, float lastParam)
        {
            // distancia_más_cercana = infinito
            float closestDistance = Mathf.Infinity;
            // parámetro_más_cercano = 0
            float closestParam = lastParam;

            // iterando desde el último_parámetro, por cada vértice en la lista de vértices,
            int startIndex = Mathf.FloorToInt(lastParam);
            for (int i = startIndex; i < vertices.Length - 1; i++)
            {
                // obtener el vector dirección entre el vértice actual y el vértice+1
                Vector3 segmentDir = vertices[i + 1].position - vertices[i].position;

                // obtener la proyección de la posición_del_agente sobre el vector dirección
                float projection = Vector3.Dot(agentPosition - vertices[i].position, segmentDir.normalized);
                projection = Mathf.Clamp(projection, 0f, segmentDir.magnitude);

                // se calcula la distancia que hay entre el agente y la proyección
                Vector3 projectedPoint = vertices[i].position + segmentDir.normalized * projection;
                float distance = Vector3.Distance(agentPosition, projectedPoint);

                // si la distancia es menor que la distancia_más_cercana, guardar información
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    // La parte entera del parámetro identifica el segmento,
                    // mientras que la parte decimal es el progreso en ese mismo segmento
                    closestParam = i + (projection / segmentDir.magnitude);
                }
            }

            // return parámetro_más_cercano
            return closestParam;
        }

        // Se obtiene el mejor parámetro, que será el más cercano a la posición actual del agente
        // float GetPosition(float parámetro)
        public Vector3 GetPosition(float param)
        {
            // si la parte entera del parámetro es mayor que el número de vértices en la lista,
            // devolver la posición del último vértice en la lista vértices
            int index = Mathf.FloorToInt(param);
            if (index >= vertices.Length - 1)
                return vertices[vertices.Length - 1].position;

            // obtener el vértice_A y vértice_B de la lista de vértices según la parte entera del parámetro
            Vector3 vertexA = vertices[index].position;
            Vector3 vertexB = vertices[index + 1].position;

            // devolver la ecuación paramétrica del segmento (Lerp) entre:
            // el vértice_A, el vértice_B y la parte decimal del parámetro
            return Vector3.Lerp(vertexA, vertexB, param - index);
        }
    }
}