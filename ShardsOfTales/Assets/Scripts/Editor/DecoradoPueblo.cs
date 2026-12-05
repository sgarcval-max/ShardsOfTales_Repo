using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

// Reconstruye el pueblo del flautista siguiendo el layout (Layout_FlautistaH_Pueblo.png)
public static class DecoradoPueblo
{
    // Escala: 50 píxeles del layout = 1 unidad (el jugador mide 2). El suelo está en y = 930 px.
    const float S = 0.02f;
    static float X(float px) { return (px - 1242f) * S; }
    static float Y(float py) { return (930f - py) * S; }

    [MenuItem("Shards of Tales/Decorado/Reconstruir el pueblo")]
    static void Reconstruir()
    {
        if (EditorSceneManager.GetActiveScene().name != "SCN_Pueblo_00")
        {
            EditorUtility.DisplayDialog("Pueblo", "Abre primero la escena SCN_Pueblo_00.", "Vale");
            return;
        }

        Decorador.BorrarInterno();

        Estructura();
        Objetos();
        Aldeanos();
        Decorar();
        Camara();

        Selection.activeGameObject = Decorador.Raiz().gameObject;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Pueblo reconstruido.");
    }

    // ---------- Estructura: suelo y paredes ----------

    static void Estructura()
    {
        Cubo("Suelo", new Vector3(0f, -0.5f, 1.5f), new Vector3(51f, 1f, 9f));
        Cubo("Pared_Izq", new Vector3(-25.8f, 7f, 1.5f), new Vector3(1f, 14f, 9f));
        Cubo("Pared_Der", new Vector3(25.8f, 7f, 1.5f), new Vector3(1f, 14f, 9f));

        // Las casas 3D de antes se sustituyen por dibujos 2D
        Activar("Casa_1", false);
        Activar("Casa_2", false);
        Activar("Casa_3", false);
    }

    // ---------- Tus objetos de siempre, en su sitio del layout ----------

    static void Objetos()
    {
        Mover("Player_2D", new Vector3(-20.5f, 1f, 0f));

        // Las 5 ratas (los garabatos azules del layout)
        float[] ratasPx = { 425f, 905f, 1175f, 1785f, 1940f };
        for (int i = 0; i < ratasPx.Length; i++)
        {
            string nombre = "Raton_" + (i + 1);
            GameObject g = Buscar(nombre);
            if (g == null) continue;

            Undo.RecordObject(g.transform, "Pueblo");
            g.transform.position = new Vector3(X(ratasPx[i]), 0.2f, 0f);

            RatonHuidizo r = g.GetComponent<RatonHuidizo>();
            if (r != null)
            {
                SerializedObject so = new SerializedObject(r);
                so.FindProperty("limiteIzq").floatValue = -24f;
                so.FindProperty("limiteDer").floatValue = 24f;
                so.ApplyModifiedProperties();
            }
        }

        // Las dos salidas
        Mover("Salida_Torre", new Vector3(-23.1f, 0f, 0f));
        Trigger("Salida_Torre", new Vector3(0f, 1.5f, 0f), new Vector3(2.5f, 3f, 4f));
        Mover("Salida_Bosque", new Vector3(22.2f, 0f, 0f));
        Trigger("Salida_Bosque", new Vector3(0f, 1.5f, 0f), new Vector3(2.5f, 3f, 4f));

        // Dónde apareces al volver del bosque
        GameObject lleg = Buscar("LlegadaPorPuerta");
        if (lleg != null)
        {
            LlegadaPorPuerta l = lleg.GetComponent<LlegadaPorPuerta>();
            if (l != null)
            {
                SerializedObject so = new SerializedObject(l);
                SerializedProperty xs = so.FindProperty("posicionesX");
                xs.arraySize = 2;
                xs.GetArrayElementAtIndex(0).floatValue = -20.5f;
                xs.GetArrayElementAtIndex(1).floatValue = 19.8f;
                so.ApplyModifiedProperties();
            }
        }

        // El papel y el bolígrafo del suelo: ahora los dan las madres
        Activar("Papel", false);
        Activar("Boligrafo", false);
    }

