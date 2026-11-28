using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using TMPro;
using System.Collections;

public class PausaMenu : MonoBehaviour
{
    enum Pagina { Principal, Confirmar }
    enum Destino { Hub, Salir }

    const string EscenaHub = "SCN_Hub_00";
    static readonly string[] escenasSinPausa = { "SCN_Hub_00", "SCN_Intro_00" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Crear()
    {
        GameObject go = new GameObject("PausaMenu");
        DontDestroyOnLoad(go);
        go.AddComponent<PausaMenu>();
    }

    RectTransform raiz;
    RectTransform panel;
    GameObject[] paginas;
    Selectable[] primeros = new Selectable[2];
    TMP_Text pie;
    TMP_Text textoConfirmar;

    Button btnContinuar, btnOpciones, btnHub, btnSalir, btnSi, btnNo;

    Pagina pagina = Pagina.Principal;
    Destino destino = Destino.Hub;
    bool pausado;
    bool cambiandoEscena;

    // ---------- Ciclo de vida ----------

    void Awake()
    {
        Time.timeScale = 1f;
        Controles.Bloqueado = false;
        Construir();
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
        Time.timeScale = 1f;
        Controles.Bloqueado = false;
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        cambiandoEscena = false;
        if (pausado) Reanudar();
    }

    static bool EscenaConPausa()
    {
        string nombre = SceneManager.GetActiveScene().name;
        foreach (string s in escenasSinPausa)
            if (nombre == s) return false;
        return true;
    }

    void Update()
    {
        if (cambiandoEscena || MenuOpciones.Ocupado) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!pausado)
            {
                if (EscenaConPausa()) Pausar();
            }
            else if (pagina == Pagina.Confirmar)
            {
                IrAPagina(Pagina.Principal, destino == Destino.Hub ? btnHub : btnSalir);
            }
            else
            {
                Reanudar();
            }
            return;
        }

