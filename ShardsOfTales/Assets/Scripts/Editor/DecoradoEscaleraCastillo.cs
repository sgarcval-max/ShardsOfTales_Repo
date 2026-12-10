using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

// Conecta la escalera nueva del castillo: el aviso, el destino y el gestor de la escena
public static class DecoradoEscaleraCastillo
{
    [MenuItem("Shards of Tales/Decorado/Preparar la escalera del castillo")]
    static void Preparar()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Castillo_00", "Escalera del castillo")) return;

        GameObject esc = DecoradoAyuda.Buscar("Escalera_Castillo");
        GameObject mensaje = DecoradoAyuda.Buscar("Texto_Mensaje");
        GameObject manager = DecoradoAyuda.Buscar("CastilloManager");
        if (esc == null || mensaje == null || manager == null) return;

        EscaleraCastillo ec = esc.GetComponent<EscaleraCastillo>();
        CastilloManager cm = manager.GetComponent<CastilloManager>();
        if (ec == null || cm == null)
        {
            EditorUtility.DisplayDialog("Escalera del castillo",
                "Falta el script EscaleraCastillo o CastilloManager en su objeto.", "Vale");
            return;
        }

        SerializedObject so = new SerializedObject(ec);
        SerializedObject sm = new SerializedObject(cm);

        if (so.FindProperty("textoMensaje") == null || sm.FindProperty("escalera") == null)
        {
            EditorUtility.DisplayDialog("Escalera del castillo",
                "Los scripts todavía no tienen los campos nuevos. Haz los Pasos 2 y 3.", "Vale");
            return;
        }

        so.FindProperty("textoMensaje").objectReferenceValue = mensaje.GetComponent<TMP_Text>();
        so.FindProperty("condicion").enumValueIndex = (int)CondicionSalida.BestiaHablada;

        // El mensaje y el destino se copian de la puerta de arriba (si todavía la tiene)
        GameObject puerta = DecoradoAyuda.Buscar("Puerta_Rosa", false);
        if (puerta != null)
        {
            SalidaEscena se = puerta.GetComponent<SalidaEscena>();
            if (se != null)
            {
                SerializedObject sp = new SerializedObject(se);

                string bloqueado = sp.FindProperty("mensajeBloqueado").stringValue;
                string destino = sp.FindProperty("escenaDestino").stringValue;

                if (!string.IsNullOrEmpty(bloqueado)) so.FindProperty("mensajeBloqueado").stringValue = bloqueado;
                if (!string.IsNullOrEmpty(destino)) so.FindProperty("escenaDestino").stringValue = destino;
                so.FindProperty("adelante").boolValue = sp.FindProperty("adelante").boolValue;

                // Esa puerta ya no se usa: ahora se entra subiendo por la escalera
                Undo.RecordObject(se, "Escalera del castillo");
                se.enabled = false;
            }
        }

        so.ApplyModifiedProperties();

        sm.FindProperty("escalera").objectReferenceValue = ec;
        sm.ApplyModifiedProperties();

        Selection.activeGameObject = esc;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Escalera del castillo preparada.");
    }
}