    // ---------- Los 5 habitantes ----------

    static void Aldeanos()
    {
        GameObject panel = Buscar("Panel_Dialogo");
        GameObject texto = Buscar("Texto_Dialogo");
        GameObject aviso = Buscar("Texto_Aviso");
        GameObject jugador = Buscar("Player_2D");

        if (panel == null || texto == null || aviso == null || jugador == null)
        {
            Debug.LogWarning("Pueblo: faltan Panel_Dialogo, Texto_Dialogo o Texto_Aviso. " +
                "No creo los habitantes (mira el Paso 3).");
            return;
        }

        // Hermano mayor de la niña ciega (piel oscura, túnica azul)
        Aldeano("Aldeano_HermanoCiega", -18.2f, new Color(0.1f, 0.2f, 0.45f), ItemEntrega.Ninguno,
            new[] { "Estas ratas no me dejan trabajar. Y mi hermana pequeña les tiene mucho miedo." },
            new[]
            {
                "Se acabaron las ratas. Gracias.",
                "Pero mi hermana no está. Ella no ve, y se habrá perdido por el bosque. ¡Encuéntrala, por favor!",
                "A ella le gusta sentarse junto al río y guiarse por el sonido de la música."
            },
            new string[0], new string[0], panel, texto, aviso, jugador);

        // Madre del niño sordo, morena (túnica naranja): te da el bolígrafo
        Aldeano("Aldeano_MadreMorena", -7.9f, new Color(1f, 0.65f, 0.25f), ItemEntrega.Boligrafo,
            new[] { "Estas ratas me tienen harta. Y mi hijo no se entera de nada, porque no oye." },
            new[] { "Por fin sin ratas. ¿Has visto a mi hijo por el bosque? No oye, así que se asusta con facilidad." },
            new[]
            {
                "¿Has hablado con mi hijo? ¿Y no podíais entenderos? Claro, es sordo.",
                "Él se comunica escribiendo. Toma este bolígrafo: con una hoja podréis hablar.",
                "(Has recibido el bolígrafo)"
            },
            new[] { "Con papel y bolígrafo os entenderéis. ¡Gracias por ayudarle!" },
            panel, texto, aviso, jugador);

        // Madre del niño sordo, rubia (túnica crema): te da el papel
        Aldeano("Aldeano_MadreRubia", 3.5f, new Color(0.96f, 0.9f, 0.8f), ItemEntrega.Papel,
            new[] { "¡Qué horror de ratas! Y mi niño no oye nada: no puede avisarme si pasa algo." },
            new[] { "Las ratas ya no están, pero mi hijo no ha vuelto del bosque. Es sordo, ¡cuánto me preocupa!" },
            new[]
            {
                "¿Has visto a mi hijo? ¿Dices que no puede oírte?",
                "Claro, no oye. Para hablar con él hay que escribir. Toma esta hoja de papel, seguro que le sirve.",
                "(Has recibido el papel)"
            },
            new[] { "Dale la hoja a mi niño y dile que lo quiero mucho." },
            panel, texto, aviso, jugador);

        // Padre del niño cojo (calvo, túnica verde oliva)
        Aldeano("Aldeano_PadreCojo", 5.9f, new Color(0.4f, 0.4f, 0.05f), ItemEntrega.Ninguno,
            new[]
            {
                "¡Malditos roedores! Se han comido media despensa.",
                "Si alguien nos librara de ellos..."
            },
            new[]
            {
                "Las ratas se han ido, ¡qué alivio!",
                "Pero mi hijo no ha vuelto del bosque... Con su pierna mala, me preocupa mucho."
            },
            new string[0], new string[0], panel, texto, aviso, jugador);

        // Madre del niño cojo (pelirroja, túnica verde azulado)
        Aldeano("Aldeano_MadreCojo", 9f, new Color(0f, 0.45f, 0.4f), ItemEntrega.Ninguno,
            new[]
            {
                "Las ratas se cuelan por todas partes. ¡Ni los niños están seguros!",
                "El flautista de la torre sabe una melodía para espantarlas, pero está enfermo."
            },
            new[]
            {
                "Gracias a ti ya no hay ratas en el pueblo.",
                "Mi niño salió al bosque con sus amigos y aún no ha vuelto. Si lo ves, dile que su madre lo espera."
            },
            new string[0], new string[0], panel, texto, aviso, jugador);
    }

