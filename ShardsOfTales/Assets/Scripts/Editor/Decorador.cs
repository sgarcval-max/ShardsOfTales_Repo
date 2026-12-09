using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using System.IO;

// Herramientas para montar decorados provisionales 2.5D:
//  - Capa 1: fondo 2D (lejos)
//  - Capa 2: sprites 2D (árboles, personajes, casas...)
//  - Capa 3: props 3D (suelo, muebles...)
public static class Decorador
{
    const string CarpetaBase = "Assets/Placeholders";
    const string CarpetaMateriales = "Assets/Placeholders/Materiales";
    const string RutaSprite = "Assets/Placeholders/SPR_Cuadrado.png";

    public const string NombreRaiz = "Decorado";
    public const string CapaFondo = "Capa1_Fondo_2D";
    public const string CapaMedio = "Capa2_Medio_2D";
    public const string CapaCercano = "Capa3_Cercano_3D";

    // Pon false si no quieres los carteles con el nombre de cada pieza
    public static bool Etiquetas = false;

    // ---------- Capas ----------

    public static Transform Raiz()
    {
        GameObject r = GameObject.Find(NombreRaiz);
        if (r == null)
        {
            r = new GameObject(NombreRaiz);
            Undo.RegisterCreatedObjectUndo(r, "Crear decorado");
        }
        return r.transform;
    }

    public static Transform Capa(string nombre)
    {
        Transform raiz = Raiz();
        Transform capa = raiz.Find(nombre);

        if (capa == null)
        {
            GameObject g = new GameObject(nombre);
            g.transform.SetParent(raiz, false);
            Undo.RegisterCreatedObjectUndo(g, "Crear capa");
            capa = g.transform;
        }

        return capa;
    }

    // ---------- Piezas ----------

    // Pieza 3D (suelo, muebles...). "centro" es el centro de la pieza; "tamano", en metros.
    public static GameObject Prop3D(string nombre, Vector3 centro, Vector3 tamano, Color color,
        bool colision = false, PrimitiveType forma = PrimitiveType.Cube)
    {
        GameObject go = GameObject.CreatePrimitive(forma);
        go.name = "SM_" + nombre;
        go.transform.SetParent(Capa(CapaCercano), false);
        go.transform.position = centro;
        go.transform.localScale = tamano;
        go.GetComponent<Renderer>().sharedMaterial = MaterialDe(color);

        if (!colision)
        {
            Collider c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
        }

        Undo.RegisterCreatedObjectUndo(go, "Crear prop 3D");
        if (Etiquetas) PonerEtiqueta(go.transform, nombre, -0.51f);
        return go;
    }

    // Imagen 2D plana (fondos, árboles, casas, personajes...). "centro" es el centro de la imagen.
    public static GameObject Sprite2D(string nombre, string capa, Vector3 centro, Vector2 tamano, Color color)
    {
        GameObject go = new GameObject("SPR_" + nombre);
        go.transform.SetParent(Capa(capa), false);
        go.transform.position = centro;
        go.transform.localScale = new Vector3(tamano.x, tamano.y, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteCuadrado();
        sr.color = color;

        Undo.RegisterCreatedObjectUndo(go, "Crear sprite 2D");
        if (Etiquetas) PonerEtiqueta(go.transform, nombre, -0.01f);
        return go;
    }

    // Imagen 2D apoyada en el suelo: "piesY" es la altura de los pies
    public static GameObject SpriteDeSuelo(string nombre, string capa, float x, float piesY, float z,
        Vector2 tamano, Color color)
    {
        return Sprite2D(nombre, capa, new Vector3(x, piesY + tamano.y * 0.5f, z), tamano, color);
    }

    // Árbol provisional: un tronco y una copa
    public static void Arbol(float x, float z, float alto, int numero)
    {
        SpriteDeSuelo("Arbol_Tronco_" + numero, CapaMedio, x, 0f, z,
            new Vector2(alto * 0.12f, alto * 0.55f), new Color(0.43f, 0.32f, 0.22f));
        SpriteDeSuelo("Arbol_Copa_" + numero, CapaMedio, x, alto * 0.45f, z - 0.02f,
            new Vector2(alto * 0.55f, alto * 0.55f), new Color(0.3f, 0.55f, 0.28f));
    }

    // ---------- Materiales y sprite provisional ----------

    static Material MaterialDe(Color c)
    {
        string nombre = "M_Deco_" + ColorUtility.ToHtmlStringRGB(c);
        string ruta = CarpetaMateriales + "/" + nombre + ".mat";

        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m != null) return m;

        AsegurarCarpetas();
        m = new Material(ShaderPorDefecto());
        m.color = c;
        AssetDatabase.CreateAsset(m, ruta);
        return m;
    }

    // El material por defecto de tu proyecto (sirve igual con URP que con el render normal)
    static Shader ShaderPorDefecto()
    {
        GameObject t = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Shader s = t.GetComponent<Renderer>().sharedMaterial.shader;
        Object.DestroyImmediate(t);
        return s;
    }

    static Sprite SpriteCuadrado()
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(RutaSprite);
        if (s != null) return s;

