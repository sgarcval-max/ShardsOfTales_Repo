using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

// Reconstruye la cueva del flautista siguiendo el layout (Layout_FlautistaH_Cueva.png)
public static class DecoradoCueva
{
    // Escala: 100 píxeles del layout = 1 unidad (el jugador mide 2). El suelo está en y = 958 px.
    const float S = 0.01f;
    static float X(float px) { return (px - 1242f) * S; }
    static float Y(float py) { return (958f - py) * S; }

    [MenuItem("Shards of Tales/Decorado/Reconstruir la cueva")]
    static void Reconstruir()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Cueva_00", "Cueva")) return;

        Decorador.BorrarInterno();

        Estructura();
        Objetos();
        Ninos();
        Decorar();
        DecoradoAyuda.FondoCamara(new Color(0.07f, 0.05f, 0.05f));

        Selection.activeGameObject = Decorador.Raiz().gameObject;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Cueva reconstruida.");
    }

    // ---------- Estructura: suelo y paredes ----------

    static void Estructura()
    {
        DecoradoAyuda.Cubo("Suelo", new Vector3(0f, -0.5f, 1f), new Vector3(30f, 1f, 6f));
        DecoradoAyuda.Cubo("Pared_Izq", new Vector3(-13.6f, 7f, 1f), new Vector3(1f, 14f, 6f));
        DecoradoAyuda.Cubo("Pared_Der", new Vector3(13.6f, 7f, 1f), new Vector3(1f, 14f, 6f));

        // La pared del fondo de antes se sustituye por una imagen 2D
        DecoradoAyuda.Activar("Fondo", false);
    }

    // ---------- Tus objetos de siempre, en su sitio del layout ----------

    static void Objetos()
    {
        DecoradoAyuda.Mover("Player_2D", new Vector3(-10.5f, 1f, 0f));

        // Las tres rocas para saltar
        DecoradoAyuda.Cubo("Roca_1", new Vector3(X(510f), 0.55f, 0f), new Vector3(2.2f, 1.1f, 2.5f));
        DecoradoAyuda.Cubo("Roca_2", new Vector3(X(1150f), 0.9f, 0f), new Vector3(2.4f, 1.8f, 2.5f));
        DecoradoAyuda.Cubo("Roca_3", new Vector3(X(1680f), 0.35f, 0f), new Vector3(2.8f, 0.7f, 2.5f));

        // El flautista, más grande que los demás
        DecoradoAyuda.Mover("Flautista", new Vector3(X(2370f), 0f, 0f));
        HijoLocal("Flautista", "SPR_Flautista", new Vector3(0f, 1.5f, 0.4f), new Vector3(1.4f, 3f, 1f));
        DecoradoAyuda.Trigger("Flautista", new Vector3(0f, 1.5f, 0f), new Vector3(2.8f, 4f, 4f));
    }

    // ---------- Los niños capturados (un solo NPC con tres dibujos) ----------

    static void Ninos()
    {
        GameObject panel = DecoradoAyuda.Buscar("Panel_Dialogo");
        GameObject texto = DecoradoAyuda.Buscar("Texto_Dialogo");
        GameObject aviso = DecoradoAyuda.Buscar("Texto_Aviso");
        GameObject jugador = DecoradoAyuda.Buscar("Player_2D");

        if (panel == null || texto == null || aviso == null || jugador == null)
        {
            Debug.LogWarning("Cueva: faltan Panel_Dialogo, Texto_Dialogo o Texto_Aviso. No creo a los niños.");
            return;
        }

        GameObject viejo = DecoradoAyuda.Buscar("Ninos_Capturados", false);
        if (viejo != null) Undo.DestroyObjectImmediate(viejo);

        GameObject npc = new GameObject("Ninos_Capturados");
        Undo.RegisterCreatedObjectUndo(npc, "Cueva");
        npc.transform.position = new Vector3(X(1990f), 0f, 0f);

        BoxCollider bc = npc.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.center = new Vector3(0f, 1f, 0f);
        bc.size = new Vector3(2.4f, 2.4f, 4f);

        float[] pxs = { 1900f, 2025f, 2140f };
        Color[] colores =
        {
            new Color(0.95f, 0.8f, 0.5f),
            new Color(0.6f, 0.8f, 0.95f),
            new Color(0.9f, 0.6f, 0.7f)
        };

        for (int i = 0; i < pxs.Length; i++)
        {
            GameObject spr = Decorador.SpriteDeSuelo("Nino_Capturado_" + (i + 1), Decorador.CapaMedio,
                X(pxs[i]), 0f, 0.8f, new Vector2(0.9f, 1.7f), colores[i]);
            spr.transform.SetParent(npc.transform, true);
        }

        NPCConversacion nc = npc.AddComponent<NPCConversacion>();
        SerializedObject so = new SerializedObject(nc);
        so.FindProperty("panelDialogo").objectReferenceValue = panel;
        so.FindProperty("textoDialogo").objectReferenceValue = texto.GetComponent<TMP_Text>();
        so.FindProperty("avisoInteractuar").objectReferenceValue = aviso;
        so.FindProperty("player").objectReferenceValue = jugador.GetComponent<PlayerPlatformer2D>();

        string[] lineas =
        {
            "Niño: ¡Ayúdanos! El flautista nos hechizó con su melodía y no podemos movernos.",
            "Niña: Tengo miedo... Quiero volver a casa con mi mamá.",
            "Niño: Tú puedes vencerlo. ¡Toca mejor que él!"
        };

        SerializedProperty p = so.FindProperty("lineas");
        p.arraySize = lineas.Length;
        for (int i = 0; i < lineas.Length; i++)
            p.GetArrayElementAtIndex(i).stringValue = lineas[i];

        so.ApplyModifiedProperties();
    }

    // ---------- El decorado ----------

    static void Decorar()
    {
        Color roca = new Color(0.35f, 0.3f, 0.28f);
        Color estalactita = new Color(0.3f, 0.25f, 0.22f);

        // Capa 1: el interior de la cueva y la luz que entra por la entrada (2D)
        Decorador.Sprite2D("Fondo_Interior", Decorador.CapaFondo, new Vector3(0f, 5f, 6f),
            new Vector2(110f, 34f), new Color(0.16f, 0.13f, 0.12f));
        Decorador.Sprite2D("Luz_Entrada", Decorador.CapaFondo, new Vector3(X(120f), 5.5f, 5.5f),
            new Vector2(4f, 9f), new Color(0.5f, 0.45f, 0.35f));

        // Capa 2: las estalactitas, colgando del techo (2D). { centro x, ancho, largo } en píxeles
        float[][] est =
        {
            new[] { 645f, 120f, 170f },
            new[] { 800f, 80f, 260f },
            new[] { 1055f, 90f, 250f },
            new[] { 1425f, 95f, 290f },
            new[] { 1600f, 90f, 470f },
            new[] { 1830f, 75f, 300f },
            new[] { 2080f, 80f, 290f },
            new[] { 2290f, 150f, 260f },
            new[] { 2430f, 90f, 180f }
        };

        for (int i = 0; i < est.Length; i++)
        {
            float largo = est[i][2] * S;
            Decorador.Sprite2D("Estalactita_" + (i + 1), Decorador.CapaMedio,
                new Vector3(X(est[i][0]), Y(0f) - largo * 0.5f, 2.5f),
                new Vector2(est[i][1] * S, largo), estalactita);
        }

        GameObject flauta = Decorador.Sprite2D("Flauta_Flautista", Decorador.CapaMedio,
            new Vector3(X(2285f), 1.1f, 0.3f), new Vector2(0.18f, 1.5f), new Color(0.25f, 0.2f, 0.15f));
        flauta.transform.rotation = Quaternion.Euler(0f, 0f, 35f);

        // Capa 3: la entrada de roca (3D), detrás del jugador, y una calavera en el suelo
        Decorador.Prop3D("Entrada_Muro", new Vector3(X(60f), 4.8f, 2.2f), new Vector3(1.6f, 9.6f, 3f), roca);
        Decorador.Prop3D("Entrada_Techo", new Vector3(X(330f), 9f, 2.2f), new Vector3(6.2f, 1.2f, 3f), roca);
        Decorador.Prop3D("Entrada_Pilar", new Vector3(X(560f), 4.4f, 2.2f), new Vector3(1.3f, 8.8f, 3f), roca);
        Decorador.Prop3D("Calavera", new Vector3(X(700f), 0.55f, 0.5f), new Vector3(1.1f, 0.9f, 0.9f),
            new Color(0.85f, 0.82f, 0.72f), false, PrimitiveType.Sphere);
    }

    // ---------- Ayudas ----------

    static void HijoLocal(string padre, string hijo, Vector3 posLocal, Vector3 escalaLocal)
    {
        GameObject p = DecoradoAyuda.Buscar(padre);
        if (p == null) return;

        Transform h = DecoradoAyuda.BuscarEn(p.transform, hijo);
        if (h == null || h == p.transform)
        {
            Debug.LogWarning("Cueva: no encuentro " + hijo + " dentro de " + padre);
            return;
        }

        Undo.RecordObject(h, "Cueva");
        h.localPosition = posLocal;
        h.localScale = escalaLocal;
    }
}