    static void Aldeano(string nombre, float x, Color color, ItemEntrega entrega,
        string[] ratas, string[] sinRatas, string[] lineasEntrega, string[] despues,
        GameObject panel, GameObject texto, GameObject aviso, GameObject jugador)
    {
        GameObject viejo = Buscar(nombre, false);
        if (viejo != null) Undo.DestroyObjectImmediate(viejo);

        GameObject npc = new GameObject(nombre);
        Undo.RegisterCreatedObjectUndo(npc, "Pueblo");
        npc.transform.position = new Vector3(x, 0f, 0f);

        BoxCollider bc = npc.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.center = new Vector3(0f, 1.5f, 0f);
        bc.size = new Vector3(2.2f, 3f, 4f);

        // El dibujo (2D) del habitante, colgado de su objeto
        GameObject spr = Decorador.SpriteDeSuelo(nombre, Decorador.CapaMedio, x, 0f, 0f,
            new Vector2(1f, 2.2f), color);
        spr.transform.SetParent(npc.transform, true);

        NPCAldeano na = npc.AddComponent<NPCAldeano>();
        SerializedObject so = new SerializedObject(na);
        so.FindProperty("panelDialogo").objectReferenceValue = panel;
        so.FindProperty("textoDialogo").objectReferenceValue = texto.GetComponent<TMP_Text>();
        so.FindProperty("avisoInteractuar").objectReferenceValue = aviso;
        so.FindProperty("player").objectReferenceValue = jugador.GetComponent<PlayerPlatformer2D>();
        so.FindProperty("entrega").enumValueIndex = (int)entrega;
        PonerLineas(so.FindProperty("lineasRatas"), ratas);
        PonerLineas(so.FindProperty("lineasSinRatas"), sinRatas);
        PonerLineas(so.FindProperty("lineasEntrega"), lineasEntrega);
        PonerLineas(so.FindProperty("lineasDespues"), despues);
        so.ApplyModifiedProperties();
    }

    static void PonerLineas(SerializedProperty p, string[] lineas)
    {
        p.arraySize = lineas.Length;
        for (int i = 0; i < lineas.Length; i++)
            p.GetArrayElementAtIndex(i).stringValue = lineas[i];
    }

    // ---------- El decorado ----------

    static void Decorar()
    {
        Color pared = new Color(0.9f, 0.85f, 0.78f);
        Color tejado = new Color(0.45f, 0.3f, 0.22f);
        Color madera = new Color(0.5f, 0.35f, 0.22f);

        // Capa 1: el cielo (2D)
        Decorador.Sprite2D("Fondo_Cielo", Decorador.CapaFondo, new Vector3(0f, 10f, 10f),
            new Vector2(120f, 40f), new Color(0.72f, 0.86f, 0.95f));

        // Capa 2: la torre, las casas, el cartel, el árbol y la hierba (2D)
        Decorador.Sprite2D("Torre", Decorador.CapaMedio, new Vector3(X(95f), 9.3f, 1.5f),
            new Vector2(3.8f, 18.6f), new Color(0.75f, 0.72f, 0.7f));

        Casa("A", 455f, 280f, 340f, 470f, 2.0f, pared, tejado);
        Casa("B", 687f, 325f, 355f, 742f, 1.6f, pared, tejado);
        Casa("C", 987f, 415f, 520f, 985f, 1.2f, pared, tejado);
        Casa("D", 1337f, 415f, 525f, 1297f, 1.3f, pared, tejado);
        Casa("E", 1620f, 290f, 340f, 1617f, 1.8f, pared, tejado);
        Casa("F", 1845f, 240f, 240f, 1825f, 2.0f, pared, tejado);

        Decorador.SpriteDeSuelo("Cartel_Poste", Decorador.CapaMedio, X(2115f), 0f, 1f,
            new Vector2(1.2f, 6.9f), madera);
        Decorador.Sprite2D("Cartel_Tabla", Decorador.CapaMedio, new Vector3(X(2210f), Y(648f), 0.98f),
            new Vector2(3.6f, 1.7f), new Color(0.62f, 0.45f, 0.3f));

        Decorador.Arbol(X(2430f), 1.2f, 12f, 1);

        for (int i = 0; i < 15; i++)
        {
            float x = -23f + i * 3.3f + (i % 3) * 0.4f;
            Decorador.SpriteDeSuelo("Hierba_" + (i + 1), Decorador.CapaMedio, x, 0f,
                0.3f + (i % 2) * 0.3f, new Vector2(0.9f, 0.7f), new Color(0.3f, 0.6f, 0.25f));
        }

        // Capa 3: el jarrón (3D)
        Decorador.Prop3D("Jarron", new Vector3(X(612f), 0.6f, 0.8f), new Vector3(0.9f, 0.6f, 0.9f),
            new Color(0.7f, 0.5f, 0.35f), false, PrimitiveType.Cylinder);
    }

