using UnityEngine;

public class CamaraHub : MonoBehaviour
{
    public enum Modo { Menu, AJuego, Juego, AMenu, AEstanteria, Estanteria }

    public Transform player;
    public PlayerHubMovement playerMovement;
    public GameObject panelMenu;
    public GameObject botonVolver;
    public Transform puntoEstanteria;
    public Transform puntoCamaraLibro;
    public Transform puntoRetorno;

    [Header("Cámara del menú (da vueltas por la sala)")]
    public Vector3 centro = new Vector3(0f, 1.5f, 0f);
    public float radio = 11f;
    public float altura = 5f;
    public float velocidadGiro = 12f;

    [Header("Primera persona")]
    public float sensibilidadMaxima = 6f;   // velocidad de la cámara con la sensibilidad del menú a 10 (100 %)
    public float alturaOjos = 0.7f;      // sobre el centro del jugador (unos 1,7 m del suelo)
    public float limiteVertical = 80f;

    [Header("Movimiento de la cámara al andar")]
    public bool balanceoActivado = true;
    public float amplitudVertical = 0.05f;    // cuánto sube y baja en total en cada paso (metros)
    public float amplitudLateral = 0.03f;     // cuánto se mece a cada lado (metros)
    public float pasosPorSegundo = 2.2f;
    public float inclinacion = 0.45f;         // la cabeza se ladea al apoyar cada pie (grados)
    public float cabeceo = 0.5f;              // la cabeza cae un poco al pisar (grados)
    public float velocidadReferencia = 5f;
    public float suavizado = 22f;             // más alto = movimiento más seco; más bajo = más blando
    public float respiracion = 0.004f;        // movimiento muy pequeño al estar quieto (metros)

    [Header("Transiciones")]
    public float duracionTransicion = 1.2f;
    public float duracionVistaLibro = 0.9f;

    [HideInInspector] public bool escOcupado;

    private Modo modo = Modo.Menu;
    private float angulo;
    private float yaw;
    private float pitch;
    private bool cursorBloqueadoAntes;
    private Renderer[] rendersPlayer;
    private CharacterController cc;
    private float bobTimer;
    private float pesoBob;
    private bool andandoAntes;
    private Vector3 bobPos;
    private float bobRoll;
    private float bobPitch;

    private float t = 1f;
    private float duracionActual = 1f;
    private Vector3 desdePos;
    private Quaternion desdeRot;
    private Transform vista;

    // ---------- Inicio ----------

