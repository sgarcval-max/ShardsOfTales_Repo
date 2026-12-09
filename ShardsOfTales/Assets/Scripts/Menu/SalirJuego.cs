using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using TMPro;
using System.Collections;

public class SalirJuego : MonoBehaviour
{
    static SalirJuego instancia;

    // True mientras se pregunta, mientras se hace el fundido y el mismo fotograma en que se cancela
    public static bool Ocupado
    {
        get
        {
            return instancia != null &&
                   (instancia.confirmando || instancia.saliendo || Time.frameCount == instancia.frameCierre);
        }
    }

    // Pregunta "¿Salir del juego?" y, si se acepta, cierra con fundido a negro
    public static void Preguntar()
    {
        Crear();
        instancia.Mostrar();
    }

    // Cierra con fundido a negro sin preguntar
    public static void Salir()
    {
        Crear();
        instancia.Cerrar();
    }

    static void Crear()
    {
        if (instancia != null) return;
        GameObject go = new GameObject("SalirJuego");
        instancia = go.AddComponent<SalirJuego>();
    }

    const float DuracionFundido = 0.9f;

    RectTransform raizConfirmar;
    GameObject canvasFundido;
    Image fundido;
    Button botonSi;
    Button botonNo;
    GameObject anterior;
    bool confirmando;
    bool saliendo;
    int frameCierre = -10;

    // ---------- Ciclo de vida ----------

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        ConstruirConfirmar();
        ConstruirFundido();
    }

    void Update()
    {
        if (!confirmando) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cancelar();
            return;
        }

        if (EventSystem.current == null) return;

        GameObject sel = EventSystem.current.currentSelectedGameObject;
        if ((sel == null || !sel.activeInHierarchy) && TeclaDeMenu())
            StartCoroutine(Seleccionar(botonNo.gameObject));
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

    void Mostrar()
    {
        if (confirmando || saliendo) return;

        confirmando = true;
        AsegurarEventSystem();
        anterior = EventSystem.current.currentSelectedGameObject;

        raizConfirmar.gameObject.SetActive(true);
        StartCoroutine(Seleccionar(botonNo.gameObject));
    }

    void Cancelar()
    {
        confirmando = false;
        frameCierre = Time.frameCount;
        raizConfirmar.gameObject.SetActive(false);

        if (EventSystem.current != null && anterior != null && anterior.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(anterior);
        }
    }

    void Cerrar()
    {
        if (saliendo) return;

        confirmando = false;
        saliendo = true;
        raizConfirmar.gameObject.SetActive(false);

        Controles.Bloqueado = true;
        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = false;

        StartCoroutine(FundidoYCierre());
    }

    IEnumerator FundidoYCierre()
    {
        canvasFundido.SetActive(true);
        float volumenInicial = AudioListener.volume;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / DuracionFundido;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));

            Color c = ColoresJuego.Fundido;
            c.a = k;
            fundido.color = c;
            AudioListener.volume = volumenInicial * (1f - k);
            yield return null;
        }

        fundido.color = ColoresJuego.Fundido;
        yield return new WaitForSecondsRealtime(0.3f);

        AudioListener.volume = volumenInicial;
        Controles.Bloqueado = false;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    IEnumerator Seleccionar(GameObject objetivo)
    {
        yield return null;
        if (EventSystem.current != null && objetivo != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(objetivo);
        }
    }

    void AsegurarEventSystem()
    {
        if (EventSystem.current != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    // ---------- Construcción ----------

    void ConstruirFundido()
    {
        canvasFundido = new GameObject("Canvas_Fundido",
            typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        canvasFundido.transform.SetParent(transform, false);

        Canvas canvas = canvasFundido.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        fundido = Fondo(canvasFundido.GetComponent<RectTransform>(), "Negro",
            Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0f));
        Estirar(fundido.rectTransform);
        fundido.raycastTarget = true;

        canvasFundido.SetActive(false);
    }

    void ConstruirConfirmar()
    {
        GameObject cgo = new GameObject("Canvas_Salir",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        cgo.transform.SetParent(transform, false);

        Canvas canvas = cgo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 600;

        CanvasScaler cs = cgo.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.matchWidthOrHeight = 0.5f;

        raizConfirmar = cgo.GetComponent<RectTransform>();

        Image oscuro = Fondo(raizConfirmar, "Oscuro", Vector2.zero, Vector2.zero, new Color(0.05f, 0.03f, 0.02f, 0.8f));
        Estirar(oscuro.rectTransform);
        oscuro.raycastTarget = true;

        Image panelImg = Fondo(raizConfirmar, "Panel", Vector2.zero, new Vector2(860f, 640f), EstiloUI.Panel);
        EstiloUI.AplicarPanel(panelImg);
        RectTransform panel = panelImg.rectTransform;

        Texto(panel, "¿SALIR DEL JUEGO?", 70, new Vector2(0f, 215f), new Vector2(800f, 110f),
            TextAlignmentOptions.Center, EstiloUI.Dorado);
        Texto(panel, "Todavía no hay partida guardada: se perderá el avance.", 38,
            new Vector2(0f, 90f), new Vector2(760f, 130f), TextAlignmentOptions.Center, EstiloUI.Crema);

        botonSi = CrearBoton(panel, "SÍ", new Vector2(0f, -60f), new Vector2(460f, 96f), 46, Cerrar);
        botonNo = CrearBoton(panel, "NO", new Vector2(0f, -180f), new Vector2(460f, 96f), 46, Cancelar);

        // Con el teclado solo se puede ir entre estos dos botones
        Navigation nSi = new Navigation();
        nSi.mode = Navigation.Mode.Explicit;
        nSi.selectOnUp = botonNo;
        nSi.selectOnDown = botonNo;
        botonSi.navigation = nSi;

        Navigation nNo = new Navigation();
        nNo.mode = Navigation.Mode.Explicit;
        nNo.selectOnUp = botonSi;
        nNo.selectOnDown = botonSi;
        botonNo.navigation = nNo;

        Texto(panel, "W/S o flechas: moverse   ·   Intro o clic: aceptar   ·   ESC: cancelar", 24,
            new Vector2(0f, -280f), new Vector2(820f, 40f), TextAlignmentOptions.Center,
            new Color(0.8f, 0.75f, 0.6f));

        raizConfirmar.gameObject.SetActive(false);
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
