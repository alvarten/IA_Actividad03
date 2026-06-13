// AgentController.cs
// Lee la pizarra cada frame y ajusta los pesos del BlendedSteering.
// Cuando el ObstacleAndWallAvoidance detecta colisión activa este frame,
// sube su peso y baja el Arrive para que el desvío tenga prioridad real.

using System.Collections.Generic;
using System.Diagnostics;
using IA26Online.Steering.Dynamic;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class AgentController : MonoBehaviour
{
    // -------------------------------------------------------------------------
    // REFERENCIAS
    // -------------------------------------------------------------------------

    private Blackboard pizarra;
    private FormationManager formationManager;
    private BlendedSteering blendedSteering;
    private Rigidbody rb;

    // -------------------------------------------------------------------------
    // BEHAVIOURS
    // -------------------------------------------------------------------------

    private Arrive arrive;
    private ObstacleAndWallAvoidance obstacleAvoidance;
    private Separation separation;

    // -------------------------------------------------------------------------
    // CONFIGURACIÓN
    // -------------------------------------------------------------------------

    [SerializeField] private float radioLlegada = 0.3f;
    [SerializeField] private float radioDeteccionObstaculos = 5f;
    [SerializeField] private LayerMask obstacleLayer;

    // -------------------------------------------------------------------------
    // AWAKE / INIT
    // -------------------------------------------------------------------------

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        blendedSteering = GetComponent<BlendedSteering>();
        arrive = GetComponent<Arrive>();
        obstacleAvoidance = GetComponent<ObstacleAndWallAvoidance>();
        separation = GetComponent<Separation>();
    }

    public void Init(Blackboard pizarra, FormationManager formationManager)
    {
        this.pizarra = pizarra;
        this.formationManager = formationManager;
    }

    // -------------------------------------------------------------------------
    // API PÚBLICA — llamada por el GameManager cada frame
    // -------------------------------------------------------------------------

    // El GameManager calcula el diccionario una vez y pasa el objetivo a cada agente
    public void SetObjetivoFormacion(Vector3 objetivo)
    {
        arrive.SetTarget(objetivo);
    }

    // -------------------------------------------------------------------------
    // UPDATE
    // -------------------------------------------------------------------------

    private void Update()
    {
        if (pizarra == null) return;

        DetectarYPublicarObstaculos();
        LeerPizarraYActualizarPesos();
    }

    // -------------------------------------------------------------------------
    // DETECCIÓN DE OBSTÁCULOS
    // -------------------------------------------------------------------------

    private void DetectarYPublicarObstaculos()
    {
        Collider[] collidersDetectados = Physics.OverlapSphere(
            rb.position, radioDeteccionObstaculos, obstacleLayer);

        if (collidersDetectados.Length == 0) return;

        List<Vector3> posiciones = new List<Vector3>();
        foreach (Collider col in collidersDetectados)
            posiciones.Add(col.transform.position);

        // Cuando un agente detecta un obstáculo, lo publica en la pizarra
        // El ObstacleExpert reaccionará en el siguiente Update del Blackboard
        pizarra.SetData(ObstacleExpert.CLAVE_OBSTACULOS, posiciones.ToArray());
    }

    // -------------------------------------------------------------------------
    // LECTURA DE PIZARRA Y AJUSTE DE PESOS
    // -------------------------------------------------------------------------

    private void LeerPizarraYActualizarPesos()
    {
        // --- ESTADO 1: FORMACIÓN ROTA (click del usuario) ---
        BlackboardData formacionRota = pizarra.GetDataByKey("formacion_rota");
        if (formacionRota != null && formacionRota.valor is bool rota && rota)
        {
            BlackboardData destinoData = pizarra.GetDataByKey("destino_comun");
            if (destinoData != null && destinoData.valor is Vector3 destino)
            {
                // En este estado el GameManager no llama a SetObjetivoFormacion,
                // así que establecemos el destino directamente aquí
                arrive.SetTarget(destino);

                // Separation desactivada: los agentes pueden agruparse hacia el destino
                blendedSteering.SetWeight<Arrive>(1f);
                blendedSteering.SetWeight<ObstacleAndWallAvoidance>(0f);
                blendedSteering.SetWeight<Separation>(0f);

                if (Vector3.Distance(rb.position, destino) < radioLlegada)
                    pizarra.SetData(FormationExpert.CLAVE_AGENTES_EN_DESTINO, true);
            }
            return;
        }

        // --- ESTADO 2: EVASIÓN ACTIVA (obstáculo detectado por el raycast este frame) ---
        // Comprobamos directamente el behaviour en lugar de solo leer la pizarra:
        // así el agente reacciona en el mismo frame que detecta el obstáculo,
        // sin esperar al ciclo del árbitro
        if (obstacleAvoidance != null && obstacleAvoidance.EstaEsquivando())
        {
            // El avoidance toma prioridad: peso alto para que su fuerza de desvío
            // supere al Arrive que tira hacia el slot
            // Arrive reducido pero activo para que el agente no olvide su destino
            // Separation activa para no colisionar con otros agentes durante la evasión
            Debug.Log("Modo evadir obstaculo");
            blendedSteering.SetWeight<ObstacleAndWallAvoidance>(1f);
            blendedSteering.SetWeight<Arrive>(0.3f);
            blendedSteering.SetWeight<Separation>(0.5f);
            return;
        }

        // --- ESTADO 3: FORMACIÓN NORMAL (por defecto) ---
        // El objetivo del Arrive (slot de formación) lo fija el GameManager
        // Arrive y Separation equilibrados para evitar choques entre agentes
        blendedSteering.SetWeight<ObstacleAndWallAvoidance>(0f);
        blendedSteering.SetWeight<Arrive>(0.8f);
        blendedSteering.SetWeight<Separation>(0.8f);
    }

    // -------------------------------------------------------------------------
    // HELPERS
    // -------------------------------------------------------------------------

    // Devuelve el Rigidbody para que el GameManager pueda usarlo como clave
    public Rigidbody GetRigidbody() => rb;

    // Comprueba si este agente ha llegado cerca de un destino dado
    public bool HaLlegado(Vector3 destino) =>
        Vector3.Distance(rb.position, destino) < radioLlegada;
}