using UnityEngine;
using UnityEngine.AI;
using IA26Online.Steering.Kynematic;

namespace IA26Online.Steering.Dynamic
{
    // El algoritmo extiende de KSeek para poder desplazarnos hacia el objetivo obtenido
    // public class PathFollowing extends Seek
    public class PathFollowing : KSeek
    {
        // camino: Path
        [SerializeField] private Path path;

        // usar NavMesh o Path manual
        [SerializeField] private bool useNavMesh = false;

        // objetivo dentro del NavMesh
        [SerializeField] private Transform navTarget;

        // fase_al_objetivo: float
        // Cuánto avanza el parámetro objetivo respecto al actual
        // para que el agente siempre busque un punto por delante de donde está
        [SerializeField] private float offsetToTarget = 0.5f;

        // índice_actual: int
        private float currentParam = 0f;

        // path de NavMesh
        private NavMeshPath navPath;
        private int currentCorner = 0;

        // control de recalculo
        private Vector3 lastTargetPosition;

        private void Start()
        {
            navPath = new NavMeshPath();
        }

        // SteeringOutput GetSteering()
        public override SteeringOutput GetSteering()
        {
            if (!useNavMesh)
            {
                currentParam = path.GetParam(agent.position, currentParam);
                float targetParam = currentParam + offsetToTarget;
                overrideTargetPosition = path.GetPosition(targetParam);
            }
            else
            {
                if (navTarget == null)
                    return new SteeringOutput();

                // recalcular si el target se mueve
                if (navPath.corners.Length == 0 || navTarget.position != lastTargetPosition)
                {
                    NavMesh.CalculatePath(agent.position, navTarget.position, NavMesh.AllAreas, navPath);
                    currentCorner = 0;
                    lastTargetPosition = navTarget.position;
                }

                if (navPath.corners != null && navPath.corners.Length > 0)
                {
                    // distancia al corner actual
                    float dist = Vector3.Distance(agent.position, navPath.corners[currentCorner]);

                    if (dist < 1f && currentCorner < navPath.corners.Length - 1)
                    {
                        currentCorner++;
                    }

                    // si es el ultimo > ir directamente al target real
                    if (currentCorner >= navPath.corners.Length - 1)
                    {
                        overrideTargetPosition = navTarget.position;
                    }
                    else
                    {
                        int targetIndex = Mathf.Min(currentCorner + 1, navPath.corners.Length - 1);
                        overrideTargetPosition = navPath.corners[targetIndex];
                    }
                }
                else
                {
                    overrideTargetPosition = navTarget.position;
                }
            }

            return base.GetSteering();
        }
    }
}