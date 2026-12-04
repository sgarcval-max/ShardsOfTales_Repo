using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using TMPro;
using System.Collections;
using System.Collections.Generic;

// Al pasar el ratón por encima, el elemento queda seleccionado (como con el teclado)
public class SeleccionarAlHover : MonoBehaviour, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData e)
    {
        if (EventSystem.current != null && !EventSystem.current.alreadySelecting)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }
}

// Ilumina el fondo de una fila mientras su elemento está seleccionado
public class FilaResaltada : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    public Image fondo;
    public Color normal = new Color(0f, 0f, 0f, 0f);
    public Color resaltado = new Color(1f, 0.8f, 0.3f, 0.18f);

    public void OnSelect(BaseEventData e)
    {
        if (fondo != null) fondo.color = resaltado;
    }

    public void OnDeselect(BaseEventData e)
    {
        if (fondo != null) fondo.color = normal;
    }

    void OnDisable()
    {
        if (fondo != null) fondo.color = normal;
    }
}

// Permite cambiar el valor de una opción con izquierda y derecha
public class SelectorFila : MonoBehaviour, IMoveHandler
{
    public System.Action<int> alCambiar;

    public void OnMove(AxisEventData e)
    {
        if (e.moveDir == MoveDirection.Left)
        {
            if (alCambiar != null) alCambiar(-1);
            e.Use();
        }
        else if (e.moveDir == MoveDirection.Right)
        {
            if (alCambiar != null) alCambiar(1);
            e.Use();
        }
    }
}

public class MenuOpciones : MonoBehaviour
{
    enum Pagina { Principal, Sonido, Controles, Graficos, Juego }

    const int NumPaginas = 5;

    public static MenuOpciones Instancia;
    static int frameCierre = -10;

    // True mientras el menú está abierto (y el mismo frame en que se cierra)
    public static bool Ocupado
    {
        get { return Instancia != null && (Instancia.abierto || Time.frameCount == frameCierre); }
    }

    public static void Abrir(System.Action alCerrar)
    {
        if (Instancia == null)
        {
            GameObject go = new GameObject("MenuOpciones");
            go.AddComponent<MenuOpciones>();
        }
        Instancia.Mostrar(alCerrar);
    }

    static readonly string[] titulos = { "OPCIONES", "SONIDO", "CONTROLES", "GRÁFICOS", "JUEGO" };

    static readonly string[] pies =
    {
        "W/S o flechas: moverse   ·   Intro o clic: entrar   ·   ESC: cerrar",
        "W/S o flechas: elegir   ·   A/D o flechas izq./der.: cambiar volumen   ·   ESC: atrás",
        "Elige una casilla con Intro o clic y pulsa la tecla nueva   ·   Retroceso: quitar   ·   ESC: atrás",
        "W/S o flechas: elegir   ·   A/D o flechas izq./der.: cambiar   ·   Intro: siguiente valor   ·   ESC: atrás",
        "W/S o flechas: elegir   ·   A/D o flechas izq./der.: cambiar el valor   ·   ESC: atrás"
    };

    RectTransform raiz;
    GameObject[] paginas;
    Selectable[] primeros = new Selectable[NumPaginas];
    TMP_Text titulo;
    TMP_Text pie;
    TMP_Text mensaje;

    Button btnSonido, btnControles, btnGraficos, btnJuego, btnIdioma;
    Slider[] sliders = new Slider[3];
    TMP_Text[] textosVol = new TMP_Text[3];
    Slider sliderSensibilidad;
    TMP_Text textoSensibilidad;
    Button[,] botonesControl;
    List<System.Action> refrescosGraficos = new List<System.Action>();
    List<KeyCode> teclasValidas = new List<KeyCode>();

    Pagina pagina = Pagina.Principal;
    bool abierto;
    System.Action alCerrar;

    bool escuchando;
    Accion accionEsc;
    bool altEsc;
    int frameEscucha;

    // ---------- Ciclo de vida ----------

    void Awake()
    {
        Instancia = this;
        DontDestroyOnLoad(gameObject);

        foreach (KeyCode k in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (k == KeyCode.None || k == KeyCode.Escape) continue;
            if (k >= KeyCode.Mouse0) continue;
            if (!teclasValidas.Contains(k)) teclasValidas.Add(k);
        }

        botonesControl = new Button[System.Enum.GetValues(typeof(Accion)).Length, 2];
        Construir();
    }