    void Start()
    {
        rendersPlayer = player.GetComponentsInChildren<Renderer>();
        cc = player.GetComponent<CharacterController>();

        // En primera persona el jugador no se ve nunca
        OcultarJugador();

        yaw = player.eulerAngles.y;
        pitch = 0f;
        vista = puntoEstanteria;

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

    void OcultarJugador()
    {
        foreach (Renderer r in rendersPlayer)
            r.enabled = false;
    }

    void ColocarJugadorEnRetorno()
    {
        if (puntoRetorno == null) return;

        if (cc != null) cc.enabled = false;
        player.SetPositionAndRotation(puntoRetorno.position, puntoRetorno.rotation);
        if (cc != null) cc.enabled = true;

        yaw = player.eulerAngles.y;
        pitch = 0f;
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

    // Al volver de un libro: la cámara empieza arriba, sobre el libro abierto
    void EmpezarEnEstanteria()
    {
        ColocarJugadorEnRetorno();

        modo = Modo.Estanteria;
        escOcupado = true;
        panelMenu.SetActive(false);
        botonVolver.SetActive(false);
        playerMovement.enabled = false;

        vista = puntoCamaraLibro != null ? puntoCamaraLibro : puntoEstanteria;
        t = 1f;
        transform.SetPositionAndRotation(vista.position, vista.rotation);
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
        if (!Input.GetKeyDown(KeyCode.Escape) || escOcupado ||
            MenuOpciones.Ocupado || SalirJuego.Ocupado) return;

        if (modo == Modo.AEstanteria || modo == Modo.Estanteria)
            SalirEstanteria();
        else if (modo == Modo.Juego)
            Volver();
    }

    // El cursor se oculta y se bloquea mientras se juega. Con Alt izquierda se libera.
    bool CursorBloqueado()
    {
        return modo == Modo.Juego && !MenuOpciones.Ocupado && !SalirJuego.Ocupado &&
               !Input.GetKey(KeyCode.LeftAlt);
    }

    void LateUpdate()
    {
        bool bloqueado = CursorBloqueado();
        bool mirar = bloqueado && cursorBloqueadoAntes;
        cursorBloqueadoAntes = bloqueado;

        Cursor.lockState = bloqueado ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloqueado;

        ActualizarBalanceo();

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
                    float sens = sensibilidadMaxima * Ajustes.Sensibilidad / 10f;
                    yaw += Input.GetAxis("Mouse X") * sens;
                    pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * sens,
                        -limiteVertical, limiteVertical);
                }

                // El cuerpo del jugador gira con la cámara, y así W va hacia donde miras
                player.rotation = Quaternion.Euler(0f, yaw, 0f);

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
                if (Avanzar(vista.position, vista.rotation))
                    modo = Modo.Estanteria;
                break;

            case Modo.Estanteria:
                if (t < 1f) Avanzar(vista.position, vista.rotation);
                else transform.SetPositionAndRotation(vista.position, vista.rotation);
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

    // Cámara en primera persona, en los ojos del jugador, con el balanceo al andar
    void PoseJuego(out Vector3 pos, out Quaternion rot)
    {
        Vector3 ojos = player.position + Vector3.up * alturaOjos;

        Quaternion giro = Quaternion.Euler(0f, yaw, 0f);
        Vector3 bob = balanceoActivado ? bobPos : Vector3.zero;
        float roll = balanceoActivado ? bobRoll : 0f;
        float cabeceoActual = balanceoActivado ? bobPitch : 0f;

        pos = ojos + giro * bob;
        rot = Quaternion.Euler(pitch + cabeceoActual, yaw, 0f) * Quaternion.Euler(0f, 0f, roll);
    }

    // El balanceo imita el caminar de una persona:
    //  - la cabeza sube y baja una vez por paso, con el golpe seco al pisar y la subida suave
    //  - se mece de lado a lado una vez por cada dos pasos, y se ladea un poco
    //  - cabecea muy poco al pisar, y respira al estar quieta
    void ActualizarBalanceo()
    {
        bool andando = false;
        float vel = 0f;

        if (modo == Modo.Juego && cc != null && playerMovement.enabled)
        {
            Vector3 v = cc.velocity;
            v.y = 0f;
            vel = v.magnitude;
            andando = cc.isGrounded && vel > 0.5f;
        }

        // Al empezar a andar, el primer paso arranca justo al pisar
        if (andando && !andandoAntes && pesoBob < 0.05f)
            bobTimer = Mathf.Round(bobTimer / Mathf.PI) * Mathf.PI;
        andandoAntes = andando;

        // Aparece rápido al empezar a andar y se apaga más despacio al parar
        pesoBob = Mathf.MoveTowards(pesoBob, andando ? 1f : 0f, Time.deltaTime * (andando ? 7f : 4f));

        // Un paso = media vuelta (π). Más rápido si vas más rápido.
        float ritmo = Mathf.Clamp(vel / Mathf.Max(0.1f, velocidadReferencia), 0.5f, 1.3f);
        if (andando || pesoBob > 0.01f)
        {
            bobTimer += Time.deltaTime * pasosPorSegundo * Mathf.PI * ritmo;
            if (bobTimer > Mathf.PI * 2f) bobTimer -= Mathf.PI * 2f;
        }

        float fuerza = pesoBob * Mathf.Clamp(ritmo, 0.7f, 1.1f);

        float s = Mathf.Sin(bobTimer);
        float paso = Mathf.Abs(s) - 0.637f;   // la cabeza cae al pisar (golpe seco) y sube suave

        float respira = Mathf.Sin(Time.time * 1.6f) * respiracion * (1f - pesoBob);

        Vector3 objetivoPos = new Vector3(
            s * amplitudLateral * fuerza,
            paso * amplitudVertical * fuerza + respira,
            0f);
        float objetivoRoll = s * inclinacion * fuerza;
        float objetivoCabeceo = -paso * cabeceo * fuerza;

        // El suavizado redondea el movimiento para que no sea mecánico
        float k = 1f - Mathf.Exp(-suavizado * Time.deltaTime);
        bobPos = Vector3.Lerp(bobPos, objetivoPos, k);
        bobRoll = Mathf.Lerp(bobRoll, objetivoRoll, k);
        bobPitch = Mathf.Lerp(bobPitch, objetivoCabeceo, k);
    }

    // ---------- Transiciones ----------

    void EmpezarTransicion(Modo nuevo, float duracion)
    {
        modo = nuevo;
        t = 0f;
        duracionActual = duracion;
        desdePos = transform.position;
        desdeRot = transform.rotation;
    }

    // Cambia la cámara de la estantería entre la vista normal y la del libro
    void CambiarVista(Transform nueva, float duracion)
    {
        vista = nueva;
        t = 0f;
        duracionActual = duracion;
        desdePos = transform.position;
        desdeRot = transform.rotation;
    }

    // Avanza el viaje hacia una pose. Devuelve true cuando llega. Termina exactamente
    // en la pose, así que lo que viene después continúa sin ningún salto.
    bool Avanzar(Vector3 destinoPos, Quaternion destinoRot)
    {
        t = Mathf.Min(1f, t + Time.deltaTime / Mathf.Max(0.1f, duracionActual));
        float k = Mathf.SmoothStep(0f, 1f, t);

        transform.SetPositionAndRotation(
            Vector3.Lerp(desdePos, destinoPos, k),
            Quaternion.Slerp(desdeRot, destinoRot, k));

        return t >= 1f;
    }

    // ---------- Acciones (las llaman los botones y otros scripts) ----------

    public void Jugar()
    {
        if (modo != Modo.Menu) return;

        yaw = player.eulerAngles.y;
        pitch = 0f;

        EmpezarTransicion(Modo.AJuego, duracionTransicion);
        panelMenu.SetActive(false);
        botonVolver.SetActive(true);
    }

    public void Volver()
    {
        if (modo != Modo.Juego && modo != Modo.AJuego) return;

        playerMovement.enabled = false;
        botonVolver.SetActive(false);
        EmpezarTransicion(Modo.AMenu, duracionTransicion);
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
        vista = puntoEstanteria;
        EmpezarTransicion(Modo.AEstanteria, duracionTransicion);
    }

    public void SalirEstanteria()
    {
        if (modo != Modo.AEstanteria && modo != Modo.Estanteria) return;

        botonVolver.SetActive(true);
        EmpezarTransicion(Modo.AJuego, duracionTransicion);
    }

    // La cámara va a ver el libro abierto desde arriba
    public void VerLibro()
    {
        if (modo != Modo.Estanteria || puntoCamaraLibro == null) return;
        CambiarVista(puntoCamaraLibro, duracionVistaLibro);
    }

    // La cámara vuelve a su punto normal de la estantería
    public void VerEstanteria()
    {
        if (modo != Modo.Estanteria) return;
        CambiarVista(puntoEstanteria, duracionVistaLibro);
    }

    public void Salir()
    {
        SalirJuego.Preguntar();
    }
}