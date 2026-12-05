using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Reconstruye el bosque, el río y el tronco siguiendo el layout (Layout_FlautistaH_Bosque.png)
public static class DecoradoBosque
{
    // Escala: 50 píxeles del layout = 1 unidad (el jugador mide 2). El suelo está en y = 915 px.
    const float S = 0.02f;
    static float Y(float py) { return (915f - py) * S; }
    static float Xb(float px) { return (px - 404f) * S; }     // panel del bosque
    static float Xt(float px) { return (px - 2042f) * S; }    // panel del tronco

    static readonly Color Madera = new Color(0.5f, 0.35f, 0.22f);
    static readonly Color CieloBosque = new Color(0.66f, 0.84f, 0.8f);
    static readonly Color Tierra = new Color(0.4f, 0.33f, 0.22f);

    // ======================== BOSQUE ========================

    [MenuItem("Shards of Tales/Decorado/Reconstruir el bosque")]
    static void Bosque()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Bosque_00", "Bosque")) return;

        Decorador.BorrarInterno();

        // Suelo nuevo (con colisión) y paredes invisibles
        DecoradoAyuda.Activar("Suelo", false);
        Decorador.Prop3D("Suelo", new Vector3(0f, -0.5f, 1.5f), new Vector3(70f, 1f, 9f), Tierra, true);

        DecoradoAyuda.Cubo("Pared_Izq", new Vector3(-8.9f, 7f, 1.5f), new Vector3(1f, 14f, 9f));
        DecoradoAyuda.Cubo("Pared_Der", new Vector3(8.9f, 7f, 1.5f), new Vector3(1f, 14f, 9f));
        DecoradoAyuda.OcultarRender("Pared_Izq");
        DecoradoAyuda.OcultarRender("Pared_Der");

        // Los troncos de cubo de antes se sustituyen por árboles de dibujo
        DecoradoAyuda.Activar("Arbol_1", false);
        DecoradoAyuda.Activar("Arbol_2", false);
        DecoradoAyuda.Activar("Arbol_3", false);

        // Tus objetos de siempre
        DecoradoAyuda.Mover("Player_2D", new Vector3(-5.9f, 1f, 0f));
        DecoradoAyuda.Mover("NinoSordo", new Vector3(Xb(440f), 0f, 0f));

        DecoradoAyuda.Mover("Salida_Pueblo", new Vector3(-7.9f, 0f, 0f));
        DecoradoAyuda.Trigger("Salida_Pueblo", new Vector3(0f, 1.5f, 0f), new Vector3(2.4f, 3f, 4f));
        DecoradoAyuda.Mover("Salida_Rio", new Vector3(7.9f, 0f, 0f));
        DecoradoAyuda.Trigger("Salida_Rio", new Vector3(0f, 1.5f, 0f), new Vector3(2.4f, 3f, 4f));

        // Capa 1: el cielo
        Decorador.Sprite2D("Fondo_Cielo", Decorador.CapaFondo, new Vector3(0f, 12f, 12f),
            new Vector2(140f, 50f), CieloBosque);

        // Capa 2: el cartel del camino, los árboles y la hierba
        Decorador.SpriteDeSuelo("Cartel_Poste", Decorador.CapaMedio, -7.3f, 0f, 1f,
            new Vector2(0.5f, 5.2f), Madera);
        Decorador.Sprite2D("Cartel_Tabla", Decorador.CapaMedio, new Vector3(-7.1f, 5.6f, 0.98f),
            new Vector2(2.4f, 1.3f), new Color(0.62f, 0.45f, 0.3f));

        // Los dos árboles grandes del layout
        DecoradoAyuda.Arbol("Grande_1", 3.6f, 3.4f, 7f, 2f, 10.5f, 12.5f, 1.5f);
        DecoradoAyuda.Arbol("Grande_2", 7.2f, 2.2f, 7f, 6.8f, 7f, 10f, 2.4f);

        // El bosque continúa a los lados y al fondo
        float[] xs = { -9.5f, -15f, -21f, -27f, 12f, 17f, 23f, 29f };
        for (int i = 0; i < xs.Length; i++)
        {
            DecoradoAyuda.Arbol("Fondo_" + (i + 1), xs[i], 2.4f, 7f + (i % 3), xs[i] - 0.5f, 8f, 9f,
                3f + (i % 4) * 1.5f);
        }

        for (int i = 0; i < 22; i++)
            DecoradoAyuda.Hierba(i + 1, -24f + i * 2.4f + (i % 3) * 0.4f, 0.3f + (i % 2) * 0.3f);

        DecoradoAyuda.FondoCamara(CieloBosque);

