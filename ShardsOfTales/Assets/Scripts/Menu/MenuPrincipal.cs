using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class MenuPrincipal : MonoBehaviour
{
    public Button botonJugar;
    public Button botonOpciones;
    public Button botonSalir;

    // Desmárcala si quieres que los botones conserven la imagen y los colores que tú les pongas
    public bool usarEstiloAutomatico = true;

    private CanvasGroup grupo;

    void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        if (grupo == null) grupo = gameObject.AddComponent<CanvasGroup>();

        Button[] botones = { botonJugar, botonOpciones, botonSalir };
        foreach (Button b in botones)
        {
            EstiloUI.NavVertical(b);

            if (usarEstiloAutomatico)
            {
                b.colors = EstiloUI.ColoresBoton();

                Image img = b.GetComponent<Image>();
                if (img != null) EstiloUI.AplicarBoton(b, img);

                TMP_Text t = b.GetComponentInChildren<TMP_Text>();
                if (t != null)
                {
                    t.color = EstiloUI.Crema;
                    if (EstiloUI.Fuente != null) t.font = EstiloUI.Fuente;
                }
            }

            if (b.GetComponent<SeleccionarAlHover>() == null)
                b.gameObject.AddComponent<SeleccionarAlHover>();
        }
    }

    void OnEnable()
    {
        StartCoroutine(Seleccionar(botonJugar));
    }

    IEnumerator Seleccionar(Button b)
    {
        yield return null;
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(b.gameObject);
        }
    }

    void Update()
    {
        if (MenuOpciones.Ocupado || SalirJuego.Ocupado || EventSystem.current == null) return;

        if (EventSystem.current.currentSelectedGameObject == null && TeclaDeMenu())
            EventSystem.current.SetSelectedGameObject(botonJugar.gameObject);
    }

    static bool TeclaDeMenu()
    {
        return Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A) ||
               Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D) ||
               Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
               Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow) ||
               Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
    }

    public void AbrirOpciones()
    {
        grupo.alpha = 0f;
        grupo.interactable = false;
        grupo.blocksRaycasts = false;
        MenuOpciones.Abrir(AlCerrarOpciones);
    }

    void AlCerrarOpciones()
    {
        grupo.alpha = 1f;
        grupo.interactable = true;
        grupo.blocksRaycasts = true;
        StartCoroutine(Seleccionar(botonOpciones));
    }
}