using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Secuencia de antes del duelo: la cámara viaja a un punto y, mientras tanto, el jugador, el flautista
// y los niños caminan a los puntos elegidos. Cuando todos han llegado, empieza el duelo.
public class PreparacionDuelo : MonoBehaviour
{
    public enum MirarAlLlegar { NoCambiar, Derecha, Izquierda }

    [System.Serializable]
    public class Caminante
    {
        public Transform quien;                                   // el que camina
        public Transform destino;                                 // a dónde va (solo cuenta la X)
        public float velocidad = 3.5f;
        public MirarAlLlegar mirarAlLlegar = MirarAlLlegar.NoCambiar;
    }

    public Transform puntoCamara;
    public Caminante[] caminantes;
    public MonoBehaviour[] desactivar;      // el jugador y las conversaciones, mientras dura la secuencia
    public GameObject avisoInteractuar;     // el "Pulsa E para hablar", que se esconde

    public float pausaFinal = 0.6f;         // segundos de calma antes de que empiece el duelo
    public float tiempoMaximo = 10f;        // por si alguien no llega nunca

    // Lo llama DueloRitmo antes de empezar
    public IEnumerator Preparar()
    {
        if (caminantes == null) caminantes = new Caminante[0];
        if (desactivar == null) desactivar = new MonoBehaviour[0];
        foreach (MonoBehaviour m in desactivar)
            if (m != null) m.enabled = false;

        if (avisoInteractuar != null) avisoInteractuar.SetActive(false);

        // La cámara viaja al punto
        CameraFollow cam = Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
        if (cam != null && puntoCamara != null) cam.FijarEn(puntoCamara);

        // Los controladores de personaje se apagan para poder moverlos a mano
        List<CharacterController> apagados = new List<CharacterController>();
        foreach (Caminante c in caminantes)
        {
            if (c.quien == null) continue;

            CharacterController cc = c.quien.GetComponent<CharacterController>();
            if (cc != null && cc.enabled)
            {
                cc.enabled = false;
                apagados.Add(cc);
            }
        }

        float t = 0f;
        while (t < tiempoMaximo)
        {
            t += Time.deltaTime;
            bool todosHanLlegado = true;

            foreach (Caminante c in caminantes)
            {
                if (c.quien == null || c.destino == null) continue;

                Vector3 p = c.quien.position;
                float x = Mathf.MoveTowards(p.x, c.destino.position.x, c.velocidad * Time.deltaTime);
                c.quien.position = new Vector3(x, p.y, p.z);

                if (Mathf.Abs(x - c.destino.position.x) > 0.01f) todosHanLlegado = false;
            }

            bool camaraLista = cam == null || puntoCamara == null ||
                (cam.transform.position - puntoCamara.position).sqrMagnitude < 0.04f;

            if (todosHanLlegado && camaraLista) break;
            yield return null;
        }

        foreach (CharacterController cc in apagados) cc.enabled = true;

        // Al llegar, cada uno mira hacia donde se haya indicado
        foreach (Caminante c in caminantes)
        {
            if (c.quien == null || c.mirarAlLlegar == MirarAlLlegar.NoCambiar) continue;

            MirarDondeVa giro = c.quien.GetComponent<MirarDondeVa>();
            if (giro != null) giro.Mirar(c.mirarAlLlegar == MirarAlLlegar.Derecha);
        }

        yield return new WaitForSeconds(pausaFinal);
    }
}