        Terminar("Bosque reconstruido.");
    }

    // ======================== RÍO ========================

    [MenuItem("Shards of Tales/Decorado/Reconstruir el río")]
    static void Rio()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Rio_00", "Río")) return;

        Decorador.BorrarInterno();

        float izq = -4.6f;    // borde de la orilla izquierda
        float der = 4.7f;     // borde de la orilla derecha

        // Alturas: cada paso de la escala sube 0,255. El centro de la piedra de Do queda en -2,215.
        float alturaPaso = 0.255f;
        float yDo = -2.215f;

        // Capa 1: el cielo
        Decorador.Sprite2D("Fondo_Cielo", Decorador.CapaFondo, new Vector3(0f, 8f, 14f),
            new Vector2(140f, 50f), CieloBosque);

        // Capa 3: las dos orillas y el agua (3D)
        Color tierra = new Color(0.45f, 0.35f, 0.25f);
        Decorador.Prop3D("Orilla_Izq", new Vector3((izq - 30f) * 0.5f, -3f, 1.5f),
            new Vector3(izq + 30f, 6f, 8f), tierra);
        Decorador.Prop3D("Orilla_Der", new Vector3((der + 30f) * 0.5f, -3f, 1.5f),
            new Vector3(30f - der, 6f, 8f), tierra);
        Decorador.Prop3D("Agua", new Vector3((izq + der) * 0.5f, -4.25f, 3.2f),
            new Vector3(der - izq, 3.5f, 6f), new Color(0.45f, 0.7f, 0.85f));

        // El pentagrama: 5 líneas que cruzan el río (2D)
        int[] pasosLinea = { 2, 4, 6, 8, 10 };
        for (int i = 0; i < pasosLinea.Length; i++)
        {
            Decorador.Sprite2D("Linea_Pentagrama_" + (i + 1), Decorador.CapaMedio,
                new Vector3((izq + der) * 0.5f, yDo + pasosLinea[i] * alturaPaso, 0.1f),
                new Vector2(der - izq, 0.08f), new Color(0.8f, 0.95f, 0.92f));
        }

        // Las 11 piedras, cada una a la altura de su nota
        string[] notas = { "Re", "Mi", "La", "Mi", "Fa", "La", "Sol", "Fa", "Mi", "Re", "La" };
        int[] pasos = { 1, 2, 5, 2, 3, 5, 4, 3, 2, 1, 5 };

        GameObject[] piedras = new GameObject[notas.Length];
        for (int i = 0; i < notas.Length; i++)
        {
            float x = -3.9f + i * 0.78f;
            float y = yDo + pasos[i] * alturaPaso;

            piedras[i] = Decorador.Prop3D("Piedra_" + (i + 1) + "_" + notas[i],
                new Vector3(x, y, 0f), new Vector3(0.7f, 0.3f, 0.6f),
                new Color(0.4f, 0.4f, 0.42f), false, PrimitiveType.Sphere);
        }

        // Dónde empieza y dónde acaba la niña
        GameObject inicio = DecoradoAyuda.Punto("Punto_Inicio", new Vector3(-5.2f, 0f, -0.5f));
        GameObject final = DecoradoAyuda.Punto("Punto_Final", new Vector3(5.2f, 0f, -0.5f));
        DecoradoAyuda.Mover("NinaCiega", inicio.transform.position);

        // El bosque del fondo: los troncos bajan hasta el fondo del río
        float[] xs = { -26f, -20f, -14f, -8f, -2f, 4f, 10f, 16f, 22f, 28f };
        for (int i = 0; i < xs.Length; i++)
        {
            DecoradoAyuda.Arbol("Fondo_" + (i + 1), xs[i], 2.6f, 14f, xs[i] - 0.4f, 8.5f, 9f,
                8f + (i % 3) * 1.5f, -6f);
        }

        // Se conecta al script del río
        GameObject go = DecoradoAyuda.Buscar("RioPartitura");
        if (go != null)
        {
            RioPartitura rp = go.GetComponent<RioPartitura>();
            if (rp != null)
            {
                SerializedObject so = new SerializedObject(rp);

                SerializedProperty pn = so.FindProperty("notas");
                pn.arraySize = notas.Length;
                for (int i = 0; i < notas.Length; i++)
                    pn.GetArrayElementAtIndex(i).stringValue = notas[i];

                SerializedProperty pp = so.FindProperty("piedras");
                pp.arraySize = piedras.Length;
                for (int i = 0; i < piedras.Length; i++)
                    pp.GetArrayElementAtIndex(i).objectReferenceValue = piedras[i].transform;

                so.FindProperty("puntoInicio").objectReferenceValue = inicio.transform;
                so.FindProperty("puntoFinal").objectReferenceValue = final.transform;
                so.FindProperty("alturaTopPiedra").floatValue = 0.15f;
                so.FindProperty("alturaPorPaso").floatValue = alturaPaso;
                so.FindProperty("zNina").floatValue = -0.5f;
                so.ApplyModifiedProperties();
            }
            else
            {
                Debug.LogWarning("Río: RioPartitura no tiene el script. ¿Pegaste el Paso 2?");
            }
        }

        DecoradoAyuda.PonerCamara(new Vector3(0f, 2f, -14f), CieloBosque);

        Terminar("Río reconstruido.");
    }

    // ======================== TRONCO ========================

    [MenuItem("Shards of Tales/Decorado/Reconstruir el tronco")]
    static void Tronco()
    {
        if (!DecoradoAyuda.EsEscena("SCN_Tronco_00", "Tronco")) return;

        Decorador.BorrarInterno();

        // Lo de cubos de antes se sustituye
        DecoradoAyuda.Activar("Orilla_Izq", false);
        DecoradoAyuda.Activar("Orilla_Der", false);
        DecoradoAyuda.Activar("Agua", false);
        DecoradoAyuda.Activar("Tronco", false);
        DecoradoAyuda.Activar("Montana", false);

        // Capa 1: el cielo
        Decorador.Sprite2D("Fondo_Cielo", Decorador.CapaFondo, new Vector3(0f, 10f, 14f),
            new Vector2(140f, 50f), CieloBosque);

        // Capa 3: el suelo y una piedra pequeña (3D)
        Decorador.Prop3D("Suelo", new Vector3(0f, -0.5f, 1.5f), new Vector3(70f, 1f, 9f), Tierra);
        Decorador.Prop3D("Roca_Pequena", new Vector3(Xt(2065f), 0.2f, -0.3f), new Vector3(1.5f, 0.5f, 1f),
            new Color(0.5f, 0.5f, 0.5f));

        // El tronco caído: sube en diagonal hacia la derecha, como en el layout
        Vector2 a = new Vector2(Xt(2150f), Y(855f));   // borde de arriba, extremo izquierdo
        Vector2 b = new Vector2(Xt(2484f), Y(775f));   // borde de arriba, extremo derecho
        Vector2 dir = (b - a).normalized;
        float largo = (b - a).magnitude + 0.5f;
        float radio = 0.7f;
        Vector2 normal = new Vector2(-dir.y, dir.x);
        Vector2 centro = (a + b) * 0.5f - normal * radio;
        float angulo = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        float pendiente = dir.y / dir.x;

        GameObject tronco = Decorador.Prop3D("Tronco_Caido", new Vector3(centro.x, centro.y, 0f),
            new Vector3(radio * 2f, largo * 0.5f, radio * 2f), new Color(0.45f, 0.3f, 0.2f),
            false, PrimitiveType.Cylinder);
        tronco.transform.rotation = Quaternion.Euler(0f, 0f, angulo - 90f);

        // Capa 2: la roca con la cueva, y los árboles (2D)
        Decorador.Sprite2D("Roca_Cueva", Decorador.CapaMedio, new Vector3(6.9f, 6.8f, 1.5f),
            new Vector2(3.9f, 8f), new Color(0.5f, 0.45f, 0.42f));
        Decorador.Sprite2D("Cueva", Decorador.CapaMedio, new Vector3(7.4f, 4.7f, 1.4f),
            new Vector2(3.2f, 3.2f), new Color(0.08f, 0.06f, 0.06f));

        DecoradoAyuda.Arbol("Grande", -6.2f, 3.6f, 7f, -4.6f, 10f, 12f, 1.5f);

        float[] xs = { -14f, -20f, -26f, -32f };
        for (int i = 0; i < xs.Length; i++)
            DecoradoAyuda.Arbol("Fondo_" + (i + 1), xs[i], 2.4f, 7f + (i % 2), xs[i] - 0.5f, 8f, 9f,
                3f + i * 1.5f);

        for (int i = 0; i < 18; i++)
            DecoradoAyuda.Hierba(i + 1, -20f + i * 2.2f + (i % 3) * 0.4f, 0.3f + (i % 2) * 0.3f);

        // Los puntos del niño: en el suelo, al principio del tronco y al final
        float xInicio = a.x + 0.3f;
        float xFin = b.x - 0.4f;
        GameObject suelo = DecoradoAyuda.Punto("Punto_Suelo", new Vector3(Xt(1940f), 0f, 0f));
        GameObject inicio = DecoradoAyuda.Punto("Punto_TroncoInicio",
            new Vector3(xInicio, a.y + (xInicio - a.x) * pendiente, 0f));
        GameObject fin = DecoradoAyuda.Punto("Punto_TroncoFin",
            new Vector3(xFin, a.y + (xFin - a.x) * pendiente, 0f));

        DecoradoAyuda.Mover("NinoCojo", suelo.transform.position);

        // Se conecta al minijuego
        GameObject go = DecoradoAyuda.Buscar("MinijuegoEquilibrio");
        if (go != null)
        {
            MinijuegoEquilibrio mj = go.GetComponent<MinijuegoEquilibrio>();
            if (mj != null)
            {
                SerializedObject so = new SerializedObject(mj);
                so.FindProperty("puntoSuelo").objectReferenceValue = suelo.transform;
                so.FindProperty("inicio").objectReferenceValue = inicio.transform;
                so.FindProperty("fin").objectReferenceValue = fin.transform;
                so.ApplyModifiedProperties();
            }
            else
            {
                Debug.LogWarning("Tronco: MinijuegoEquilibrio no tiene el script. ¿Pegaste el Paso 2?");
            }
        }

        DecoradoAyuda.PonerCamara(new Vector3(0f, 3.5f, -13f), CieloBosque);

        Terminar("Tronco reconstruido.");
    }

    // ---------- Ayudas ----------

    static void Terminar(string mensaje)
    {
        Selection.activeGameObject = Decorador.Raiz().gameObject;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log(mensaje);
    }
}