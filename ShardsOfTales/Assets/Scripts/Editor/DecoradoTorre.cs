using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Reconstruye la torre del flautista siguiendo el layout (Layout_FlautistaH_Torre.png)
public static class DecoradoTorre
{
    // Escala: 50 píxeles del layout = 1 unidad (el jugador mide 2)
    const float S = 0.02f;
    static float X(float px) { return (px - 535f) * S; }
    static float Y(float py) { return (1920f - py) * S; }

    // Altura de la parte de arriba de cada suelo
    const float SueloPiso1 = 12.6f;
    const float SueloPiso2 = 24.3f;

    [MenuItem("Shards of Tales/Decorado/Reconstruir la torre")]
    static void Reconstruir()
    {
        if (EditorSceneManager.GetActiveScene().name != "SCN_Flautista_00")
        {
            EditorUtility.DisplayDialog("Torre", "Abre primero la escena SCN_Flautista_00.", "Vale");
            return;
        }

        Decorador.BorrarInterno();

        Estructura();
        Objetos();
        Puzzle();
        Decorar();
        Camara();

        Selection.activeGameObject = Decorador.Raiz().gameObject;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Torre reconstruida.");
    }

    // ---------- Estructura: paredes, techo y suelos ----------

    static void Estructura()
    {
        Cubo("Suelo", new Vector3(0f, -0.5f, 1.5f), new Vector3(18.6f, 1f, 9f));
        Cubo("Pared_Izq", new Vector3(-8.8f, 19.2f, 1.5f), new Vector3(1f, 40f, 9f));
        Cubo("Pared_Der", new Vector3(8.8f, 19.2f, 1.5f), new Vector3(1f, 40f, 9f));
        Cubo("Techo", new Vector3(0f, 38.9f, 1.5f), new Vector3(18.6f, 1f, 9f));

        // Los suelos de los pisos, con el hueco de la escalera a la derecha
        Cubo("Piso1_Izq", new Vector3(-2.05f, SueloPiso1 - 0.5f, 1.5f), new Vector3(12.5f, 1f, 9f));
        Cubo("Piso1_Der", new Vector3(7.4f, SueloPiso1 - 0.5f, 1.5f), new Vector3(1.8f, 1f, 9f));
        Cubo("Piso2_Izq", new Vector3(-2.05f, SueloPiso2 - 0.5f, 1.5f), new Vector3(12.5f, 1f, 9f));
        Cubo("Piso2_Der", new Vector3(7.4f, SueloPiso2 - 0.5f, 1.5f), new Vector3(1.8f, 1f, 9f));

        // La pared del fondo antigua se sustituye por una imagen 2D
        Activar("Fondo", false);
    }

    // ---------- Tus objetos de siempre, en su sitio del layout ----------

    static void Objetos()
    {
        Mover("Player_2D", new Vector3(-5.4f, 1f, 0f));
        Mover("Flautista", new Vector3(2.5f, 0f, 0f));

        Mover("Cofre", new Vector3(-4.9f, SueloPiso1, 0f));
        Hijo("Cofre", "SPR_Cofre", new Vector3(0f, 0.8f, 0.3f), new Vector3(2.4f, 1.6f, 1f));

        Mover("Llave", new Vector3(-5.8f, 33.6f, 0f));

        // Puerta de salida al pueblo (derecha)
        Mover("Puerta", new Vector3(7.4f, 0f, 0f));
        Hijo("Puerta", "SPR_Puerta", new Vector3(0f, 2.5f, 0.5f), new Vector3(2.2f, 5f, 1f));
        Trigger("Puerta", new Vector3(0f, 2f, 0f), new Vector3(2.4f, 4f, 4f));

        // Escalera (llega hasta un poco por encima del suelo de arriba)
        Mover("Escalera", new Vector3(5.35f, 13.5f, 0f));
        Trigger("Escalera", Vector3.zero, new Vector3(2.2f, 27.5f, 2f));
        GameObject esc = Buscar("Escalera");
        if (esc != null)
        {
            Transform visual = BuscarEn(esc.transform, "Visual");
            if (visual != null && visual != esc.transform)
            {
                Undo.RecordObject(visual.gameObject, "Torre");
                visual.gameObject.SetActive(false);
            }
        }

        // Dónde aparece el jugador al volver del pueblo
        GameObject lleg = Buscar("LlegadaPorPuerta");
        if (lleg != null)
        {
            LlegadaPorPuerta l = lleg.GetComponent<LlegadaPorPuerta>();
            if (l != null)
            {
                SerializedObject so = new SerializedObject(l);
                SerializedProperty xs = so.FindProperty("posicionesX");
                xs.arraySize = 2;
                xs.GetArrayElementAtIndex(0).floatValue = -5.4f;
                xs.GetArrayElementAtIndex(1).floatValue = 6.9f;
                so.ApplyModifiedProperties();
            }
        }
    }

