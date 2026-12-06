using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Reconstruye el castillo y el comedor siguiendo el layout (Layout_BellaYBestia.png)
public static class DecoradoCastillo
{
    // Escala: 40 píxeles del layout = 1 unidad (el jugador mide 2)
    const float S = 0.025f;

    static readonly Vector3 OffsetCamara = new Vector3(0f, 2.5f, -9f);

    static readonly Color Piedra = new Color(0.62f, 0.57f, 0.64f);
    static readonly Color Oscuro = new Color(0.22f, 0.2f, 0.22f);
    static readonly Color Madera = new Color(0.5f, 0.33f, 0.22f);
    static readonly Color Marco = new Color(0.45f, 0.35f, 0.25f);

    // Entrada: el centro de la sala está en x = 347,5 px y el suelo en y = 1025 px
    static float XE(float px) { return (px - 347.5f) * S; }
    static float YE(float py) { return (1025f - py) * S; }

    // Comedor: el centro de la sala está en x = 1012 px y el suelo en y = 1025 px
    static float XC(float px) { return (px - 1012f) * S; }
    static float YC(float py) { return (1025f - py) * S; }

    // ======================== CASTILLO (ENTRADA) ========================

    [MenuItem("Shards of Tales/Decorado/Reconstruir el castillo")]
    static void Castillo()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Castillo_00", "Castillo")) return;

        Decorador.BorrarInterno();

        // ----- Estructura -----
        DecoradoAyuda.Cubo("Suelo", new Vector3(0f, -0.5f, 1f), new Vector3(17.4f, 1f, 6f));
        DecoradoAyuda.Cubo("Pared_Izq", new Vector3(-9.2f, 5.5f, 1f), new Vector3(1f, 12f, 6f));
        DecoradoAyuda.Cubo("Pared_Der", new Vector3(9.2f, 5.5f, 1f), new Vector3(1f, 12f, 6f));
        DecoradoAyuda.OcultarRender("Pared_Izq");
        DecoradoAyuda.OcultarRender("Pared_Der");
        DecoradoAyuda.Activar("Fondo", false);

        Decorador.Prop3D("Techo", new Vector3(0f, 10.6f, 1f), new Vector3(19.4f, 1f, 6f), Oscuro, true);

        // ----- La escalera: una rampa invisible y su dibujo 2D -----
        Vector2 p0 = new Vector2(XE(120f), 0f);
        Vector2 p1 = new Vector2(XE(500f), YE(715f));
        Vector2 dir = (p1 - p0).normalized;
        float largo = (p1 - p0).magnitude;
        Vector2 normal = new Vector2(-dir.y, dir.x);
        float angulo = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Vector2 mitad = (p0 + p1) * 0.5f;

        Vector2 centroRampa = mitad - normal * 0.3f;
        GameObject rampa = Decorador.Prop3D("Rampa_Escaleras", new Vector3(centroRampa.x, centroRampa.y, 0f),
            new Vector3(largo + 0.4f, 0.6f, 3f), Oscuro, true);
        rampa.transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        rampa.GetComponent<MeshRenderer>().enabled = false;

        Vector2 centroDibujo = mitad - normal * 0.5f;
        GameObject dibujo = Decorador.Sprite2D("Escaleras", Decorador.CapaMedio,
            new Vector3(centroDibujo.x, centroDibujo.y, 0.6f), new Vector2(largo, 1f),
            new Color(0.5f, 0.42f, 0.38f));
        dibujo.transform.rotation = Quaternion.Euler(0f, 0f, angulo);

        // El descansillo de arriba
        Decorador.Prop3D("Descansillo", new Vector3(5.4f, p1.y - 0.25f, 0f), new Vector3(3.8f, 0.5f, 3f),
            new Color(0.5f, 0.44f, 0.42f), true);

