using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Globalization;
using System.Text;

// Solo lee: copia al portapapeles la lista de objetos de la escena abierta. No cambia nada.
public static class ListarEscena
{
    [MenuItem("Shards of Tales/Herramientas/Copiar lista de objetos de la escena")]
    static void Copiar()
    {
        var escena = EditorSceneManager.GetActiveScene();

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("ESCENA: " + escena.name);

        foreach (GameObject raiz in escena.GetRootGameObjects())
            Volcar(raiz.transform, 0, sb);

        EditorGUIUtility.systemCopyBuffer = sb.ToString();
        Debug.Log("Lista copiada al portapapeles (" + escena.name + "). Ya puedes pegarla con Ctrl+V.");
    }

    static void Volcar(Transform t, int nivel, StringBuilder sb)
    {
        string sangria = new string(' ', nivel * 2);
        GameObject go = t.gameObject;

        sb.Append(sangria).Append(go.name);
        if (!go.activeSelf) sb.Append(" (desactivado)");
        sb.Append(" | pos ").Append(V(t.position));
        sb.Append(" | esc ").Append(V(t.localScale));
        sb.AppendLine();

        foreach (Component c in go.GetComponents<Component>())
        {
            if (c == null)
            {
                sb.AppendLine(sangria + "  - (script que falta)");
                continue;
            }

            if (c is Transform) continue;

            string linea = sangria + "  - " + c.GetType().Name;

            BoxCollider bc = c as BoxCollider;
            if (bc != null)
                linea += " [trigger=" + bc.isTrigger + ", centro " + V(bc.center) + ", tamaño " + V(bc.size) + "]";

            Camera cam = c as Camera;
            if (cam != null)
                linea += " [ortográfica=" + cam.orthographic + ", fov " + N(cam.fieldOfView) +
                         ", tamaño " + N(cam.orthographicSize) + "]";

            sb.AppendLine(linea);
            Propiedades(c, sangria + "      ", sb);
        }

        // El decorado generado no hace falta repasarlo pieza a pieza
        if (go.name == "Decorado") return;

        foreach (Transform hijo in t)
            Volcar(hijo, nivel + 1, sb);
    }

    // Los campos de tus scripts (los de Unity no se listan)
    static void Propiedades(Component c, string sangria, StringBuilder sb)
    {
        if (c.GetType().Assembly.GetName().Name != "Assembly-CSharp") return;

        SerializedObject so = new SerializedObject(c);
        SerializedProperty p = so.GetIterator();
        bool entrar = true;

        while (p.NextVisible(entrar))
        {
            entrar = false;
            if (p.name == "m_Script") continue;
            sb.AppendLine(sangria + p.name + " = " + Valor(p));
        }
    }

    static string Valor(SerializedProperty p)
    {
        if (p.isArray && p.propertyType != SerializedPropertyType.String)
            return "lista de " + p.arraySize;

        if (p.propertyType == SerializedPropertyType.Integer) return p.intValue.ToString();
        if (p.propertyType == SerializedPropertyType.Boolean) return p.boolValue.ToString();
        if (p.propertyType == SerializedPropertyType.Float) return N(p.floatValue);
        if (p.propertyType == SerializedPropertyType.String) return "\"" + p.stringValue + "\"";
        if (p.propertyType == SerializedPropertyType.Vector3) return V(p.vector3Value);

        if (p.propertyType == SerializedPropertyType.Enum)
        {
            int i = p.enumValueIndex;
            return (i >= 0 && i < p.enumDisplayNames.Length) ? p.enumDisplayNames[i] : i.ToString();
        }

        if (p.propertyType == SerializedPropertyType.ObjectReference)
            return p.objectReferenceValue != null ? p.objectReferenceValue.name : "(vacío)";

        return "(" + p.propertyType + ")";
    }

    static string N(float f)
    {
        return f.ToString("0.##", CultureInfo.InvariantCulture);
    }

    static string V(Vector3 v)
    {
        return "(" + N(v.x) + ", " + N(v.y) + ", " + N(v.z) + ")";
    }
}
