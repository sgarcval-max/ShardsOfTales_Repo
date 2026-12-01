using UnityEngine;

public class CamaraHub : MonoBehaviour
{
    public enum Modo { Menu, AJuego, Juego, AMenu, AEstanteria, Estanteria }

    public Transform player;
    public PlayerHubMovement playerMovement;
    public GameObject panelMenu;
    public GameObject botonVolver;
    public Transform puntoEstanteria;
    public Transform puntoRetorno;

    [Header("Cámara del menú (da vueltas por la sala)")]
    public Vector3 centro = new Vector3(0f, 1.5f, 0f);
    public float radio = 11f;
    public float altura = 5f;
    public float velocidadGiro = 12f;

    [Header("Cámara en tercera persona (se mueve con el ratón)")]
    public float sensibilidad = 3f;
    public float distancia = 9f;
    public float alturaFoco = 1.6f;
    public float pitchInicial = 30f;
    public float pitchMin = 5f;
    public float pitchMax = 70f;
    public float radioColision = 0.35f;

    [Header("Transiciones")]
    public float duracionTransicion = 1.2f;

    [HideInInspector] public bool escOcupado;

    private Modo modo = Modo.Menu;
    private float angulo;
    private float yaw;
    private float pitch;
    private float distanciaActual;
    private bool cursorBloqueadoAntes;
    private Renderer[] rendersPlayer;

    private float t;
    private Vector3 desdePos;
    private Quaternion desdeRot;

    // ---------- Inicio ----------

    void Start()
    {
        rendersPlayer = player.GetComponentsInChildren<Renderer>();
        pitch = pitchInicial;
        yaw = 0f;
        distanciaActual = distancia;

        if (HistorialEscenas.VieneDeUnNivel)
        {
            if (GameState.libroActual >= 0) EmpezarEnEstanteria();
            else EmpezarEnJuego();
            return;
        }

        playerMovement.enabled = false;
        botonVolver.SetActive(false);
        panelMenu.SetActive(true);

        Vector3 p;
        Quaternion r;
        PoseOrbita(out p, out r);
        transform.SetPositionAndRotation(p, r);
    }

    void ColocarJugadorEnRetorno()
    {
        if (puntoRetorno == null) return;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.SetPositionAndRotation(puntoRetorno.position, puntoRetorno.rotation);
        if (cc != null) cc.enabled = true;
    }

    // Al volver de un nivel sin libro conocido: sin menú, el jugador delante de la estantería
    void EmpezarEnJuego()
    {
        ColocarJugadorEnRetorno();

        modo = Modo.Juego;
        panelMenu.SetActive(false);
        botonVolver.SetActive(true);
        playerMovement.enabled = true;

        Vector3 p;
        Quaternion r;
        PoseJuego(out p, out r);
        transform.SetPositionAndRotation(p, r);
    }

    // Al volver de un libro: la cámara empieza en la vista de la estantería
    void EmpezarEnEstanteria()
    {
        ColocarJugadorEnRetorno();

        modo = Modo.Estanteria;
        escOcupado = true;
        panelMenu.SetActive(false);
        botonVolver.SetActive(false);
        playerMovement.enabled = false;
        MostrarPlayer(false);

        transform.SetPositionAndRotation(puntoEstanteria.position, puntoEstanteria.rotation);
    }

