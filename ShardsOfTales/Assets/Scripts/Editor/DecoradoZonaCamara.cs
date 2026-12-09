using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Crea la zona de cámara del piso 3 de la torre y el punto donde se queda la cámara
public static class DecoradoZonaCamara
{
    [MenuItem("Shards of Tales/Decorado/Crear zona de cámara del piso 3 (torre)")]
    static void Crear()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Flautista_00", "Zona de cámara")) return;

        Camera cam = Camera.main;
        CameraFollow cf = cam != null ? cam.GetComponent<CameraFollow>() : null;
        if (cf == null)
        {
            EditorUtility.DisplayDialog("Zona de cámara",
                "La Main Camera no tiene el componente Camera Follow.", "Vale");
            return;
        }

        // Piso 3: el suelo está en y = 24,3 y el techo en y = 38,4
        float sueloY = 24.3f;
        float techoY = 38.4f;

        // Se borra la zona anterior si ya existía
        GameObject vieja = DecoradoAyuda.Buscar("Zona_Camara_Piso3", false);
        if (vieja != null) Undo.DestroyObjectImmediate(vieja);

        // El punto de la cámara: en medio del piso, a la misma distancia de siempre
        GameObject punto = DecoradoAyuda.Punto("Punto_Camara_Piso3",
            new Vector3(0f, (sueloY + techoY) * 0.5f, cf.offset.z));

        // La zona: todo el piso 3, desde justo sobre el suelo hasta el techo
        GameObject zona = new GameObject("Zona_Camara_Piso3");
        Undo.RegisterCreatedObjectUndo(zona, "Zona de cámara");
        zona.transform.position = Vector3.zero;

        float baseY = sueloY + 1.9f;
        BoxCollider bc = zona.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.center = new Vector3(0f, (baseY + techoY) * 0.5f, 0f);
        bc.size = new Vector3(17.4f, techoY - baseY, 6f);

        ZonaCamara zc = zona.AddComponent<ZonaCamara>();
        SerializedObject so = new SerializedObject(zc);
        so.FindProperty("puntoCamara").objectReferenceValue = punto.transform;
        so.ApplyModifiedProperties();

        float alto = 2f * Mathf.Abs(cf.offset.z) * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        Debug.Log("Zona de cámara creada. La pantalla enseña " + alto.ToString("0.0") +
                  " de alto y el piso 3 mide " + (techoY - sueloY).ToString("0.0") + ".");

        Selection.activeGameObject = zona;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }
}