    void OnDestroy()
    {
        Idioma.AlCambiar -= RefrescarBotonIdioma;
        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = true;
    }

    void Mostrar(System.Action alCerrarCallback)
    {
        alCerrar = alCerrarCallback;
        abierto = true;
        escuchando = false;
        raiz.gameObject.SetActive(true);
        AsegurarEventSystem();
        IrAPagina(Pagina.Principal, btnSonido);
    }

    void Cerrar()
    {
        abierto = false;
        frameCierre = Time.frameCount;
        raiz.gameObject.SetActive(false);

        System.Action cb = alCerrar;
        alCerrar = null;
        if (cb != null) cb();
    }

    void Atras()
    {
        switch (pagina)
        {
            case Pagina.Principal: Cerrar(); break;
            case Pagina.Sonido: IrAPagina(Pagina.Principal, btnSonido); break;
            case Pagina.Controles: IrAPagina(Pagina.Principal, btnControles); break;
            case Pagina.Graficos: IrAPagina(Pagina.Principal, btnGraficos); break;
            default: IrAPagina(Pagina.Principal, btnJuego); break;
        }
    }

    void Update()
    {
        if (!abierto) return;

        if (escuchando)
        {
            Escuchar();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Atras();
            return;
        }

        if (EventSystem.current != null &&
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

        for (int i = 0; i < paginas.Length; i++)
            paginas[i].SetActive(i == (int)p);

        titulo.text = titulos[(int)p];
        pie.text = pies[(int)p];
        mensaje.text = "";

        if (p == Pagina.Sonido) RefrescarSonido();
        if (p == Pagina.Controles) RefrescarControles();
        if (p == Pagina.Graficos) RefrescarGraficos();
        if (p == Pagina.Juego) RefrescarJuego();

        Seleccionar(seleccionar != null ? seleccionar : primeros[(int)p]);
    }

    // ---------- Construcción del menú ----------

    void Construir()
    {
        GameObject cgo = new GameObject("Canvas_Opciones",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        cgo.transform.SetParent(transform, false);

        Canvas canvas = cgo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        CanvasScaler cs = cgo.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.matchWidthOrHeight = 0.5f;

        raiz = cgo.GetComponent<RectTransform>();

        Image oscuro = Fondo(raiz, "Oscuro", Vector2.zero, Vector2.zero, new Color(0.05f, 0.03f, 0.02f, 0.88f));
        Estirar(oscuro.rectTransform);
        oscuro.raycastTarget = true;

        Image panelImg = Fondo(raiz, "Panel", Vector2.zero, new Vector2(1500f, 860f), EstiloUI.Panel);
        EstiloUI.AplicarPanel(panelImg);
        RectTransform panel = panelImg.rectTransform;

        titulo = Texto(panel, "OPCIONES", 70, new Vector2(0f, 375f), new Vector2(1200f, 100f),
            TextAlignmentOptions.Center, EstiloUI.Dorado);
        pie = Texto(panel, "", 24, new Vector2(0f, -405f), new Vector2(1400f, 40f),
            TextAlignmentOptions.Center, new Color(0.8f, 0.75f, 0.6f));

        paginas = new GameObject[NumPaginas];
        RectTransform[] ps = new RectTransform[NumPaginas];
        for (int i = 0; i < NumPaginas; i++)
        {
            ps[i] = Hijo("Pagina_" + i, panel);
            Estirar(ps[i]);
            paginas[i] = ps[i].gameObject;
        }

        ConstruirPrincipal(ps[0]);
        ConstruirSonido(ps[1]);
        ConstruirControles(ps[2]);
        ConstruirGraficos(ps[3]);
        ConstruirJuego(ps[4]);

        raiz.gameObject.SetActive(false);
    }

    void ConstruirPrincipal(RectTransform p)
    {
        btnSonido = CrearBoton(p, "SONIDO", new Vector2(0f, 190f), new Vector2(620f, 100f), 46,
            () => IrAPagina(Pagina.Sonido, primeros[(int)Pagina.Sonido]));
        btnControles = CrearBoton(p, "CONTROLES", new Vector2(0f, 70f), new Vector2(620f, 100f), 46,
            () => IrAPagina(Pagina.Controles, primeros[(int)Pagina.Controles]));
        btnGraficos = CrearBoton(p, "GRÁFICOS", new Vector2(0f, -50f), new Vector2(620f, 100f), 46,
            () => IrAPagina(Pagina.Graficos, primeros[(int)Pagina.Graficos]));
        btnJuego = CrearBoton(p, "JUEGO", new Vector2(0f, -170f), new Vector2(620f, 100f), 46,
            () => IrAPagina(Pagina.Juego, primeros[(int)Pagina.Juego]));

        EstiloUI.NavVertical(btnSonido);
        EstiloUI.NavVertical(btnControles);
        EstiloUI.NavVertical(btnGraficos);
        EstiloUI.NavVertical(btnJuego);

        btnIdioma = CrearBoton(p, TextoIdioma(), new Vector2(0f, -290f), new Vector2(620f, 100f), 42,
            () => Idioma.Alternar());
        EstiloUI.NavVertical(btnIdioma);

        SelectorFila selIdioma = btnIdioma.gameObject.AddComponent<SelectorFila>();
        selIdioma.alCambiar = d => Idioma.Alternar();

        Idioma.AlCambiar += RefrescarBotonIdioma;

        primeros[(int)Pagina.Principal] = btnSonido;
    }

    static string TextoIdioma()
    {
        return Idioma.EsIngles ? "LANGUAGE: ENGLISH" : "IDIOMA: ESPAÑOL";
    }

    void RefrescarBotonIdioma()
    {
        if (btnIdioma == null) return;

        TMP_Text t = btnIdioma.GetComponentInChildren<TMP_Text>();
        if (t != null) t.text = TextoIdioma();
    }

    // Una fila con nombre, slider y número (de 0 a 10)
    Slider CrearFilaSlider(RectTransform p, string nombre, int tamanoEtiqueta, float y, out TMP_Text valor)
    {
        Image filaFondo = Fondo(p, "FilaFondo", new Vector2(0f, y), new Vector2(1300f, 120f), new Color(0f, 0f, 0f, 0f));
        Texto(p, nombre, tamanoEtiqueta, new Vector2(-500f, y), new Vector2(300f, 80f),
            TextAlignmentOptions.Left, EstiloUI.Crema);

        Slider s = CrearSlider(p, new Vector2(60f, y), new Vector2(700f, 44f));
        valor = Texto(p, "8", 54, new Vector2(510f, y), new Vector2(120f, 80f),
            TextAlignmentOptions.Center, EstiloUI.Dorado);

        FilaResaltada fr = s.gameObject.AddComponent<FilaResaltada>();
        fr.fondo = filaFondo;

        return s;
    }

    void ConstruirSonido(RectTransform p)
    {
        string[] nombres = { "GENERAL", "MÚSICA", "EFECTOS" };

        for (int i = 0; i < 3; i++)
        {
            int canal = i;
            TMP_Text valor;
            Slider s = CrearFilaSlider(p, nombres[i], 46, 130f - i * 150f, out valor);
            s.onValueChanged.AddListener(v => CambioVolumen(canal, Mathf.RoundToInt(v)));

            sliders[i] = s;
            textosVol[i] = valor;
        }

        Button reset = CrearBoton(p, "RESTABLECER", new Vector2(0f, -320f), new Vector2(560f, 80f), 34, () =>
        {
            Ajustes.RestaurarSonido();
            RefrescarSonido();
        });
        EstiloUI.NavVertical(reset);

        primeros[(int)Pagina.Sonido] = sliders[0];
    }

    void CambioVolumen(int canal, int valor)
    {
        Ajustes.SetVolumen(canal, valor);
        textosVol[canal].text = valor.ToString();
        GestorAudio.PitidoPrueba(canal);
    }

    void RefrescarSonido()
    {
        for (int i = 0; i < 3; i++)
        {
            int v = Ajustes.GetVolumen(i);
            sliders[i].SetValueWithoutNotify(v);
            textosVol[i].text = v.ToString();
        }
    }

    void ConstruirJuego(RectTransform p)
    {
        sliderSensibilidad = CrearFilaSlider(p, "SENSIBILIDAD", 38, 130f, out textoSensibilidad);
        sliderSensibilidad.minValue = 1f;
        sliderSensibilidad.onValueChanged.AddListener(v => CambioSensibilidad(Mathf.RoundToInt(v)));

        Button reset = CrearBoton(p, "RESTABLECER", new Vector2(0f, -320f), new Vector2(560f, 80f), 34, () =>
        {
            Ajustes.RestaurarSensibilidad();
            RefrescarJuego();
        });
        EstiloUI.NavVertical(reset);

        primeros[(int)Pagina.Juego] = sliderSensibilidad;
    }

    void CambioSensibilidad(int valor)
    {
        Ajustes.SetSensibilidad(valor);
        textoSensibilidad.text = valor.ToString();
    }

    void RefrescarJuego()
    {
        int v = Ajustes.Sensibilidad;
        sliderSensibilidad.SetValueWithoutNotify(v);
        textoSensibilidad.text = v.ToString();
    }

    void ConstruirControles(RectTransform p)
    {
        float izq = -740f;
        float der = 40f;

        Texto(p, "MOVIMIENTO Y ACCIONES", 32, new Vector2(izq + 345f, 275f), new Vector2(700f, 60f),
            TextAlignmentOptions.Center, EstiloUI.Dorado);
        Texto(p, "FLAUTA", 32, new Vector2(der + 345f, 275f), new Vector2(700f, 60f),
            TextAlignmentOptions.Center, EstiloUI.Dorado);

        Accion[] izquierda =
        {
            Accion.Izquierda, Accion.Derecha, Accion.Arriba,
            Accion.Abajo, Accion.Saltar, Accion.Interactuar
        };

        for (int i = 0; i < izquierda.Length; i++)
            CrearFilaControl(p, izquierda[i], izq, 200f - i * 80f);

        for (int i = 0; i < 7; i++)
            CrearFilaControl(p, (Accion)((int)Accion.Nota1 + i), der, 200f - i * 80f);

        CrearBoton(p, "RESTABLECER", new Vector2(izq + 280f, -320f), new Vector2(560f, 80f), 34, () =>
        {
            Controles.RestaurarPorDefecto();
            RefrescarControles();
            mensaje.text = "Controles restablecidos.";
        });

        mensaje = Texto(p, "", 24, new Vector2(der + 345f, -355f), new Vector2(700f, 60f),
            TextAlignmentOptions.Center, EstiloUI.Dorado);

        primeros[(int)Pagina.Controles] = botonesControl[(int)Accion.Izquierda, 0];
    }

    void CrearFilaControl(RectTransform p, Accion a, float colX, float y)
    {
        Texto(p, Controles.NombreAccion(a), 32, new Vector2(colX + 125f, y), new Vector2(250f, 70f),
            TextAlignmentOptions.Left, EstiloUI.Crema);

        botonesControl[(int)a, 0] = CrearBoton(p, "", new Vector2(colX + 365f, y), new Vector2(200f, 66f), 26,
            () => EmpezarEscucha(a, false));
        botonesControl[(int)a, 1] = CrearBoton(p, "", new Vector2(colX + 585f, y), new Vector2(200f, 66f), 26,
            () => EmpezarEscucha(a, true));
    }

    void RefrescarControles()
    {
        int n = System.Enum.GetValues(typeof(Accion)).Length;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                TMP_Text t = botonesControl[i, j].GetComponentInChildren<TMP_Text>();
                t.text = Controles.NombreTecla(Controles.Obtener((Accion)i, j == 1));
            }
        }
    }

