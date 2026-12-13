using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// Conecta el minijuego de la rosa con los 4 dibujos del decorado y crea la secuencia de la cámara
public static class DecoradoPreparacionRosa
{
    [MenuItem("Shards of Tales/Decorado/Preparar el minijuego de la rosa")]
    static void Preparar()
    {
        if (!DecoradoAyuda.EsEscena("SCN_SalaRosa_00", "Minijuego de la rosa")) return;

        Camera cam = Camera.main;
        CameraFollow cf = cam != null ? cam.GetComponent<CameraFollow>() : null;
        GameObject jugador = DecoradoAyuda.Buscar("Player_2D");
        GameObject rosaNpc = DecoradoAyuda.Buscar("Rosa");
        GameObject minijuego = DecoradoAyuda.Buscar("MinijuegoRosa");
        GameObject aviso = DecoradoAyuda.Buscar("Texto_Aviso");

        if (cf == null || jugador == null || rosaNpc == null || minijuego == null || aviso == null)
        {
            EditorUtility.DisplayDialog("Minijuego de la rosa",
                "Faltan objetos de la sala (mira los avisos de la Console), o la Main Camera no tiene Camera Follow.", "Vale");
            return;
        }

        MinijuegoRosa mr = minijuego.GetComponent<MinijuegoRosa>();
        SerializedObject sm = mr != null ? new SerializedObject(mr) : null;
        if (sm == null || sm.FindProperty("spritesRosa") == null || sm.FindProperty("preparacion") == null)
        {
            EditorUtility.DisplayDialog("Minijuego de la rosa",
                "MinijuegoRosa todavía no tiene los campos nuevos. Haz primero el Paso 1.", "Vale");
            return;
        }

        // Los 4 dibujos de la rosa: el normal primero y después los de fallo por orden de número
        List<Transform> candidatos = new List<Transform>();
        GameObject capa = DecoradoAyuda.Buscar("Capa2_Medio_2D", false);
        Transform raizBusqueda = capa != null ? capa.transform : null;

        if (raizBusqueda != null)
        {
            foreach (Transform t in raizBusqueda.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLower();
                if (n.StartsWith("spr_rosa") && (n.Contains("normal") || n.Contains("fallo")))
                    candidatos.Add(t);
            }
        }

        candidatos.Sort((a, b) => Orden(a.name).CompareTo(Orden(b.name)));

        bool encontrados = candidatos.Count == 4;
        if (!encontrados)
        {
            string lista = "";
            foreach (Transform t in candidatos) lista += t.name + ", ";
            Debug.LogWarning("Rosa: he encontrado " + candidatos.Count + " dibujos de la rosa (" + lista +
                ") y necesito 4. Arrástralos tú, en orden, a MinijuegoRosa > Sprites Rosa.");
        }

        // El punto donde se queda la cámara: centrado en la rosa y más cerca
        Vector3 centroRosa = new Vector3(6.28f, 3.3f, 0f);
        if (candidatos.Count > 0)
        {
            Renderer r = candidatos[0].GetComponentInChildren<Renderer>(true);
            centroRosa = r != null ? r.bounds.center : candidatos[0].position;
        }

        GameObject pCamara = PuntoSiNoExiste("Punto_Camara_Rosa",
            new Vector3(centroRosa.x, centroRosa.y + 0.5f, cf.offset.z * 0.6f), 0);

        // La secuencia de la cámara
        GameObject vieja = DecoradoAyuda.Buscar("Preparacion_Rosa", false);
        if (vieja != null) Undo.DestroyObjectImmediate(vieja);

        GameObject go = new GameObject("Preparacion_Rosa");
        Undo.RegisterCreatedObjectUndo(go, "Minijuego de la rosa");

        PreparacionDuelo pd = go.AddComponent<PreparacionDuelo>();
        SerializedObject so = new SerializedObject(pd);
        so.FindProperty("puntoCamara").objectReferenceValue = pCamara.transform;
        so.FindProperty("avisoInteractuar").objectReferenceValue = aviso;
        so.FindProperty("caminantes").arraySize = 0;

        // Mientras la cámara viaja no se puede mover el jugador ni hablar con la rosa
        List<Object> apagar = new List<Object>();
        PlayerPlatformer2D pp = jugador.GetComponent<PlayerPlatformer2D>();
        NPCConversacion conv = rosaNpc.GetComponent<NPCConversacion>();
        if (pp != null) apagar.Add(pp);
        if (conv != null) apagar.Add(conv);

        SerializedProperty desactivar = so.FindProperty("desactivar");
        desactivar.arraySize = apagar.Count;
        for (int i = 0; i < apagar.Count; i++)
            desactivar.GetArrayElementAtIndex(i).objectReferenceValue = apagar[i];

        so.ApplyModifiedProperties();

        // Se conecta todo al minijuego
        sm.FindProperty("preparacion").objectReferenceValue = pd;
        sm.FindProperty("toquesMaximos").intValue = 4;

        SerializedProperty sprites = sm.FindProperty("spritesRosa");
        if (encontrados)
        {
            sprites.arraySize = 4;
            for (int i = 0; i < 4; i++)
                sprites.GetArrayElementAtIndex(i).objectReferenceValue = candidatos[i].gameObject;

            // Solo el normal queda visible al empezar
            for (int i = 0; i < 4; i++)
                candidatos[i].gameObject.SetActive(i == 0);
        }

        sm.ApplyModifiedProperties();

        Selection.activeGameObject = go;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log(encontrados
            ? "Minijuego de la rosa preparado con 4 vidas y los 4 dibujos del decorado."
            : "Minijuego de la rosa preparado, pero faltan los 4 dibujos: mira el aviso de arriba.");
    }

    // El normal va primero; los de fallo, por el número que lleven en el nombre
    static float Orden(string nombre)
    {
        string n = nombre.ToLower();
        if (n.Contains("normal")) return -1f;

        Match m = Regex.Match(n, @"fallo\D*(\d+)");
        return m.Success ? float.Parse(m.Groups[1].Value) : 99f;
    }

    // Un punto invisible con un icono de color para verlo en la Scene; si ya existe, no se mueve
    static GameObject PuntoSiNoExiste(string nombre, Vector3 pos, int icono)
    {
        GameObject g = DecoradoAyuda.Buscar(nombre, false);
        if (g != null) return g;

        g = new GameObject(nombre);
        Undo.RegisterCreatedObjectUndo(g, "Minijuego de la rosa");
        g.transform.position = pos;

        GUIContent c = EditorGUIUtility.IconContent("sv_label_" + icono);
        if (c != null && c.image != null) EditorGUIUtility.SetIconForObject(g, (Texture2D)c.image);

        return g;
    }
}