    // ---------- El puzle de las 7 plataformas ----------

    static void Puzzle()
    {
        GameObject padre = Buscar("PuzzlePlataformas");
        if (padre == null) return;

        // Fuera las plataformas antiguas
        for (int i = padre.transform.childCount - 1; i >= 0; i--)
        {
            Transform h = padre.transform.GetChild(i);
            if (h.name.StartsWith("Plataforma_"))
                Undo.DestroyObjectImmediate(h.gameObject);
        }

        // De la más baja (junto a la escalera) a la más alta (donde está la llave)
        Vector3[] posiciones =
        {
            new Vector3(X(709f), Y(602f), 0f),
            new Vector3(X(651f), Y(530f), 0f),
            new Vector3(X(558f), Y(508f), 0f),
            new Vector3(X(477f), Y(468f), 0f),
            new Vector3(X(397f), Y(410f), 0f),
            new Vector3(X(327f), Y(352f), 0f),
            new Vector3(X(245f), Y(297f), 0f)
        };

        GameObject[] plataformas = new GameObject[posiciones.Length];

        for (int i = 0; i < posiciones.Length; i++)
        {
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.name = "Plataforma_" + (i + 1);
            p.transform.SetParent(padre.transform, false);
            p.transform.position = posiciones[i];
            p.transform.localScale = new Vector3(1.6f, 0.35f, 2.5f);
            Undo.RegisterCreatedObjectUndo(p, "Torre");
            plataformas[i] = p;
        }

        // La zona donde suenan las notas: todo el piso de arriba
        Trigger("PuzzlePlataformas", new Vector3(0f, 31f, 0f), new Vector3(17f, 16f, 4f));

        // Se conectan al script del puzle: 7 plataformas y la escala 1 a 7 (Do a Si)
        PuzzleNotas pz = padre.GetComponent<PuzzleNotas>();
        if (pz == null)
        {
            Debug.LogWarning("Torre: PuzzlePlataformas no tiene el script PuzzleNotas.");
            return;
        }

        SerializedObject so = new SerializedObject(pz);
        SerializedProperty lista = so.FindProperty("plataformas");
        SerializedProperty secuencia = so.FindProperty("secuencia");

        lista.arraySize = plataformas.Length;
        secuencia.arraySize = plataformas.Length;

        for (int i = 0; i < plataformas.Length; i++)
        {
            lista.GetArrayElementAtIndex(i).objectReferenceValue = plataformas[i];
            secuencia.GetArrayElementAtIndex(i).intValue = i + 1;
        }

        so.ApplyModifiedProperties();
    }

    // ---------- El decorado ----------

