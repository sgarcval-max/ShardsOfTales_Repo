using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Reconstruye la cocina (vista de lado) y la sala de la rosa siguiendo el layout (Layout_BellaYBestia.png)
public static class DecoradoCocinaRosa
{
    static readonly Vector3 OffsetCamara = new Vector3(0f, 2.5f, -9f);

    static readonly Color Oscuro = new Color(0.22f, 0.2f, 0.22f);
    static readonly Color Madera = new Color(0.5f, 0.33f, 0.22f);

    // ======================== COCINA (de lado) ========================

    [MenuItem("Shards of Tales/Decorado/Reconstruir la cocina")]
    static void Cocina()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Cocina_00", "Cocina")) return;

        GameObject mj = DecoradoAyuda.Buscar("MinijuegoCocina");
        GameObject jugador = DecoradoAyuda.Buscar("Player_Cocina");
        GameObject potts = DecoradoAyuda.Buscar("Potts");
        if (mj == null || jugador == null || potts == null) return;

        // El minijuego tiene que tener los campos nuevos (Paso 1)
        MinijuegoCocina script = mj.GetComponent<MinijuegoCocina>();
        SerializedObject comprobar = script != null ? new SerializedObject(script) : null;
        if (comprobar == null ||
            comprobar.FindProperty("puntosCocina") == null ||
            comprobar.FindProperty("vistaLateral") == null ||
            comprobar.FindProperty("alturaMarca") == null)
        {
            EditorUtility.DisplayDialog("Cocina",
                "MinijuegoCocina todavía no tiene los campos nuevos. Haz primero el Paso 1.", "Vale");
            return;
        }

        Decorador.BorrarInterno();

        Color pared = new Color(0.95f, 0.88f, 0.7f);
        Color azulejo = new Color(0.9f, 0.55f, 0.3f);
        Color cristal = new Color(0.7f, 0.85f, 0.95f);

        // ----- Capa 1: la pared del fondo, los azulejos y las ventanas (2D) -----
        Decorador.Sprite2D("Fondo_Pared", Decorador.CapaFondo, new Vector3(0f, 5.5f, 4.6f),
            new Vector2(60f, 24f), pared);
        Decorador.Sprite2D("Fondo_Azulejos", Decorador.CapaFondo, new Vector3(0f, 1.6f, 4.5f),
            new Vector2(60f, 3.2f), azulejo);
        Decorador.Sprite2D("Ventana_1", Decorador.CapaFondo, new Vector3(6f, 6.2f, 4.4f),
            new Vector2(3f, 3.4f), cristal);
        Decorador.Sprite2D("Ventana_2", Decorador.CapaFondo, new Vector3(9.8f, 6.2f, 4.4f),
            new Vector2(3f, 3.4f), cristal);

        // ----- Capa 3: el suelo y las paredes laterales (3D, con colisión) -----
        Decorador.Prop3D("Suelo", new Vector3(0f, -0.5f, 1f), new Vector3(60f, 1f, 6f),
            new Color(0.8f, 0.62f, 0.42f), true);

        GameObject oeste = Decorador.Prop3D("Pared_Oeste", new Vector3(-12f, 5.5f, 1f),
            new Vector3(1f, 12f, 6f), pared, true);
        GameObject este = Decorador.Prop3D("Pared_Este", new Vector3(12f, 5.5f, 1f),
            new Vector3(1f, 12f, 6f), pared, true);
        oeste.GetComponent<MeshRenderer>().enabled = false;
        este.GetComponent<MeshRenderer>().enabled = false;

        // ----- Capa 3: el estante y el mueble en L (3D) -----
        float[] alturas = { 2.6f, 3.8f, 5f };
        for (int i = 0; i < alturas.Length; i++)
            Decorador.Prop3D("Estante_Balda_" + (i + 1), new Vector3(-3f, alturas[i], 3.2f),
                new Vector3(8.4f, 0.2f, 1f), Madera);

