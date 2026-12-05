using UnityEngine;

public class ProgresoPruebas : MonoBehaviour
{
    public bool aplicar = false;

    [Header("Estantería del hub")]
    public bool flautistaCompletado;
    public bool flautistaFinalBueno = true;
    public bool bellaBestiaCompletado;
    public bool bellaBestiaFinalBueno = true;

    [Header("Nivel del flautista")]
    public bool tieneFlauta;
    public bool ratonesCompletados;
    public bool ninoSordoHablado;
    public bool tienePapel;
    public bool tieneBoligrafo;

    void Awake()
    {
        if (!aplicar) return;

        GameState.flautistaCompletado = flautistaCompletado;
        GameState.finalFlautistaBueno = flautistaFinalBueno;
        GameState.bellaBestiaCompletado = bellaBestiaCompletado;
        GameState.finalBellaBestiaBueno = bellaBestiaFinalBueno;

        GameState.tieneFlauta = tieneFlauta;
        GameState.ratonesCompletados = ratonesCompletados;
        GameState.ninoSordoHablado = ninoSordoHablado;
        GameState.tienePapel = tienePapel;
        GameState.tieneBoligrafo = tieneBoligrafo;
    }
}