    static void Decorar()
    {
        Color piedra = new Color(0.82f, 0.78f, 0.72f);
        Color cristal = new Color(0.7f, 0.85f, 0.95f);
        Color oscuro = new Color(0.25f, 0.25f, 0.25f);
        Color madera = new Color(0.55f, 0.38f, 0.24f);
        Color cajas = new Color(0.7f, 0.5f, 0.28f);

        // Capa 1: la pared del fondo y las ventanas (2D)
        Decorador.Sprite2D("Fondo_Pared", Decorador.CapaFondo, new Vector3(0f, 19.2f, 3.5f),
            new Vector2(17.2f, 40f), piedra);
        Decorador.Sprite2D("Ventana_Piso0", Decorador.CapaFondo, new Vector3(X(540f), Y(1495f), 3.4f),
            new Vector2(4.8f, 5f), cristal);
        Decorador.Sprite2D("Ventana_Piso1_Izq", Decorador.CapaFondo, new Vector3(X(322f), Y(910f), 3.4f),
            new Vector2(3.5f, 4.6f), cristal);
        Decorador.Sprite2D("Ventana_Piso1_Der", Decorador.CapaFondo, new Vector3(X(770f), Y(910f), 3.4f),
            new Vector2(3.4f, 4.4f), cristal);
        Decorador.Sprite2D("Ventana_Piso2", Decorador.CapaFondo, new Vector3(X(765f), Y(190f), 3.4f),
            new Vector2(3.3f, 3.8f), cristal);

        // Capa 2: el pentagrama, la escalera y la puerta de entrada (2D)
        Decorador.Sprite2D("Clave_de_Sol", Decorador.CapaMedio, new Vector3(X(230f), Y(290f), 3.2f),
            new Vector2(1.9f, 7.5f), oscuro);

        float[] lineas = { 28.4f, 30.5f, 32.6f, 34.8f, 37f };
        for (int i = 0; i < lineas.Length; i++)
        {
            Decorador.Sprite2D("Linea_Pentagrama_" + (i + 1), Decorador.CapaMedio,
                new Vector3(0f, lineas[i], 3.3f), new Vector2(16.6f, 0.12f), oscuro);
        }

        Decorador.Sprite2D("Escalera", Decorador.CapaMedio, new Vector3(5.35f, 13.6f, 0.4f),
            new Vector2(2.1f, 27.2f), new Color(0.5f, 0.42f, 0.35f));
        Decorador.SpriteDeSuelo("Puerta_Entrada", Decorador.CapaMedio, -7f, 0f, 0.5f,
            new Vector2(2.2f, 5f), new Color(0.35f, 0.22f, 0.12f));

        // Capa 3: los muebles (3D)
        Decorador.Prop3D("Cama", new Vector3(2f, 0.7f, 1.8f), new Vector3(3.2f, 1.4f, 2.2f),
            new Color(0.85f, 0.8f, 0.7f));
        Decorador.Prop3D("Mesita", new Vector3(-0.2f, 0.6f, -1.2f), new Vector3(3f, 1.2f, 1.4f), madera);
        Decorador.Prop3D("Libreria", new Vector3(-4.5f, 2.9f, 1.8f), new Vector3(3.2f, 5.8f, 1.2f), madera);
        Decorador.Prop3D("Balda_1", new Vector3(-6f, 8.8f, 1.8f), new Vector3(2.4f, 0.3f, 1f), madera);
        Decorador.Prop3D("Balda_2", new Vector3(-3.7f, 10.1f, 1.8f), new Vector3(2.4f, 0.3f, 1f), madera);
        Decorador.Prop3D("Estante", new Vector3(0.6f, SueloPiso1 + 2.3f, 2f), new Vector3(3.6f, 4.6f, 1.2f), madera);
        Decorador.Prop3D("Caja_1", new Vector3(-0.6f, SueloPiso1 + 0.9f, 1f), new Vector3(1.8f, 1.8f, 1.8f), cajas);
        Decorador.Prop3D("Caja_2", new Vector3(1.3f, SueloPiso1 + 0.9f, 1f), new Vector3(1.8f, 1.8f, 1.8f), cajas);
        Decorador.Prop3D("Caja_3", new Vector3(0.35f, SueloPiso1 + 2.7f, 1f), new Vector3(1.8f, 1.8f, 1.8f), cajas);
    }

    // ---------- La cámara ----------

    static void Camara()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Undo.RecordObject(cam, "Torre");
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.1f, 0.14f);
    }

    // ---------- Ayudas ----------

    static void Cubo(string nombre, Vector3 pos, Vector3 escala)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        Undo.RecordObject(g.transform, "Torre");
        g.transform.position = pos;
        g.transform.localScale = escala;
    }

    static void Mover(string nombre, Vector3 pos)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        Undo.RecordObject(g.transform, "Torre");
        g.transform.position = pos;
    }

    static void Hijo(string padre, string hijo, Vector3 posLocal, Vector3 escalaLocal)
    {
        GameObject p = Buscar(padre);
        if (p == null) return;

        Transform h = BuscarEn(p.transform, hijo);
        if (h == null || h == p.transform)
        {
            Debug.LogWarning("Torre: no encuentro " + hijo + " dentro de " + padre);
            return;
        }

        Undo.RecordObject(h, "Torre");
        h.localPosition = posLocal;
        h.localScale = escalaLocal;
    }

    static void Trigger(string nombre, Vector3 centro, Vector3 tamano)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        BoxCollider bc = g.GetComponent<BoxCollider>();
        if (bc == null)
        {
            Debug.LogWarning("Torre: " + nombre + " no tiene Box Collider.");
            return;
        }

        Undo.RecordObject(bc, "Torre");
        bc.center = centro;
        bc.size = tamano;
    }

    static void Activar(string nombre, bool activo)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        Undo.RecordObject(g, "Torre");
        g.SetActive(activo);
    }

    static GameObject Buscar(string nombre)
    {
        foreach (GameObject raiz in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            Transform t = BuscarEn(raiz.transform, nombre);
            if (t != null) return t.gameObject;
        }

        Debug.LogWarning("Torre: no encuentro el objeto " + nombre);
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