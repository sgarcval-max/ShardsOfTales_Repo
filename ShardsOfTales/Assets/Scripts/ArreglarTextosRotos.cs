using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Text;

public static class ArreglarTextosRotos
{
    // { script, línea, texto que debe contener la línea rota, línea correcta }
    // En la línea correcta: ~a = á, ~e = é, ~i = í, ~o = ó, ~u = ú, ~n = ñ,
    // ~A = Á, ~U = Ú, ~! = ¡, ~. = ·
    static readonly string[][] arreglos =
    {
        new[] { "CofreInteract", "52", "cerrado. Necesitas una llave.",
            "MostrarTemporal(\"El cofre est~a cerrado. Necesitas una llave.\");" },

        new[] { "MinijuegoVelas", "131", "Aciertos: ",
            "\"   ~.   Aciertos: \" + aciertos + \"/\" + aciertosPorVela +" },
        new[] { "MinijuegoVelas", "132", "Fallos: ",
            "\"   ~.   Fallos: \" + fallos + \"/\" + fallosPorVela;" },
        new[] { "MinijuegoVelas", "134", "ltima oportunidad!",
            "t += \"   ~.   ~!~Ultima oportunidad!\";" },
        new[] { "MinijuegoVelas", "180", "velas ya est",
            "Mostrar(\"Las \" + velasTotales + \" velas ya est~an encendidas. ~!Gracias!\");" },
        new[] { "MinijuegoVelas", "198", "Pulsa ESPACIO (o haz clic) cuando el c",
            "Mostrar(\"Pulsa ESPACIO (o haz clic) cuando el c~irculo que se encoge coincida con el c~irculo fijo.\");" },
        new[] { "MinijuegoVelas", "220", "Vela encendida!",
            "Mostrar(\"~!Vela encendida!\");" },
        new[] { "MinijuegoVelas", "253", "ltima oportunidad!",
            "Mostrar(\"Se han apagado todas las velas. ~!~Ultima oportunidad!\");" },
        new[] { "MinijuegoVelas", "260", "Se ha apagado una vela.",
            "Mostrar(\"Se ha apagado una vela. ~!Hay que volver a encenderla!\");" },
        new[] { "MinijuegoVelas", "272", "Game over! Las velas",
            "Mostrar(\"~!Game over! Las velas se han apagado.\\nVuelve a intentarlo.\");" },
        new[] { "MinijuegoVelas", "281", "velas est",
            "Mostrar(\"~!Las \" + velasTotales + \" velas est~an encendidas!\\nEl comedor luce de lo m~as rom~antico.\");" },

        new[] { "NPCConversacion", "24", "Bienvenido al castillo de la Bestia!",
            "\"~!Bienvenido al castillo de la Bestia! Soy Din Don, el reloj.\"," },
        new[] { "NPCConversacion", "25", "Tenemos un problema: Bella y la Bestia se han peleado",
            "\"Tenemos un problema: Bella y la Bestia se han peleado, y as~i no se romper~a el maleficio.\"," },
        new[] { "NPCConversacion", "26", "Necesitamos tu ayuda. Ayuda a Lumiere",
            "\"Necesitamos tu ayuda. Ayuda a Lumiere en el comedor y a la se~nora Potts en la cocina.\"," },
        new[] { "NPCConversacion", "27", "Cuando termines, podr",
            "\"Cuando termines, podr~as afrontar el ~ultimo desaf~io. ~!El orden no importa!\"" },
        new[] { "NPCConversacion", "32", "Recuerda: ayuda a Lumiere en el comedor y a la se",
            "\"Recuerda: ayuda a Lumiere en el comedor y a la se~nora Potts en la cocina.\"" },

        new[] { "NPCDialogo", "14", "Mi partitura est",
            "\"Mi partitura est~a en el cofre del primer piso, pero est~a cerrado.\"," },

        new[] { "NPCNinoSordo", "12", "te mira y mueve los labios",
            "\"(El ni~no te mira y mueve los labios, pero no oye nada de lo que le dices.)\"," },
        new[] { "NPCNinoSordo", "13", "No hay forma de hablar con",
            "\"(No hay forma de hablar con ~el. Quiz~a escribiendo...)\"," },
        new[] { "NPCNinoSordo", "18", "Le entregas el papel y el bol",
            "\"(Le entregas el papel y el bol~igrafo.)\"," },
        new[] { "NPCNinoSordo", "19", "Gracias. Los dem",
            "\"Ni~no: Gracias. Los dem~as ni~nos siguieron el camino del bosque, hacia la monta~na.\"," },
        new[] { "NPCNinoSordo", "20", "Ya sabes hacia d",
            "\"(Ya sabes hacia d~onde seguir.)\"" },
        new[] { "NPCNinoSordo", "24", "Sigue el camino hacia la monta",
            "\"Ni~no: Sigue el camino hacia la monta~na. ~!Suerte!\"" },
        new[] { "NPCNinoSordo", "100", "sordo ayudado",
            "Debug.Log(\"Ni~no sordo ayudado\");" },

        new[] { "ObjetoRecogible", "35", "TipoObjeto.Papel ?",
            "return tipo == TipoObjeto.Papel ? \"el papel\" : \"el bol~igrafo\";" },
        new[] { "ObjetoRecogible", "78", "Ya puedes escribirle al ni",
            "mensaje += \". Ya puedes escribirle al ni~no sordo.\";" },

        new[] { "PuertaSalida", "48", "La puerta est",
            "Mostrar(\"La puerta est~a cerrada. Falta la partitura.\");" },

        new[] { "RioPartitura", "58", "Nota no v",
            "Debug.LogError(\"Nota no v~alida en la lista: \" + notas[i]);" },
        new[] { "RioPartitura", "112", "// Pentagrama: 5 l",
            "// Pentagrama: 5 l~ineas" },
        new[] { "RioPartitura", "131", "rboles del fondo",
            "// ~Arboles del fondo" },
        new[] { "RioPartitura", "281", "al agua! Vuelve a empezar.",
            "textoMensaje.text = \"~!La ni~na ha ca~ido al agua! Vuelve a empezar.\";" },
        new[] { "RioPartitura", "303", "sana y salva!",
            "textoMensaje.text = \"~!La ni~na ha cruzado el r~io sana y salva!\";" },

        new[] { "SalidaEscena", "22", "mensajeBloqueado",
            "public string mensajeBloqueado = \"No puedes salir todav~ia\";" },
        new[] { "SalidaEscena", "61", "Esta sala a",
            "MostrarTemporal(\"Esta sala a~un no est~a construida.\");" }
    };

