using UnityEngine;
using TMPro;
using System.Collections;

// Secuencia de entrada de la cueva: espera unos segundos, la cámara viaja hasta los niños y el
// flautista, hablan los niños y luego el flautista, y la cámara vuelve al jugador.
public class IntroCueva : MonoBehaviour
{
    public bool jugarSecuencia = true;       // desmárcala para saltarte la secuencia
    public PlayerPlatformer2D player;
    public Transform puntoCamara;            // dónde se queda la cámara mientras hablan
    public GameObject panelDialogo;
    public TMP_Text textoDialogo;

    public float esperaInicial = 2.5f;       // segundos antes de que la cámara se mueva
    public float tiempoMaximoViaje = 4f;     // por si la cámara tarda mucho en llegar
    public float tiempoVuelta = 1.5f;        // segundos que tarda la cámara en volver al jugador

    public string[] lineasNinos = new string[0];
    public string[] lineasFlautista = new string[0];

    IEnumerator Start()
    {
        if (!jugarSecuencia) yield break;

        CameraFollow cam = Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
        if (cam == null || puntoCamara == null || player == null ||
            panelDialogo == null || textoDialogo == null)
        {
            Debug.LogWarning("IntroCueva: faltan referencias. Usa Shards of Tales > Decorado > Crear la secuencia de entrada de la cueva.");
            yield break;
        }

        player.enabled = false;
        panelDialogo.SetActive(false);

        // 1. Se espera un momento
        yield return new WaitForSeconds(esperaInicial);

        // 2. La cámara viaja hasta los niños
        cam.FijarEn(puntoCamara);

        float t = 0f;
        while (t < tiempoMaximoViaje &&
               (cam.transform.position - puntoCamara.position).sqrMagnitude > 0.04f)
        {
            t += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(0.4f);

        // 3. Hablan los niños y luego el flautista
        yield return Decir(lineasNinos);
        yield return Decir(lineasFlautista);

        // 4. La cámara vuelve al jugador
        cam.Liberar(puntoCamara);
        yield return new WaitForSeconds(tiempoVuelta);

        player.enabled = true;
    }

    // Enseña las frases una a una; con E se completa la frase o se pasa a la siguiente
    IEnumerator Decir(string[] lineas)
    {
        if (lineas == null || lineas.Length == 0) yield break;

        panelDialogo.SetActive(true);
        MaquinaEscribir maquina = MaquinaEscribir.De(textoDialogo);

        for (int i = 0; i < lineas.Length; i++)
        {
            maquina.Escribir(lineas[i]);
            yield return null;   // un fotograma, para que no cuente la tecla anterior

            while (true)
            {
                if (Controles.Pulsado(Accion.Interactuar))
                {
                    if (maquina.Escribiendo) maquina.Completar();
                    else break;
                }

                yield return null;
            }
        }

        panelDialogo.SetActive(false);
    }
}
