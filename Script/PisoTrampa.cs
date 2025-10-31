using UnityEngine;
using System.Collections;

public class PisoTrampa : MonoBehaviour
{
    [Header("Configuración del Piso Trampa")]
    public float tiempoAntesDeCaer = 2f;       // Tiempo que Avian puede quedarse encima
    public float tiempoParaDesaparecer = 3f;   // Cuánto tarda en desaparecer tras caer

    private Rigidbody2D rb;
    private bool jugadorEncima = false;
    private float tiempoActual = 0f;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; // Al inicio no cae
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
    }

    void Update()
    {
        // Si el jugador está encima, empieza a contar el tiempo
        if (jugadorEncima)
        {
            tiempoActual += Time.deltaTime;
            if (tiempoActual >= tiempoAntesDeCaer)
            {
                // Activa la gravedad y suelta el piso
                rb.gravityScale = 2;
                StartCoroutine(Desaparecer());
                jugadorEncima = false;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            jugadorEncima = true;
            tiempoActual = 0f;
        }
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            jugadorEncima = false;
            tiempoActual = 0f;
        }
    }

    IEnumerator Desaparecer()
    {
        yield return new WaitForSeconds(tiempoParaDesaparecer);

        // Desactivar el piso
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;

        // Esperar un poco antes de reaparecer
        yield return new WaitForSeconds(3f);

        // Restaurar su posición original
        transform.position = posicionInicial;
        transform.rotation = rotacionInicial;
        GetComponent<SpriteRenderer>().enabled = true;
        GetComponent<Collider2D>().enabled = true;
    }
}
