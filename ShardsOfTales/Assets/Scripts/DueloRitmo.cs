using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DueloRitmo : MonoBehaviour
{
    [System.Serializable]
    public class FaseDuelo
    {
        public string nombre = "Normal";
        public float bpm = 110f;               // velocidad de la música
        public float tiempoViaje = 1.8f;       // lo que tarda cada nota en bajar (menos = más rápido)
        public float ventana = 0.18f;          // margen para acertar, en segundos (menos = más difícil)
        public float vidaInicial = 0.5f;
        public float vidaAcierto = 0.03f;
        public float vidaFallo = 0.07f;

        // 0 a 3 = carril de la nota. El punto es un silencio. Cada carácter dura medio tiempo.
        [TextArea(2, 6)]
        public string patron = "0.1.2.3.1.2.0.3.0123.3210.0.2.1.3.0.1.2.3.1.0.3.2.0.1.1.2.2.3.3.0.0.1230.3210.0.2.1.3.0.1.2.3.1.3.0.";
    }

    public GameObject panelDuelo;
    public RectTransform panelNotas;
    public RectTransform[] receptores;
    public RectTransform barraVida;
    public TMP_Text textoMensaje;
    public TMP_Text textoPuntos;
    public PlayerPlatformer2D player;

    public float yInicio = 650f;
    public string escenaFinal = "SCN_Hub_00";

    [Header("Fases")]
    public int faseInicial = 0;                  // para probar: 0 fácil, 1 normal, 2 difícil
    public bool reintentarDesdeLaFase1 = false;  // si pierdes: ¿vuelves a la fase 1 o repites la fase actual?

    public FaseDuelo[] fases =
    {
        new FaseDuelo
        {
            nombre = "Fácil",
            bpm = 90f,
            tiempoViaje = 2.2f,
            ventana = 0.24f,
            vidaInicial = 0.6f,
            vidaAcierto = 0.05f,
            vidaFallo = 0.04f,
            patron = "0.1.2.3.1.2.0.3.1.2.3.0.2.1.3.0.1.2.3.1.0.3.2.1.0.2.1.3.2.0.3.1."
        },
        new FaseDuelo
        {
            nombre = "Normal",
            bpm = 110f,
            tiempoViaje = 1.8f,
            ventana = 0.18f,
            vidaInicial = 0.5f,
            vidaAcierto = 0.03f,
            vidaFallo = 0.07f,
            patron = "0.1.2.3.1.2.0.3.0123.3210.0.2.1.3.0.1.2.3.1.0.3.2.0.1.1.2.2.3.3.0.0.1230.3210.0.2.1.3.0.1.2.3.1.3.0."
        },
        new FaseDuelo
        {
            nombre = "Difícil",
            bpm = 125f,
            tiempoViaje = 1.45f,
            ventana = 0.14f,
            vidaInicial = 0.45f,
            vidaAcierto = 0.025f,
            vidaFallo = 0.09f,
            patron = "0123.3210.0213.1302.00.11.22.33.0123.3210.01.23.32.10.0.3.0.3.1.2.1.2.0123.3210.0213.1302.0123.3210."
        }
    };

    public Color[] colorCarril =
    {
        new Color(0.7f, 0.25f, 0.9f),
        new Color(0f, 0.85f, 1f),
        new Color(0.25f, 0.9f, 0.25f),
        new Color(0.95f, 0.2f, 0.25f)
    };

    class Nota
    {
        public int carril;
        public float tiempo;
        public RectTransform rt;
        public bool resuelta;
    }

    private List<Nota> notas = new List<Nota>();
    private int faseActual;
    private int siguienteSpawn;
    private float tiempoCancion;
    private float ultimoTiempo;
    private float vida;
    private int aciertos;
    private int fallos;
    private bool jugando;
    private bool activo;

    FaseDuelo Fase
    {
        get { return fases[Mathf.Clamp(faseActual, 0, fases.Length - 1)]; }
    }

    void Awake()
    {
        if (panelDuelo != null) panelDuelo.SetActive(false);
        if (fases == null || fases.Length == 0) fases = new FaseDuelo[] { new FaseDuelo() };
    }

    public PreparacionDuelo preparacion;   // la secuencia de antes del duelo (si está, se hace primero)

    private bool preparando;

    // Lo llama la conversación con el flautista cuando termina
    public void Iniciar()
    {
        if (activo || preparando) return;

        if (preparacion != null)
            StartCoroutine(PrepararYEmpezar());
        else
            Empezar();
    }

    // Primero la secuencia (cámara y personajes) y, cuando todo está en su sitio, el duelo
    IEnumerator PrepararYEmpezar()
    {
        preparando = true;
        yield return preparacion.Preparar();
        preparando = false;

        Empezar();
    }

    void Empezar()
    {
        activo = true;

        faseActual = Mathf.Clamp(faseInicial, 0, fases.Length - 1);

        panelDuelo.SetActive(true);
        if (player != null) player.enabled = false;

        PonerEtiquetas();
        StartCoroutine(Partida(true, false));
    }

    // Empieza la fase actual: saludo (solo la primera vez), título de la fase y cuenta atrás
    IEnumerator Partida(bool primera, bool repeticion)
    {
        Reiniciar();

        if (primera)
        {
            Mostrar("¡Prepárate!\nPulsa las teclas de abajo al ritmo.");
            yield return new WaitForSeconds(2.5f);
        }

        if (repeticion)
        {
            Mostrar("¡Otra vez!");
            yield return new WaitForSeconds(1.2f);
        }

        Mostrar("FASE " + (faseActual + 1) + ": " + Fase.nombre.ToUpper());
        yield return new WaitForSeconds(1.6f);

        for (int i = 3; i >= 1; i--)
        {
            Mostrar(i.ToString());
            yield return new WaitForSeconds(1f);
        }

        Mostrar("¡Ya!");
        tiempoCancion = -Fase.tiempoViaje;
        jugando = true;

        yield return new WaitForSeconds(0.8f);
        if (jugando) textoMensaje.gameObject.SetActive(false);
    }

    void Reiniciar()
    {
        LimpiarNotas();
        ConstruirNotas();

        siguienteSpawn = 0;
        vida = Fase.vidaInicial;
        aciertos = 0;
        fallos = 0;
        ActualizarUI();
    }

    void ConstruirNotas()
    {
        notas.Clear();
        ultimoTiempo = 0f;

        string patron = Fase.patron;
        float paso = 60f / Fase.bpm / 2f;
        for (int i = 0; i < patron.Length; i++)
        {
            char c = patron[i];
            if (c >= '0' && c <= '3')
            {
                Nota n = new Nota();
                n.carril = c - '0';
                n.tiempo = i * paso;
                notas.Add(n);
                ultimoTiempo = n.tiempo;
            }
        }
    }

    void LimpiarNotas()
    {
        foreach (Nota n in notas)
            if (n.rt != null) Destroy(n.rt.gameObject);
        notas.Clear();
    }

    void Update()
    {
        if (!activo) return;

        for (int c = 0; c < 4; c++)
        {
            Color col = colorCarril[c];
            col.a = Mantenida(c) ? 1f : 0.35f;
            receptores[c].GetComponent<Image>().color = col;
        }

        if (!jugando) return;

        tiempoCancion += Time.deltaTime;

        float viaje = Fase.tiempoViaje;
        float margen = Fase.ventana;

        while (siguienteSpawn < notas.Count &&
               notas[siguienteSpawn].tiempo - tiempoCancion <= viaje)
        {
            CrearVisual(notas[siguienteSpawn]);
            siguienteSpawn++;
        }

        for (int c = 0; c < 4; c++)
            if (Pulsada(c)) Intentar(c);

        float yReceptor = receptores[0].anchoredPosition.y;

        for (int i = 0; i < siguienteSpawn; i++)
        {
            Nota n = notas[i];
            if (n.resuelta) continue;

            float restante = n.tiempo - tiempoCancion;
            float y = yReceptor + (restante / viaje) * (yInicio - yReceptor);
            float x = receptores[n.carril].anchoredPosition.x;
            n.rt.anchoredPosition = new Vector2(x, y);

            if (restante < -margen) Fallo(n);
        }

        if (vida <= 0f)
        {
            StartCoroutine(Final(false));
            return;
        }

        if (siguienteSpawn >= notas.Count && tiempoCancion > ultimoTiempo + margen + 0.5f)
            StartCoroutine(Final(true));
    }

    Accion AccionCarril(int c)
    {
        switch (c)
        {
            case 0: return Accion.Izquierda;
            case 1: return Accion.Abajo;
            case 2: return Accion.Arriba;
            default: return Accion.Derecha;
        }
    }

    bool Pulsada(int c)
    {
        return Controles.Pulsado(AccionCarril(c));
    }

    bool Mantenida(int c)
    {
        return Controles.Mantenido(AccionCarril(c));
    }

    // Las letras de los cuadros de abajo muestran las teclas que haya elegido el jugador
    void PonerEtiquetas()
    {
        for (int c = 0; c < 4; c++)
        {
            TMP_Text t = receptores[c].GetComponentInChildren<TMP_Text>(true);
            if (t == null) continue;

            t.enableAutoSizing = true;
            t.fontSizeMin = 18f;
            t.fontSizeMax = 70f;
            t.text = Controles.TextoAccion(AccionCarril(c));
        }
    }

    void Intentar(int carril)
    {
        Nota mejor = null;
        float mejorDif = Fase.ventana;

        for (int i = 0; i < siguienteSpawn; i++)
        {
            Nota n = notas[i];
            if (n.resuelta || n.carril != carril) continue;

            float dif = Mathf.Abs(n.tiempo - tiempoCancion);
            if (dif <= mejorDif)
            {
                mejorDif = dif;
                mejor = n;
            }
        }

        if (mejor != null) Acierto(mejor);
    }

    void Acierto(Nota n)
    {
        n.resuelta = true;
        Destroy(n.rt.gameObject);
        aciertos++;
        vida = Mathf.Clamp01(vida + Fase.vidaAcierto);
        ActualizarUI();
    }

    void Fallo(Nota n)
    {
        n.resuelta = true;
        Destroy(n.rt.gameObject);
        fallos++;
        vida = Mathf.Clamp01(vida - Fase.vidaFallo);
        ActualizarUI();
    }

    void CrearVisual(Nota n)
    {
        GameObject go = new GameObject("Nota", typeof(RectTransform), typeof(Image));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(panelNotas, false);
        rt.sizeDelta = new Vector2(110f, 110f);
        rt.SetAsFirstSibling();

        Image img = go.GetComponent<Image>();
        img.color = colorCarril[n.carril];
        img.raycastTarget = false;

        n.rt = rt;
    }

    void ActualizarUI()
    {
        barraVida.localScale = new Vector3(vida, 1f, 1f);
        textoPuntos.text = "Fase " + (faseActual + 1) + "/" + fases.Length +
                           "   Aciertos: " + aciertos + "   Fallos: " + fallos;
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

    IEnumerator Final(bool bueno)
    {
        jugando = false;
        LimpiarNotas();

        if (bueno)
        {
            // Si quedan fases, se pasa a la siguiente
            if (faseActual < fases.Length - 1)
            {
                Mostrar("¡Fase superada!");
                yield return new WaitForSeconds(2f);

                faseActual++;
                yield return Partida(false, false);
                yield break;
            }

            GameState.flautistaCompletado = true;
            GameState.finalFlautistaBueno = true;

            Mostrar("¡Has ganado el duelo!\nLos niños vuelven a sus casas, felices.");
            yield return new WaitForSeconds(5f);
            TransicionLibro.IrA(escenaFinal);
        }
        else
        {
            Mostrar("¡Has fallado!\nEl flautista se ríe de ti...");
            yield return new WaitForSeconds(2f);
            Ocultar();

            PanelDerrota.Mostrar(
                "HAS PERDIDO",
                "El flautista se marcha con todos los niños...\n(Final malo)",
                Reintentar,
                IrAlMenu);
        }
    }

    // Volver a intentar: repite la fase actual (o empieza desde la primera, según la casilla)
    void Reintentar()
    {
        if (reintentarDesdeLaFase1) faseActual = 0;
        StartCoroutine(Partida(false, true));
    }

    // El jugador se rinde: el libro queda con el final malo (si no lo había completado ya)
    void IrAlMenu()
    {
        if (!GameState.flautistaCompletado)
        {
            GameState.flautistaCompletado = true;
            GameState.finalFlautistaBueno = false;
        }

        TransicionLibro.IrA(escenaFinal);
    }
}
