using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

// Pone los límites de la cámara en las escenas de los niveles
public static class LimitesCamara
{
    struct Limite
    {
        public string escena;
        public Vector2 min;
        public Vector2 max;

        public Limite(string escena, float x0, float y0, float x1, float y1)
        {
            this.escena = escena;
            min = new Vector2(x0, y0);
            max = new Vector2(x1, y1);
        }
    }

    // El rectángulo del escenario que sí tiene decorado: (x mínima, y mínima, x máxima, y máxima)
    static readonly Limite[] Todos =
    {
        new Limite("SCN_Flautista_00", -8.3f, 0f, 8.3f, 38.4f),
        new Limite("SCN_Pueblo_00", -25.3f, 0f, 25.3f, 30f),
        new Limite("SCN_Bosque_00", -35f, 0f, 35f, 30f),
        new Limite("SCN_Cueva_00", -13.1f, 0f, 13.1f, 14f),
        new Limite("SCN_Castillo_00", -8.7f, 0f, 8.7f, 10.1f),
        new Limite("SCN_Comedor_00", -8.4f, 0f, 8.4f, 10.1f),
        new Limite("SCN_Cocina_00", -11.5f, 0f, 11.5f, 14f),
        new Limite("SCN_SalaRosa_00", -8.4f, 0f, 8.4f, 11.5f)
    };

    [MenuItem("Shards of Tales/Herramientas/Poner límites de cámara en los niveles")]
    static void PonerTodos()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        string escenaInicial = EditorSceneManager.GetActiveScene().path;
        int hechas = 0;

        foreach (Limite l in Todos)
        {
            string ruta = BuscarEscena(l.escena);
            if (ruta == null)
            {
                Debug.LogWarning("Límites: no encuentro la escena " + l.escena);
                continue;
            }

            UnityEngine.SceneManagement.Scene escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);

            Camera cam = Camera.main;
            CameraFollow cf = cam != null ? cam.GetComponent<CameraFollow>() : null;
            if (cf == null)
            {
                Debug.LogWarning("Límites: " + l.escena + " no tiene Camera Follow en la Main Camera. La salto.");
                continue;
            }

            SerializedObject so = new SerializedObject(cf);
            so.FindProperty("usarLimites").boolValue = true;
            so.FindProperty("limiteMin").vector2Value = l.min;
            so.FindProperty("limiteMax").vector2Value = l.max;
            so.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
            hechas++;
        }

        if (!string.IsNullOrEmpty(escenaInicial))
            EditorSceneManager.OpenScene(escenaInicial);

        Debug.Log("Límites de cámara puestos en " + hechas + " escenas.");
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
