using UnityEngine;

public class EnemigoPerseguidor : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadPatrulla = 2f;
    public float velocidadPersecucion = 4f;
    public Transform puntoA;
    public Transform puntoB;
    private Vector3 objetivoActual;

    [Header("Detección")]
    public float rangoDeteccion = 6f;
    private Transform jugador;
    private bool persiguiendo = false;

    [Header("Vida y efectos")]
    public int impactosParaMorir = 2;
    private int impactosRecibidos = 0;
    public GameObject efectoMuerte;
    public AudioClip sonidoMolesto;
    private AudioSource audioSource;
    private Animator anim;

    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player")?.transform;
        objetivoActual = puntoB.position;
        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (jugador == null) return;

        float distancia = Vector2.Distance(transform.position, jugador.position);

        // Si el jugador está dentro del rango, empieza persecución
        if (distancia < rangoDeteccion && !persiguiendo)
        {
            persiguiendo = true;
            if (audioSource && sonidoMolesto)
            {
                audioSource.clip = sonidoMolesto;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        // Si se aleja demasiado, vuelve a patrullar
        else if (distancia > rangoDeteccion * 1.5f && persiguiendo)
        {
            persiguiendo = false;
            if (audioSource && audioSource.isPlaying)
                audioSource.Stop();
        }

        if (persiguiendo)
            Perseguir();
        else
            Patrullar();
    }

    void Patrullar()
    {
        float step = velocidadPatrulla * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, objetivoActual, step);

        if (Vector2.Distance(transform.position, objetivoActual) <= 0.05f)
        {
            objetivoActual = objetivoActual == puntoA.position ? puntoB.position : puntoA.position;
            Girar();
        }
    }

    void Perseguir()
    {
        if (jugador == null) return;
        Vector2 direccion = (jugador.position - transform.position).normalized;
        transform.position += (Vector3)direccion * velocidadPersecucion * Time.deltaTime;

        // Voltea sprite según dirección
        if (direccion.x > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (direccion.x < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    void Girar()
    {
        Vector3 escala = transform.localScale;
        escala.x *= -1;
        transform.localScale = escala;
    }

    public void RecibirImpacto()
    {
        impactosRecibidos++;
        if (impactosRecibidos >= impactosParaMorir)
        {
            Morir();
        }
    }

    void Morir()
    {
        if (audioSource && audioSource.isPlaying)
            audioSource.Stop();

        if (anim) anim.SetTrigger("Morir");
        if (efectoMuerte) Instantiate(efectoMuerte, transform.position, Quaternion.identity);
        Destroy(gameObject, 0.4f);
    }

    // 💥 Detecta disparos del jugador
  private void OnTriggerEnter2D(Collider2D other)
{
    // Detecta si lo golpea una BolaMágica
    BolaMagica proyectil = other.GetComponent<BolaMagica>();
    if (proyectil != null)
    {
        RecibirImpacto();
        Destroy(other.gameObject); // destruye la bola mágica
    }
}

}
