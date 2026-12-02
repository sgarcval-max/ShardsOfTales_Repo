using UnityEngine;
using TMPro;
using System.Collections;

// Escribe un texto letra a letra. Se pone solo en el texto del diálogo.
public class MaquinaEscribir : MonoBehaviour
{
    // Letras por segundo (más alto = más rápido)
    public static float CaracteresPorSegundo = 45f;

    const float PausaPunto = 0.2f;
    const float PausaComa = 0.09f;

    private TMP_Text texto;
    private Coroutine rutina;

    public bool Escribiendo { get; private set; }

    public static MaquinaEscribir De(TMP_Text t)
    {
        MaquinaEscribir m = t.GetComponent<MaquinaEscribir>();
        if (m == null) m = t.gameObject.AddComponent<MaquinaEscribir>();
        m.texto = t;
        return m;
    }

    // El objeto del texto tiene que estar activo antes de llamar a este método
    public void Escribir(string contenido)
    {
        if (rutina != null) StopCoroutine(rutina);

        texto.text = Idioma.T(contenido);
        texto.maxVisibleCharacters = 0;
        rutina = StartCoroutine(Rutina());
    }

    // Enseña de golpe lo que falte por escribir
    public void Completar()
    {
        if (rutina != null) StopCoroutine(rutina);
        rutina = null;

        if (texto != null) texto.maxVisibleCharacters = 99999;
        Escribiendo = false;
    }

    void OnDisable()
    {
        if (texto != null) texto.maxVisibleCharacters = 99999;
        Escribiendo = false;
        rutina = null;
    }

    IEnumerator Rutina()
    {
        Escribiendo = true;
        texto.ForceMeshUpdate();

        int total = texto.textInfo.characterCount;
        float intervalo = 1f / Mathf.Max(1f, CaracteresPorSegundo);

        int visibles = 0;
        float acumulado = 0f;

        while (visibles < total)
        {
            acumulado += Time.unscaledDeltaTime;

            while (visibles < total)
            {
                float coste = intervalo + PausaAntes(visibles);
                if (acumulado < coste) break;

                acumulado -= coste;
                visibles++;
            }

            texto.maxVisibleCharacters = visibles;
            yield return null;
        }

        texto.maxVisibleCharacters = 99999;
        Escribiendo = false;
        rutina = null;
    }

    // Pausa que se hace antes de enseñar el carácter k, según el anterior
    float PausaAntes(int k)
    {
        if (k <= 0) return 0f;

        char c = texto.textInfo.characterInfo[k - 1].character;
        if (c == '.' || c == '!' || c == '?' || c == ':' || c == ';') return PausaPunto;
        if (c == ',') return PausaComa;
        return 0f;
    }
}