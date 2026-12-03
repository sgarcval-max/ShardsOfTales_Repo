using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;

[InitializeOnLoad]
public static class RevisarCodificacion
{
    // Se ejecuta sola cada vez que Unity recompila los scripts
    static RevisarCodificacion()
    {
        EditorApplication.delayCall += () => Revisar(false);
    }

    [MenuItem("Shards of Tales/Revisar codificación de scripts")]
    static void Manual()
    {
        Revisar(true);
    }

    static Encoding Ansi()
    {
        try { return Encoding.GetEncoding(1252); }
        catch { return Encoding.GetEncoding("iso-8859-1"); }
    }

    static void Revisar(bool informar)
    {
        string[] archivos = Directory.GetFiles(Application.dataPath, "*.cs", SearchOption.AllDirectories);
        UTF8Encoding estricto = new UTF8Encoding(false, true);
        Encoding ansi = Ansi();
        StringBuilder informe = new StringBuilder();

        int convertidos = 0;
        int rotas = 0;

        foreach (string ruta in archivos)
        {
            byte[] bytes = File.ReadAllBytes(ruta);
            string texto;

            try
            {
                texto = estricto.GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                // No era UTF-8: lo leemos como ANSI y lo guardamos bien
                texto = ansi.GetString(bytes);
                File.WriteAllText(ruta, texto, new UTF8Encoding(true));
                convertidos++;
                Debug.Log("Codificación: convertido a UTF-8 -> " + Path.GetFileName(ruta));
                continue;
            }

            if (texto.IndexOf('\uFFFD') < 0) continue;

            string[] lineas = texto.Split('\n');
            for (int i = 0; i < lineas.Length; i++)
            {
                if (lineas[i].IndexOf('\uFFFD') < 0) continue;

                rotas++;
                informe.AppendLine(Path.GetFileName(ruta) + " | línea " + (i + 1) + " | " + lineas[i].Trim());
            }
        }

        if (convertidos > 0) AssetDatabase.Refresh();

        if (informar)
        {
            string destino = Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop),
                "lineas_rotas.txt");

            if (rotas > 0)
            {
                File.WriteAllText(destino, informe.ToString(), new UTF8Encoding(true));
                Debug.LogWarning("Hay " + rotas + " líneas con caracteres rotos. " +
                    "He guardado la lista en tu Escritorio: " + destino);
            }

            Debug.Log("Revisión terminada. Scripts convertidos: " + convertidos +
                ". Líneas con caracteres rotos: " + rotas + ".");
        }
        else if (rotas > 0)
        {
            Debug.LogWarning("Hay " + rotas + " líneas con caracteres rotos. " +
                "Usa el menú Shards of Tales > Revisar codificación de scripts para verlas.");
        }
    }
}
