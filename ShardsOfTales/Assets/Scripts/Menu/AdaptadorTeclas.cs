using UnityEngine;
using TMPro;

public class AdaptadorTeclas : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Crear()
    {
        GameObject go = new GameObject("AdaptadorTeclas");
        DontDestroyOnLoad(go);
        go.AddComponent<AdaptadorTeclas>();
    }

    // Cambia "Pulsa E ..." por la tecla que haya elegido el jugador
    void LateUpdate()
    {
        string tecla = Controles.TextoAccion(Accion.Interactuar);
        string saltar = Controles.TextoAccion(Accion.Saltar).ToUpper();

        // Con los controles por defecto no hay nada que cambiar
        if (tecla == "E" && saltar == "ESPACIO") return;

        TMP_Text[] textos = FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);
        foreach (TMP_Text t in textos)
        {
            string s = t.text;
            if (string.IsNullOrEmpty(s)) continue;

            if (s.Contains("Pulsa E "))
                t.text = s.Replace("Pulsa E ", "Pulsa " + tecla + " ");
            else if (s.Contains("Pulsa ESPACIO"))
                t.text = s.Replace("Pulsa ESPACIO", "Pulsa " + saltar);
        }
    }
}