    void ConstruirGraficos(RectTransform p)
    {
        Button primero = CrearSelector(p, "Pantalla completa", 180f,
            () => Ajustes.PantallaCompleta ? "Sí" : "No",
            d => Ajustes.SetPantallaCompleta(!Ajustes.PantallaCompleta));

        CrearSelector(p, "Resolución", 80f, Ajustes.TextoResolucion, d => Ajustes.CambiarResolucion(d));
        CrearSelector(p, "Calidad gráfica", -20f, Ajustes.TextoCalidad, d => Ajustes.CambiarCalidad(d));
        CrearSelector(p, "Sincronización vertical", -120f,
            () => Ajustes.VSync ? "Activada" : "Desactivada",
            d => Ajustes.SetVSync(!Ajustes.VSync));
        CrearSelector(p, "Límite de FPS", -220f, Ajustes.TextoFps, d => Ajustes.CambiarFps(d));

        Button reset = CrearBoton(p, "RESTABLECER", new Vector2(0f, -320f), new Vector2(560f, 80f), 34, () =>
        {
            Ajustes.RestaurarGraficos();
            RefrescarGraficos();
        });
        EstiloUI.NavVertical(reset);

        primeros[(int)Pagina.Graficos] = primero;
    }

    Button CrearSelector(RectTransform p, string etiqueta, float y,
        System.Func<string> valor, System.Action<int> cambiar)
    {
        Texto(p, etiqueta, 40, new Vector2(-330f, y), new Vector2(620f, 80f),
            TextAlignmentOptions.Left, EstiloUI.Crema);

        Button b = CrearBoton(p, "", new Vector2(330f, y), new Vector2(640f, 84f), 38, null);
        EstiloUI.NavVertical(b);
        TMP_Text t = b.GetComponentInChildren<TMP_Text>();

        b.onClick.AddListener(() =>
        {
            cambiar(1);
            t.text = Formato(valor());
        });

        SelectorFila sel = b.gameObject.AddComponent<SelectorFila>();
        sel.alCambiar = d =>
        {
            cambiar(d);
            t.text = Formato(valor());
        };

        refrescosGraficos.Add(() => t.text = Formato(valor()));
        t.text = Formato(valor());
        return b;
    }