        // ----- Decorado -----
        Decorador.Sprite2D("Fondo_Pared", Decorador.CapaFondo, new Vector3(0f, 5f, 3.5f),
            new Vector2(40f, 22f), Piedra);
        Decorador.Sprite2D("Cuadro_Grande", Decorador.CapaFondo, new Vector3(XE(70f), YE(738f), 3.2f),
            new Vector2(1.9f, 5f), Marco);
        Decorador.Sprite2D("Cuadro_Pequeno", Decorador.CapaFondo, new Vector3(XE(68f), YE(900f), 3.2f),
            new Vector2(2.1f, 2f), Marco);

        Decorador.Prop3D("Mesa", new Vector3(XE(537f), 1.1f, 1.6f), new Vector3(5.1f, 2.2f, 1.8f), Madera);

        // ----- Tus objetos de siempre -----
        DecoradoAyuda.Mover("Player_2D", new Vector3(-2f, 1f, 0f));

        // Din Don, sobre la mesa
        DecoradoAyuda.Mover("DinDon", new Vector3(XE(537f), 0f, 0f));
        HijoLocal("DinDon", "SPR_DinDon", new Vector3(0f, 3.05f, 0.4f), new Vector3(1.2f, 1.7f, 1f));
        DecoradoAyuda.Trigger("DinDon", new Vector3(0f, 2f, 0f), new Vector3(4f, 5f, 4f));

        // La Bestia, a la izquierda
        DecoradoAyuda.Mover("Bestia", new Vector3(-7.4f, 0f, 0f));
        DecoradoAyuda.Trigger("Bestia", new Vector3(0f, 1.5f, 0f), new Vector3(3.6f, 3f, 4f));

        // Las puertas
        Puerta("Puerta_Comedor", new Vector3(7.8f, 0f, 0f), new Color(1f, 0.6f, 0.25f));
        Puerta("Puerta_Rosa", new Vector3(5.4f, p1.y, 0f), new Color(0.55f, 0.1f, 0.12f));
        DecoradoAyuda.Activar("Puerta_Cocina", false);

        // Dónde apareces según la puerta
        GameObject cm = DecoradoAyuda.Buscar("CastilloManager");
        if (cm != null)
        {
            CastilloManager m = cm.GetComponent<CastilloManager>();
            SerializedObject so = m != null ? new SerializedObject(m) : null;
            SerializedProperty ys = so != null ? so.FindProperty("posicionesY") : null;

            if (ys == null)
            {
                Debug.LogWarning("Castillo: CastilloManager no tiene el campo posicionesY. ¿Pegaste el Paso 1?");
            }
            else
            {
                PonerFloats(so.FindProperty("posicionesX"), new[] { -2f, 6.6f, 6.6f, 4.5f });
                PonerFloats(ys, new[] { 1f, 1f, 1f, p1.y + 1.05f });
                so.FindProperty("offsetCamara").vector3Value = OffsetCamara;
                so.ApplyModifiedProperties();
            }
        }

