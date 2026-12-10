using UnityEngine;
using TMPro;
using System.Collections;

public class CastilloManager : MonoBehaviour
{
    public Transform player;
    public GameObject bestia;
    public TMP_Text textoMensaje;
    public EscaleraCastillo escalera;

    // Dónde aparece el jugador según la puerta: inicio, puerta del comedor, (libre),
    // y lo alto de la escalera (sala de la rosa)
    public float[] posicionesX = { -2f, 6.6f, 6.6f, 4.5f };
    public float[] posicionesY = { 1f, 1f, 1f, 8.8f };
    public Vector3 offsetCamara = new Vector3(0f, 2.5f, -9f);

    public bool forzarMinijuegosParaPruebas = false;

    void Awake()
    {
        if (forzarMinijuegosParaPruebas)
        {
            GameState.dinDonHablado = true;
            GameState.velasCompletadas = true;
            GameState.cocinaCompletada = true;
        }
    }

    void Start()
    {
        int indice = Mathf.Clamp(GameState.spawnCastillo, 0, posicionesX.Length - 1);
        GameState.spawnCastillo = 0;

        float y = indice < posicionesY.Length ? posicionesY[indice] : 1f;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.position = new Vector3(posicionesX[indice], y, 0f);
        if (cc != null) cc.enabled = true;

        Camera cam = Camera.main;
        if (cam != null) cam.transform.position = player.position + offsetCamara;

        // Al volver de la sala de la rosa, el jugador baja solo por la escalera
        if (indice == 3 && escalera != null) escalera.EmpezarBajando();

        bool listos = GameState.velasCompletadas && GameState.cocinaCompletada;
        bestia.SetActive(listos);

        if (listos && !GameState.bestiaHablada)
            StartCoroutine(AvisoBestia());
    }

    IEnumerator AvisoBestia()
    {
        yield return new WaitForSeconds(1.2f);

        textoMensaje.text = "¡Comedor y cocina listos!\nLa Bestia quiere hablar contigo.";
        textoMensaje.gameObject.SetActive(true);
        yield return new WaitForSeconds(3.5f);
        textoMensaje.gameObject.SetActive(false);
    }
}