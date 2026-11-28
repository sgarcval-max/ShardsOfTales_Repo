using UnityEngine;
using TMPro;

[CreateAssetMenu(fileName = "EstiloMenu", menuName = "Shards of Tales/Estilo del menú")]
public class SO_EstiloMenu : ScriptableObject
{
    [Header("Imágenes (opcionales: si están vacías se usan colores lisos)")]
    public Sprite spriteFondoPanel;
    public Sprite spriteBoton;
    public Sprite spriteBotonResaltado;
    public Sprite spriteBotonSeleccionado;
    public Sprite spriteBotonPulsado;
    public Sprite spriteSliderFondo;
    public Sprite spriteSliderRelleno;
    public Sprite spriteSliderMango;

    [Header("Fuente (opcional)")]
    public TMP_FontAsset fuente;

    [Header("Colores de texto y panel")]
    public Color colorTexto = new Color(0.96f, 0.92f, 0.8f);
    public Color colorDestacado = new Color(1f, 0.8f, 0.3f);
    public Color colorPanel = new Color(0.2f, 0.13f, 0.09f, 0.98f);

    [Header("Colores de los botones lisos (sin imagen)")]
    public Color botonNormal = new Color(0.36f, 0.24f, 0.16f);
    public Color botonResaltado = new Color(0.55f, 0.38f, 0.2f);
    public Color botonSeleccionado = new Color(0.78f, 0.55f, 0.15f);
    public Color botonPulsado = new Color(0.92f, 0.72f, 0.25f);
}