        float[] postes = { -7.2f, -3f, 1.2f };
        for (int i = 0; i < postes.Length; i++)
            Decorador.Prop3D("Estante_Poste_" + (i + 1), new Vector3(postes[i], 2.6f, 3.2f),
                new Vector3(0.25f, 5.2f, 1f), Madera);

        Decorador.Prop3D("Mueble_L_Fondo", new Vector3(6.5f, 0.7f, 3f), new Vector3(10f, 1.4f, 1.4f), Madera);
        Decorador.Prop3D("Mueble_L_Pie", new Vector3(10.9f, 0.7f, 1.6f), new Vector3(1.4f, 1.4f, 1.6f), Madera);

        // Chip, la tacita, encima de la encimera (decorativa)
        Decorador.Sprite2D("Chip", Decorador.CapaMedio, new Vector3(9.3f, 1.75f, 3f),
            new Vector2(0.7f, 0.7f), new Color(0.95f, 0.95f, 0.9f));

        // ----- Los seis muebles del minijuego: a la izquierda se coge, a la derecha se deja -----
        GameObject[] muebles = new GameObject[6];
        muebles[0] = Mueble("Olla", 2.8f, new Color(0.5f, 0.5f, 0.55f));
        muebles[1] = Mueble("Sarten", 5.4f, new Color(0.2f, 0.2f, 0.22f));
        muebles[2] = Mueble("Cazo", 8f, new Color(0.85f, 0.4f, 0.2f));
        muebles[3] = Mueble("Despensa", -5.2f, new Color(0.4f, 0.28f, 0.2f));
        muebles[4] = Mueble("Caja_Carne", -2.6f, new Color(0.6f, 0.65f, 0.7f));
        muebles[5] = Mueble("Nevera", 0f, new Color(0.8f, 0.9f, 0.95f));

        // ----- Tus objetos de siempre, de lado -----
        DecoradoAyuda.Mover("Player_Cocina", new Vector3(-7.6f, 1f, 0f));
        Transform sprJugador = DecoradoAyuda.BuscarEn(jugador.transform, "SPR_Player_Cocina");
        if (sprJugador != null && sprJugador != jugador.transform)
        {
            Undo.RecordObject(sprJugador, "Cocina");
            sprJugador.localPosition = Vector3.zero;
            sprJugador.localRotation = Quaternion.identity;
            sprJugador.localScale = new Vector3(0.8f, 2f, 1f);
        }

        // Potts, sobre el pie del mueble en L
        DecoradoAyuda.Mover("Potts", new Vector3(10.9f, 0f, 0f));
        DecoradoAyuda.Trigger("Potts", new Vector3(0f, 1.5f, 0f), new Vector3(3.2f, 3.4f, 4f));
        Transform sprPotts = DecoradoAyuda.BuscarEn(potts.transform, "SPR_Potts");
        if (sprPotts != null && sprPotts != potts.transform)
        {
            Undo.RecordObject(sprPotts, "Cocina");
            sprPotts.localPosition = new Vector3(0f, 2.05f, 1.6f);
            sprPotts.localRotation = Quaternion.identity;
            sprPotts.localScale = new Vector3(1.2f, 1.2f, 1f);
        }

        // La puerta del comedor, en el extremo izquierdo
        Puerta("Puerta_Castillo", new Vector3(-10.6f, 0f, 0f), new Color(1f, 0.6f, 0.25f));

        // ----- La cámara: ahora sigue al jugador, de lado -----
        Camera cam = Camera.main;
        if (cam != null)
        {
            Undo.RecordObject(cam.transform, "Cocina");
            cam.transform.rotation = Quaternion.identity;
            cam.transform.position = new Vector3(-7.6f, 3.5f, -9f);

            CameraFollow cf = cam.GetComponent<CameraFollow>();
            if (cf == null) cf = Undo.AddComponent<CameraFollow>(cam.gameObject);

            SerializedObject sc = new SerializedObject(cf);
            SerializedProperty objetivo = sc.FindProperty("target");
            objetivo.objectReferenceValue = jugador.transform;
            if (objetivo.objectReferenceValue == null) objetivo.objectReferenceValue = jugador;
            sc.FindProperty("offset").vector3Value = OffsetCamara;
            sc.FindProperty("smoothSpeed").floatValue = 5f;
            sc.ApplyModifiedProperties();
        }

