using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;

public static class MigrarControles
{
    // Solo se tocan estos scripts
    static readonly string[] archivos =
    {
        "PlayerHubMovement", "PlayerPlatformer2D", "PlayerCocina",
        "NPCDialogo", "NPCNinoSordo", "NPCConversacion",
        "CofreInteract", "PuertaSalida", "SalidaEscena", "ObjetoRecogible",
        "EstanteriaInteract", "MinijuegoCocina",
        "FlautaPlayer", "RioPartitura",
        "MinijuegoVelas", "MinijuegoEquilibrio", "DueloRitmo"
    };

    // { script ("*" = todos), texto a buscar, texto nuevo, [no aplicar si el script ya contiene esto] }
    static readonly string[][] reemplazos =
    {
        // Duelo de ritmo: las cuatro direcciones
        new[] { "*", "Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)", "Controles.Pulsado(Accion.Izquierda)" },
        new[] { "*", "Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)", "Controles.Pulsado(Accion.Abajo)" },
        new[] { "*", "Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)", "Controles.Pulsado(Accion.Arriba)" },
        new[] { "*", "Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)", "Controles.Pulsado(Accion.Derecha)" },
        new[] { "*", "Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)", "Controles.Mantenido(Accion.Izquierda)" },
        new[] { "*", "Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)", "Controles.Mantenido(Accion.Abajo)" },
        new[] { "*", "Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)", "Controles.Mantenido(Accion.Arriba)" },
        new[] { "*", "Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)", "Controles.Mantenido(Accion.Derecha)" },

        // Movimiento
        new[] { "*", "Input.GetAxisRaw(\"Horizontal\")", "Controles.EjeHorizontal()" },
        new[] { "*", "Input.GetAxisRaw(\"Vertical\")", "Controles.EjeVertical()" },
        new[] { "*", "Input.GetAxis(\"Horizontal\")", "Controles.EjeHorizontal()" },
        new[] { "*", "Input.GetAxis(\"Vertical\")", "Controles.EjeVertical()" },

        // Interactuar y saltar
        new[] { "*", "Input.GetKeyDown(KeyCode.E)", "Controles.Pulsado(Accion.Interactuar)" },
        new[] { "*", "Input.GetKeyDown(KeyCode.Space)", "Controles.Pulsado(Accion.Saltar)" },

        // Notas de la flauta (torre, pueblo, río)
        new[] { "*", "Input.GetKeyDown(teclas[i])", "Controles.Pulsado((Accion)((int)Accion.Nota1 + i))" },

        // Duelo: texto de ayuda y letras de los cuadros
        new[] { "DueloRitmo", "Pulsa A S W D (o las flechas) al ritmo.", "Pulsa las teclas de abajo al ritmo." },
        new[] { "DueloRitmo", "StartCoroutine(Secuencia());",
            "PonerEtiquetas();\n        StartCoroutine(Secuencia());", "PonerEtiquetas" },
        new[] { "DueloRitmo", "bool Pulsada(int c)",
            "void PonerEtiquetas()\n    {\n        Accion[] carriles = { Accion.Izquierda, Accion.Abajo, Accion.Arriba, Accion.Derecha };\n        for (int c = 0; c < 4; c++)\n        {\n            TMPro.TMP_Text t = receptores[c].GetComponentInChildren<TMPro.TMP_Text>();\n            if (t == null) continue;\n            t.enableAutoSizing = true;\n            t.fontSizeMin = 18f;\n            t.fontSizeMax = 70f;\n            t.text = Controles.TextoAccion(carriles[c]);\n        }\n    }\n\n    bool Pulsada(int c)",
            "PonerEtiquetas" }
    };

    [MenuItem("Shards of Tales/Migrar controles")]
    static void Migrar()
    {
        string[] todos = Directory.GetFiles(Application.dataPath, "*.cs", SearchOption.AllDirectories);
        int cambiados = 0;

        foreach (string nombre in archivos)
        {
            string ruta = null;
            foreach (string f in todos)
            {
                if (Path.GetFileNameWithoutExtension(f) == nombre)
                {
                    ruta = f;
                    break;
                }
            }

            if (ruta == null)
            {
                Debug.LogWarning("Migrar controles: no encuentro el script " + nombre);
                continue;
            }

            string original = File.ReadAllText(ruta);
            string texto = original;

            foreach (string[] r in reemplazos)
            {
                if (r[0] != "*" && r[0] != nombre) continue;
                if (r.Length > 3 && original.Contains(r[3])) continue;
                texto = texto.Replace(r[1], r[2]);
            }

            if (texto != original)
            {
                File.WriteAllText(ruta, texto, new UTF8Encoding(true));
                cambiados++;
                Debug.Log("Migrar controles: actualizado " + nombre);
            }
            else
            {
                Debug.Log("Migrar controles: sin cambios en " + nombre);
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("Migrar controles: terminado. Scripts actualizados: " + cambiados);
    }
}