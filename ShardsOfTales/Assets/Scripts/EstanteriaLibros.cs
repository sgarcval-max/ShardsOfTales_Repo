using UnityEngine;
using TMPro;
using System.Collections;

public class EstanteriaLibros : MonoBehaviour
{
    public CamaraHub camara;
    public Transform puntoLibro;
    public TMP_Text textoLibroAbierto;

    private Camera cam;
    private LibroEstanteria actual;
    private LibroEstanteria abierto;
    private bool animando;
    private bool cargando;

    IEnumerator Start()
    {
        cam = camara.GetComponent<Camera>();
        textoLibroAbierto.gameObject.SetActive(false);

        if (HistorialEscenas.VieneDeUnNivel && GameState.libroActual >= 0)
            yield return LlegadaDesdeNivel();
    }

    // Al volver de un nivel: el libro aparece abierto, se cierra y vuelve a la balda
    IEnumerator LlegadaDesdeNivel()
    {
        animando = true;

        // Esperamos un momento para que todos los libros hayan arrancado
        yield return null;

        LibroEstanteria libro = BuscarPorNivel(GameState.libroActual);
        GameState.libroActual = -1;

        if (libro == null)
        {
            animando = false;
            camara.TerminarLlegada();
            yield break;
        }

        libro.PonerAbierto(puntoLibro.position, puntoLibro.rotation);

        while (TransicionLibro.Ocupada) yield return null;
        yield return new WaitForSeconds(0.5f);

        // El libro se cierra y, cuando empieza a volver a la balda, la cámara baja a la estantería
        yield return libro.CerrarPaginas();
        camara.VerEstanteria();
        yield return libro.VolverABalda();

        animando = false;
        camara.TerminarLlegada();
    }

    LibroEstanteria BuscarPorNivel(int nivel)
    {
        foreach (LibroEstanteria l in GetComponentsInChildren<LibroEstanteria>())
            if ((int)l.nivel == nivel) return l;
        return null;
    }

    void Update()
    {
        if (cargando) return;

        if (abierto != null)
        {
            if (animando) return;

            if (Input.GetKeyDown(KeyCode.Escape))
                StartCoroutine(CerrarLibro());
            else if (Input.GetMouseButtonDown(0) && BuscarLibro() == abierto)
                CargarNivel(abierto);

            return;
        }

        if (animando) return;

        LibroEstanteria bajoRaton = null;

        if (camara.EnVistaEstanteria())
            bajoRaton = BuscarLibro();

        if (bajoRaton != actual)
        {
            if (actual != null) actual.resaltado = false;
            actual = bajoRaton;
            if (actual != null) actual.resaltado = true;
        }

        if (actual != null && Input.GetMouseButtonDown(0))
            StartCoroutine(AbrirLibro(actual));
    }

    IEnumerator AbrirLibro(LibroEstanteria libro)
    {
        animando = true;
        abierto = libro;
        camara.escOcupado = true;

        libro.resaltado = false;
        actual = null;

        // La cámara viaja a ver el libro desde arriba a la vez que el libro se abre
        camara.VerLibro();
        yield return StartCoroutine(libro.Abrir(puntoLibro.position, puntoLibro.rotation));

        textoLibroAbierto.text = libro.nombreNivel +
            "\n<size=38>" + libro.TextoEstado() + "</size>" +
            "\n<size=30>Haz clic en el libro para jugar · ESC para cerrar</size>";
        textoLibroAbierto.gameObject.SetActive(true);
        animando = false;
    }

    IEnumerator CerrarLibro()
    {
        animando = true;
        textoLibroAbierto.gameObject.SetActive(false);

        // Primero se cierra el libro...
        yield return StartCoroutine(abierto.CerrarPaginas());

        // ...y cuando empieza a volver a la balda, la cámara vuelve a su punto
        camara.VerEstanteria();
        yield return StartCoroutine(abierto.VolverABalda());

        abierto = null;
        camara.escOcupado = false;
        animando = false;
    }

    void CargarNivel(LibroEstanteria libro)
    {
        cargando = true;
        textoLibroAbierto.gameObject.SetActive(false);

        GameState.libroActual = (int)libro.nivel;
        TransicionLibro.IrA(libro.escenaNivel);
    }

    LibroEstanteria BuscarLibro()
    {
        Ray rayo = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit[] golpes = Physics.RaycastAll(rayo, 50f, ~0, QueryTriggerInteraction.Ignore);

        LibroEstanteria mejor = null;
        float mejorDistancia = float.MaxValue;

        foreach (RaycastHit g in golpes)
        {
            LibroEstanteria libro = g.collider.GetComponentInParent<LibroEstanteria>();
            if (libro != null && g.distance < mejorDistancia)
            {
                mejorDistancia = g.distance;
                mejor = libro;
            }
        }

        return mejor;
    }
}