    // Lo llama la estantería cuando el libro ya se ha cerrado
    public void TerminarLlegada()
    {
        escOcupado = false;
        SalirEstanteria();
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ---------- Cada fotograma ----------

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape) || escOcupado || MenuOpciones.Ocupado) return;

        if (modo == Modo.AEstanteria || modo == Modo.Estanteria)
            SalirEstanteria();
        else if (modo == Modo.Juego)
            Volver();
    }

    // El cursor se oculta y se bloquea mientras se juega. Con Alt izquierda se libera.
    bool CursorBloqueado()
    {
        return modo == Modo.Juego && !MenuOpciones.Ocupado && !Input.GetKey(KeyCode.LeftAlt);
    }

    void LateUpdate()
    {
        bool bloqueado = CursorBloqueado();
        bool mirar = bloqueado && cursorBloqueadoAntes;
        cursorBloqueadoAntes = bloqueado;

        Cursor.lockState = bloqueado ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloqueado;

        Vector3 p;
        Quaternion r;

        switch (modo)
        {
            case Modo.Menu:
                angulo += velocidadGiro * Time.deltaTime;
                PoseOrbita(out p, out r);
                transform.SetPositionAndRotation(p, r);
                break;

            case Modo.AJuego:
                PoseJuego(out p, out r);
                if (Avanzar(p, r))
                {
                    modo = Modo.Juego;
                    playerMovement.enabled = true;
                }
                break;

            case Modo.Juego:
                if (mirar)
                {
                    yaw += Input.GetAxis("Mouse X") * sensibilidad;
                    pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * sensibilidad, pitchMin, pitchMax);
                }
                PoseJuego(out p, out r);
                transform.SetPositionAndRotation(p, r);
                break;

            case Modo.AMenu:
                PoseOrbita(out p, out r);
                if (Avanzar(p, r))
                {
                    modo = Modo.Menu;
                    panelMenu.SetActive(true);
                }
                break;

            case Modo.AEstanteria:
                if (Avanzar(puntoEstanteria.position, puntoEstanteria.rotation))
                    modo = Modo.Estanteria;
                break;

            case Modo.Estanteria:
                transform.SetPositionAndRotation(puntoEstanteria.position, puntoEstanteria.rotation);
                break;
        }
    }

    // ---------- Poses de la cámara ----------

    // Cámara que da vueltas por la sala (menú)
    void PoseOrbita(out Vector3 pos, out Quaternion rot)
    {
        float rad = angulo * Mathf.Deg2Rad;
        pos = centro + new Vector3(Mathf.Sin(rad) * radio, altura, Mathf.Cos(rad) * radio);
        rot = Quaternion.LookRotation(centro - pos);
    }

    // Cámara en tercera persona, detrás del jugador y sin atravesar paredes
    void PoseJuego(out Vector3 pos, out Quaternion rot)
    {
        Vector3 foco = player.position + Vector3.up * alturaFoco;
        Quaternion q = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 haciaCamara = q * Vector3.back;

        float d = distancia;
        RaycastHit hit;
        if (Physics.SphereCast(foco, radioColision, haciaCamara, out hit, distancia, ~0,
                QueryTriggerInteraction.Ignore))
        {
            d = Mathf.Max(1.5f, hit.distance);
        }

        // Si hay una pared, la cámara se acerca de golpe; si se despeja, se aleja poco a poco
        if (d < distanciaActual) distanciaActual = d;
        else distanciaActual = Mathf.MoveTowards(distanciaActual, d, 20f * Time.deltaTime);

        pos = foco + haciaCamara * distanciaActual;
        rot = q;
    }

    // ---------- Transiciones ----------

    void EmpezarTransicion(Modo nuevo)
    {
        modo = nuevo;
        t = 0f;
        desdePos = transform.position;
        desdeRot = transform.rotation;
    }

    // Avanza el viaje hacia una pose. Devuelve true cuando llega. Termina exactamente
    // en la pose, así que el modo siguiente continúa sin ningún salto.
    bool Avanzar(Vector3 destinoPos, Quaternion destinoRot)
    {
        t = Mathf.Min(1f, t + Time.deltaTime / Mathf.Max(0.1f, duracionTransicion));
        float k = Mathf.SmoothStep(0f, 1f, t);

        transform.SetPositionAndRotation(
            Vector3.Lerp(desdePos, destinoPos, k),
            Quaternion.Slerp(desdeRot, destinoRot, k));

        return t >= 1f;
    }

    void MostrarPlayer(bool visible)
    {
        foreach (Renderer r in rendersPlayer)
            r.enabled = visible;
    }

    // ---------- Acciones (las llaman los botones y otros scripts) ----------

    public void Jugar()
    {
        if (modo != Modo.Menu) return;

        yaw = 0f;
        pitch = pitchInicial;

        EmpezarTransicion(Modo.AJuego);
        panelMenu.SetActive(false);
        botonVolver.SetActive(true);
    }

    public void Volver()
    {
        if (modo != Modo.Juego && modo != Modo.AJuego) return;

        playerMovement.enabled = false;
        botonVolver.SetActive(false);
        EmpezarTransicion(Modo.AMenu);
    }

    public bool PuedeEntrarEstanteria()
    {
        return modo == Modo.Juego;
    }

    public bool EnVistaEstanteria()
    {
        return modo == Modo.Estanteria;
    }

    public void EntrarEstanteria()
    {
        if (modo != Modo.Juego) return;

        playerMovement.enabled = false;
        botonVolver.SetActive(false);
        MostrarPlayer(false);
        EmpezarTransicion(Modo.AEstanteria);
    }

    public void SalirEstanteria()
    {
        if (modo != Modo.AEstanteria && modo != Modo.Estanteria) return;

        botonVolver.SetActive(true);
        MostrarPlayer(true);
        EmpezarTransicion(Modo.AJuego);
    }

    public void Salir()
    {
        Debug.Log("Salir del juego");
        Application.Quit();
    }
}