        AsegurarCarpetas();

        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] px = new Color[16];
        for (int i = 0; i < px.Length; i++) px[i] = Color.white;
        tex.SetPixels(px);
        tex.Apply();
        File.WriteAllBytes(RutaSprite, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(RutaSprite);
        TextureImporter ti = (TextureImporter)AssetImporter.GetAtPath(RutaSprite);
        ti.textureType = TextureImporterType.Sprite;
        ti.spritePixelsPerUnit = 4f;
        ti.filterMode = FilterMode.Point;
        ti.mipmapEnabled = false;
        ti.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(RutaSprite);
    }

    static void AsegurarCarpetas()
    {
        if (!AssetDatabase.IsValidFolder(CarpetaBase))
            AssetDatabase.CreateFolder("Assets", "Placeholders");
        if (!AssetDatabase.IsValidFolder(CarpetaMateriales))
            AssetDatabase.CreateFolder(CarpetaBase, "Materiales");
    }

    static void PonerEtiqueta(Transform padre, string texto, float zLocal)
    {
        GameObject lg = new GameObject("Etiqueta");
        lg.transform.SetParent(padre, false);

        // El cartel no se deforma aunque la pieza sea alargada
        Vector3 s = padre.lossyScale;
        lg.transform.localScale = new Vector3(
            1f / Mathf.Max(0.0001f, s.x),
            1f / Mathf.Max(0.0001f, s.y),
            1f / Mathf.Max(0.0001f, s.z));
        lg.transform.localPosition = new Vector3(0f, 0f, zLocal);

        TextMeshPro t = lg.AddComponent<TextMeshPro>();
        t.text = texto.Replace('_', ' ');
        t.fontSize = 4f;
        t.alignment = TextAlignmentOptions.Center;
        t.color = new Color(0.1f, 0.1f, 0.1f);
        t.rectTransform.sizeDelta = new Vector2(10f, 3f);
        t.sortingOrder = 200;
    }

    // ---------- Órdenes del menú ----------

    [MenuItem("Shards of Tales/Decorado/Crear demostración")]
    static void Demostracion()
    {
        BorrarInterno();

        // Capa 1: fondo 2D, muy lejos (el cielo, el sol y una nube)
        Sprite2D("Fondo_Cielo", CapaFondo, new Vector3(0f, 8f, 18f), new Vector2(140f, 50f),
            new Color(0.6f, 0.8f, 0.93f));
        Sprite2D("Sol", CapaFondo, new Vector3(-16f, 15f, 17.5f), new Vector2(5f, 5f),
            new Color(1f, 0.9f, 0.45f));
        Sprite2D("Nube", CapaFondo, new Vector3(8f, 14f, 17.5f), new Vector2(11f, 3f), Color.white);

        // Capa 2: sprites 2D (árboles y personajes), a distintas distancias
        for (int i = 0; i < 8; i++)
            Arbol(-24f + i * 7f, 3f + (i % 3) * 2f, 7f + (i % 2) * 2f, i);

        SpriteDeSuelo("Personaje", CapaMedio, 0f, 0f, 0f, new Vector2(1f, 2f), new Color(1f, 0.6f, 0.1f));
        SpriteDeSuelo("NPC", CapaMedio, 4f, 0f, 0f, new Vector2(1f, 2f), new Color(0.7f, 0.2f, 0.9f));

        // Capa 3: props 3D, cerca de la cámara (el suelo y unos muebles)
        Prop3D("Suelo", new Vector3(0f, -0.5f, 2f), new Vector3(70f, 1f, 12f),
            new Color(0.45f, 0.35f, 0.25f), true);
        Prop3D("Caja_1", new Vector3(-6f, 0.75f, -1f), new Vector3(1.5f, 1.5f, 1.5f),
            new Color(0.7f, 0.5f, 0.25f));
        Prop3D("Caja_2", new Vector3(-4.2f, 0.5f, -1.5f), new Vector3(1f, 1f, 1f),
            new Color(0.7f, 0.5f, 0.25f));
        Prop3D("Mesa", new Vector3(8f, 0.6f, -1f), new Vector3(3f, 1.2f, 1.6f),
            new Color(0.55f, 0.3f, 0.2f));

        Selection.activeGameObject = Raiz().gameObject;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    [MenuItem("Shards of Tales/Decorado/Quitar carteles de nombre")]
    static void QuitarEtiquetas()
    {
        int n = 0;

        TextMeshPro[] textos = Object.FindObjectsByType<TextMeshPro>(FindObjectsSortMode.None);
        foreach (TextMeshPro t in textos)
        {
            if (t.gameObject.name != "Etiqueta") continue;

            Undo.DestroyObjectImmediate(t.gameObject);
            n++;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Carteles quitados: " + n);
    }

    [MenuItem("Shards of Tales/Decorado/Borrar decorado de la escena")]
    static void Borrar()
    {
        BorrarInterno();
    }

    public static void BorrarInterno()
    {
        GameObject r = GameObject.Find(NombreRaiz);
        if (r != null) Undo.DestroyObjectImmediate(r);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }
}
