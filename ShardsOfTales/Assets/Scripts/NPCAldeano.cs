using UnityEngine;
using TMPro;

public enum ItemEntrega
{
    Ninguno,
    Papel,
    Boligrafo
}

// Un habitante del pueblo: charla según el progreso y, si toca, te entrega un objeto
public class NPCAldeano : MonoBehaviour
{
    public GameObject panelDialogo;
    public TMP_Text textoDialogo;
    public GameObject avisoInteractuar;
    public MonoBehaviour player;

    public ItemEntrega entrega = ItemEntrega.Ninguno;

    public string[] lineasRatas = new string[0];       // mientras quedan ratas
    public string[] lineasSinRatas = new string[0];    // cuando ya se han capturado todas
    public string[] lineasEntrega = new string[0];     // cuando toca darte el objeto
    public string[] lineasDespues = new string[0];     // después de darte el objeto

    const string PistaAmbos = "(Ya tienes el papel y el bolígrafo. ¡Vuelve con el niño sordo!)";

    private string[] actual;
    private int indice;
    private bool cerca;
    private bool hablando;
    private bool entregando;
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

    bool TieneItem()
    {
        if (entrega == ItemEntrega.Papel) return GameState.tienePapel;
        if (entrega == ItemEntrega.Boligrafo) return GameState.tieneBoligrafo;
        return false;
    }

    // Toca entregar si ya has hablado con el niño sordo y aún no tienes el objeto
    bool EntregaDisponible()
    {
        return entrega != ItemEntrega.Ninguno &&
               GameState.ninoSordoHablado &&
               !TieneItem() &&
               lineasEntrega.Length > 0;
    }

    string[] ElegirLineas()
    {
        entregando = false;

        if (EntregaDisponible())
        {
            entregando = true;

            bool tieneElOtro = entrega == ItemEntrega.Papel ? GameState.tieneBoligrafo : GameState.tienePapel;
            if (!tieneElOtro) return lineasEntrega;

            // Si ya tienes el otro objeto, se añade una pista al final
            string[] conPista = new string[lineasEntrega.Length + 1];
            lineasEntrega.CopyTo(conPista, 0);
            conPista[conPista.Length - 1] = PistaAmbos;
            return conPista;
        }

        if (TieneItem() && lineasDespues.Length > 0) return lineasDespues;
        if (GameState.ratonesCompletados && lineasSinRatas.Length > 0) return lineasSinRatas;
        return lineasRatas.Length > 0 ? lineasRatas : lineasSinRatas;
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

        if (entregando)
        {
            if (entrega == ItemEntrega.Papel) GameState.tienePapel = true;
            else if (entrega == ItemEntrega.Boligrafo) GameState.tieneBoligrafo = true;
            entregando = false;
        }

        if (cerca) avisoInteractuar.SetActive(true);
    }
}
