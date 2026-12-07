using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Reconstruye la sala de la rosa siguiendo el layout (panel de arriba de Layout_BellaYBestia.png)
public static class DecoradoRosa
{
    // El panel mide 647 x 530 px y se estira a 17,8 x 10 unidades para llenar la pantalla.
    // Centro del panel: x = 1008,5 px. El suelo está en y = 555 px.
    const float SX = 0.0275f;
    const float SY = 0.0189f;
    static float X(float px) { return (px - 1008.5f) * SX; }
    static float Y(float py) { return (555f - py) * SY; }

    static readonly Vector3 OffsetCamara = new Vector3(0f, 2.5f, -9f);

    [MenuItem("Shards of Tales/Decorado/Reconstruir la sala de la rosa")]
    static void Reconstruir()
    {
        if (!DecoradoAyuda.EsEscena("SCN_SalaRosa_00", "Sala de la rosa")) return;

        Decorador.BorrarInterno();

        Estructura();
        Objetos();
        Decorar();
        FijarCamara(new Vector3(-5.2f, 1f, 0f));

        Selection.activeGameObject = Decorador.Raiz().gameObject;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Sala de la rosa reconstruida.");
    }

    // ---------- Estructura: suelo, paredes y techo ----------

    static void Estructura()
    {
        DecoradoAyuda.Cubo("Suelo", new Vector3(0f, -0.5f, 1f), new Vector3(17.8f, 1f, 6f));
        DecoradoAyuda.Cubo("Pared_Izq", new Vector3(-8.9f, 5.5f, 1f), new Vector3(1f, 12f, 6f));
        DecoradoAyuda.Cubo("Pared_Der", new Vector3(8.9f, 5.5f, 1f), new Vector3(1f, 12f, 6f));
        DecoradoAyuda.OcultarRender("Pared_Izq");
        DecoradoAyuda.OcultarRender("Pared_Der");
        DecoradoAyuda.Activar("Fondo", false);

        Decorador.Prop3D("Techo", new Vector3(0f, 10.6f, 1f), new Vector3(19.8f, 1f, 6f),
            new Color(0.15f, 0.12f, 0.22f), true);
    }

    // ---------- Tus objetos de siempre ----------

    static void Objetos()
    {
        DecoradoAyuda.Mover("Player_2D", new Vector3(-5.2f, 1f, 0f));

        // La rosa: el objeto que habla, sobre la mesa. Los dibujos 3D de antes se apagan.
        DecoradoAyuda.Mover("Rosa", new Vector3(X(1237f), 0f, 0f));
        DecoradoAyuda.Trigger("Rosa", new Vector3(0f, 1.5f, 0f), new Vector3(7f, 3f, 4f));
        DecoradoAyuda.Activar("Pedestal", false);
        DecoradoAyuda.Activar("Tallo", false);
        DecoradoAyuda.Activar("Flor", false);

        // La puerta de vuelta al castillo (izquierda)
        DecoradoAyuda.Mover("Puerta_Castillo", new Vector3(-7.6f, 0f, 0f));
        HijoLocal("Puerta_Castillo", "SPR_Puerta", new Vector3(0f, 1.7f, 0.4f), new Vector3(2.2f, 3.4f, 1f));
        DecoradoAyuda.Trigger("Puerta_Castillo", new Vector3(0f, 1.7f, 0f), new Vector3(2f, 3.4f, 4f));
        ColorPuerta("Puerta_Castillo", new Color(0.55f, 0.1f, 0.12f));
    }

    // ---------- El decorado ----------

    static void Decorar()
    {
        Color pared = new Color(0.22f, 0.17f, 0.33f);
        Color cortina = new Color(0.4f, 0.1f, 0.2f);
        Color madera = new Color(0.5f, 0.33f, 0.22f);
        Color verde = new Color(0.2f, 0.6f, 0.3f);
        Color rojo = new Color(0.9f, 0.15f, 0.3f);

        // Capa 1: la pared, la vidriera y las cortinas (2D)
        Decorador.Sprite2D("Fondo_Pared", Decorador.CapaFondo, new Vector3(0f, 5f, 3.5f),
            new Vector2(40f, 22f), pared);

        Decorador.Sprite2D("Vidriera", Decorador.CapaFondo, new Vector3(X(1009f), Y(320f), 3.3f),
            new Vector2(262f * SX, 340f * SY), new Color(0.35f, 0.45f, 0.75f));
        Decorador.Sprite2D("Vidriera_Bella", Decorador.CapaFondo, new Vector3(X(1040f), Y(300f), 3.25f),
            new Vector2(2f, 4.2f), new Color(0.95f, 0.8f, 0.35f));
        Decorador.Sprite2D("Vidriera_Bestia", Decorador.CapaFondo, new Vector3(X(930f), Y(390f), 3.25f),
            new Vector2(1.8f, 3.2f), new Color(0.6f, 0.35f, 0.2f));

        Decorador.SpriteDeSuelo("Cortina_Izq", Decorador.CapaFondo, X(842f), 0f, 3.2f,
            new Vector2(2.8f, 8.6f), cortina);
        Decorador.SpriteDeSuelo("Cortina_Der", Decorador.CapaFondo, X(1170f), 0f, 3.2f,
            new Vector2(2.8f, 8.6f), cortina);

        // Capa 3: la mesa (3D)
        float xm = X(1237f);
        Decorador.Prop3D("Mesa_Tablero", new Vector3(xm, 2.05f, 1.2f), new Vector3(3.6f, 0.3f, 2.2f), madera);
        Decorador.Prop3D("Mesa_Pie", new Vector3(xm, 1f, 1.2f), new Vector3(0.9f, 1f, 0.9f), madera,
            false, PrimitiveType.Cylinder);

        // Capa 2: la rosa con su campana de cristal (2D), sobre la mesa
        Decorador.SpriteDeSuelo("Rosa_Tallo", Decorador.CapaMedio, xm, 2.2f, 0.7f, new Vector2(0.1f, 1.1f), verde);
        Decorador.SpriteDeSuelo("Rosa_Flor", Decorador.CapaMedio, xm, 3.1f, 0.68f, new Vector2(0.75f, 0.75f), rojo);
        Decorador.SpriteDeSuelo("Rosa_Campana", Decorador.CapaMedio, xm, 2.2f, 0.6f, new Vector2(1.6f, 2.3f),
            new Color(0.75f, 0.9f, 1f, 0.3f));
    }

    // ---------- Ayudas ----------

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

    static void ColorPuerta(string puerta, Color color)
    {
        GameObject p = DecoradoAyuda.Buscar(puerta);
        if (p == null) return;

        Transform h = DecoradoAyuda.BuscarEn(p.transform, "SPR_Puerta");
        if (h == null || h == p.transform) return;

        SpriteRenderer sr = h.GetComponent<SpriteRenderer>();
        if (sr == null) return;

        Undo.RecordObject(sr, "Decorado");
        sr.color = color;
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
        DecoradoAyuda.FondoCamara(new Color(0.1f, 0.08f, 0.14f));
    }
}
