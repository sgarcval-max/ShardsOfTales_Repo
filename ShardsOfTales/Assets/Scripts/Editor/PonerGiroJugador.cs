using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

// Pone el giro del dibujo en el jugador de todos los niveles
public static class PonerGiroJugador
{
    static readonly string[] Escenas =
    {
        "SCN_Flautista_00", "SCN_Pueblo_00", "SCN_Bosque_00", "SCN_Cueva_00",
        "SCN_Castillo_00", "SCN_Comedor_00", "SCN_Cocina_00", "SCN_SalaRosa_00"
    };

    [MenuItem("Shards of Tales/Herramientas/Giro del jugador: el dibujo mira a la DERECHA")]
    static void Derecha()
    {
        Poner(true);
    }

    [MenuItem("Shards of Tales/Herramientas/Giro del jugador: el dibujo mira a la IZQUIERDA")]
    static void Izquierda()
    {
        Poner(false);
    }

    static void Poner(bool miraALaDerecha)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        string inicial = EditorSceneManager.GetActiveScene().path;
        int hechas = 0;

        foreach (string nombre in Escenas)
        {
            string ruta = BuscarEscena(nombre);
            if (ruta == null)
            {
                Debug.LogWarning("Giro: no encuentro la escena " + nombre);
                continue;
            }

            UnityEngine.SceneManagement.Scene escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);

            GameObject jugador = DecoradoAyuda.Buscar("Player_2D", false);
            if (jugador == null) jugador = DecoradoAyuda.Buscar("Player_Cocina", false);
            if (jugador == null)
            {
                Debug.LogWarning("Giro: " + nombre + " no tiene Player_2D ni Player_Cocina.");
                continue;
            }

            MirarDondeVa m = jugador.GetComponent<MirarDondeVa>();
            if (m == null) m = jugador.AddComponent<MirarDondeVa>();

            SerializedObject so = new SerializedObject(m);
            so.FindProperty("imagenMiraALaDerecha").boolValue = miraALaDerecha;
            so.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
            hechas++;
        }

        if (!string.IsNullOrEmpty(inicial))
            EditorSceneManager.OpenScene(inicial);

        Debug.Log("Giro del jugador puesto en " + hechas + " escenas (dibujo mira a la " +
                  (miraALaDerecha ? "derecha" : "izquierda") + ").");
    }

    static string BuscarEscena(string nombre)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Scene " + nombre))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(ruta) == nombre) return ruta;
        }

        return null;
    }
}