    // Una casa de dibujo 2D: pared, tejado, puerta y ventana
    static void Casa(string id, float pxCentro, float pxAncho, float pxAlto, float pxPuerta, float z,
        Color pared, Color tejado)
    {
        float w = pxAncho * S;
        float h = pxAlto * S;
        float x = X(pxCentro);
        float techo = Mathf.Min(1.8f, h * 0.3f);

        Decorador.SpriteDeSuelo("Casa_" + id + "_Pared", Decorador.CapaMedio, x, 0f, z,
            new Vector2(w * 0.82f, h - techo * 0.5f), pared);
        Decorador.SpriteDeSuelo("Casa_" + id + "_Tejado", Decorador.CapaMedio, x, h - techo, z - 0.02f,
            new Vector2(w, techo), tejado);
        Decorador.SpriteDeSuelo("Casa_" + id + "_Puerta", Decorador.CapaMedio, X(pxPuerta), 0f, z - 0.04f,
            new Vector2(1.4f, 2.1f), new Color(0.35f, 0.22f, 0.12f));
        Decorador.SpriteDeSuelo("Casa_" + id + "_Ventana", Decorador.CapaMedio, x, h * 0.55f, z - 0.04f,
            new Vector2(1f, 1f), new Color(0.7f, 0.85f, 0.95f));
    }

    // ---------- La cámara ----------

    static void Camara()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Undo.RecordObject(cam, "Pueblo");
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.72f, 0.86f, 0.95f);
    }

    // ---------- Ayudas ----------

    static void Cubo(string nombre, Vector3 pos, Vector3 escala)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        Undo.RecordObject(g.transform, "Pueblo");
        g.transform.position = pos;
        g.transform.localScale = escala;
    }

    static void Mover(string nombre, Vector3 pos)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        Undo.RecordObject(g.transform, "Pueblo");
        g.transform.position = pos;
    }

    static void Trigger(string nombre, Vector3 centro, Vector3 tamano)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        BoxCollider bc = g.GetComponent<BoxCollider>();
        if (bc == null)
        {
            Debug.LogWarning("Pueblo: " + nombre + " no tiene Box Collider.");
            return;
        }

        Undo.RecordObject(bc, "Pueblo");
        bc.center = centro;
        bc.size = tamano;
    }

    static void Activar(string nombre, bool activo)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        Undo.RecordObject(g, "Pueblo");
        g.SetActive(activo);
    }

    static GameObject Buscar(string nombre, bool avisar = true)
    {
        foreach (GameObject raiz in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            Transform t = BuscarEn(raiz.transform, nombre);
            if (t != null) return t.gameObject;
        }

        if (avisar) Debug.LogWarning("Pueblo: no encuentro el objeto " + nombre);
        return null;
    }

    static Transform BuscarEn(Transform t, string nombre)
    {
        if (t.name == nombre) return t;

        foreach (Transform hijo in t)
        {
            Transform r = BuscarEn(hijo, nombre);
            if (r != null) return r;
        }

        return null;
    }
}
