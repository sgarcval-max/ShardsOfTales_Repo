using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

// Crea la secuencia de entrada de la cueva y el punto donde se queda la cámara
public static class DecoradoIntroCueva
{
    [MenuItem("Shards of Tales/Decorado/Crear la secuencia de entrada de la cueva")]
    static void Crear()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Cueva_00", "Secuencia de la cueva")) return;

        Camera cam = Camera.main;
        CameraFollow cf = cam != null ? cam.GetComponent<CameraFollow>() : null;
        GameObject jugador = DecoradoAyuda.Buscar("Player_2D");
        GameObject panel = DecoradoAyuda.Buscar("Panel_Dialogo");
        GameObject texto = DecoradoAyuda.Buscar("Texto_Dialogo");

        if (cf == null || jugador == null || panel == null || texto == null)
        {
            EditorUtility.DisplayDialog("Secuencia de la cueva",
                "Faltan Player_2D, Panel_Dialogo, Texto_Dialogo, o la Main Camera no tiene Camera Follow.", "Vale");
            return;
        }

        // Si ya existía, se rehace
        GameObject vieja = DecoradoAyuda.Buscar("Intro_Cueva", false);
        if (vieja != null) Undo.DestroyObjectImmediate(vieja);

        // El punto de la cámara: junto a los niños y el flautista, más cerca que la cámara normal
        GameObject punto = DecoradoAyuda.Punto("Punto_Camara_Ninos",
            new Vector3(9f, 2.4f, cf.offset.z * 0.6f));

        GameObject go = new GameObject("Intro_Cueva");
        Undo.RegisterCreatedObjectUndo(go, "Secuencia de la cueva");

        IntroCueva ic = go.AddComponent<IntroCueva>();
        SerializedObject so = new SerializedObject(ic);
        so.FindProperty("player").objectReferenceValue = jugador.GetComponent<PlayerPlatformer2D>();
        so.FindProperty("puntoCamara").objectReferenceValue = punto.transform;
        so.FindProperty("panelDialogo").objectReferenceValue = panel;
        so.FindProperty("textoDialogo").objectReferenceValue = texto.GetComponent<TMP_Text>();

        PonerLineas(so.FindProperty("lineasNinos"), new[]
        {
            "Niño: ¡Ayúdanos! El flautista nos hechizó con su melodía y no podemos movernos.",
            "Niña: Tengo miedo... Quiero volver a casa con mi mamá.",
            "Niño: Tú puedes vencerlo. ¡Toca mejor que él!"
        });

        PonerLineas(so.FindProperty("lineasFlautista"), new[]
        {
            "Flautista: ¡Silencio, niños! Alguien se acerca a mi cueva...",
            "Flautista: Ja, ja, ja... Que venga. Nadie me quita mi música."
        });

        so.ApplyModifiedProperties();

        Selection.activeGameObject = go;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Secuencia de la cueva creada.");
    }

    static void PonerLineas(SerializedProperty p, string[] lineas)
    {
        p.arraySize = lineas.Length;
        for (int i = 0; i < lineas.Length; i++)
            p.GetArrayElementAtIndex(i).stringValue = lineas[i];
    }
}