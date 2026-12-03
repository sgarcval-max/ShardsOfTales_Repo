using UnityEngine;
using System.Collections;

public enum LibroNivel
{
    Flautista,
    BellaBestia
}

public class LibroEstanteria : MonoBehaviour
{
    public LibroNivel nivel = LibroNivel.Flautista;
    public string nombreNivel = "Libro";
    public string escenaNivel = "SCN_Flautista_00";
    public Color color = Color.white;
    public Color colorPaginas = new Color(0.96f, 0.92f, 0.8f);

    public Vector3 direccionSalida = new Vector3(0f, 0f, -1f);
    public float distanciaSalida = 0.4f;
    public float velocidad = 10f;
    public float escalaAbierto = 3f;

    public Vector3 posicionSello = new Vector3(0f, 0.45f, -0.4f);
    public float tamanoSello = 0.35f;

    [HideInInspector] public bool resaltado;

    private Vector3 posBase;
    private Vector3 escalaBase;
    private Quaternion rotBase;
    private Renderer rend;
    private bool bloqueado;
    private Transform sello;

    void Start()
    {
        posBase = transform.position;
        escalaBase = transform.localScale;
        rotBase = transform.rotation;
        rend = GetComponent<Renderer>();
        rend.material.color = color;

        CrearSello();
    }

    void Update()
    {
        if (bloqueado) return;

        Vector3 destino = posBase;
        if (resaltado)
            destino += direccionSalida.normalized * distanciaSalida;

        float t = 1f - Mathf.Exp(-velocidad * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, destino, t);
    }

    void LateUpdate()
    {
        if (sello == null) return;

        sello.gameObject.SetActive(!bloqueado);

        float flota = Mathf.Sin(Time.time * 2.5f) * 0.03f;
        sello.position = transform.position + posicionSello + new Vector3(0f, flota, 0f);
    }

    void OnDestroy()
    {
        if (sello != null) Destroy(sello.gameObject);
    }

    // ---------- Estado del libro ----------

    public bool Completado()
    {
        switch (nivel)
        {
            case LibroNivel.Flautista: return GameState.flautistaCompletado;
            case LibroNivel.BellaBestia: return GameState.bellaBestiaCompletado;
            default: return false;
        }
    }

    public bool FinalBueno()
    {
        switch (nivel)
        {
            case LibroNivel.Flautista: return GameState.finalFlautistaBueno;
            case LibroNivel.BellaBestia: return GameState.finalBellaBestiaBueno;
            default: return false;
        }
    }

    public string TextoEstado()
    {
        if (!Completado()) return "Sin completar";
        if (FinalBueno()) return "<color=#B8860B>Final bueno conseguido</color>";
        return "<color=#B71C1C>Final malo conseguido</color>";
    }

    void CrearSello()
    {
        if (!Completado()) return;

        bool bueno = FinalBueno();

        GameObject go = GameObject.CreatePrimitive(bueno ? PrimitiveType.Sphere : PrimitiveType.Cube);
        go.name = bueno ? "Sello_FinalBueno" : "Sello_FinalMalo";
        Destroy(go.GetComponent<Collider>());
        go.GetComponent<Renderer>().material.color = bueno
            ? new Color(1f, 0.82f, 0.2f)
            : new Color(0.55f, 0.08f, 0.1f);
        go.transform.localScale = Vector3.one * tamanoSello;
        go.transform.rotation = bueno ? Quaternion.identity : Quaternion.Euler(0f, 0f, 45f);

        sello = go.transform;
    }

    // ---------- Animación de abrir y cerrar ----------

    // Para empezar con el libro ya abierto (al volver de un nivel)
    public void PonerAbierto(Vector3 destinoPos, Quaternion destinoRot)
    {
        bloqueado = true;
        transform.SetPositionAndRotation(destinoPos, destinoRot);
        transform.localScale = new Vector3(escalaBase.x * escalaAbierto, escalaBase.y, escalaBase.z);
        rend.material.color = colorPaginas;
    }

    public IEnumerator Abrir(Vector3 destinoPos, Quaternion destinoRot)
    {
        bloqueado = true;

        Vector3 desde = transform.position;
        Quaternion rotDesde = transform.rotation;
        yield return Animar(0.7f, t =>
        {
            transform.position = Vector3.Lerp(desde, destinoPos, t);
            transform.rotation = Quaternion.Slerp(rotDesde, destinoRot, t);
        });

        Vector3 escA = escalaBase;
        Vector3 escB = new Vector3(escalaBase.x * escalaAbierto, escalaBase.y, escalaBase.z);
        yield return Animar(0.5f, t =>
        {
            transform.localScale = Vector3.Lerp(escA, escB, t);
            rend.material.color = Color.Lerp(color, colorPaginas, t);
        });
    }

    // Primer tiempo: el libro se cierra, sin moverse del sitio
    public IEnumerator CerrarPaginas()
    {
        Vector3 escA = transform.localScale;
        Color colA = rend.material.color;
        yield return Animar(0.4f, t =>
        {
            transform.localScale = Vector3.Lerp(escA, escalaBase, t);
            rend.material.color = Color.Lerp(colA, color, t);
        });
    }

    // Segundo tiempo: el libro vuelve a su hueco de la balda
    public IEnumerator VolverABalda()
    {
        Vector3 desde = transform.position;
        Quaternion rotDesde = transform.rotation;
        yield return Animar(0.6f, t =>
        {
            transform.position = Vector3.Lerp(desde, posBase, t);
            transform.rotation = Quaternion.Slerp(rotDesde, rotBase, t);
        });

        transform.rotation = rotBase;
        resaltado = false;
        bloqueado = false;
    }

    // Las dos cosas seguidas
    public IEnumerator Cerrar()
    {
        yield return CerrarPaginas();
        yield return VolverABalda();
    }

    IEnumerator Animar(float duracion, System.Action<float> paso)
    {
        float tiempo = 0f;
        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / duracion;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tiempo));
            paso(t);
            yield return null;
        }
        paso(1f);
    }
}