using UnityEngine;
using TMPro;
using System;

public class FlautaPlayer : MonoBehaviour
{
    public static event Action<int> OnNotaTocada;

    public TMP_Text textoNota;

    private readonly string[] nombres = { "Do", "Re", "Mi", "Fa", "Sol", "La", "Si" };

    private PlayerPlatformer2D movimiento;
    private float ocultarEn;

    void Start()
    {
        movimiento = GetComponent<PlayerPlatformer2D>();
        if (textoNota != null) textoNota.gameObject.SetActive(false);
    }

    void Update()
    {
        bool puede = GameState.tieneFlauta && movimiento.enabled;
        bool algunaMantenida = false;

        for (int i = 0; i < nombres.Length; i++)
        {
            Accion a = (Accion)((int)Accion.Nota1 + i);
            bool mantenida = puede && Controles.Mantenido(a);

            if (mantenida) algunaMantenida = true;
            if (puede && Controles.Pulsado(a)) Tocar(i);

            // El sonido sigue a la tecla: suena mientras se mantiene y se desvanece al soltar
            GestorNotas.Actualizar(i, mantenida);
        }

        // El nombre de la nota se queda en pantalla mientras la mantienes
        if (algunaMantenida) ocultarEn = Time.unscaledTime + 0.4f;

        if (textoNota != null && textoNota.gameObject.activeSelf && Time.unscaledTime > ocultarEn)
            textoNota.gameObject.SetActive(false);
    }

    // indice: 0 = Do ... 6 = Si
    void Tocar(int indice)
    {
        if (textoNota != null)
        {
            textoNota.text = "Nota: " + nombres[indice];
            textoNota.gameObject.SetActive(true);
        }
        ocultarEn = Time.unscaledTime + 0.4f;

        // Los puzles reciben la nota como 1 = Do ... 7 = Si
        if (OnNotaTocada != null) OnNotaTocada(indice + 1);
    }
}