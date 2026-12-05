using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MinijuegoEquilibrio : MonoBehaviour
{
    public RectTransform barra;
    public RectTransform indicadorViento;
    public RectTransform indicadorEquilibrio;
    public Image imagenEquilibrio;
    public TMP_Text textoMensaje;

    public Transform nino;
    public Transform puntoSuelo;     // dónde está el niño al empezar (en el suelo)
    public Transform inicio;         // principio del tronco
    public Transform fin;            // final del tronco

    public float velocidadJugador = 450f;
    public float velocidadViento = 0.6f;
    public float duracionCruce = 15f;
    public float tiempoParaCaer = 2f;
    public float inclinacionMax = 30f;
    public float duracionEntrada = 1.4f;
    public string escenaSiguiente = "SCN_Cueva_00";

    public Color colorBien = new Color(0.3f, 1f, 0.3f);
    public Color colorMal = new Color(1f, 0.25f, 0.25f);

    private float seed;
    private float fase;
    private float progreso;
    private float peligro;
    private float lado = 1f;
    private bool terminado;
    private bool reiniciando;
    private bool listo;

    void Start()
    {
        seed = Random.Range(0f, 100f);
        textoMensaje.gameObject.SetActive(false);
        StartCoroutine(Entrada());
    }

    float MaxX(RectTransform ind)
    {
        return barra.rect.width / 2f - ind.rect.width / 2f;
    }

    // El niño empieza en el suelo y camina hasta el principio del tronco
    IEnumerator Entrada()
    {
        listo = false;
        fase = 0f;
        progreso = 0f;
        peligro = 0f;
        indicadorEquilibrio.anchoredPosition = Vector2.zero;
        nino.rotation = Quaternion.identity;

        Vector3 desde = puntoSuelo != null ? puntoSuelo.position : inicio.position;
        nino.position = desde;

        if (puntoSuelo != null)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / Mathf.Max(0.1f, duracionEntrada);
                nino.position = Vector3.Lerp(desde, inicio.position, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t)));
                yield return null;
            }
        }

        nino.position = inicio.position;
        reiniciando = false;
        listo = true;
    }

    void Update()
    {
        if (terminado || reiniciando || !listo) return;

        // Viento: se mueve solo y cada vez más rápido
        fase += Time.deltaTime * velocidadViento * (1f + progreso * 0.8f);
        float ruido = Mathf.PerlinNoise(seed + fase, 0f);
        float normal = Mathf.Clamp((ruido - 0.5f) * 2f * 1.8f, -1f, 1f);
        float posViento = normal * MaxX(indicadorViento);
        indicadorViento.anchoredPosition = new Vector2(posViento, 0f);

        // Jugador: mueve su marcador con A y D
        float input = Controles.EjeHorizontal();
        float x = indicadorEquilibrio.anchoredPosition.x + input * velocidadJugador * Time.deltaTime;
        float maxEq = MaxX(indicadorEquilibrio);
        x = Mathf.Clamp(x, -maxEq, maxEq);
        indicadorEquilibrio.anchoredPosition = new Vector2(x, 0f);

        // ¿Está dentro de la zona del viento?
        float distancia = Mathf.Abs(x - posViento);
        bool dentro = distancia <= indicadorViento.rect.width / 2f;
        imagenEquilibrio.color = dentro ? colorBien : colorMal;

        if (x != posViento) lado = Mathf.Sign(x - posViento);

        if (dentro)
        {
            progreso += Time.deltaTime / duracionCruce;
            peligro = Mathf.Max(0f, peligro - Time.deltaTime);
        }
        else
        {
            peligro += Time.deltaTime;
        }

        // El niño sube por el tronco y se inclina
        nino.position = Vector3.Lerp(inicio.position, fin.position, Mathf.Clamp01(progreso));
        float inclinacion = Mathf.Clamp01(peligro / tiempoParaCaer) * inclinacionMax * lado;
        nino.rotation = Quaternion.Euler(0f, 0f, -inclinacion);

        if (peligro >= tiempoParaCaer)
            StartCoroutine(Caida());
        else if (progreso >= 1f)
            StartCoroutine(Victoria());
    }

    IEnumerator Caida()
    {
        reiniciando = true;
        nino.rotation = Quaternion.Euler(0f, 0f, -90f * lado);
        textoMensaje.text = "¡El niño ha perdido el equilibrio! Inténtalo de nuevo.";
        textoMensaje.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.8f);
        textoMensaje.gameObject.SetActive(false);

        StartCoroutine(Entrada());
    }

    IEnumerator Victoria()
    {
        terminado = true;
        GameState.ninoCojoAyudado = true;
        textoMensaje.text = "¡El niño ha cruzado el tronco! La cueva está justo delante.";
        textoMensaje.gameObject.SetActive(true);
        yield return new WaitForSeconds(3f);
        TransicionPagina.IrA(escenaSiguiente, true);
    }
}
