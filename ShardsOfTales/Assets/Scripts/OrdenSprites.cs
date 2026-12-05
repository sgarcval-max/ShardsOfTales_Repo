using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Ordena los dibujos 2D por profundidad: lo más lejano (Z mayor) se pinta detrás.
// Así los dibujos no desaparecen ni aparecen según dónde esté la cámara.
public static class OrdenSprites
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Iniciar()
    {
        GraphicsSettings.transparencySortMode = TransparencySortMode.CustomAxis;
        GraphicsSettings.transparencySortAxis = new Vector3(0f, 0f, 1f);

        SceneManager.sceneLoaded -= AlCargar;
        SceneManager.sceneLoaded += AlCargar;
    }

    static void AlCargar(Scene escena, LoadSceneMode modo)
    {
        foreach (Camera cam in Camera.allCameras)
        {
            cam.transparencySortMode = TransparencySortMode.CustomAxis;
            cam.transparencySortAxis = new Vector3(0f, 0f, 1f);
        }

        // El jugador siempre se pinta por delante de los demás dibujos
        SpriteRenderer[] sprites = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
        foreach (SpriteRenderer sr in sprites)
        {
            if (sr.GetComponentInParent<PlayerPlatformer2D>() != null)
                sr.sortingOrder = 10;
        }
    }
}