        DecoradoAyuda.FondoCamara(new Color(0.16f, 0.1f, 0.06f));

        // ----- Se conectan los muebles al minijuego -----
        SerializedObject so = new SerializedObject(script);
        SerializedProperty lista = so.FindProperty("puntosCocina");
        lista.arraySize = muebles.Length;
        for (int i = 0; i < muebles.Length; i++)
            lista.GetArrayElementAtIndex(i).objectReferenceValue = muebles[i].transform;

        so.FindProperty("vistaLateral").boolValue = true;
        so.FindProperty("alturaMarca").floatValue = 1.4f;
        so.FindProperty("radioInteraccion").floatValue = 1.4f;
        so.ApplyModifiedProperties();

        Terminar("Cocina reconstruida.");
    }

    // ======================== SALA DE LA ROSA ========================

    [MenuItem("Shards of Tales/Decorado/Reconstruir la sala de la rosa")]
    static void SalaRosa()
    {
        if (!DecoradoAyuda.EsEscena("SCN_SalaRosa_00", "Sala de la rosa")) return;

        Decorador.BorrarInterno();

        // ----- Estructura -----
        DecoradoAyuda.Cubo("Suelo", new Vector3(0f, -0.5f, 1f), new Vector3(17.8f, 1f, 6f));
        DecoradoAyuda.Cubo("Pared_Izq", new Vector3(-8.9f, 5.5f, 1f), new Vector3(1f, 12f, 6f));
        DecoradoAyuda.Cubo("Pared_Der", new Vector3(8.9f, 5.5f, 1f), new Vector3(1f, 12f, 6f));
        DecoradoAyuda.OcultarRender("Pared_Izq");
        DecoradoAyuda.OcultarRender("Pared_Der");

        // La pared 3D de antes y la rosa 3D de antes se sustituyen por dibujos 2D
        DecoradoAyuda.Activar("Fondo", false);
        DecoradoAyuda.Activar("Pedestal", false);
        DecoradoAyuda.Activar("Tallo", false);
        DecoradoAyuda.Activar("Flor", false);

        Decorador.Prop3D("Techo", new Vector3(0f, 12f, 1f), new Vector3(19.8f, 1f, 6f), Oscuro, true);

        // ----- Capa 1: la pared, la vidriera y las cortinas (2D) -----
        Color cortina = new Color(0.45f, 0.12f, 0.2f);

        Decorador.Sprite2D("Fondo_Pared", Decorador.CapaFondo, new Vector3(0f, 5f, 3.5f),
            new Vector2(40f, 22f), new Color(0.32f, 0.25f, 0.42f));
        Decorador.Sprite2D("Marco_Vidriera", Decorador.CapaFondo, new Vector3(0f, 5.7f, 3.4f),
            new Vector2(7.2f, 8.6f), Oscuro);
        Decorador.Sprite2D("Vidriera", Decorador.CapaFondo, new Vector3(0f, 5.7f, 3.3f),
            new Vector2(6.6f, 8f), new Color(0.55f, 0.65f, 0.9f));
        Decorador.Sprite2D("Vidriera_Bestia", Decorador.CapaFondo, new Vector3(-1.6f, 3.2f, 3.25f),
            new Vector2(1.6f, 2.6f), new Color(0.45f, 0.3f, 0.2f));
        Decorador.Sprite2D("Vidriera_Bella", Decorador.CapaFondo, new Vector3(0.6f, 4.6f, 3.25f),
            new Vector2(1.5f, 5.2f), new Color(0.95f, 0.8f, 0.3f));
        Decorador.Sprite2D("Cortina_Izq", Decorador.CapaFondo, new Vector3(-4.3f, 5.5f, 3.2f),
            new Vector2(3.1f, 11f), cortina);
        Decorador.Sprite2D("Cortina_Der", Decorador.CapaFondo, new Vector3(4.3f, 5.5f, 3.2f),
            new Vector2(3.1f, 11f), cortina);

        // ----- Capa 3: la mesa de la rosa (3D) -----
        float mx = 6.28f;   // la misma X que el objeto Rosa
        float mz = 1.6f;
        Decorador.Prop3D("Mesa_Base", new Vector3(mx, 0.1f, mz), new Vector3(1.6f, 0.1f, 1.6f), Madera,
            false, PrimitiveType.Cylinder);
        Decorador.Prop3D("Mesa_Pie", new Vector3(mx, 1.2f, mz), new Vector3(0.7f, 1.2f, 0.7f), Madera,
            false, PrimitiveType.Cylinder);
        Decorador.Prop3D("Mesa_Tablero", new Vector3(mx, 2.5f, mz), new Vector3(2.8f, 0.1f, 2.8f), Madera,
            false, PrimitiveType.Cylinder);

        // ----- Capa 2: la rosa bajo su campana de cristal (2D) -----
        Color verde = new Color(0.2f, 0.6f, 0.3f);

        Decorador.SpriteDeSuelo("Rosa_Tallo", Decorador.CapaMedio, mx, 2.6f, mz, new Vector2(0.1f, 1.3f), verde);
        Decorador.Sprite2D("Rosa_Hoja_1", Decorador.CapaMedio, new Vector3(mx - 0.3f, 3.4f, mz),
            new Vector2(0.4f, 0.25f), verde);
        Decorador.Sprite2D("Rosa_Hoja_2", Decorador.CapaMedio, new Vector3(mx + 0.3f, 3.1f, mz),
            new Vector2(0.4f, 0.25f), verde);
        Decorador.Sprite2D("Rosa_Flor", Decorador.CapaMedio, new Vector3(mx, 4.1f, mz),
            new Vector2(0.7f, 0.7f), new Color(0.9f, 0.15f, 0.3f));
        Decorador.SpriteDeSuelo("Rosa_Campana", Decorador.CapaMedio, mx, 2.6f, mz - 0.2f,
            new Vector2(1.8f, 2.4f), new Color(0.8f, 0.92f, 1f, 0.35f));

        // ----- La puerta y la cámara -----
        Puerta("Puerta_Castillo", new Vector3(-7.6f, 0f, 0f), new Color(0.55f, 0.1f, 0.12f));

        FijarCamara(new Vector3(-5.2f, 1f, 0f), new Color(0.1f, 0.08f, 0.1f));

        Terminar("Sala de la rosa reconstruida.");
    }

    // ---------- Ayudas ----------

    // Un mueble del minijuego de la cocina: 2 de ancho, 1,2 de alto, sin colisión
    static GameObject Mueble(string nombre, float x, Color color)
    {
        return Decorador.Prop3D(nombre, new Vector3(x, 0.6f, 1.2f), new Vector3(2f, 1.2f, 1.2f), color);
    }

    static void Puerta(string nombre, Vector3 pos, Color color)
    {
        DecoradoAyuda.Mover(nombre, pos);

        GameObject p = DecoradoAyuda.Buscar(nombre);
        if (p == null) return;

        Transform h = DecoradoAyuda.BuscarEn(p.transform, "SPR_Puerta");
        if (h != null && h != p.transform)
        {
            Undo.RecordObject(h, "Decorado");
            h.localPosition = new Vector3(0f, 1.7f, 0.4f);
            h.localRotation = Quaternion.identity;
            h.localScale = new Vector3(2.2f, 3.4f, 1f);

            SpriteRenderer sr = h.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Undo.RecordObject(sr, "Decorado");
                sr.color = color;
            }
        }

        DecoradoAyuda.Trigger(nombre, new Vector3(0f, 1.7f, 0f), new Vector3(2f, 3.4f, 4f));
    }

    static void FijarCamara(Vector3 posJugador, Color fondo)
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
        DecoradoAyuda.FondoCamara(fondo);
    }

    static void Terminar(string mensaje)
    {
        Selection.activeGameObject = Decorador.Raiz().gameObject;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log(mensaje);
    }
}
