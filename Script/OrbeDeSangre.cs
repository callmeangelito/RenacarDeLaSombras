using UnityEngine;
using System.Collections;

public class OrbeDeSangre : MonoBehaviour
{
    private Transform objetivo;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    [Header("Comportamiento del Orbe")]
    public float velocidad = 2.5f;
    public float vidaMaxima = 8f;
    public int daño = 1;

    private float tiempoVida;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0;
            rb.freezeRotation = true;
        }

        tiempoVida = vidaMaxima;
    }

    void Update()
    {
        if (objetivo == null) return;

        // Movimiento suave hacia el jugador
        Vector2 direccion = (objetivo.position - transform.position).normalized;
        rb.MovePosition(rb.position + direccion * velocidad * Time.deltaTime);

        // Tiempo de vida
        tiempoVida -= Time.deltaTime;
        if (tiempoVida <= 0)
            Desintegrar();
    }

    public void DefinirObjetivo(Transform jugador)
    {
        objetivo = jugador;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("💥 Orbe impactó a Avian");

            if (ControlVidas.instancia != null)
                ControlVidas.instancia.RestarVida();

            // Vibración y empuje
            Rigidbody2D rbJugador = other.GetComponent<Rigidbody2D>();
            if (rbJugador != null)
            {
                Vector2 direccionEmpuje = (other.transform.position - transform.position).normalized;
                StartCoroutine(EfectoImpacto(rbJugador, direccionEmpuje));
            }

            Desintegrar();
        }

        if (other.CompareTag("AtaqueJugador"))
        {
            Debug.Log("✨ Orbe destruido por ataque del jugador");
            Desintegrar();
        }
    }

    private IEnumerator EfectoImpacto(Rigidbody2D rbJugador, Vector2 direccion)
    {
        float duracion = 0.15f;
        float fuerza = 3f;
        float tiempo = 0f;

        Vector3 posOriginal = rbJugador.transform.position;

        while (tiempo < duracion)
        {
            rbJugador.MovePosition(rbJugador.position + direccion * fuerza * Time.deltaTime);

            float sacudida = Mathf.Sin(Time.time * 60f) * 0.05f;
            rbJugador.transform.position = new Vector3(posOriginal.x + sacudida, posOriginal.y, posOriginal.z);

            tiempo += Time.deltaTime;
            yield return null;
        }

        rbJugador.linearVelocity = Vector2.zero;
        rbJugador.transform.position = posOriginal;
    }

    private void Desintegrar()
    {
        StartCoroutine(Desvanecer());
    }

    private IEnumerator Desvanecer()
    {
        Color colorOriginal = spriteRenderer.color;

        for (float t = 0; t < 1; t += Time.deltaTime * 2f)
        {
            colorOriginal.a = Mathf.Lerp(1f, 0f, t);
            spriteRenderer.color = colorOriginal;
            yield return null;
        }

        Destroy(gameObject);
    }
}
