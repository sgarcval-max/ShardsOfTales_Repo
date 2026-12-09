using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Reconstruye la cocina y la sala de la rosa siguiendo el layout (Layout_BellaYBestia.png)
public static class DecoradoCocinaRosa
{
    static readonly Vector3 OffsetCamara = new Vector3(0f, 2.5f, -9f);

    static readonly Color Oscuro = new Color(0.22f, 0.2f, 0.22f);
    static readonly Color Madera = new Color(0.5f, 0.33f, 0.22f);

    // ======================== COCINA (vista desde arriba) ========================

    [MenuItem("Shards of Tales/Decorado/Reconstruir la cocina")]
    static void Cocina()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Cocina_00", "Cocina")) return;

        // El minijuego tiene que tener el campo nuevo (Paso 1)
        GameObject mj = DecoradoAyuda.Buscar("MinijuegoCocina");
        if (mj == null) return;

        MinijuegoCocina script = mj.GetComponent<MinijuegoCocina>();
        if (script == null || new SerializedObject(script).FindProperty("puntosCocina") == null)
        {
            EditorUtility.DisplayDialog("Cocina",
                "MinijuegoCocina todavía no tiene el campo Puntos Cocina. Haz primero el Paso 1.", "Vale");
            return;
        }

        Decorador.BorrarInterno();

        Color pared = new Color(0.45f, 0.3f, 0.2f);

        // Capa 1: el suelo de baldosas (2D, plano). Las naranjas van sobre la base crema.
        Plano("Suelo_Base", Decorador.CapaFondo, new Vector3(0f, 0f, 0f), new Vector2(24f, 14f),
            new Color(1f, 0.95f, 0.78f), -10);

        for (int ix = 0; ix < 12; ix++)
        {
            for (int iz = 0; iz < 7; iz++)
            {
                if ((ix + iz) % 2 == 0) continue;

                Plano("Baldosa_" + ix + "_" + iz, Decorador.CapaFondo,
                    new Vector3(-11f + 2f * ix, 0f, -6f + 2f * iz), new Vector2(2f, 2f),
                    new Color(1f, 0.7f, 0.35f), -9);
            }
        }

        // Capa 3: las paredes (3D)
        Decorador.Prop3D("Pared_Norte", new Vector3(0f, 1.25f, 7.5f), new Vector3(26f, 2.5f, 1f), pared, true);
        Decorador.Prop3D("Pared_Sur", new Vector3(0f, 1.25f, -7.5f), new Vector3(26f, 2.5f, 1f), pared, true);
        Decorador.Prop3D("Pared_Oeste", new Vector3(-12.5f, 1.25f, 0f), new Vector3(1f, 2.5f, 16f), pared, true);
        Decorador.Prop3D("Pared_Este", new Vector3(12.5f, 1.25f, 0f), new Vector3(1f, 2.5f, 16f), pared, true);

        // Capa 3: los seis muebles del minijuego (3D). Arriba se deja, abajo se coge.
        GameObject[] muebles = new GameObject[6];
        muebles[0] = Mueble("Olla", -6f, 5.5f, new Color(0.5f, 0.5f, 0.55f));
        muebles[1] = Mueble("Sarten", 0f, 5.5f, new Color(0.2f, 0.2f, 0.22f));
        muebles[2] = Mueble("Cazo", 6f, 5.5f, new Color(0.85f, 0.4f, 0.2f));
        muebles[3] = Mueble("Despensa", -9f, -5f, new Color(0.4f, 0.28f, 0.2f));
        muebles[4] = Mueble("Caja_Carne", 0f, -5f, new Color(0.6f, 0.65f, 0.7f));
        muebles[5] = Mueble("Nevera", 9f, -5f, new Color(0.8f, 0.9f, 0.95f));

        // Capa 3: los estantes (pared izquierda) y el mueble en L (pared derecha), en 3D
        Decorador.Prop3D("Estante_1", new Vector3(-11.3f, 1.5f, 4.8f), new Vector3(1.4f, 3f, 3.6f), Madera, true);
        Decorador.Prop3D("Estante_2", new Vector3(-11.3f, 1.5f, -4.8f), new Vector3(1.4f, 3f, 3.6f), Madera, true);
        Decorador.Prop3D("Mueble_L_Pared", new Vector3(11.1f, 0.6f, 0.5f), new Vector3(1.8f, 1.2f, 6f), Madera, true);
        Decorador.Prop3D("Mueble_L_Pie", new Vector3(8.8f, 0.6f, 3.5f), new Vector3(2.8f, 1.2f, 1.8f), Madera, true);

        // Chip, la tacita, encima del mueble en L (decorativa)
        Plano("Chip", Decorador.CapaMedio, new Vector3(11.1f, 1.25f, 2.2f), new Vector2(0.7f, 0.7f),
            new Color(0.95f, 0.95f, 0.9f), 1);

        // Potts se mueve junto al mueble en L, como en el layout
        DecoradoAyuda.Mover("Potts", new Vector3(8.2f, 0f, 0.5f));

        // Se conectan los 6 muebles al minijuego
        SerializedObject so = new SerializedObject(script);
        SerializedProperty lista = so.FindProperty("puntosCocina");
        lista.arraySize = muebles.Length;
        for (int i = 0; i < muebles.Length; i++)
            lista.GetArrayElementAtIndex(i).objectReferenceValue = muebles[i].transform;
        so.ApplyModifiedProperties();

        DecoradoAyuda.FondoCamara(new Color(0.16f, 0.1f, 0.06f));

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

    // Un dibujo 2D tumbado en el suelo (para la vista desde arriba)
    static GameObject Plano(string nombre, string capa, Vector3 centro, Vector2 tamano, Color color, int orden)
    {
        GameObject g = Decorador.Sprite2D(nombre, capa, centro, tamano, color);
        g.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        g.GetComponent<SpriteRenderer>().sortingOrder = orden;
        return g;
    }

    // Un mueble del minijuego: 3 de ancho, 1 de alto, 2 de fondo, con colisión
    static GameObject Mueble(string nombre, float x, float z, Color color)
    {
        return Decorador.Prop3D(nombre, new Vector3(x, 0.5f, z), new Vector3(3f, 1f, 2f), color, true);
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