    static string Acentos(string s)
    {
        return s.Replace("~a", "\u00e1").Replace("~e", "\u00e9").Replace("~i", "\u00ed")
                .Replace("~o", "\u00f3").Replace("~u", "\u00fa").Replace("~n", "\u00f1")
                .Replace("~A", "\u00c1").Replace("~U", "\u00da").Replace("~!", "\u00a1")
                .Replace("~.", "\u00b7");
    }

    [MenuItem("Shards of Tales/Arreglar textos rotos")]
    static void Arreglar()
    {
        string[] todos = Directory.GetFiles(Application.dataPath, "*.cs", SearchOption.AllDirectories);

        List<string> scripts = new List<string>();
        foreach (string[] a in arreglos)
            if (!scripts.Contains(a[0])) scripts.Add(a[0]);

        int arreglados = 0;
        int noTocados = 0;

        foreach (string script in scripts)
        {
            string ruta = null;
            foreach (string f in todos)
            {
                if (Path.GetFileNameWithoutExtension(f) == script)
                {
                    ruta = f;
                    break;
                }
            }

            if (ruta == null)
            {
                Debug.LogWarning("Textos rotos: no encuentro el script " + script);
                continue;
            }

            string[] lineas = File.ReadAllText(ruta).Split('\n');
            bool cambio = false;

            foreach (string[] a in arreglos)
            {
                if (a[0] != script) continue;

                int n = int.Parse(a[1]) - 1;
                if (n < 0 || n >= lineas.Length)
                {
                    noTocados++;
                    Debug.LogWarning("No toco " + script + " línea " + a[1] + ": el archivo es más corto.");
                    continue;
                }

                string original = lineas[n];

                if (original.IndexOf('\uFFFD') < 0 || !original.Contains(a[2]))
                {
                    noTocados++;
                    Debug.LogWarning("No toco " + script + " línea " + a[1] +
                        ": no coincide con lo esperado (¿ya está arreglada?).");
                    continue;
                }

                string sangria = original.Substring(0, original.Length - original.TrimStart().Length);
                string fin = original.EndsWith("\r") ? "\r" : "";

                lineas[n] = sangria + Acentos(a[3]) + fin;
                cambio = true;
                arreglados++;
            }

            if (cambio)
                File.WriteAllText(ruta, string.Join("\n", lineas), new UTF8Encoding(true));
        }

        AssetDatabase.Refresh();
        Debug.Log("Textos rotos: arreglados " + arreglados + ", no tocados " + noTocados + ".");
    }
}