    static string Formato(string v)
    {
        return "«   " + v + "   »";
    }

    void RefrescarGraficos()
    {
        foreach (System.Action a in refrescosGraficos) a();
    }

    // ---------- Cambiar una tecla ----------

    void EmpezarEscucha(Accion a, bool alt)
    {
        if (escuchando) RefrescarControles();

        escuchando = true;
        accionEsc = a;
        altEsc = alt;
        frameEscucha = Time.frameCount;

        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = false;

        botonesControl[(int)a, alt ? 1 : 0].GetComponentInChildren<TMP_Text>().text = "Pulsa una tecla...";
        mensaje.text = "";
    }

    void Escuchar()
    {
        if (Time.frameCount == frameEscucha) return;

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(0))
        {
            TerminarEscucha();
            return;
        }

        foreach (KeyCode k in teclasValidas)
        {
            if (!Input.GetKeyDown(k)) continue;

            KeyCode nueva = (k == KeyCode.Backspace) ? KeyCode.None : k;
            string quitada = Controles.Asignar(accionEsc, altEsc, nueva);

            TerminarEscucha();
            MensajeControles(quitada);
            return;
        }
    }

    void TerminarEscucha()
    {
        escuchando = false;
        RefrescarControles();
        StartCoroutine(RehabilitarNavegacion());
    }

    IEnumerator RehabilitarNavegacion()
    {
        yield return null;

        float espera = 0f;
        while (Input.anyKey && espera < 1f)
        {
            espera += Time.unscaledDeltaTime;
            yield return null;
        }

        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = true;
    }

    void MensajeControles(string quitada)
    {
        mensaje.text = quitada != null
            ? "Esa tecla ya se usaba en \"" + quitada + "\". Se la hemos quitado."
            : "";

        int n = System.Enum.GetValues(typeof(Accion)).Length;
        for (int i = 0; i < n; i++)
        {
            if (Controles.SinTecla((Accion)i))
            {
                mensaje.text = "Atención: \"" + Controles.NombreAccion((Accion)i) + "\" se ha quedado sin tecla.";
                break;
            }
        }
    }

    // ---------- Piezas de interfaz ----------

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

    Slider CrearSlider(RectTransform padre, Vector2 pos, Vector2 tam)
    {
        GameObject go = DefaultControls.CreateSlider(new DefaultControls.Resources());
        go.name = "Slider";

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(padre, false);
        Fijar(rt, pos, tam);

        Slider s = go.GetComponent<Slider>();
        s.minValue = 0f;
        s.maxValue = 10f;
        s.wholeNumbers = true;

        rt.Find("Background").GetComponent<Image>().color = new Color(0.1f, 0.07f, 0.05f);
        rt.Find("Fill Area/Fill").GetComponent<Image>().color = EstiloUI.Dorado;

        Image mango = rt.Find("Handle Slide Area/Handle").GetComponent<Image>();
        mango.color = Color.white;
        mango.rectTransform.sizeDelta = new Vector2(28f, 0f);
        EstiloUI.AplicarSlider(
            rt.Find("Background").GetComponent<Image>(),
            rt.Find("Fill Area/Fill").GetComponent<Image>(),
            mango);

        ColorBlock c = ColorBlock.defaultColorBlock;
        c.normalColor = new Color(0.95f, 0.9f, 0.75f);
        c.highlightedColor = new Color(1f, 0.95f, 0.8f);
        c.selectedColor = new Color(1f, 0.75f, 0.2f);
        c.pressedColor = new Color(1f, 0.65f, 0.1f);
        c.colorMultiplier = 1f;
        c.fadeDuration = 0.08f;
        s.colors = c;

        EstiloUI.NavVertical(s);
        go.AddComponent<SeleccionarAlHover>();
        return s;
    }
}