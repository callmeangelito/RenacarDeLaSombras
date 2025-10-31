using UnityEngine;
using System.Collections;
using TMPro;

public class BossTitan : MonoBehaviour
{
    [Header("Movimiento Automático")]
    public float velocidad = 2f;
    public Transform puntoIzquierda;
    public Transform puntoDerecha;

    [Header("Ataque a Avian")]
    public float rangoVision = 8f;
    public float tiempoEntreDisparos = 2.5f;
    public GameObject proyectilPrefab;
    public Transform puntoDisparo;

    [Header("Vida del Titan")]
    public int vidas = 3;
    public TMP_Text textoVidasBoss;
    public GameObject efectoMuerte;
    public GameObject fragmentoPrefab;   // 💎 Fragmento al morir

    [Header("Sonidos")]
    public AudioClip sonidoDisparo;
    public AudioClip sonidoDaño;
    public AudioClip sonidoMuerte;
    private AudioSource audioSource;

    private bool moviendoDerecha = true;
    private bool puedeDisparar = true;
    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Transform avian;
    private bool muriendo = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        avian = GameObject.FindGameObjectWithTag("Player")?.transform;
        ActualizarTextoVidas();
    }

    void Update()
    {
        if (muriendo || avian == null) return;

        float distancia = Vector2.Distance(transform.position, avian.position);

        if (distancia <= rangoVision)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("isWalking", false);
            sr.flipX = avian.position.x > transform.position.x;

            if (puedeDisparar)
                StartCoroutine(Disparar());
        }
        else
        {
            Patrullar();
        }
    }

    void LateUpdate()
    {
        if (textoVidasBoss != null)
        {
            Vector3 offset = new Vector3(0, 1.4f, 0);
            Vector3 posicionPantalla = Camera.main.WorldToScreenPoint(transform.position + offset);
            textoVidasBoss.transform.position = posicionPantalla;
        }
    }

    void Patrullar()
    {
        anim.SetBool("isWalking", true);

        if (moviendoDerecha)
{
    rb.linearVelocity = new Vector2(velocidad, rb.linearVelocity.y);
    sr.flipX = true; // 👉 ahora mira hacia la derecha
    if (transform.position.x >= puntoDerecha.position.x)
        moviendoDerecha = false;
}
else
{
    rb.linearVelocity = new Vector2(-velocidad, rb.linearVelocity.y);
    sr.flipX = false; // 👉 ahora mira hacia la izquierda
    if (transform.position.x <= puntoIzquierda.position.x)
        moviendoDerecha = true;
}

    }

    IEnumerator Disparar()
    {
        puedeDisparar = false;

        if (sonidoDisparo && audioSource)
            audioSource.PlayOneShot(sonidoDisparo);

        if (proyectilPrefab && puntoDisparo && avian)
        {
            GameObject orbe = Instantiate(proyectilPrefab, puntoDisparo.position, Quaternion.identity);
            Vector2 direccion = (avian.position - puntoDisparo.position).normalized;
            orbe.GetComponent<ProyectilBoss>().SetDireccion(direccion);
        }

        yield return new WaitForSeconds(tiempoEntreDisparos);
        puedeDisparar = true;
    }

    // 🩸 --- REACCIÓN AL SER GOLPEADO ---
    public void RecibirDaño(int daño)
    {
        if (muriendo) return;

        vidas -= daño;
        ActualizarTextoVidas();

        if (sonidoDaño && audioSource)
            audioSource.PlayOneShot(sonidoDaño);

        StartCoroutine(EfectoGolpe());

        if (vidas <= 0)
            StartCoroutine(MorirSuavemente());
    }

    IEnumerator EfectoGolpe()
    {
        // 🔴 Parpadeo y vibración
        Color original = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        sr.color = original;

        Vector3 posInicial = transform.position;
        for (int i = 0; i < 5; i++)
        {
            transform.position = posInicial + (Vector3)Random.insideUnitCircle * 0.05f;
            yield return new WaitForSeconds(0.02f);
        }
        transform.position = posInicial;
    }

    void ActualizarTextoVidas()
    {
        if (textoVidasBoss != null)
        {
            textoVidasBoss.text = "Titan: " + vidas + "/3";

            // 🎨 Cambiar color según vida restante
            if (vidas == 3)
                textoVidasBoss.color = new Color32(0, 255, 0, 255);      // Verde
            else if (vidas == 2)
                textoVidasBoss.color = new Color32(255, 215, 0, 255);    // Amarillo
            else if (vidas == 1)
                textoVidasBoss.color = new Color32(255, 0, 0, 255);      // Rojo
        }
    }

    // 💀 --- MUERTE SUAVE + FRAGMENTO ---
    IEnumerator MorirSuavemente()
    {
        muriendo = true;

        if (sonidoMuerte && audioSource)
            audioSource.PlayOneShot(sonidoMuerte);

        if (efectoMuerte)
            Instantiate(efectoMuerte, transform.position, Quaternion.identity);

        if (textoVidasBoss != null)
            textoVidasBoss.gameObject.SetActive(false);

        // 🌀 Desintegración visual
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color c = sr.color;
        for (float t = 0; t < 1; t += Time.deltaTime * 1.5f)
        {
            c.a = Mathf.Lerp(1f, 0f, t);
            sr.color = c;
            yield return null;
        }

        // 💎 Deja un fragmento
        if (fragmentoPrefab != null)
            Instantiate(fragmentoPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
