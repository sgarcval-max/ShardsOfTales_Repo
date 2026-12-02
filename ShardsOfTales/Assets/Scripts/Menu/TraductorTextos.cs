using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;
using System.Text;

// Pone en el idioma elegido todos los textos que salen en pantalla.
// También cambia "Pulsa E" por la tecla que haya elegido el jugador.
public class TraductorTextos : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Crear()
    {
        GameObject go = new GameObject("TraductorTextos");
        DontDestroyOnLoad(go);
        go.AddComponent<TraductorTextos>();
    }

    // Texto que ya hemos procesado en cada objeto, para no repetir el trabajo
    private readonly Dictionary<int, string> procesados = new Dictionary<int, string>();

    void OnEnable()
    {
        Idioma.AlCambiar += Reiniciar;
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDisable()
    {
        Idioma.AlCambiar -= Reiniciar;
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    void Reiniciar()
    {
        procesados.Clear();
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        procesados.Clear();
    }

    void LateUpdate()
    {
        TMP_Text[] textos = FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);

        foreach (TMP_Text t in textos)
        {
            string actual = t.text;
            if (string.IsNullOrEmpty(actual)) continue;

            int id = t.GetInstanceID();
            string visto;
            if (procesados.TryGetValue(id, out visto) && visto == actual) continue;

            string nuevo = Procesar(actual);
            if (nuevo != actual) t.text = nuevo;
            procesados[id] = nuevo;
        }
    }

    string Procesar(string texto)
    {
        string interactuar = Controles.TextoAccion(Accion.Interactuar);
        string interactuarEn = Idioma.EnIngles(interactuar);

        string saltar = Controles.TextoAccion(Accion.Saltar).ToUpper();
        string saltarEn = Idioma.EnIngles(Controles.TextoAccion(Accion.Saltar)).ToUpper();

        // 1. Volvemos a la tecla de fábrica, para poder traducir
        if (interactuar != "E")
        {
            texto = texto.Replace("Pulsa " + interactuar + " ", "Pulsa E ")
                         .Replace("Press " + interactuarEn + " ", "Press E ");
        }

        if (saltar != "ESPACIO")
        {
            texto = texto.Replace("Pulsa " + saltar, "Pulsa ESPACIO")
                         .Replace("Press " + saltarEn, "Press SPACE");
        }

        // 2. Traducimos
        string r = Idioma.Traducir(texto);

        // 3. Ponemos la tecla que haya elegido el jugador
        if (interactuar != "E")
        {
            string nombre = Idioma.EsIngles ? interactuarEn : interactuar;
            r = r.Replace("Pulsa E ", "Pulsa " + nombre + " ")
                 .Replace("Press E ", "Press " + nombre + " ");
        }

        if (saltar != "ESPACIO")
        {
            string nombre = Idioma.EsIngles ? saltarEn : saltar;
            r = r.Replace("Pulsa ESPACIO", "Pulsa " + nombre)
                 .Replace("Press SPACE", "Press " + nombre);
        }

        return r;
    }

    // Al parar el juego en el editor, lista los textos que faltan por traducir
    void OnApplicationQuit()
    {
        if (!Application.isEditor || Idioma.SinTraducir.Count == 0) return;

        StringBuilder sb = new StringBuilder();
        foreach (string s in Idioma.SinTraducir)
            sb.AppendLine(s.Replace("\n", " "));

        Debug.LogWarning("Textos sin traducir (" + Idioma.SinTraducir.Count + "):\n" + sb);
    }
}
