// GameManager.cs
// VERSION DE DIAGNÓSTICO DE FORMACIONES

using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Agentes")]
    [SerializeField] private List<Rigidbody> agentes;

    [Header("Movimiento de la formación")]
    [SerializeField] private Vector3 direccionFormacion = new Vector3(0f, 0f, 1f);
    [SerializeField] private float velocidadFormacion = 2f;

    [Header("Configuración de patrones")]
    [SerializeField] private float separacionLinea = 2f;
    [SerializeField] private float separacionCunaX = 2f;
    [SerializeField] private float separacionCunaZ = 2f;
    [SerializeField] private float separacionCirculo = 2f;

    [Header("Click")]
    [SerializeField] private float umbraClick = 5f;
    [SerializeField] private float radioLlegadaGrupo = 2f;
    [SerializeField] private Camera camaraEscena;

    private Blackboard pizarra;

    private ClickExpert clickExpert;
    private ObstacleExpert obstacleExpert;
    private FormationExpert formationExpert;

    private FormationManager formationManager;

    private LinePattern linePattern;
    private WedgePattern wedgePattern;
    private CirclePattern circlePattern;

    private int patronActivo = 0;
    private Vector3 anclaFormacion;

    private List<AgentController> agentControllers = new List<AgentController>();

    // -------------------------------------------------------------------------
    // AWAKE
    // -------------------------------------------------------------------------

    private void Awake()
    {
        anclaFormacion = CalcularCentroAgentes();

        pizarra = new Blackboard();

        clickExpert = new ClickExpert();
        obstacleExpert = new ObstacleExpert();
        formationExpert = new FormationExpert();

        pizarra.AddExperto(clickExpert);
        pizarra.AddExperto(obstacleExpert);
        pizarra.AddExperto(formationExpert);

        linePattern = new LinePattern(separacionLinea);
        wedgePattern = new WedgePattern(separacionCunaX, separacionCunaZ);
        circlePattern = new CirclePattern(separacionCirculo);

        formationManager = new FormationManager(linePattern);
        linePattern.SetAnchorPoint(anclaFormacion);

        foreach (Rigidbody agente in agentes)
            formationManager.AddAgent(agente);

        foreach (Rigidbody agente in agentes)
        {
            AgentController controller = agente.GetComponent<AgentController>();
            if (controller != null)
            {
                controller.Init(pizarra, formationManager);
                agentControllers.Add(controller);
            }
        }

        if (camaraEscena == null)
            camaraEscena = Camera.main;
    }

    // -------------------------------------------------------------------------
    // UPDATE
    // -------------------------------------------------------------------------

    private void Update()
    {
        GestionarInputFormacion();
        GestionarClick();

        if (!PizarraFormacionRota())
            MoverAncla();

        // Árbitro de la pizarra: evalúa expertos y ejecuta el de mayor insistencia
        // Pseudocódigo: Action[] Update()
        pizarra.Update();

        DistribuirObjetivosFormacion();
        ComprobarLlegadaAlDestino();
    }

    // -------------------------------------------------------------------------
    // DISTRIBUCIÓN DE OBJETIVOS
    // -------------------------------------------------------------------------

    private void DistribuirObjetivosFormacion()
    {
        // Si la formación está rota, el AgentController gestiona su destino
        // leyendo la pizarra directamente
        if (PizarraFormacionRota()) return;

        if (!formationManager.EsFormacionValida()) return;

        // FormationManager.Update() se llama UNA SOLA VEZ por frame
        // Pseudocódigo: void Update() > por cada slot, localización = transformación + ancla - ajuste
        Dictionary<Rigidbody, Vector3> objetivos = formationManager.Update();

        

        foreach (AgentController controller in agentControllers)
        {
            if (objetivos.TryGetValue(controller.GetRigidbody(), out Vector3 objetivo))
            {
                

                controller.SetObjetivoFormacion(objetivo);
            }
            else
            {
                // LOG F3: El Rigidbody del controller no está en el diccionario
                // Significa que GetRigidbody() devuelve una referencia distinta a la registrada
                if (Time.frameCount % 120 == 0)
                    Debug.LogWarning($"[GameManager] F3 - {controller.name} NO encontrado en diccionario");
            }
        }
    }

    // -------------------------------------------------------------------------
    // INPUT DE TECLADO
    // -------------------------------------------------------------------------

    private void GestionarInputFormacion()
    {
        // Ante la entrada del teclado ('1', '2', '3'), la formación activa cambia
        if (Input.GetKeyDown(KeyCode.Alpha1) && patronActivo != 0)
        {
            patronActivo = 0;
            CambiarPatron(linePattern);
            Debug.Log("[GameManager] Formación: LÍNEA");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && patronActivo != 1)
        {
            patronActivo = 1;
            CambiarPatron(wedgePattern);
            Debug.Log("[GameManager] Formación: CUÑA");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && patronActivo != 2)
        {
            patronActivo = 2;
            CambiarPatron(circlePattern);
            Debug.Log("[GameManager] Formación: CÍRCULO");
        }
    }

    private void CambiarPatron(FormationPattern nuevoPatron)
    {
        nuevoPatron.SetAnchorPoint(anclaFormacion);
        formationManager.SetPatron(nuevoPatron);
    }

    // -------------------------------------------------------------------------
    // CLICK DEL RATÓN
    // -------------------------------------------------------------------------

    private void GestionarClick()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Ray rayo = camaraEscena.ScreenPointToRay(Input.mousePosition);
        Plane plano = new Plane(Vector3.up, Vector3.zero);

        if (!plano.Raycast(rayo, out float distancia)) return;

        Vector3 posicionClick = rayo.GetPoint(distancia);

        // Se evalúa la proximidad de los agentes a la posición seleccionada
        bool hayAgenteCercano = false;
        foreach (Rigidbody agente in agentes)
        {
            // Si algún agente se encuentra dentro del umbral definido
            if (Vector3.Distance(agente.position, posicionClick) <= umbraClick)
            {
                hayAgenteCercano = true;
                break;
            }
        }

        if (!hayAgenteCercano) return;

        // La posición se publica en la pizarra
        pizarra.SetData(ClickExpert.CLAVE_DESTINO, posicionClick);
        Debug.Log($"[GameManager] Click publicado: {posicionClick}");
    }

    // -------------------------------------------------------------------------
    // MOVIMIENTO DEL ANCLA
    // -------------------------------------------------------------------------

    private void MoverAncla()
    {
        // La formación se desplaza en una dirección determinada
        anclaFormacion += direccionFormacion.normalized * velocidadFormacion * Time.deltaTime;
        formationManager.GetPatron().SetAnchorPoint(anclaFormacion);
    }

    // -------------------------------------------------------------------------
    // COMPROBACIÓN DE LLEGADA AL DESTINO COMÚN
    // -------------------------------------------------------------------------

    private void ComprobarLlegadaAlDestino()
    {
        if (!PizarraFormacionRota()) return;

        BlackboardData destinoData = pizarra.GetDataByKey("destino_comun");
        if (destinoData == null || destinoData.valor is not Vector3 destino) return;

        // Usamos el centroide del grupo: la Separation impide que cada agente
        // llegue individualmente al mismo punto exacto
        Vector3 centroide = CalcularCentroAgentes();
        float distanciaCentroide = Vector3.Distance(centroide, destino);

        if (distanciaCentroide < radioLlegadaGrupo)
        {
            // El GameManager limpia la pizarra directamente
            // No delegamos en el FormationExpert porque el ClickExpert siempre
            // gana al árbitro mientras haya un destino en la pizarra,
            // impidiendo que el FormationExpert ejecute Run()
            pizarra.RemoveData(ClickExpert.CLAVE_DESTINO);
            pizarra.RemoveData("formacion_rota");
            pizarra.RemoveData("destino_comun");
            pizarra.RemoveData(FormationExpert.CLAVE_AGENTES_EN_DESTINO);

            // El ancla se actualiza al destino para retomar la formación desde ahí
            anclaFormacion = destino;
            formationManager.GetPatron().SetAnchorPoint(anclaFormacion);
            Debug.Log("[GameManager] Grupo llegado al destino. Retomando formación.");
        }
    }

    // -------------------------------------------------------------------------
    // HELPERS
    // -------------------------------------------------------------------------

    private bool PizarraFormacionRota()
    {
        BlackboardData dato = pizarra.GetDataByKey("formacion_rota");
        return dato != null && dato.valor is bool v && v;
    }

    private Vector3 CalcularCentroAgentes()
    {
        if (agentes == null || agentes.Count == 0)
            return Vector3.zero;

        Vector3 suma = Vector3.zero;
        foreach (Rigidbody agente in agentes)
            suma += agente.position;

        return suma / agentes.Count;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(anclaFormacion, 0.3f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(anclaFormacion, direccionFormacion.normalized * 2f);
    }
}