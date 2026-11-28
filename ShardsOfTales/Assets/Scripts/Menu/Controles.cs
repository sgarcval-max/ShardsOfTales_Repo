using UnityEngine;

public enum Accion
{
    Izquierda,
    Derecha,
    Arriba,
    Abajo,
    Saltar,
    Interactuar,
    Nota1,
    Nota2,
    Nota3,
    Nota4,
    Nota5,
    Nota6,
    Nota7
}

public static class Controles
{
    const int Total = 13;

    static KeyCode[] principal;
    static KeyCode[] alternativa;

    // La pausa lo pone a true para que el juego no lea teclas mientras está en pausa
    public static bool Bloqueado;

    public static bool ClicIzquierdo()
    {
        return !Bloqueado && Input.GetMouseButtonDown(0);
    }

    public static string TextoEscrito()
    {
        return Bloqueado ? "" : Input.inputString;
    }

    static readonly KeyCode[] porDefectoPrincipal =
    {
        KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S, KeyCode.Space, KeyCode.E,
        KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4,
        KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7
    };

    static readonly KeyCode[] porDefectoAlternativa =
    {
        KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.UpArrow, KeyCode.DownArrow,
        KeyCode.None, KeyCode.None,
        KeyCode.None, KeyCode.None, KeyCode.None, KeyCode.None,
        KeyCode.None, KeyCode.None, KeyCode.None
    };

    static readonly string[] nombres =
    {
        "Izquierda", "Derecha", "Arriba (subir)", "Abajo (bajar)", "Saltar", "Interactuar",
        "Nota Do", "Nota Re", "Nota Mi", "Nota Fa", "Nota Sol", "Nota La", "Nota Si"
    };

    static void Asegurar()
    {
        if (principal != null) return;

        principal = new KeyCode[Total];
        alternativa = new KeyCode[Total];

        for (int i = 0; i < Total; i++)
        {
            principal[i] = (KeyCode)PlayerPrefs.GetInt("ctrl_p_" + i, (int)porDefectoPrincipal[i]);
            alternativa[i] = (KeyCode)PlayerPrefs.GetInt("ctrl_a_" + i, (int)porDefectoAlternativa[i]);
        }
    }

    // ---------- Lectura ----------

    public static bool Pulsado(Accion a)
    {
        if (Bloqueado) return false;
        Asegurar();
        KeyCode p = principal[(int)a];
        KeyCode alt = alternativa[(int)a];
        return (p != KeyCode.None && Input.GetKeyDown(p)) ||
               (alt != KeyCode.None && Input.GetKeyDown(alt));
    }

    public static bool Mantenido(Accion a)
    {
        if (Bloqueado) return false;
        Asegurar();
        KeyCode p = principal[(int)a];
        KeyCode alt = alternativa[(int)a];
        return (p != KeyCode.None && Input.GetKey(p)) ||
               (alt != KeyCode.None && Input.GetKey(alt));
    }

    public static float EjeHorizontal()
    {
        return (Mantenido(Accion.Derecha) ? 1f : 0f) - (Mantenido(Accion.Izquierda) ? 1f : 0f);
    }

    public static float EjeVertical()
    {
        return (Mantenido(Accion.Arriba) ? 1f : 0f) - (Mantenido(Accion.Abajo) ? 1f : 0f);
    }

    // ---------- Configuración ----------

    public static KeyCode Obtener(Accion a, bool esAlternativa)
    {
        Asegurar();
        return esAlternativa ? alternativa[(int)a] : principal[(int)a];
    }

    // Devuelve el nombre de otra acción a la que se le ha quitado esa tecla (o null)
    public static string Asignar(Accion a, bool esAlternativa, KeyCode tecla)
    {
        Asegurar();
        int ia = (int)a;
        string quitada = null;

        if (tecla != KeyCode.None)
        {
            for (int i = 0; i < Total; i++)
            {
                bool esta = (i == ia);

                if (principal[i] == tecla && !(esta && !esAlternativa))
                {
                    principal[i] = KeyCode.None;
                    if (!esta) quitada = nombres[i];
                }

                if (alternativa[i] == tecla && !(esta && esAlternativa))
                {
                    alternativa[i] = KeyCode.None;
                    if (!esta) quitada = nombres[i];
                }
            }
        }

        if (esAlternativa) alternativa[ia] = tecla;
        else principal[ia] = tecla;

        Guardar();
        return quitada;
    }

    public static bool SinTecla(Accion a)
    {
        Asegurar();
        return principal[(int)a] == KeyCode.None && alternativa[(int)a] == KeyCode.None;
    }

    public static void RestaurarPorDefecto()
    {
        Asegurar();
        for (int i = 0; i < Total; i++)
        {
            principal[i] = porDefectoPrincipal[i];
            alternativa[i] = porDefectoAlternativa[i];
        }
        Guardar();
    }

    static void Guardar()
    {
        for (int i = 0; i < Total; i++)
        {
            PlayerPrefs.SetInt("ctrl_p_" + i, (int)principal[i]);
            PlayerPrefs.SetInt("ctrl_a_" + i, (int)alternativa[i]);
        }
        PlayerPrefs.Save();
    }

    // ---------- Nombres ----------

    public static string NombreAccion(Accion a)
    {
        return nombres[(int)a];
    }

    // La tecla que se enseña en los avisos: la principal, o la alternativa si no hay principal
    public static string TextoAccion(Accion a)
    {
        Asegurar();
        KeyCode k = principal[(int)a];
        if (k == KeyCode.None) k = alternativa[(int)a];
        return NombreTecla(k);
    }

    public static string NombreTecla(KeyCode k)
    {
        switch (k)
        {
            case KeyCode.None: return "Sin asignar";
            case KeyCode.Space: return "Espacio";
            case KeyCode.Return: return "Intro";
            case KeyCode.KeypadEnter: return "Intro (num)";
            case KeyCode.Tab: return "Tab";
            case KeyCode.Backspace: return "Retroceso";
            case KeyCode.Delete: return "Suprimir";
            case KeyCode.LeftArrow: return "Flecha izq.";
            case KeyCode.RightArrow: return "Flecha der.";
            case KeyCode.UpArrow: return "Flecha arriba";
            case KeyCode.DownArrow: return "Flecha abajo";
            case KeyCode.LeftShift: return "Mayús izq.";
            case KeyCode.RightShift: return "Mayús der.";
            case KeyCode.LeftControl: return "Ctrl izq.";
            case KeyCode.RightControl: return "Ctrl der.";
            case KeyCode.LeftAlt: return "Alt izq.";
            case KeyCode.RightAlt: return "Alt der.";
            case KeyCode.CapsLock: return "Bloq Mayús";
            case KeyCode.Comma: return ",";
            case KeyCode.Period: return ".";
            case KeyCode.Minus: return "-";
            case KeyCode.Equals: return "=";
            case KeyCode.Semicolon: return ";";
            case KeyCode.Slash: return "/";
            case KeyCode.BackQuote: return "`";
        }

        string s = k.ToString();
        if (s.StartsWith("Alpha")) return s.Substring(5);
        if (s.StartsWith("Keypad")) return "Num " + s.Substring(6);
        return s;
    }
}