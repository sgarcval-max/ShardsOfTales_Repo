using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using TMPro;
using System;
using System.Collections;

public class PanelDerrota : MonoBehaviour
{
    public static void Mostrar(string titulo, string detalle, Action reintentar, Action menu)
    {
        GameObject go = new GameObject("PanelDerrota");
        PanelDerrota p = go.AddComponent<PanelDerrota>();
        p.Construir(titulo, detalle, reintentar, menu);
    }

    private Button primero;

    void Update()
    {
        if (EventSystem.current == null || primero == null) return;

        GameObject sel = EventSystem.current.currentSelectedGameObject;
        if ((sel == null || !sel.activeInHierarchy) && TeclaDeMenu())
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(primero.gameObject);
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

    void Cerrar()
    {
        Destroy(gameObject);
    }

    IEnumerator SeleccionarPrimero()
    {
        yield return null;
        if (EventSystem.current != null && primero != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(primero.gameObject);
        }
    }

    void Construir(string titulo, string detalle, Action reintentar, Action menu)
    {
        GameObject cgo = new GameObject("Canvas_Derrota",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        cgo.transform.SetParent(transform, false);

        Canvas canvas = cgo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;

        CanvasScaler cs = cgo.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.matchWidthOrHeight = 0.5f;

        RectTransform raiz = cgo.GetComponent<RectTransform>();

        Image oscuro = Fondo(raiz, "Oscuro", Vector2.zero, Vector2.zero, new Color(0.05f, 0.03f, 0.02f, 0.7f));
        Estirar(oscuro.rectTransform);
        oscuro.raycastTarget = true;

        Image panelImg = Fondo(raiz, "Panel", Vector2.zero, new Vector2(900f, 640f), EstiloUI.Panel);
        EstiloUI.AplicarPanel(panelImg);
        RectTransform panel = panelImg.rectTransform;

        Texto(panel, titulo, 90, new Vector2(0f, 215f), new Vector2(800f, 120f),
            TextAlignmentOptions.Center, EstiloUI.Dorado);
        Texto(panel, detalle, 38, new Vector2(0f, 70f), new Vector2(820f, 160f),
            TextAlignmentOptions.Center, EstiloUI.Crema);

        primero = CrearBoton(panel, "VOLVER A INTENTAR", new Vector2(0f, -110f), new Vector2(620f, 96f), 42, () =>
        {
            Cerrar();
            if (reintentar != null) reintentar();
        });

        Button segundo = CrearBoton(panel, "VOLVER AL MENÚ", new Vector2(0f, -230f), new Vector2(620f, 96f), 42, () =>
        {
            Cerrar();
            if (menu != null) menu();
        });

        EstiloUI.NavVertical(primero);
        EstiloUI.NavVertical(segundo);

        StartCoroutine(SeleccionarPrimero());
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
}
