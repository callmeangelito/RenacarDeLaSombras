using UnityEngine;

public class MovimientoAvian : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 6f;
    public float fuerzaSalto = 10f;
    public float fuerzaSaltoDoble = 15f;          // 💥 salto potenciado
    public float tiempoMaxEntreSaltos = 0.25f;    // ⏱ tiempo entre toques
    private float tiempoUltimoSalto = -1f;

    private Rigidbody2D rb;
    private Animator animator;
    private bool enSuelo;

    [Header("Escalera")]
    public float velocidadEscalada = 4f;          // 🧗 velocidad al subir o bajar
    private bool enEscalera = false;
    private bool subiendo = false;
    private float entradaVertical;

    [Header("Ataque")]
    public GameObject bolaPrefab;
    public Transform puntoDisparo;
    public float tiempoEntreDisparos = 0.5f;

    [Header("Sonido de disparo")]
    public AudioClip sonidoDisparo;
    private AudioSource audioSource;
    private float tiempoUltimoDisparo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        float movimiento = Input.GetAxisRaw("Horizontal");
        entradaVertical = Input.GetAxisRaw("Vertical");

        // --- Movimiento horizontal ---
        rb.linearVelocity = new Vector2(movimiento * velocidad, rb.linearVelocity.y);

        // --- Animación de movimiento ---
        if (animator != null)
            animator.SetFloat("Velocidad", Mathf.Abs(movimiento));

        // --- Flip visual ---
        if (movimiento > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (movimiento < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        // --- ESCALERA: subir o bajar ---
        if (enEscalera)
        {
            if (Mathf.Abs(entradaVertical) > 0.1f)
            {
                subiendo = true;
                rb.gravityScale = 0; // 🚫 desactiva gravedad
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, entradaVertical * velocidadEscalada);

                if (animator != null)
                    animator.SetBool("EnEscalera", true);
            }
            else if (subiendo)
            {
                // Si suelta teclas, se queda quieto
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            }
        }
        else
        {
            // Si no está en escalera, usa gravedad normal
            rb.gravityScale = 3f;
            if (animator != null)
                animator.SetBool("EnEscalera", false);
        }

        // --- SALTO normal o potenciado ---
        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            float tiempoActual = Time.time;

            // Si presiona por segunda vez rápido
            if (tiempoActual - tiempoUltimoSalto <= tiempoMaxEntreSaltos)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * fuerzaSaltoDoble, ForceMode2D.Impulse);
                Debug.Log("🚀 Salto POTENCIADO");
                tiempoUltimoSalto = -1f;
                enSuelo = false;
            }
            else
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
                Debug.Log("🟢 Salto normal");
                tiempoUltimoSalto = tiempoActual;
                enSuelo = false;
            }
        }

        // --- Disparo mágico (Enter ↩️) ---
        if (Input.GetKeyDown(KeyCode.Return) && Time.time > tiempoUltimoDisparo + tiempoEntreDisparos)
        {
            Disparar();
            tiempoUltimoDisparo = Time.time;
        }
    }

    void Disparar()
    {
        if (bolaPrefab != null && puntoDisparo != null)
        {
            GameObject bola = Instantiate(bolaPrefab, puntoDisparo.position, Quaternion.identity);
            Vector3 direccion = transform.localScale.x > 0 ? Vector3.right : Vector3.left;
            bola.transform.right = direccion;

            if (sonidoDisparo != null && audioSource != null)
                audioSource.PlayOneShot(sonidoDisparo);

            Debug.Log("💥 Avian lanzó una bola mágica");
        }
        else
        {
            Debug.LogWarning("⚠️ Falta asignar el prefab de la bola o el punto de disparo en el Inspector.");
        }
    } 

    public void RecibirDanio(int cantidad)
{
    // Aquí puedes personalizar la reacción de Avian al daño
    Debug.Log("💢 Avian recibió daño: -" + cantidad);

    // Si tienes un sistema de vidas, puedes restarle aquí:
    // SistemaVidas.instancia.QuitarVida();

    // Efecto visual de retroceso
    if (animator != null)
        animator.SetTrigger("Daño");

    // Pequeño retroceso físico
    rb.AddForce(Vector2.up * 4f, ForceMode2D.Impulse);
}
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
            enSuelo = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
            enSuelo = false;
    }

    // --- DETECCIÓN DE ESCALERA ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Escalera"))
            enEscalera = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Escalera"))
        {
            enEscalera = false;
            subiendo = false;
        }
    }
}
