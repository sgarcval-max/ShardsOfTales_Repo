using UnityEngine;

public class SceneLoader : MonoBehaviour
{
    public void CargarEscena(string nombreEscena)
    {
        TransicionLibro.IrA(nombreEscena);
    }
}