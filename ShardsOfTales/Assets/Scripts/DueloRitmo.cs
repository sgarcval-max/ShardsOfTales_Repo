using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DueloRitmo : MonoBehaviour
{
    public GameObject panelDuelo;
    public RectTransform panelNotas;
    public RectTransform[] receptores;
    public RectTransform barraVida;
    public TMP_Text textoMensaje;
    public TMP_Text textoPuntos;
    public PlayerPlatformer2D player;

    public float bpm = 110f;
    public float tiempoViaje = 1.8f;
    public float ventana = 0.18f;
    public float yInicio = 650f;
    public float vidaInicial = 0.5f;
    public float vidaAcierto = 0.03f;
    public float vidaFallo = 0.07f;
    public string escenaFinal = "SCN_Hub_00";

    // 0 a 3 = carril de la nota. El punto es un silencio.
    public string patron = "0.1.2.3.1.2.0.3.0123.3210.0.2.1.3.0.1.2.3.1.0.3.2.0.1.1.2.2.3.3.0.0.1230.3210.0.2.1.3.0.1.2.3.1.3.0.";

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
    private int siguienteSpawn;
    private float tiempoCancion;
    private float ultimoTiempo;
    private float vida;
    private int aciertos;
    private int fallos;
    private bool jugando;
    private bool activo;

    void Awake()
    {
        if (panelDuelo != null) panelDuelo.SetActive(false);
    }

    // Lo llama la conversación con el flautista cuando termina
    public void Iniciar()
    {
        if (activo) return;
        activo = true;

        panelDuelo.SetActive(true);
        if (player != null) player.enabled = false;

        PonerEtiquetas();
        StartCoroutine(Partida(true));
    }

    IEnumerator Partida(bool primera)
    {
        Reiniciar();

        Mostrar(primera
            ? "¡Prepárate!\nPulsa las teclas de abajo al ritmo."
            : "¡Otra vez!");
        yield return new WaitForSeconds(primera ? 2.5f : 1.5f);

        for (int i = 3; i >= 1; i--)
        {
            Mostrar(i.ToString());
            yield return new WaitForSeconds(1f);
        }

        Mostrar("¡Ya!");
        tiempoCancion = -tiempoViaje;
        jugando = true;

        yield return new WaitForSeconds(0.8f);
        if (jugando) textoMensaje.gameObject.SetActive(false);
    }

    void Reiniciar()
    {
        LimpiarNotas();
        ConstruirNotas();

        siguienteSpawn = 0;
        vida = vidaInicial;
        aciertos = 0;
        fallos = 0;
        ActualizarUI();
    }

    void ConstruirNotas()
    {
        notas.Clear();
        ultimoTiempo = 0f;

        float paso = 60f / bpm / 2f;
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

        while (siguienteSpawn < notas.Count &&
               notas[siguienteSpawn].tiempo - tiempoCancion <= tiempoViaje)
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
            float y = yReceptor + (restante / tiempoViaje) * (yInicio - yReceptor);
            float x = receptores[n.carril].anchoredPosition.x;
            n.rt.anchoredPosition = new Vector2(x, y);

            if (restante < -ventana) Fallo(n);
        }

        if (vida <= 0f)
        {
            StartCoroutine(Final(false));
            return;
        }

        if (siguienteSpawn >= notas.Count && tiempoCancion > ultimoTiempo + ventana + 0.5f)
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
        float mejorDif = ventana;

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
        vida = Mathf.Clamp01(vida + vidaAcierto);
        ActualizarUI();
    }

    void Fallo(Nota n)
    {
        n.resuelta = true;
        Destroy(n.rt.gameObject);
        fallos++;
        vida = Mathf.Clamp01(vida - vidaFallo);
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
        textoPuntos.text = "Aciertos: " + aciertos + "   Fallos: " + fallos;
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
                () => StartCoroutine(Partida(false)),
                IrAlMenu);
        }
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
