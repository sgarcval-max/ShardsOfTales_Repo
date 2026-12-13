using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class MinijuegoRosa : MonoBehaviour
{
    [System.Serializable]
    public class FaseRosa
    {
        public string nombre = "Normal";
        public int totalMoscas = 10;              // moscas que hay que derrotar para pasar la fase
        public int maxActivas = 4;                // máximo de moscas a la vez en pantalla
        public float velocidadInicial = 170f;
        public float incrementoVelocidad = 15f;   // lo que aumenta la velocidad con cada mosca derrotada
        public float intervaloInicial = 2.2f;     // segundos entre una mosca y la siguiente
        public float intervaloMinimo = 0.9f;
        public float reduccionIntervalo = 0.12f;

        [Range(0f, 1f)]
        public float probabilidadRafaga = 0.15f;  // probabilidad de que salgan varias a la vez
        public int tamanoRafaga = 2;              // cuántas salen a la vez, como máximo, en una ráfaga
    }

    public GameObject panel;
    public TMP_Text textoInfo;
    public TMP_Text textoMensaje;
    public MonoBehaviour player;

    public int toquesMaximos = 4;
    public string teclasPosibles = "ASDFQWERZXCV";
    public bool reintentarAlPerder = true;
    public string escenaFinal = "SCN_Hub_00";

    [Header("La rosa del decorado")]
    public GameObject[] spritesRosa;                  // los 4 dibujos de la rosa, de sana a marchita
    public PreparacionDuelo preparacion;              // la secuencia de antes del minijuego (la cámara)
    public Color colorFondoPanel = new Color(0f, 0f, 0f, 0.3f);   // el velo del panel, para que se vea la sala
    public float proporcionRadio = 0.8f;              // hasta dónde llegan las moscas dentro del dibujo (1 = el borde)

    [Header("Fases")]
    public int faseInicial = 0;                   // para probar: 0 fácil, 1 normal, 2 difícil
    public bool reintentarDesdeLaFase1 = false;   // si pierdes: ¿vuelves a la fase 1 o repites la fase actual?

    public FaseRosa[] fases =
    {
        new FaseRosa
        {
            nombre = "Fácil",
            totalMoscas = 6,
            maxActivas = 2,
            velocidadInicial = 130f,
            incrementoVelocidad = 8f,
            intervaloInicial = 2.8f,
            intervaloMinimo = 1.6f,
            reduccionIntervalo = 0.1f,
            probabilidadRafaga = 0f,
            tamanoRafaga = 1
        },
        new FaseRosa
        {
            nombre = "Normal",
            totalMoscas = 10,
            maxActivas = 4,
            velocidadInicial = 170f,
            incrementoVelocidad = 15f,
            intervaloInicial = 2.2f,
            intervaloMinimo = 0.9f,
            reduccionIntervalo = 0.12f,
            probabilidadRafaga = 0.15f,
            tamanoRafaga = 2
        },
        new FaseRosa
        {
            nombre = "Difícil",
            totalMoscas = 15,
            maxActivas = 6,
            velocidadInicial = 200f,
            incrementoVelocidad = 12f,
            intervaloInicial = 1.8f,
            intervaloMinimo = 0.8f,
            reduccionIntervalo = 0.12f,
            probabilidadRafaga = 0.35f,
            tamanoRafaga = 3
        }
    };

    // Solo se usan si no hay rosa del decorado (la rosa de círculos de antes)
    public Vector2 centroRosa = new Vector2(0f, 40f);
    public float radioRosa = 80f;

    class Mosca
    {
        public RectTransform rt;
        public RectTransform alaIzq;
        public RectTransform alaDer;
        public char tecla;
        public float fase;
        public bool muriendo;
    }

    static readonly Color RojoFlor = new Color(0.9f, 0.15f, 0.3f);
    static readonly Color RojoCentro = new Color(0.65f, 0.08f, 0.22f);
    static readonly Color FlorMarchita = new Color(0.32f, 0.2f, 0.22f);
    static readonly Color CentroMarchito = new Color(0.22f, 0.13f, 0.15f);

    private RectTransform contenedor;
    private Sprite circulo;
    private Image flor;
    private Image florCentro;
    private List<Mosca> moscas = new List<Mosca>();

    private int faseActual;
    private bool activo;
    private bool preparando;
    private bool jugando;
    private bool victoria;
    private int derrotadas;
    private int toques;
    private float intervalo;
    private float tiempoSpawn;

    private bool usaRosaDelDecorado;
    private Vector2 objetivo;        // dónde está la rosa dentro del panel
    private float radioActual;       // lo grande que se ve

    FaseRosa Fase
    {
        get { return fases[Mathf.Clamp(faseActual, 0, fases.Length - 1)]; }
    }

    Vector2 PuntoRosa
    {
        get { return usaRosaDelDecorado ? objetivo : centroRosa + new Vector2(0f, 70f); }
    }

    float RadioRosa
    {
        get { return usaRosaDelDecorado ? radioActual : radioRosa; }
    }

    void Start()
    {
        if (fases == null || fases.Length == 0) fases = new FaseRosa[] { new FaseRosa() };

        contenedor = panel.GetComponent<RectTransform>();
        circulo = CrearCirculo(128);

        usaRosaDelDecorado = HayRosaDelDecorado();

        if (usaRosaDelDecorado)
        {
            // El panel pasa a ser un velo, para que se vea la rosa de la sala
            Image fondo = panel.GetComponent<Image>();
            if (fondo != null) fondo.color = colorFondoPanel;
        }
        else
        {
            DibujarRosa();
        }

        textoInfo.transform.SetAsLastSibling();
        textoMensaje.transform.SetAsLastSibling();
        textoMensaje.gameObject.SetActive(false);

        panel.SetActive(false);
    }

    bool HayRosaDelDecorado()
    {
        if (spritesRosa == null || spritesRosa.Length == 0) return false;

        foreach (GameObject g in spritesRosa)
            if (g == null) return false;

        return true;
    }

    // ---------- La rosa del decorado ----------

    // Enseña solo el dibujo que toca según los toques recibidos
    void MostrarRosa()
    {
        int estado = Mathf.Clamp(toques, 0, spritesRosa.Length - 1);

        for (int i = 0; i < spritesRosa.Length; i++)
            spritesRosa[i].SetActive(i == estado);
    }

    // Calcula dónde está en el panel el dibujo de la rosa y lo grande que se ve
    void ActualizarObjetivo()
    {
        GameObject activa = spritesRosa[Mathf.Clamp(toques, 0, spritesRosa.Length - 1)];
        Renderer r = activa.GetComponentInChildren<Renderer>();
        Camera cam = Camera.main;
        if (r == null || cam == null) return;

        Canvas canvas = panel.GetComponentInParent<Canvas>();
        Camera camUI = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? canvas.worldCamera : null;

        Bounds b = r.bounds;
        Vector2 a = AlPanel(cam.WorldToScreenPoint(new Vector3(b.min.x, b.min.y, b.center.z)), camUI);
        Vector2 c = AlPanel(cam.WorldToScreenPoint(new Vector3(b.max.x, b.max.y, b.center.z)), camUI);

        objetivo = (a + c) * 0.5f;
        float ancho = Mathf.Abs(c.x - a.x);
        float alto = Mathf.Abs(c.y - a.y);
        radioActual = Mathf.Max(20f, proporcionRadio * 0.5f * Mathf.Min(ancho, alto));
    }

    Vector2 AlPanel(Vector3 pantalla, Camera camUI)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(contenedor, pantalla, camUI, out local);
        return local;
    }

    // ---------- Dibujo ----------

    static Sprite CrearCirculo(int tam)
    {
        Texture2D tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        float c = (tam - 1) * 0.5f;
        Color[] px = new Color[tam * tam];

        for (int y = 0; y < tam; y++)
        {
            for (int x = 0; x < tam; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                float alpha = Mathf.Clamp01((1f - d) * c);
                px[y * tam + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f), 100f);
    }

    Image Img(RectTransform padre, string nombre, Vector2 pos, Vector2 tam, Color color, Sprite sprite)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(padre, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;

        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    // La rosa de círculos de antes (solo si no hay rosa del decorado)
    void DibujarRosa()
    {
        Vector2 c = centroRosa;
        Color verde = new Color(0.2f, 0.6f, 0.3f);

        Img(contenedor, "Pedestal", c + new Vector2(0f, -310f), new Vector2(480f, 150f),
            new Color(0.35f, 0.28f, 0.32f), null);
        Img(contenedor, "Tallo", c + new Vector2(0f, -70f), new Vector2(14f, 260f), verde, null);

        Image h1 = Img(contenedor, "Hoja_1", c + new Vector2(-45f, -30f), new Vector2(76f, 34f), verde, circulo);
        h1.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 25f);
        Image h2 = Img(contenedor, "Hoja_2", c + new Vector2(45f, -60f), new Vector2(76f, 34f), verde, circulo);
        h2.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -25f);

        flor = Img(contenedor, "Flor", c + new Vector2(0f, 70f), new Vector2(130f, 130f), RojoFlor, circulo);
        florCentro = Img(contenedor, "Flor_Centro", c + new Vector2(0f, 70f), new Vector2(70f, 70f), RojoCentro, circulo);

        Img(contenedor, "Jarron", c + new Vector2(0f, -155f), new Vector2(170f, 170f),
            new Color(0.6f, 0.8f, 0.95f, 0.35f), null);
    }

    Mosca CrearMosca(char tecla, Vector2 pos)
    {
        Image cuerpo = Img(contenedor, "Mosca", pos, new Vector2(56f, 56f), new Color(0.12f, 0.12f, 0.15f), circulo);
        RectTransform rt = cuerpo.rectTransform;

        Color colorAla = new Color(0.8f, 0.92f, 1f, 0.65f);
        Image ai = Img(rt, "AlaIzq", new Vector2(-28f, 22f), new Vector2(46f, 30f), colorAla, circulo);
        Image ad = Img(rt, "AlaDer", new Vector2(28f, 22f), new Vector2(46f, 30f), colorAla, circulo);
        Img(rt, "OjoIzq", new Vector2(-10f, 8f), new Vector2(14f, 14f), new Color(0.9f, 0.15f, 0.15f), circulo);
        Img(rt, "OjoDer", new Vector2(10f, 8f), new Vector2(14f, 14f), new Color(0.9f, 0.15f, 0.15f), circulo);

        GameObject lg = new GameObject("Letra", typeof(RectTransform));
        lg.transform.SetParent(rt, false);
        TextMeshProUGUI tmp = lg.AddComponent<TextMeshProUGUI>();
        tmp.font = textoInfo.font;
        tmp.text = tecla.ToString();
        tmp.fontSize = 64f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 0.95f, 0.4f);
        tmp.raycastTarget = false;
        tmp.rectTransform.anchoredPosition = new Vector2(0f, 62f);
        tmp.rectTransform.sizeDelta = new Vector2(100f, 80f);

        Mosca m = new Mosca();
        m.rt = rt;
        m.alaIzq = ai.rectTransform;
        m.alaDer = ad.rectTransform;
        m.tecla = tecla;
        m.fase = Random.Range(0f, 6.28f);
        return m;
    }

    // ---------- Juego ----------

    // Lo llama la conversación con la rosa cuando termina
    public void Iniciar()
    {
        if (activo || preparando) return;

        if (GameState.rosaSalvada)
            StartCoroutine(YaSalvada());
        else
            StartCoroutine(PrepararYJugar());
    }

    // Primero la cámara viaja a su punto y, cuando llega, empieza el minijuego
    IEnumerator PrepararYJugar()
    {
        if (preparacion != null)
        {
            preparando = true;
            yield return preparacion.Preparar();
            preparando = false;
        }

        yield return Partida();
    }

    IEnumerator YaSalvada()
    {
        activo = true;
        player.enabled = false;
        panel.SetActive(true);

        faseActual = 0;
        Reiniciar();
        textoInfo.text = "La rosa está a salvo";
        Mostrar("La rosa luce preciosa. ¡Gracias por cuidarla!");
        yield return new WaitForSeconds(2.5f);
        Ocultar();

        panel.SetActive(false);
        player.enabled = true;
        activo = false;
    }

    IEnumerator Partida()
    {
        activo = true;
        player.enabled = false;
        panel.SetActive(true);

        faseActual = Mathf.Clamp(faseInicial, 0, fases.Length - 1);

        bool intro = true;
        bool repetir = false;

        while (true)
        {
            Reiniciar();

            if (intro)
            {
                Mostrar("Pulsa la tecla que lleva cada mosca para derrotarla\nantes de que toque la rosa.");
                yield return new WaitForSeconds(3.5f);
                intro = false;
            }
            else if (repetir)
            {
                Mostrar("¡Otra vez! Protege la rosa.");
                yield return new WaitForSeconds(1.8f);
                repetir = false;
            }

            Mostrar("FASE " + (faseActual + 1) + ": " + Fase.nombre.ToUpper());
            yield return new WaitForSeconds(1.6f);
            Ocultar();

            victoria = false;
            jugando = true;
            while (jugando) yield return null;

            LimpiarMoscas();

            if (victoria)
            {
                // Si quedan fases, se pasa a la siguiente
                if (faseActual < fases.Length - 1)
                {
                    Mostrar("¡Fase superada!");
                    yield return new WaitForSeconds(2f);
                    faseActual++;
                    continue;
                }

                break;
            }

            if (reintentarAlPerder)
            {
                Mostrar("La rosa se ha marchitado...\n¡Inténtalo de nuevo!");
                yield return new WaitForSeconds(3f);

                if (reintentarDesdeLaFase1) faseActual = 0;
                repetir = true;
            }
            else
            {
                GameState.bellaBestiaCompletado = true;
                GameState.finalBellaBestiaBueno = false;
                Mostrar("La rosa se ha marchitado y el maleficio no se rompe...\n(Final malo)");
                yield return new WaitForSeconds(5f);
                TransicionLibro.IrA(escenaFinal);
                yield break;
            }
        }

        // La rosa se salva: vuelve a verse sana
        toques = 0;
        ColorearRosa();

        GameState.rosaSalvada = true;
        GameState.bellaBestiaCompletado = true;
        GameState.finalBellaBestiaBueno = true;
        Mostrar("¡Has salvado la rosa!\nBella y la Bestia hacen las paces y el maleficio se rompe.");
        yield return new WaitForSeconds(5f);
        TransicionLibro.IrA(escenaFinal);
    }

    void Update()
    {
        if (!jugando) return;

        float dt = Time.deltaTime;
        FaseRosa f = Fase;

        if (usaRosaDelDecorado) ActualizarObjetivo();

        // Teclas
        foreach (char ch in Controles.TextoEscrito())
        {
            if (char.IsLetter(ch)) Intentar(char.ToUpper(ch));
        }

        // Aparecen moscas, a veces varias a la vez
        tiempoSpawn -= dt;
        if (tiempoSpawn <= 0f && Vivas() < f.maxActivas && derrotadas + Vivas() < f.totalMoscas)
        {
            int cuantas = 1;
            if (f.tamanoRafaga > 1 && Random.value < f.probabilidadRafaga)
                cuantas = Random.Range(2, f.tamanoRafaga + 1);

            // No más de las que caben en pantalla ni de las que faltan
            cuantas = Mathf.Min(cuantas, f.maxActivas - Vivas());
            cuantas = Mathf.Min(cuantas, f.totalMoscas - derrotadas - Vivas());

            for (int i = 0; i < cuantas; i++) Aparecer();

            intervalo = Mathf.Max(f.intervaloMinimo, intervalo - f.reduccionIntervalo);
            tiempoSpawn = intervalo * (cuantas > 1 ? 1.4f : 1f);   // tras una ráfaga hay más respiro
        }

        // Vuelan hacia la rosa
        float vel = f.velocidadInicial + f.incrementoVelocidad * derrotadas;

        for (int i = moscas.Count - 1; i >= 0; i--)
        {
            Mosca m = moscas[i];
            if (m.muriendo) continue;

            Vector2 pos = m.rt.anchoredPosition;
            Vector2 haciaRosa = PuntoRosa - pos;
            float dist = haciaRosa.magnitude;

            if (dist <= RadioRosa)
            {
                Toque(m);
                continue;
            }

            Vector2 dir = haciaRosa / dist;
            Vector2 perp = new Vector2(-dir.y, dir.x);
            float zigzag = Mathf.Sin(Time.time * 7f + m.fase) * 70f;

            pos += (dir * vel + perp * zigzag) * dt;
            m.rt.anchoredPosition = pos;

            float aleteo = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(Time.time * 35f + m.fase));
            m.alaIzq.localScale = new Vector3(1f, aleteo, 1f);
            m.alaDer.localScale = new Vector3(1f, aleteo, 1f);
        }

        // ¿Ha terminado la fase?
        if (toques >= toquesMaximos)
        {
            victoria = false;
            jugando = false;
        }
        else if (derrotadas >= f.totalMoscas)
        {
            victoria = true;
            jugando = false;
        }
    }

    int Vivas()
    {
        int n = 0;
        foreach (Mosca m in moscas)
            if (!m.muriendo) n++;
        return n;
    }

    void Aparecer()
    {
        char tecla = ElegirTecla();
        Vector2 pos;
        int lado = Random.Range(0, 3);

        if (lado == 0) pos = new Vector2(-1080f, Random.Range(-400f, 450f));
        else if (lado == 1) pos = new Vector2(1080f, Random.Range(-400f, 450f));
        else pos = new Vector2(Random.Range(-800f, 800f), 650f);

        moscas.Add(CrearMosca(tecla, pos));

        textoInfo.transform.SetAsLastSibling();
        textoMensaje.transform.SetAsLastSibling();
    }

    char ElegirTecla()
    {
        string letras = teclasPosibles.ToUpper();
        List<char> libres = new List<char>();

        foreach (char c in letras)
        {
            bool usada = false;
            foreach (Mosca m in moscas)
                if (!m.muriendo && m.tecla == c) usada = true;
            if (!usada) libres.Add(c);
        }

        if (libres.Count == 0)
            return letras[Random.Range(0, letras.Length)];

        return libres[Random.Range(0, libres.Count)];
    }

    void Intentar(char c)
    {
        Mosca mejor = null;
        float mejorDist = float.MaxValue;

        foreach (Mosca m in moscas)
        {
            if (m.muriendo || m.tecla != c) continue;

            float d = (m.rt.anchoredPosition - PuntoRosa).sqrMagnitude;
            if (d < mejorDist)
            {
                mejorDist = d;
                mejor = m;
            }
        }

        if (mejor != null) Derrotar(mejor);
    }

    void Derrotar(Mosca m)
    {
        m.muriendo = true;
        derrotadas++;
        RefrescarHud();
        StartCoroutine(Desvanecer(m));
    }

    IEnumerator Desvanecer(Mosca m)
    {
        Vector3 inicial = m.rt.localScale;
        float t = 0f;

        while (t < 1f)
        {
            if (m.rt == null) yield break;
            t += Time.deltaTime / 0.18f;
            m.rt.localScale = Vector3.Lerp(inicial, Vector3.zero, Mathf.Clamp01(t));
            yield return null;
        }

        if (m.rt != null) Destroy(m.rt.gameObject);
        moscas.Remove(m);
    }

    void Toque(Mosca m)
    {
        moscas.Remove(m);
        Destroy(m.rt.gameObject);

        toques++;
        ColorearRosa();
        RefrescarHud();
    }

    // La rosa se ve más marchita con cada toque: con los dibujos del decorado, o con los círculos
    void ColorearRosa()
    {
        if (usaRosaDelDecorado)
        {
            MostrarRosa();
            return;
        }

        float k = Mathf.Clamp01(toques / (float)toquesMaximos);
        flor.color = Color.Lerp(RojoFlor, FlorMarchita, k);
        florCentro.color = Color.Lerp(RojoCentro, CentroMarchito, k);
    }

    void LimpiarMoscas()
    {
        foreach (Mosca m in moscas)
            if (m.rt != null) Destroy(m.rt.gameObject);
        moscas.Clear();
    }

    void Reiniciar()
    {
        LimpiarMoscas();
        derrotadas = 0;
        toques = 0;
        intervalo = Fase.intervaloInicial;
        tiempoSpawn = 0.8f;
        ColorearRosa();
        RefrescarHud();
    }

    // ---------- Textos ----------

    void RefrescarHud()
    {
        textoInfo.text = "Fase " + (faseActual + 1) + "/" + fases.Length +
                         "   ·   Moscas derrotadas: " + derrotadas + "/" + Fase.totalMoscas +
                         "   ·   Salud de la rosa: " + (toquesMaximos - toques) + "/" + toquesMaximos;
    }

    void Mostrar(string texto)
    {
        textoMensaje.text = texto;
        textoMensaje.gameObject.SetActive(true);
    }

    void Ocultar()
    {
        textoMensaje.gameObject.SetActive(false);
    }
}