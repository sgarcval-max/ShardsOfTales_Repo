using UnityEngine;
using TMPro;
using System.Collections;

// Minijuego del río: la niña salta de piedra en piedra según la nota que toques.
// Las piedras, el inicio y el final son objetos de la escena (los coloca la herramienta del decorado).
public class RioPartitura : MonoBehaviour
{
    public Transform nina;
    public SpriteRenderer spriteNina;
    public TMP_Text textoMensaje;
    public TMP_Text textoNota;

    public string[] notas = { "Re", "Mi", "La", "Mi", "Fa", "La", "Sol", "Fa", "Mi", "Re", "La" };
    public Transform[] piedras;
    public Transform puntoInicio;
    public Transform puntoFinal;

    public float alturaTopPiedra = 0.15f;
    public float alturaPorPaso = 0.255f;
    public float zNina = -0.5f;
    public string escenaSiguiente = "SCN_Tronco_00";
    public bool forzarFlautaParaPruebas = true;
    public bool volverAlInicioAlFallar = true;

    static readonly string[] nombres = { "Do", "Re", "Mi", "Fa", "Sol", "La", "Si" };

    private Vector3 posInicio;
    private Vector3 posFinal;
    private Vector3[] posPiedras;
    private int[] pasos;
    private float yPiesDo;
    private int indice = -1;
    private bool ocupada;
    private bool terminado;
    private Coroutine rutinaNota;

    void Awake()
    {
        if (forzarFlautaParaPruebas) GameState.tieneFlauta = true;
    }

    void Start()
    {
        textoMensaje.gameObject.SetActive(false);
        textoNota.gameObject.SetActive(false);

        int n = notas.Length;
        if (piedras == null || piedras.Length != n || puntoInicio == null || puntoFinal == null)
        {
            Debug.LogError("RioPartitura: faltan piedras o puntos. Hay " + n + " notas y " +
                (piedras == null ? 0 : piedras.Length) + " piedras. Usa Shards of Tales > Decorado > Reconstruir el río.");
            enabled = false;
            return;
        }

        pasos = new int[n];
        posPiedras = new Vector3[n];

        for (int i = 0; i < n; i++)
        {
            pasos[i] = BuscarNota(notas[i]);
            if (pasos[i] < 0)
            {
                Debug.LogError("Nota no válida en la lista: " + notas[i]);
                pasos[i] = 0;
            }

            Vector3 p = piedras[i].position;
            posPiedras[i] = new Vector3(p.x, p.y + alturaTopPiedra, zNina);
        }

        // Altura de los pies para la nota Do, según la primera piedra (sirve para las notas que fallan)
        yPiesDo = posPiedras[0].y - pasos[0] * alturaPorPaso;

        posInicio = new Vector3(puntoInicio.position.x, puntoInicio.position.y, zNina);
        posFinal = new Vector3(puntoFinal.position.x, puntoFinal.position.y, zNina);

        nina.position = posInicio;
        if (spriteNina != null) spriteNina.flipX = false;
    }

    int BuscarNota(string nombre)
    {
        string limpio = nombre.Trim();
        for (int i = 0; i < nombres.Length; i++)
            if (string.Equals(nombres[i], limpio, System.StringComparison.OrdinalIgnoreCase))
                return i;
        return -1;
    }

    // ---------- Juego ----------

    void Update()
    {
        bool puede = GameState.tieneFlauta && !terminado;

        // El sonido sigue a la tecla, aunque la niña esté saltando
        for (int i = 0; i < nombres.Length; i++)
        {
            Accion a = (Accion)((int)Accion.Nota1 + i);
            GestorNotas.Actualizar(i, puede && Controles.Mantenido(a));
        }

        if (!puede || ocupada) return;

        for (int i = 0; i < nombres.Length; i++)
        {
            if (Controles.Pulsado((Accion)((int)Accion.Nota1 + i)))
            {
                Tocar(i);
                break;
            }
        }
    }

    void Tocar(int paso)
    {
        if (rutinaNota != null) StopCoroutine(rutinaNota);
        rutinaNota = StartCoroutine(MostrarNota(nombres[paso]));
        StartCoroutine(Intentar(paso));
    }

    IEnumerator Intentar(int paso)
    {
        ocupada = true;

        int siguiente = indice + 1;
        Vector3 origen = nina.position;
        Vector3 destino = posPiedras[siguiente];

        if (paso == pasos[siguiente])
        {
            yield return Saltar(origen, destino);
            indice = siguiente;

            if (indice == posPiedras.Length - 1)
            {
                yield return new WaitForSeconds(0.3f);
                yield return Saltar(nina.position, posFinal);
                yield return Victoria();
                yield break;
            }
        }
        else
        {
            // Salta apuntando a la altura de la nota que has tocado, y no encuentra piedra
            Vector3 fallo = new Vector3(destino.x, yPiesDo + paso * alturaPorPaso, zNina);

            yield return Saltar(origen, fallo);
            yield return Caer();
        }

        ocupada = false;
    }

    IEnumerator Saltar(Vector3 a, Vector3 b)
    {
        float dist = Mathf.Abs(b.x - a.x);
        float duracion = 0.35f + dist * 0.08f;
        float altura = 0.8f + dist * 0.12f;

        if (spriteNina != null && dist > 0.01f)
            spriteNina.flipX = b.x < a.x;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duracion;
            float k = Mathf.Clamp01(t);
            Vector3 p = Vector3.Lerp(a, b, k);
            p.y += 4f * altura * k * (1f - k);
            nina.position = p;
            yield return null;
        }

        nina.position = b;
    }

    IEnumerator Caer()
    {
        float limite = posInicio.y - 9f;
        float vel = 0f;

        while (nina.position.y > limite)
        {
            vel += 20f * Time.deltaTime;
            nina.position += Vector3.down * vel * Time.deltaTime;
            yield return null;
        }

        textoMensaje.text = "¡La niña ha caído al agua! Vuelve a empezar.";
        textoMensaje.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.4f);
        textoMensaje.gameObject.SetActive(false);

        if (volverAlInicioAlFallar || indice < 0)
        {
            indice = -1;
            nina.position = posInicio;
            if (spriteNina != null) spriteNina.flipX = false;
        }
        else
        {
            nina.position = posPiedras[indice];
        }
    }

    IEnumerator Victoria()
    {
        terminado = true;
        GameState.ninaCiegaAyudada = true;

        textoMensaje.text = "¡La niña ha cruzado el río sana y salva!";
        textoMensaje.gameObject.SetActive(true);
        yield return new WaitForSeconds(2.5f);

        TransicionPagina.IrA(escenaSiguiente, true);
    }

    IEnumerator MostrarNota(string nombre)
    {
        textoNota.text = "Nota: " + nombre;
        textoNota.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.8f);
        textoNota.gameObject.SetActive(false);
    }
}