        FijarCamara(new Vector3(-2f, 1f, 0f));
        Terminar("Castillo reconstruido.");
    }

    // ======================== COMEDOR ========================

    [MenuItem("Shards of Tales/Decorado/Reconstruir el comedor")]
    static void Comedor()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Comedor_00", "Comedor")) return;

        Decorador.BorrarInterno();

        // ----- Estructura -----
        DecoradoAyuda.Cubo("Suelo", new Vector3(0f, -0.5f, 1f), new Vector3(17.8f, 1f, 6f));
        DecoradoAyuda.Cubo("Pared_Izq", new Vector3(-8.9f, 5.5f, 1f), new Vector3(1f, 12f, 6f));
        DecoradoAyuda.Cubo("Pared_Der", new Vector3(8.9f, 5.5f, 1f), new Vector3(1f, 12f, 6f));
        DecoradoAyuda.OcultarRender("Pared_Izq");
        DecoradoAyuda.OcultarRender("Pared_Der");
        DecoradoAyuda.Activar("Fondo", false);
        DecoradoAyuda.Activar("Mesa", false);

        Decorador.Prop3D("Techo", new Vector3(0f, 10.6f, 1f), new Vector3(19.8f, 1f, 6f), Oscuro, true);

        // ----- Decorado -----
        Color pared = new Color(0.55f, 0.25f, 0.28f);
        Color cortina = new Color(0.45f, 0.12f, 0.18f);

        Decorador.Sprite2D("Fondo_Pared", Decorador.CapaFondo, new Vector3(0f, 5f, 3.5f),
            new Vector2(40f, 22f), pared);
        Decorador.Sprite2D("Ventana_Grande", Decorador.CapaFondo, new Vector3(XC(1032f), YC(777f), 3.3f),
            new Vector2(8.9f, 7.4f), new Color(0.75f, 0.85f, 0.95f));
        Decorador.Sprite2D("Cortina_Izq", Decorador.CapaFondo, new Vector3(XC(820f), YC(750f), 3.2f),
            new Vector2(1.5f, 6.1f), cortina);
        Decorador.Sprite2D("Cortina_Der", Decorador.CapaFondo, new Vector3(XC(1232f), YC(750f), 3.2f),
            new Vector2(1.5f, 6.1f), cortina);
        Decorador.Sprite2D("Candelabro", Decorador.CapaMedio, new Vector3(XC(1010f), YC(702f), 2f),
            new Vector2(3.75f, 3.6f), Oscuro);

        Decorador.Prop3D("Mesa", new Vector3(XC(1020f), 0.5f, 1.6f), new Vector3(10.2f, 1f, 2.2f),
            new Color(0.95f, 0.92f, 0.85f));
        Decorador.Prop3D("Silla_Izq", new Vector3(XC(795f), 1.5f, 1.6f), new Vector3(1.6f, 3f, 1.2f), Madera);
        Decorador.Prop3D("Silla_Der", new Vector3(XC(1242f), 1.5f, 1.6f), new Vector3(1.6f, 3f, 1.2f), Madera);

        // ----- Tus objetos de siempre -----
        DecoradoAyuda.Mover("Player_2D", new Vector3(-5.4f, 1f, 0f));

        // Lumiere, sobre la mesa
        DecoradoAyuda.Mover("Lumiere", new Vector3(XC(1007f), 0f, 0f));
        HijoLocal("Lumiere", "SPR_Lumiere", new Vector3(0f, 1.9f, 0.2f), new Vector3(1f, 1.8f, 1f));
        DecoradoAyuda.Trigger("Lumiere", new Vector3(0f, 1.5f, 0f), new Vector3(4f, 4f, 4f));

        // Las puertas: la izquierda vuelve a la entrada y la derecha va a la cocina
        Puerta("Puerta_Castillo", new Vector3(-7.4f, 0f, 0f), new Color(1f, 0.6f, 0.25f));

        GameObject origen = DecoradoAyuda.Buscar("Puerta_Castillo");
        GameObject cocina = DecoradoAyuda.Buscar("Puerta_Cocina", false);

        if (cocina == null && origen != null)
        {
            cocina = Object.Instantiate(origen);
            cocina.name = "Puerta_Cocina";
            Undo.RegisterCreatedObjectUndo(cocina, "Comedor");
        }

        if (cocina != null)
        {
            Undo.RecordObject(cocina.transform, "Comedor");
            cocina.transform.position = new Vector3(7.4f, 0f, 0f);

            SalidaEscena se = cocina.GetComponent<SalidaEscena>();
            if (se != null)
            {
                SerializedObject so = new SerializedObject(se);
                so.FindProperty("escenaDestino").stringValue = "SCN_Cocina_00";
                so.FindProperty("adelante").boolValue = true;
                so.FindProperty("spawnDestino").intValue = 0;
                so.FindProperty("mensajeAviso").stringValue = "Pulsa E para entrar a la cocina";
                so.ApplyModifiedProperties();
            }

            ColorPuerta(cocina, new Color(0.3f, 0.45f, 0.9f));
        }

        // Dónde apareces: a la izquierda (viniendo de la entrada) o a la derecha (viniendo de la cocina)
        GameObject lleg = DecoradoAyuda.Buscar("LlegadaPorPuerta", false);
        if (lleg == null)
        {
            lleg = new GameObject("LlegadaPorPuerta");
            Undo.RegisterCreatedObjectUndo(lleg, "Comedor");
        }

        LlegadaPorPuerta l = lleg.GetComponent<LlegadaPorPuerta>();
        if (l == null) l = lleg.AddComponent<LlegadaPorPuerta>();

        GameObject jugador = DecoradoAyuda.Buscar("Player_2D");
        SerializedObject sl = new SerializedObject(l);
        if (jugador != null) sl.FindProperty("player").objectReferenceValue = jugador.transform;
        PonerFloats(sl.FindProperty("posicionesX"), new[] { -5.4f, 5.4f });
        PonerBools(sl.FindProperty("miraALaIzquierda"), new[] { false, true });
        sl.FindProperty("alturaJugador").floatValue = 1f;
        sl.FindProperty("offsetCamara").vector3Value = OffsetCamara;
        sl.ApplyModifiedProperties();

        FijarCamara(new Vector3(-5.4f, 1f, 0f));
        Terminar("Comedor reconstruido.");
    }

    // ---------- Ayudas ----------

    static void Puerta(string nombre, Vector3 pos, Color color)
    {
        DecoradoAyuda.Mover(nombre, pos);
        HijoLocal(nombre, "SPR_Puerta", new Vector3(0f, 1.7f, 0.4f), new Vector3(2.2f, 3.4f, 1f));
        DecoradoAyuda.Trigger(nombre, new Vector3(0f, 1.7f, 0f), new Vector3(2f, 3.4f, 4f));

        GameObject p = DecoradoAyuda.Buscar(nombre);
        if (p != null) ColorPuerta(p, color);
    }

    static void ColorPuerta(GameObject puerta, Color color)
    {
        Transform h = DecoradoAyuda.BuscarEn(puerta.transform, "SPR_Puerta");
        if (h == null || h == puerta.transform) return;

        SpriteRenderer sr = h.GetComponent<SpriteRenderer>();
        if (sr == null) return;

        Undo.RecordObject(sr, "Decorado");
        sr.color = color;
    }

    static void HijoLocal(string padre, string hijo, Vector3 posLocal, Vector3 escalaLocal)
    {
        GameObject p = DecoradoAyuda.Buscar(padre);
        if (p == null) return;

        Transform h = DecoradoAyuda.BuscarEn(p.transform, hijo);
        if (h == null || h == p.transform)
        {
            Debug.LogWarning("Decorado: no encuentro " + hijo + " dentro de " + padre);
            return;
        }

        Undo.RecordObject(h, "Decorado");
        h.localPosition = posLocal;
        h.localScale = escalaLocal;
    }

    static void PonerFloats(SerializedProperty p, float[] valores)
    {
        p.arraySize = valores.Length;
        for (int i = 0; i < valores.Length; i++)
            p.GetArrayElementAtIndex(i).floatValue = valores[i];
    }

    static void PonerBools(SerializedProperty p, bool[] valores)
    {
        p.arraySize = valores.Length;
        for (int i = 0; i < valores.Length; i++)
            p.GetArrayElementAtIndex(i).boolValue = valores[i];
    }

    // La cámara de estas salas está más cerca: la sala llena una pantalla
    static void FijarCamara(Vector3 posJugador)
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        CameraFollow cf = cam.GetComponent<CameraFollow>();
        if (cf != null)
        {
            SerializedObject so = new SerializedObject(cf);
            so.FindProperty("offset").vector3Value = OffsetCamara;
            so.ApplyModifiedProperties();
        }

        Undo.RecordObject(cam.transform, "Decorado");
        cam.transform.position = posJugador + OffsetCamara;
        DecoradoAyuda.FondoCamara(new Color(0.1f, 0.08f, 0.1f));
    }

    static void Terminar(string mensaje)
    {
        Selection.activeGameObject = Decorador.Raiz().gameObject;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log(mensaje);
    }
}
