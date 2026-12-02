using UnityEngine;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

public static class Idioma
{
    public enum Lengua { Espanol = 0, Ingles = 1 }

    // Se lanza cuando el jugador cambia de idioma
    public static event Action AlCambiar;

    // Textos que se han pedido en inglés y no tienen traducción (solo para avisar en el editor)
    public static readonly HashSet<string> SinTraducir = new HashSet<string>();

    class Patron
    {
        public Regex deEs;
        public Regex deEn;
        public string plantillaEs;
        public string plantillaEn;
    }

    static bool cargado;
    static Lengua actual = Lengua.Espanol;

    static readonly Dictionary<string, string> esEn = new Dictionary<string, string>();
    static readonly Dictionary<string, string> enEs = new Dictionary<string, string>();
    static readonly List<Patron> patrones = new List<Patron>();

    // Parte un texto en trozos: etiquetas <...>, saltos de línea y texto normal
    static readonly Regex separador = new Regex(@"(<[^>]*>|\r?\n)");

    // ---------- Idioma actual ----------

    public static Lengua Actual { get { Cargar(); return actual; } }
    public static bool EsIngles { get { return Actual == Lengua.Ingles; } }
    public static string NombreActual { get { return EsIngles ? "English" : "Español"; } }

    public static void Establecer(Lengua nueva)
    {
        Cargar();
        if (actual == nueva) return;

        actual = nueva;
        PlayerPrefs.SetInt("idioma", (int)nueva);
        PlayerPrefs.Save();

        if (AlCambiar != null) AlCambiar();
    }

    // El texto en inglés, sin importar el idioma actual
    public static string EnIngles(string texto)
    {
        Cargar();
        if (string.IsNullOrEmpty(texto)) return texto;
        return Traducir(texto, true);
    }

    public static void Alternar()
    {
        Establecer(Actual == Lengua.Ingles ? Lengua.Espanol : Lengua.Ingles);
    }

    static void Cargar()
    {
        if (cargado) return;
        cargado = true;

        actual = PlayerPrefs.GetInt("idioma", 0) == 1 ? Lengua.Ingles : Lengua.Espanol;

        List<string[]> todos = new List<string[]>();
        todos.AddRange(Traducciones.Pares);
        todos.AddRange(TraduccionesJuego.Pares);

        foreach (string[] par in todos)
        {
            string es = par[0];
            string en = par[1];

            if (es.Contains("{"))
            {
                Patron p = new Patron();
                p.deEs = Construir(es);
                p.deEn = Construir(en);
                p.plantillaEs = es;
                p.plantillaEn = en;
                patrones.Add(p);
            }
            else
            {
                if (!esEn.ContainsKey(es)) esEn[es] = en;
                if (!enEs.ContainsKey(en)) enEs[en] = es;
            }
        }
    }

    // ---------- Traducir ----------

    // Para los scripts: recibe el texto original en español
    public static string T(string texto)
    {
        Cargar();
        if (actual == Lengua.Espanol || string.IsNullOrEmpty(texto)) return texto;
        return Traducir(texto, true);
    }

    // Para el traductor de pantalla: deja el texto en el idioma actual
    public static string Traducir(string texto)
    {
        Cargar();
        return Traducir(texto, actual == Lengua.Ingles);
    }

    static string Traducir(string texto, bool aIngles)
    {
        string[] partes = separador.Split(texto);
        StringBuilder sb = new StringBuilder();

        foreach (string parte in partes)
        {
            if (parte.Length == 0) continue;

            if (parte[0] == '<' || parte == "\n" || parte == "\r\n")
            {
                sb.Append(parte);
                continue;
            }

            sb.Append(TraducirParte(parte, aIngles));
        }

        return sb.ToString();
    }

    static string TraducirParte(string parte, bool aIngles)
    {
        int ini = 0;
        while (ini < parte.Length && char.IsWhiteSpace(parte[ini])) ini++;

        int fin = parte.Length;
        while (fin > ini && char.IsWhiteSpace(parte[fin - 1])) fin--;

        if (fin <= ini) return parte;

        string nucleo = parte.Substring(ini, fin - ini);
        bool conocido;
        string resultado = TraducirNucleo(nucleo, aIngles, out conocido);

        if (!conocido && aIngles) Anotar(nucleo);

        return parte.Substring(0, ini) + resultado + parte.Substring(fin);
    }

    static string TraducirNucleo(string s, bool aIngles, out bool conocido)
    {
        Dictionary<string, string> directo = aIngles ? esEn : enEs;
        Dictionary<string, string> inverso = aIngles ? enEs : esEn;

        string r;
        if (directo.TryGetValue(s, out r))
        {
            conocido = true;
            return r;
        }

        // Ya está en el idioma de destino
        if (inverso.ContainsKey(s))
        {
            conocido = true;
            return s;
        }

        foreach (Patron p in patrones)
        {
            Regex origen = aIngles ? p.deEs : p.deEn;
            Regex destino = aIngles ? p.deEn : p.deEs;
            string plantilla = aIngles ? p.plantillaEn : p.plantillaEs;

            Match m = origen.Match(s);
            if (m.Success)
            {
                conocido = true;
                string resultado = plantilla;

                for (int i = 0; i < 10; i++)
                {
                    Group g = m.Groups["g" + i];
                    if (!g.Success) continue;
                    resultado = resultado.Replace("{" + i + "}", Traducir(g.Value, aIngles));
                }

                return resultado;
            }

            if (destino.IsMatch(s))
            {
                conocido = true;
                return s;
            }
        }

        conocido = false;
        return s;
    }

    // Convierte "Ratones: {0}/{1}" en una expresión que reconoce cualquier número
    static Regex Construir(string plantilla)
    {
        StringBuilder sb = new StringBuilder("^");
        string[] trozos = Regex.Split(plantilla, @"(\{\d+\})");

        foreach (string trozo in trozos)
        {
            Match m = Regex.Match(trozo, @"^\{(\d+)\}$");
            if (m.Success)
            {
                sb.Append("(?<g" + m.Groups[1].Value + ">.*?)");
            }
            else
            {
                string[] palabras = Regex.Split(trozo, @"\s+");
                for (int i = 0; i < palabras.Length; i++)
                {
                    sb.Append(Regex.Escape(palabras[i]));
                    if (i < palabras.Length - 1) sb.Append(@"\s+");
                }
            }
        }

        sb.Append("$");
        return new Regex(sb.ToString(), RegexOptions.Singleline);
    }

    static void Anotar(string s)
    {
        if (!Application.isEditor || s.Length < 4) return;

        foreach (char c in s)
        {
            if (char.IsLetter(c))
            {
                SinTraducir.Add(s);
                return;
            }
        }
    }
}
