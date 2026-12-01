using UnityEngine;
using TMPro;

public class NPCDialogo : MonoBehaviour
{
    public GameObject panelDialogo;
    public TMP_Text textoDialogo;
    public GameObject avisoInteractuar;
    public PlayerPlatformer2D player;

    // Primera vez: te da la flauta
    public string[] lineas =
    {
        "Ay... estoy enfermo y no puedo salir de la torre.",
        "Toma mi flauta, la vas a necesitar.",
        "Mi partitura está en el cofre del primer piso, pero está cerrado.",
        "Busca la llave en el segundo piso.",
        "(Has recibido la flauta)"
    };

    // Ya tienes la flauta, pero aún no la llave
    public string[] lineasDespues =
    {
        "Busca la llave en el segundo piso y abre el cofre del primer piso."
    };

    // Ya tienes la llave, pero aún no la partitura
    public string[] lineasConLlave =
    {
        "¡Has encontrado la llave! Ahora abre el cofre del primer piso.",
        "Dentro está mi partitura. ¡La necesito para atrapar a las ratas!"
    };

    // Ya tienes la partitura
    public string[] lineasConPartitura =
    {
        "¡Mi partitura! Sabía que podrías conseguirla.",
        "Con la flauta y esta melodía, las ratas se quedarán quietas. Toca Do, Mi y Sol, seguidos.",
        "Sal por la puerta de la derecha y atrapa a las cinco ratas del pueblo.",
        "¡Mucha suerte!"
    };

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

    string[] ElegirLineas()
    {
        if (!GameState.tieneFlauta) return lineas;
        if (GameState.tienePartitura) return lineasConPartitura;
        if (GameState.tieneLlave) return lineasConLlave;
        return lineasDespues;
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

        if (actual == lineas)
        {
            GameState.tieneFlauta = true;
            Debug.Log("Flauta obtenida");
        }

        if (cerca) avisoInteractuar.SetActive(true);
    }
}