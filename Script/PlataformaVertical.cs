using UnityEngine;

public class PlataformaVertical : MonoBehaviour
{
    [Header("Configuración de movimiento")]
    public Transform puntoArriba;
    public Transform puntoAbajo;
    public float velocidad = 2f;

    private Vector3 destinoActual;

    void Start()
    {
        if (puntoArriba == null || puntoAbajo == null)
        {
            Debug.LogError("⚠️ Asigna los puntos Arriba y Abajo en el inspector.");
            enabled = false;
            return;
        }

        destinoActual = puntoArriba.position;
    }

    void Update()
    {
        // Mueve la plataforma hacia el destino actual
        transform.position = Vector3.MoveTowards(transform.position, destinoActual, velocidad * Time.deltaTime);

        // Cambia de dirección cuando llega a un extremo
        if (Vector3.Distance(transform.position, destinoActual) < 0.05f)
        {
            destinoActual = destinoActual == puntoArriba.position ? puntoAbajo.position : puntoArriba.position;
        }
    }

    // 💡 Para que Avian se mueva junto con la plataforma
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
            collision.transform.SetParent(transform);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
            collision.transform.SetParent(null);
    }
}
