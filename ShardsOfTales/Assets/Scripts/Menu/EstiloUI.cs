using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class EstiloUI
{
    static SO_EstiloMenu skin;
    static bool skinCargado;

    // Busca el archivo Assets/Resources/EstiloMenu. Si no existe, se usan los valores por defecto.
    public static SO_EstiloMenu Skin
    {
        get
        {
            if (!skinCargado)
            {
                skin = Resources.Load<SO_EstiloMenu>("EstiloMenu");
                skinCargado = true;
            }
            return skin;
        }
    }

    public static Color Crema
    {
        get { return Skin != null ? Skin.colorTexto : new Color(0.96f, 0.92f, 0.8f); }
    }

    public static Color Dorado
    {
        get { return Skin != null ? Skin.colorDestacado : new Color(1f, 0.8f, 0.3f); }
    }

    public static Color Panel
    {
        get { return Skin != null ? Skin.colorPanel : new Color(0.2f, 0.13f, 0.09f, 0.98f); }
    }

    public static TMP_FontAsset Fuente
    {
        get { return Skin != null ? Skin.fuente : null; }
    }

    public static ColorBlock ColoresBoton()
    {
        SO_EstiloMenu e = Skin;

        ColorBlock c = ColorBlock.defaultColorBlock;
        c.normalColor = e != null ? e.botonNormal : new Color(0.36f, 0.24f, 0.16f);
        c.highlightedColor = e != null ? e.botonResaltado : new Color(0.55f, 0.38f, 0.2f);
        c.selectedColor = e != null ? e.botonSeleccionado : new Color(0.78f, 0.55f, 0.15f);
        c.pressedColor = e != null ? e.botonPulsado : new Color(0.92f, 0.72f, 0.25f);
        c.disabledColor = new Color(0.25f, 0.2f, 0.18f, 0.5f);
        c.colorMultiplier = 1f;
        c.fadeDuration = 0.08f;
        return c;
    }

    public static void NavVertical(Selectable s)
    {
        Navigation n = new Navigation();
        n.mode = Navigation.Mode.Vertical;
        s.navigation = n;
    }

    // Pone la imagen de botón del estilo (si la hay)
    public static void AplicarBoton(Button b, Image img)
    {
        SO_EstiloMenu e = Skin;
        if (e == null || e.spriteBoton == null) return;

        img.sprite = e.spriteBoton;
        img.type = Image.Type.Sliced;
        img.color = Color.white;

        bool cambiaSprite = e.spriteBotonResaltado != null ||
                            e.spriteBotonSeleccionado != null ||
                            e.spriteBotonPulsado != null;

        if (cambiaSprite)
        {
            b.transition = Selectable.Transition.SpriteSwap;

            SpriteState s = new SpriteState();
            s.highlightedSprite = Elegir(e.spriteBotonResaltado, e.spriteBoton, null);
            s.selectedSprite = Elegir(e.spriteBotonSeleccionado, e.spriteBotonResaltado, e.spriteBoton);
            s.pressedSprite = Elegir(e.spriteBotonPulsado, e.spriteBotonSeleccionado, e.spriteBoton);
            s.disabledSprite = e.spriteBoton;
            b.spriteState = s;
        }
        else
        {
            ColorBlock c = ColorBlock.defaultColorBlock;
            c.normalColor = Color.white;
            c.highlightedColor = new Color(1f, 0.95f, 0.8f);
            c.selectedColor = new Color(1f, 0.88f, 0.55f);
            c.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            c.colorMultiplier = 1f;
            c.fadeDuration = 0.08f;
            b.colors = c;
        }
    }

    public static void AplicarPanel(Image img)
    {
        SO_EstiloMenu e = Skin;
        if (e == null || e.spriteFondoPanel == null) return;

        img.sprite = e.spriteFondoPanel;
        img.type = Image.Type.Sliced;
        img.color = Color.white;
    }

    public static void AplicarSlider(Image fondo, Image relleno, Image mango)
    {
        SO_EstiloMenu e = Skin;
        if (e == null) return;

        Poner(fondo, e.spriteSliderFondo, Image.Type.Sliced);
        Poner(relleno, e.spriteSliderRelleno, Image.Type.Sliced);
        Poner(mango, e.spriteSliderMango, Image.Type.Simple);
        if (e.spriteSliderMango != null) mango.preserveAspect = true;
    }

    static void Poner(Image img, Sprite s, Image.Type tipo)
    {
        if (s == null) return;
        img.sprite = s;
        img.type = tipo;
        img.color = Color.white;
    }

    static Sprite Elegir(Sprite a, Sprite b, Sprite c)
    {
        if (a != null) return a;
        if (b != null) return b;
        return c;
    }
}
