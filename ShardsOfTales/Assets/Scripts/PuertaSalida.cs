using UnityEngine;
using TMPro;
using System.Collections;

public class PuertaSalida : MonoBehaviour
{
    public TMP_Text textoMensaje;
    public string escenaDestino = "SCN_Pueblo_00";

    private bool cerca;
    private Coroutine rutina;

    void Start()
    {
        textoMensaje.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cerca = true;
            Mostrar("Pulsa E para abrir la puerta");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cerca = false;
            if (rutina != null) StopCoroutine(rutina);
            textoMensaje.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (cerca && Controles.Pulsado(Accion.Interactuar))
        {
            if (GameState.tienePartitura)
            {
                textoMensaje.gameObject.SetActive(false);
                TransicionPagina.IrA(escenaDestino, true);
            }
            else
            {
                Mostrar("La puerta est� cerrada. Falta la partitura.");
                if (rutina != null) StopCoroutine(rutina);
                rutina = StartCoroutine(Ocultar());
            }
        }
    }

    void Mostrar(string texto)
    {
        textoMensaje.text = texto;
        textoMensaje.gameObject.SetActive(true);
    }

    IEnumerator Ocultar()
    {
        yield return new WaitForSeconds(2.5f);
        textoMensaje.gameObject.SetActive(false);
    }
}