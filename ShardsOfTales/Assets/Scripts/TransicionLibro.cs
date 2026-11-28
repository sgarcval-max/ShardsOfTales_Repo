using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class TransicionLibro : MonoBehaviour
{
    static TransicionLibro instancia;

    // True mientras las páginas se cierran, se carga la escena y se abren
    public static bool Ocupada
    {
        get { return instancia != null && instancia.ocupado; }
    }

    public static void IrA(string escena)
    {
        if (instancia == null)
        {
            GameObject go = new GameObject("TransicionLibro");
            instancia = go.AddComponent<TransicionLibro>();
        }
        instancia.Iniciar(escena);
    }

    const float Duracion = 0.7f;
    static readonly Color ColorPagina = new Color(0.96f, 0.92f, 0.8f);
    static readonly Color ColorLomo = new Color(0.25f, 0.14f, 0.06f, 0.55f);
    static readonly Color ColorLineas = new Color(0.45f, 0.35f, 0.22f, 0.22f);

    private RectTransform izq;
    private RectTransform der;
    private Image imgIzq;
    private Image imgDer;
    private bool ocupado;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);

        GameObject cgo = new GameObject("Canvas_Libro",
            typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        cgo.transform.SetParent(transform, false);

        Canvas canvas = cgo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 998;

        izq = CrearPagina(cgo.transform, "Pagina_Izq", true, out imgIzq);
        der = CrearPagina(cgo.transform, "Pagina_Der", false, out imgDer);

        Aplicar(0f);
        izq.gameObject.SetActive(false);
        der.gameObject.SetActive(false);
    }

    RectTransform CrearPagina(Transform padre, string nombre, bool esIzquierda, out Image img)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(padre, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        img = go.GetComponent<Image>();
        img.color = ColorPagina;
        img.raycastTarget = false;

        // Rayas que imitan líneas de texto
        for (int i = 0; i < 14; i++)
        {
            float y = 0.12f + i * 0.055f;

            GameObject lg = new GameObject("Linea", typeof(RectTransform), typeof(Image));
            lg.transform.SetParent(go.transform, false);

            RectTransform lr = lg.GetComponent<RectTransform>();
            lr.anchorMin = new Vector2(0.16f, y);
            lr.anchorMax = new Vector2(i % 5 == 4 ? 0.55f : 0.84f, y);
            lr.pivot = new Vector2(0.5f, 0.5f);
            lr.anchoredPosition = Vector2.zero;
            lr.sizeDelta = new Vector2(0f, 6f);

            Image li = lg.GetComponent<Image>();
            li.color = ColorLineas;
            li.raycastTarget = false;
        }

        // Sombra junto al lomo del libro
        GameObject sg = new GameObject("Lomo", typeof(RectTransform), typeof(Image));
        sg.transform.SetParent(go.transform, false);

        float borde = esIzquierda ? 1f : 0f;
        RectTransform sr = sg.GetComponent<RectTransform>();
        sr.anchorMin = new Vector2(borde, 0f);
        sr.anchorMax = new Vector2(borde, 1f);
        sr.pivot = new Vector2(borde, 0.5f);
        sr.anchoredPosition = Vector2.zero;
        sr.sizeDelta = new Vector2(26f, 0f);

        Image si = sg.GetComponent<Image>();
        si.color = ColorLomo;
        si.raycastTarget = false;

        return rt;
    }

    void Iniciar(string escena)
    {
        if (ocupado) return;
        ocupado = true;
        StartCoroutine(Rutina(escena));
    }

    IEnumerator Rutina(string escena)
    {
        izq.gameObject.SetActive(true);
        der.gameObject.SetActive(true);
        imgIzq.raycastTarget = true;
        imgDer.raycastTarget = true;

        yield return Mover(0f, 1f);
        yield return new WaitForSecondsRealtime(0.15f);

        AsyncOperation op = SceneManager.LoadSceneAsync(escena);
        if (op != null)
        {
            while (!op.isDone) yield return null;
            yield return null;
        }

        yield return Mover(1f, 0f);

        imgIzq.raycastTarget = false;
        imgDer.raycastTarget = false;
        izq.gameObject.SetActive(false);
        der.gameObject.SetActive(false);
        ocupado = false;
    }

    IEnumerator Mover(float de, float a)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Duracion;
            Aplicar(Mathf.Lerp(de, a, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t))));
            yield return null;
        }
        Aplicar(a);
    }

    // k = 0: páginas abiertas (fuera de la pantalla), k = 1: páginas cerradas (cubren todo)
    void Aplicar(float k)
    {
        float d = 1f - k;

        izq.anchorMin = new Vector2(-0.5f * d, 0f);
        izq.anchorMax = new Vector2(0.5f - 0.5f * d, 1f);
        izq.offsetMin = Vector2.zero;
        izq.offsetMax = Vector2.zero;

        der.anchorMin = new Vector2(0.5f + 0.5f * d, 0f);
        der.anchorMax = new Vector2(1f + 0.5f * d, 1f);
        der.offsetMin = Vector2.zero;
        der.offsetMax = Vector2.zero;
    }
}