        if (pausado && EventSystem.current != null &&
            EventSystem.current.currentSelectedGameObject == null && TeclaDeMenu())
        {
            Seleccionar(primeros[(int)pagina]);
        }
    }

    static bool TeclaDeMenu()
    {
        return Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A) ||
               Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D) ||
               Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
               Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow) ||
               Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
    }

    // ---------- Acciones ----------

    void Pausar()
    {
        pausado = true;
        Controles.Bloqueado = true;
        Time.timeScale = 0f;

        AsegurarEventSystem();
        raiz.gameObject.SetActive(true);
        panel.gameObject.SetActive(true);
        IrAPagina(Pagina.Principal, btnContinuar);
    }

    void Reanudar()
    {
        pausado = false;
        Time.timeScale = 1f;
        raiz.gameObject.SetActive(false);
        StartCoroutine(Desbloquear());
    }

    // Se espera un momento para que la tecla que cierra la pausa no cuente también en el juego
    IEnumerator Desbloquear()
    {
        yield return null;
        yield return null;
        if (!pausado) Controles.Bloqueado = false;
    }

    void AbrirOpciones()
    {
        panel.gameObject.SetActive(false);
        MenuOpciones.Abrir(AlCerrarOpciones);
    }

    void AlCerrarOpciones()
    {
        panel.gameObject.SetActive(true);
        IrAPagina(Pagina.Principal, btnOpciones);
    }

    void PedirConfirmacion(Destino d)
    {
        destino = d;

        if (d == Destino.Hub)
            textoConfirmar.text = "¿Volver al hub?\n<size=30>Se perderá el avance del minijuego en curso.</size>";
        else
            textoConfirmar.text = "¿Salir del juego?\n<size=30>Todavía no hay partida guardada: se perderá el avance.</size>";

        IrAPagina(Pagina.Confirmar, btnNo);
    }

    void Confirmar()
    {
        if (destino == Destino.Hub)
        {
            cambiandoEscena = true;
            Reanudar();
            TransicionPagina.IrA(EscenaHub, false);
        }
        else
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    void AsegurarEventSystem()
    {
        if (EventSystem.current != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    void Seleccionar(Selectable s)
    {
        if (EventSystem.current == null || s == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(s.gameObject);
    }

    void IrAPagina(Pagina p, Selectable seleccionar)
    {
        pagina = p;
        paginas[0].SetActive(p == Pagina.Principal);
        paginas[1].SetActive(p == Pagina.Confirmar);

        pie.text = p == Pagina.Principal
            ? "W/S o flechas: moverse   ·   Intro o clic: aceptar   ·   ESC: continuar"
            : "W/S o flechas: moverse   ·   Intro o clic: aceptar   ·   ESC: cancelar";

        Seleccionar(seleccionar != null ? seleccionar : primeros[(int)p]);
    }

    // ---------- Construcción del menú ----------

    void Construir()
    {
        GameObject cgo = new GameObject("Canvas_Pausa",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        cgo.transform.SetParent(transform, false);

        Canvas canvas = cgo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 400;

        CanvasScaler cs = cgo.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.matchWidthOrHeight = 0.5f;

        raiz = cgo.GetComponent<RectTransform>();

        Image oscuro = Fondo(raiz, "Oscuro", Vector2.zero, Vector2.zero, new Color(0.05f, 0.03f, 0.02f, 0.75f));
        Estirar(oscuro.rectTransform);
        oscuro.raycastTarget = true;

        Image panelImg = Fondo(raiz, "Panel", Vector2.zero, new Vector2(760f, 760f), EstiloUI.Panel);
        EstiloUI.AplicarPanel(panelImg);
        panel = panelImg.rectTransform;

        Texto(panel, "PAUSA", 80, new Vector2(0f, 290f), new Vector2(700f, 110f),
            TextAlignmentOptions.Center, EstiloUI.Dorado);
        pie = Texto(panel, "", 24, new Vector2(0f, -345f), new Vector2(720f, 40f),
            TextAlignmentOptions.Center, new Color(0.8f, 0.75f, 0.6f));

        paginas = new GameObject[2];
        RectTransform p0 = Hijo("Pagina_Principal", panel);
        RectTransform p1 = Hijo("Pagina_Confirmar", panel);
        Estirar(p0);
        Estirar(p1);
        paginas[0] = p0.gameObject;
        paginas[1] = p1.gameObject;

        // Página principal
        btnContinuar = CrearBoton(p0, "CONTINUAR", new Vector2(0f, 140f), new Vector2(600f, 96f), 44, Reanudar);
        btnOpciones = CrearBoton(p0, "OPCIONES", new Vector2(0f, 20f), new Vector2(600f, 96f), 44, AbrirOpciones);
        btnHub = CrearBoton(p0, "VOLVER AL HUB", new Vector2(0f, -100f), new Vector2(600f, 96f), 44,
            () => PedirConfirmacion(Destino.Hub));
        btnSalir = CrearBoton(p0, "SALIR DEL JUEGO", new Vector2(0f, -220f), new Vector2(600f, 96f), 44,
            () => PedirConfirmacion(Destino.Salir));

        EstiloUI.NavVertical(btnContinuar);
        EstiloUI.NavVertical(btnOpciones);
        EstiloUI.NavVertical(btnHub);
        EstiloUI.NavVertical(btnSalir);
        primeros[0] = btnContinuar;

        // Página de confirmación
        textoConfirmar = Texto(p1, "", 52, new Vector2(0f, 110f), new Vector2(700f, 220f),
            TextAlignmentOptions.Center, EstiloUI.Crema);

        btnSi = CrearBoton(p1, "SÍ", new Vector2(0f, -70f), new Vector2(420f, 96f), 44, Confirmar);
        btnNo = CrearBoton(p1, "NO", new Vector2(0f, -190f), new Vector2(420f, 96f), 44,
            () => IrAPagina(Pagina.Principal, destino == Destino.Hub ? btnHub : btnSalir));

        EstiloUI.NavVertical(btnSi);
        EstiloUI.NavVertical(btnNo);
        primeros[1] = btnNo;

        raiz.gameObject.SetActive(false);
    }

    static void Fijar(RectTransform rt, Vector2 pos, Vector2 tam)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
    }

    static void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    RectTransform Hijo(string nombre, RectTransform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(padre, false);
        return rt;
    }

    Image Fondo(RectTransform padre, string nombre, Vector2 pos, Vector2 tam, Color color)
    {
        RectTransform rt = Hijo(nombre, padre);
        Fijar(rt, pos, tam);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    TMP_Text Texto(RectTransform padre, string texto, int tamano, Vector2 pos, Vector2 tam,
        TextAlignmentOptions alineacion, Color color)
    {
        RectTransform rt = Hijo("Texto", padre);
        Fijar(rt, pos, tam);

        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        if (EstiloUI.Fuente != null) t.font = EstiloUI.Fuente;
        t.fontSize = tamano;
        t.alignment = alineacion;
        t.color = color;
        t.raycastTarget = false;
        return t;
    }

    Button CrearBoton(RectTransform padre, string texto, Vector2 pos, Vector2 tam, int tamanoTexto, UnityAction accion)
    {
        RectTransform rt = Hijo("Boton", padre);
        Fijar(rt, pos, tam);

        Image img = rt.gameObject.AddComponent<Image>();
        img.color = Color.white;

        Button b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.colors = EstiloUI.ColoresBoton();
        EstiloUI.AplicarBoton(b, img);
        if (accion != null) b.onClick.AddListener(accion);

        rt.gameObject.AddComponent<SeleccionarAlHover>();

        TMP_Text t = Texto(rt, texto, tamanoTexto, Vector2.zero, tam, TextAlignmentOptions.Center, EstiloUI.Crema);
        Estirar(t.rectTransform);
        return b;
    }
}
