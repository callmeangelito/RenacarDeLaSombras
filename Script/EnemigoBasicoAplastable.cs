using UnityEngine;

public class EnemigoBasicoAplastable : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;
    public Transform puntoA;
    public Transform puntoB;
    private Vector3 objetivoActual;

    [Header("Vida y daño")]
    public int danoAlJugador = 1;
    private bool estaMuerto = false;

    [Header("Efectos opcionales")]
    public GameObject efectoMuerte;
    public AudioClip sonidoMuerte;
    private AudioSource audioSource;
    private Animator anim;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        objetivoActual = puntoB.position;
    }

    void Update()
    {
        if (estaMuerto) return;

        // Movimiento horizontal constante entre dos puntos
        transform.position = Vector2.MoveTowards(transform.position, objetivoActual, velocidad * Time.deltaTime);

        if (Vector2.Distance(transform.position, objetivoActual) < 0.1f)
        {
            // Cambia de dirección
            objetivoActual = objetivoActual == puntoA.position ? puntoB.position : puntoA.position;
            Girar();
        }
    }

    void Girar()
    {
        Vector3 escala = transform.localScale;
        escala.x *= -1;
        transform.localScale = escala;
    }

    // Colisión con el jugador
    void OnCollisionEnter2D(Collision2D col)
    {
        if (estaMuerto) return;

        if (col.gameObject.CompareTag("Player"))
        {
            // Detecta si el jugador viene desde arriba (aplastamiento)
            foreach (ContactPoint2D punto in col.contacts)
            {
                if (punto.normal.y < -0.5f) // golpe hacia abajo
                {
                    Aplastado();
                    Rigidbody2D rbJugador = col.gameObject.GetComponent<Rigidbody2D>();
                    if (rbJugador != null)
                        rbJugador.linearVelocity = new Vector2(rbJugador.linearVelocity.x, 7f); // rebote
                    return;
                }
            }

            // Si no fue desde arriba → daño al jugador
            MovimientoAvian jugador = col.gameObject.GetComponent<MovimientoAvian>();
            if (jugador != null)
            {
                jugador.RecibirDanio(danoAlJugador);
            }
        }
    }

    void Aplastado()
    {
        estaMuerto = true;
        if (anim) anim.SetTrigger("Aplastado");
        if (audioSource && sonidoMuerte) audioSource.PlayOneShot(sonidoMuerte);
        if (efectoMuerte) Instantiate(efectoMuerte, transform.position, Quaternion.identity);

        // desactiva colisión para evitar errores
        GetComponent<Collider2D>().enabled = false;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;

        Destroy(gameObject, 0.4f);
    }
}
