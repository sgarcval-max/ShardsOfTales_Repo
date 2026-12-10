using UnityEngine;
using TMPro;
using System.Collections;

// La escalera del castillo:
//  - Al pulsar arriba junto al pie, el jugador sube solo (la cámara se queda abajo) y, al llegar
//    arriba, se cambia de escena. Si aún no se puede entrar, sale un aviso y no sube.
//  - Al volver de esa sala, el jugador aparece arriba y baja solo hasta el pie, y la cámara
//    vuelve a seguirle.
public class EscaleraCastillo : MonoBehaviour
{
    public PlayerPlatformer2D player;
    public Transform pie;           // centro del jugador al pie de la escalera
    public Transform cima;          // centro del jugador al final de los escalones
    public Transform descansillo;   // dónde queda el jugador arriba

    public string escenaDestino = "SCN_SalaRosa_00";
    public bool adelante = true;
    public CondicionSalida condicion = CondicionSalida.BestiaHablada;
    public string mensajeBloqueado = "Aún no puedes entrar. Habla primero con la Bestia.";
    public TMP_Text textoMensaje;

    public float velocidad = 5f;
    public float radioPie = 1.8f;           // a qué distancia del pie se puede empezar a subir
    public float esperaAntesDeBajar = 0.9f; // al volver, cuánto se espera antes de bajar

    private bool ocupado;
    private Coroutine rutinaMensaje;
    private GameObject puntoCamara;

    void Update()
    {
        if (ocupado || player == null || !player.enabled || Time.timeScale <= 0f) return;
        if (!Controles.Pulsado(Accion.Arriba)) return;

        Vector3 p = player.transform.position;
        bool alPie = Mathf.Abs(p.x - pie.position.x) <= radioPie && p.y < pie.position.y + 1.5f;
        if (!alPie) return;

        if (!CondicionCumplida())
        {
            MostrarTemporal(mensajeBloqueado);
            return;
        }

        StartCoroutine(Subir());
    }

    bool CondicionCumplida()
    {
        switch (condicion)
        {
            case CondicionSalida.RatonesCapturados: return GameState.ratonesCompletados;
            case CondicionSalida.NinoSordoAyudado: return GameState.ninoSordoAyudado;
            case CondicionSalida.DinDonHablado: return GameState.dinDonHablado;
            case CondicionSalida.BestiaHablada: return GameState.bestiaHablada;
            default: return true;
        }
    }

    // ---------- Subir ----------

    IEnumerator Subir()
    {
        ocupado = true;
        player.enabled = false;
        OcultarMensaje();

        // La cámara se queda donde está, abajo
        FijarCamara(Camara());

        yield return Recorrer(new[] { pie.position, cima.position, descansillo.position });

        yield return new WaitForSeconds(0.15f);
        TransicionPagina.IrA(escenaDestino, adelante);
    }

    // ---------- Bajar (lo llama CastilloManager al volver de la sala de la rosa) ----------

    public void EmpezarBajando()
    {
        StartCoroutine(Bajar());
    }

    IEnumerator Bajar()
    {
        ocupado = true;
        player.enabled = false;

        // La cámara empieza abajo, donde estaría si el jugador estuviera al pie de la escalera
        CameraFollow cam = Camara();
        if (cam != null)
        {
            cam.transform.position = cam.PosicionPara(pie.position);
            FijarCamara(cam);
        }

        yield return new WaitForSeconds(esperaAntesDeBajar);
        yield return Recorrer(new[] { descansillo.position, cima.position, pie.position });

        // Vuelve el control, y la cámara vuelve a seguir al jugador
        SoltarCamara();
        player.enabled = true;
        ocupado = false;
    }

    // ---------- Movimiento del jugador por la escalera ----------

    IEnumerator Recorrer(Vector3[] ruta)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Transform t = player.transform;

        for (int i = 0; i < ruta.Length; i++)
        {
            float vel = i == 0 ? 9f : velocidad;
            Vector3 destino = new Vector3(ruta[i].x, ruta[i].y, t.position.z);

            if (player.sprite != null && Mathf.Abs(destino.x - t.position.x) > 0.05f)
                player.sprite.flipX = destino.x < t.position.x;

            while ((t.position - destino).sqrMagnitude > 0.0001f)
            {
                t.position = Vector3.MoveTowards(t.position, destino, vel * Time.deltaTime);
                yield return null;
            }
        }

        if (cc != null) cc.enabled = true;
    }

    // ---------- Cámara ----------

    CameraFollow Camara()
    {
        return Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
    }

    void FijarCamara(CameraFollow cam)
    {
        if (cam == null) return;

        if (puntoCamara != null) Destroy(puntoCamara);
        puntoCamara = new GameObject("Camara_Escalera");
        puntoCamara.transform.position = cam.transform.position;
        cam.FijarEn(puntoCamara.transform);
    }

    void SoltarCamara()
    {
        CameraFollow cam = Camara();
        if (cam != null && puntoCamara != null) cam.Liberar(puntoCamara.transform);
        if (puntoCamara != null) Destroy(puntoCamara);
    }

    // ---------- Mensaje de "aún no puedes entrar" ----------

    void MostrarTemporal(string texto)
    {
        if (textoMensaje == null) return;

        textoMensaje.text = texto;
        textoMensaje.gameObject.SetActive(true);

        if (rutinaMensaje != null) StopCoroutine(rutinaMensaje);
        rutinaMensaje = StartCoroutine(OcultarTras(2.5f));
    }

    void OcultarMensaje()
    {
        if (rutinaMensaje != null) StopCoroutine(rutinaMensaje);
        if (textoMensaje != null) textoMensaje.gameObject.SetActive(false);
    }

    IEnumerator OcultarTras(float segundos)
    {
        yield return new WaitForSeconds(segundos);
        textoMensaje.gameObject.SetActive(false);
    }
}