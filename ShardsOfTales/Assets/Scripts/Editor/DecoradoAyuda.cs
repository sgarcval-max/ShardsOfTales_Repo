using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Funciones comunes de las herramientas que reconstruyen los niveles
public static class DecoradoAyuda
{
    public static bool EsEscena(string nombre, string titulo)
    {
        if (EditorSceneManager.GetActiveScene().name == nombre) return true;

        EditorUtility.DisplayDialog(titulo, "Abre primero la escena " + nombre + ".", "Vale");
        return false;
    }

    public static GameObject Buscar(string nombre, bool avisar = true)
    {
        foreach (GameObject raiz in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            Transform t = BuscarEn(raiz.transform, nombre);
            if (t != null) return t.gameObject;
        }

        if (avisar) Debug.LogWarning("Decorado: no encuentro el objeto " + nombre);
        return null;
    }

    public static Transform BuscarEn(Transform t, string nombre)
    {
        if (t.name == nombre) return t;

        foreach (Transform hijo in t)
        {
            Transform r = BuscarEn(hijo, nombre);
            if (r != null) return r;
        }

        return null;
    }

    public static void Mover(string nombre, Vector3 pos)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        Undo.RecordObject(g.transform, "Decorado");
        g.transform.position = pos;
    }

    public static void Cubo(string nombre, Vector3 pos, Vector3 escala)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        Undo.RecordObject(g.transform, "Decorado");
        g.transform.position = pos;
        g.transform.localScale = escala;
    }

    public static void Activar(string nombre, bool activo)
    {
        GameObject g = Buscar(nombre, false);
        if (g == null) return;

        Undo.RecordObject(g, "Decorado");
        g.SetActive(activo);
    }

    // Deja de dibujar el objeto, pero sigue chocando
    public static void OcultarRender(string nombre)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        MeshRenderer mr = g.GetComponent<MeshRenderer>();
        if (mr == null) return;

        Undo.RecordObject(mr, "Decorado");
        mr.enabled = false;
    }

    public static void Trigger(string nombre, Vector3 centro, Vector3 tamano)
    {
        GameObject g = Buscar(nombre);
        if (g == null) return;

        BoxCollider bc = g.GetComponent<BoxCollider>();
        if (bc == null)
        {
            Debug.LogWarning("Decorado: " + nombre + " no tiene Box Collider.");
            return;
        }

        Undo.RecordObject(bc, "Decorado");
        bc.center = centro;
        bc.size = tamano;
    }

    // Un punto invisible (si ya existe, solo se mueve)
    public static GameObject Punto(string nombre, Vector3 pos)
    {
        GameObject g = Buscar(nombre, false);
        if (g == null)
        {
            g = new GameObject(nombre);
            Undo.RegisterCreatedObjectUndo(g, "Decorado");
        }

        Undo.RecordObject(g.transform, "Decorado");
        g.transform.position = pos;
        return g;
    }

    public static void PonerCamara(Vector3 pos, Color fondo)
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Undo.RecordObject(cam.transform, "Decorado");
        Undo.RecordObject(cam, "Decorado");
        cam.transform.position = pos;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = fondo;
    }

    public static void FondoCamara(Color fondo)
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Undo.RecordObject(cam, "Decorado");
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = fondo;
    }

    // Árbol grande de dibujo 2D: tronco y copa por separado
    public static void Arbol(string id, float xTronco, float anchoTronco, float altoTronco,
        float xCopa, float anchoCopa, float altoCopa, float z, float piesY = 0f)
    {
        Decorador.SpriteDeSuelo("Arbol_" + id + "_Tronco", Decorador.CapaMedio, xTronco, piesY, z,
            new Vector2(anchoTronco, altoTronco), new Color(0.43f, 0.32f, 0.22f));

        Decorador.SpriteDeSuelo("Arbol_" + id + "_Copa", Decorador.CapaMedio, xCopa,
            piesY + altoTronco - 1f, z - 0.02f,
            new Vector2(anchoCopa, altoCopa), new Color(0.3f, 0.55f, 0.28f));
    }

    public static void Hierba(int numero, float x, float z)
    {
        Decorador.SpriteDeSuelo("Hierba_" + numero, Decorador.CapaMedio, x, 0f, z,
            new Vector2(0.9f, 0.7f), new Color(0.3f, 0.6f, 0.25f));
    }
}