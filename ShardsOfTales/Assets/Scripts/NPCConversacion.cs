using UnityEngine;
using UnityEngine.Events;
using TMPro;

public enum AccionFinalConversacion
{
    Ninguna,
    DinDonHablado,
    BestiaHablada
}

public enum CondicionCompletado
{
    Ninguna,
    Velas,
    Cocina,
    ComedorYCocina,
    Rosa
}

public class NPCConversacion : MonoBehaviour
{
    public GameObject panelDialogo;
    public TMP_Text textoDialogo;
    public GameObject avisoInteractuar;
    public MonoBehaviour player;

    public AccionFinalConversacion alTerminar = AccionFinalConversacion.Ninguna;
    public UnityEvent alAcabarConversacion;

    public string[] lineas =
    {
        "¡Bienvenido al castillo de la Bestia! Soy Din Don, el reloj.",
        "Tenemos un problema: Bella y la Bestia se han peleado, y así no se romperá el maleficio.",
        "Necesitamos tu ayuda. Ayuda a Lumiere en el comedor y a la señora Potts en la cocina.",
        "Cuando termines, podrás afrontar el último desafío. ¡El orden no importa!"
    };

    public string[] lineasDespues =
    {
        "Recuerda: ayuda a Lumiere en el comedor y a la señora Potts en la cocina."
    };

    // Cuando ya se ha completado lo indicado en "Completado Si", dice esto y NO se lanza el evento
    public CondicionCompletado completadoSi = CondicionCompletado.Ninguna;
    public string[] lineasCompletado = new string[0];

    private string[] actual;
    private int indice;
    private bool cerca;
    private bool hablando;
    private MaquinaEscribir maquina;

    void Start()
    {
        panelDialogo.SetActive(false);
        avisoInteractuar.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cerca = true;
            if (!hablando) avisoInteractuar.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cerca = false;
            avisoInteractuar.SetActive(false);
        }
    }

    void Update()
    {
        if (!Controles.Pulsado(Accion.Interactuar)) return;

        if (!hablando)
        {
            if (cerca) Iniciar();
        }
        else if (maquina != null && maquina.Escribiendo)
        {
            maquina.Completar();
        }
        else
        {
            Siguiente();
        }
    }

    bool YaHablado()
    {
        switch (alTerminar)
        {
            case AccionFinalConversacion.DinDonHablado: return GameState.dinDonHablado;
            case AccionFinalConversacion.BestiaHablada: return GameState.bestiaHablada;
            default: return false;
        }
    }

    bool EstaCompletado()
    {
        switch (completadoSi)
        {
            case CondicionCompletado.Velas: return GameState.velasCompletadas;
            case CondicionCompletado.Cocina: return GameState.cocinaCompletada;
            case CondicionCompletado.ComedorYCocina:
                return GameState.velasCompletadas && GameState.cocinaCompletada;
            case CondicionCompletado.Rosa: return GameState.rosaSalvada;
            default: return false;
        }
    }

    string[] ElegirLineas()
    {
        if (EstaCompletado() && lineasCompletado != null && lineasCompletado.Length > 0)
            return lineasCompletado;

        return YaHablado() ? lineasDespues : lineas;
    }

    void Iniciar()
    {
        hablando = true;
        indice = 0;
        actual = ElegirLineas();

        panelDialogo.SetActive(true);
        avisoInteractuar.SetActive(false);
        player.enabled = false;

        maquina = MaquinaEscribir.De(textoDialogo);
        maquina.Escribir(actual[0]);
    }

    void Siguiente()
    {
        indice++;
        if (indice >= actual.Length)
            Terminar();
        else
            maquina.Escribir(actual[indice]);
    }

    void Terminar()
    {
        hablando = false;
        panelDialogo.SetActive(false);
        player.enabled = true;

        bool completado = (actual == lineasCompletado);

        if (!completado && actual == lineas)
        {
            if (alTerminar == AccionFinalConversacion.DinDonHablado)
                GameState.dinDonHablado = true;
            else if (alTerminar == AccionFinalConversacion.BestiaHablada)
                GameState.bestiaHablada = true;
        }

        if (cerca) avisoInteractuar.SetActive(true);

        // Si ya está todo hecho, no se vuelve a abrir el minijuego
        if (!completado && alAcabarConversacion != null)
            alAcabarConversacion.Invoke();
    }
}