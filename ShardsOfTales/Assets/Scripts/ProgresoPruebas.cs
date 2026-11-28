using UnityEngine;

public class ProgresoPruebas : MonoBehaviour
{
    public bool aplicar = false;

    public bool flautistaCompletado;
    public bool flautistaFinalBueno = true;
    public bool bellaBestiaCompletado;
    public bool bellaBestiaFinalBueno = true;

    void Awake()
    {
        if (!aplicar) return;

        GameState.flautistaCompletado = flautistaCompletado;
        GameState.finalFlautistaBueno = flautistaFinalBueno;
        GameState.bellaBestiaCompletado = bellaBestiaCompletado;
        GameState.finalBellaBestiaBueno = bellaBestiaFinalBueno;
    }
}
