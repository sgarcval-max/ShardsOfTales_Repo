using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

// Crea la secuencia de antes del duelo de la cueva y los puntos a los que van la cámara y los personajes
public static class DecoradoPreparacionDuelo
{
    [MenuItem("Shards of Tales/Decorado/Crear la preparación del duelo (cueva)")]
    static void Crear()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Cueva_00", "Preparación del duelo")) return;

        Camera cam = Camera.main;
        CameraFollow cf = cam != null ? cam.GetComponent<CameraFollow>() : null;
        GameObject jugador = DecoradoAyuda.Buscar("Player_2D");
        GameObject flautista = DecoradoAyuda.Buscar("Flautista");
        GameObject ninos = DecoradoAyuda.Buscar("Ninos_Capturados");
        GameObject duelo = DecoradoAyuda.Buscar("DueloRitmo");
        GameObject aviso = DecoradoAyuda.Buscar("Texto_Aviso");

        if (cf == null || jugador == null || flautista == null || ninos == null || duelo == null || aviso == null)
        {
            EditorUtility.DisplayDialog("Preparación del duelo",
                "Faltan objetos de la cueva (mira los avisos de la Console), o la Main Camera no tiene Camera Follow.", "Vale");
            return;
        }

        DueloRitmo dr = duelo.GetComponent<DueloRitmo>();
        if (dr == null || new SerializedObject(dr).FindProperty("preparacion") == null)
        {
            EditorUtility.DisplayDialog("Preparación del duelo",
                "DueloRitmo todavía no tiene el campo Preparacion. Haz primero el Paso 2.", "Vale");
            return;
        }

        // Los dibujos de los niños (los hijos de Ninos_Capturados)
        SpriteRenderer[] dibujosNinos = ninos.GetComponentsInChildren<SpriteRenderer>();
        if (dibujosNinos.Length == 0)
        {
            EditorUtility.DisplayDialog("Preparación del duelo",
                "Ninos_Capturados no tiene dibujos (Sprite Renderer) dentro.", "Vale");
            return;
        }

        // Los tres puntos de cada uno y el de la cámara. Si ya existen, se respetan donde los hayas puesto.
        GameObject pCamara = PuntoSiNoExiste("Punto_Duelo_Camara", new Vector3(8.6f, 2.6f, cf.offset.z * 0.6f), 0);
        GameObject pJugador = PuntoSiNoExiste("Punto_Duelo_Jugador", new Vector3(6.8f, 1f, 0f), 1);
        GameObject pFlautista = PuntoSiNoExiste("Punto_Duelo_Flautista", new Vector3(10.4f, 1f, 0f), 2);

        GameObject[] pNinos = new GameObject[dibujosNinos.Length];
        for (int i = 0; i < pNinos.Length; i++)
            pNinos[i] = PuntoSiNoExiste("Punto_Duelo_Nino_" + (i + 1), new Vector3(11.4f + 0.7f * i, 1f, 0f), 3);

        // Todos giran el dibujo hacia donde caminan
        PonerGiro(flautista);
        foreach (SpriteRenderer sr in dibujosNinos) PonerGiro(sr.gameObject);

        // La secuencia
        GameObject vieja = DecoradoAyuda.Buscar("Preparacion_Duelo", false);
        if (vieja != null) Undo.DestroyObjectImmediate(vieja);

        GameObject go = new GameObject("Preparacion_Duelo");
        Undo.RegisterCreatedObjectUndo(go, "Preparación del duelo");

        PreparacionDuelo pd = go.AddComponent<PreparacionDuelo>();
        SerializedObject so = new SerializedObject(pd);

        so.FindProperty("puntoCamara").objectReferenceValue = pCamara.transform;
        so.FindProperty("avisoInteractuar").objectReferenceValue = aviso;

        // Qué se apaga mientras dura: el jugador y las dos conversaciones
        List<Object> apagar = new List<Object>();
        PlayerPlatformer2D pp = jugador.GetComponent<PlayerPlatformer2D>();
        NPCConversacion convFlautista = flautista.GetComponent<NPCConversacion>();
        NPCConversacion convNinos = ninos.GetComponent<NPCConversacion>();
        if (pp != null) apagar.Add(pp);
        if (convFlautista != null) apagar.Add(convFlautista);
        if (convNinos != null) apagar.Add(convNinos);

        SerializedProperty desactivar = so.FindProperty("desactivar");
        desactivar.arraySize = apagar.Count;
        for (int i = 0; i < apagar.Count; i++)
            desactivar.GetArrayElementAtIndex(i).objectReferenceValue = apagar[i];

        // Quién camina a dónde (el jugador, el flautista y cada niño)
        SerializedProperty lista = so.FindProperty("caminantes");
        lista.arraySize = 2 + dibujosNinos.Length;

        PonerCaminante(lista.GetArrayElementAtIndex(0), jugador.transform, pJugador.transform, 4f,
            PreparacionDuelo.MirarAlLlegar.Derecha);
        PonerCaminante(lista.GetArrayElementAtIndex(1), flautista.transform, pFlautista.transform, 3.5f,
            PreparacionDuelo.MirarAlLlegar.Izquierda);

        for (int i = 0; i < dibujosNinos.Length; i++)
            PonerCaminante(lista.GetArrayElementAtIndex(2 + i), dibujosNinos[i].transform, pNinos[i].transform, 3f,
                PreparacionDuelo.MirarAlLlegar.Izquierda);

        so.ApplyModifiedProperties();

        // El duelo espera a esta secuencia
        SerializedObject sd = new SerializedObject(dr);
        sd.FindProperty("preparacion").objectReferenceValue = pd;
        sd.ApplyModifiedProperties();

        Selection.activeGameObject = go;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Preparación del duelo creada. Mueve los puntos Punto_Duelo_... para elegir a dónde van.");
    }

    static void PonerCaminante(SerializedProperty p, Transform quien, Transform destino, float velocidad,
        PreparacionDuelo.MirarAlLlegar mirar)
    {
        p.FindPropertyRelative("quien").objectReferenceValue = quien;
        p.FindPropertyRelative("destino").objectReferenceValue = destino;
        p.FindPropertyRelative("velocidad").floatValue = velocidad;
        p.FindPropertyRelative("mirarAlLlegar").enumValueIndex = (int)mirar;
    }

    static void PonerGiro(GameObject g)
    {
        if (g.GetComponent<MirarDondeVa>() == null) Undo.AddComponent<MirarDondeVa>(g);
    }

    // Un punto invisible con un icono de color para verlo en la Scene; si ya existe, no se mueve
    static GameObject PuntoSiNoExiste(string nombre, Vector3 pos, int icono)
    {
        GameObject g = DecoradoAyuda.Buscar(nombre, false);
        if (g != null) return g;

        g = new GameObject(nombre);
        Undo.RegisterCreatedObjectUndo(g, "Preparación del duelo");
        g.transform.position = pos;

        GUIContent c = EditorGUIUtility.IconContent("sv_label_" + icono);
        if (c != null && c.image != null) EditorGUIUtility.SetIconForObject(g, (Texture2D)c.image);

        return g;
    }
}
