using UnityEngine;
using System.Collections;

public class EnemigoPortador : MonoBehaviour
{
    [Header("Detección y ataque")]
    public float rangoVision = 8f;                // Distancia para detectar a Avian
    public float tiempoEntreDisparos = 3f;        // Intervalo entre orbes
    public Transform puntoDisparo;                // Posición desde donde dispara
    public GameObject orbePrefab;                 // Prefab del orbe de sangre

    [Header("Movimiento leve (flotación)")]
    public float distanciaMovimiento = 1.2f;      // Amplitud del movimiento lateral
    public float velocidadMovimiento = 1f;        // Velocidad del movimiento

    [Header("Vida y fragmento al morir")]
    public int vida = 3;
    public GameObject fragmentoPrefab;            // Fragmento que deja al morir

    [Header("Sonido de combate")]
    public AudioClip sonidoGolpe;                 // 🎵 Sonido al recibir daño
    public AudioClip sonidoMuerte;                // 💀 Sonido al morir
    private AudioSource audioSource;              // Fuente de audio

    // Variables internas
    private Transform jugador;
    private Vector3 posicionInicial;
    private float tiempoUltimoDisparo;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player")?.transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
        posicionInicial = transform.position;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (jugador == null)
        {
            Debug.LogWarning("⚠️ No se encontró al jugador con Tag 'Player'");
            return;
        }

        float distancia = Vector2.Distance(transform.position, jugador.position);

        if (distancia <= rangoVision)
        {
            // 👁️ Avian detectado — se detiene y lanza orbes, sin girar ni moverse
            if (Time.time > tiempoUltimoDisparo + tiempoEntreDisparos)
            {
                LanzarOrbe();
                tiempoUltimoDisparo = Time.time;
            }
        }
        else
        {
            // 🌫️ Movimiento flotante cuando no detecta a Avian
            MovimientoOscilante();
        }
    }

    // 🌫️ Movimiento leve tipo "flotación"
    void MovimientoOscilante()
    {
        float offset = Mathf.Sin(Time.time * velocidadMovimiento) * distanciaMovimiento;
        transform.position = new Vector3(posicionInicial.x + offset, posicionInicial.y, posicionInicial.z);
    }

    // 🩸 Instancia un orbe y le asigna el objetivo (Avian)
    void LanzarOrbe()
    {
        if (orbePrefab != null && puntoDisparo != null)
        {
            GameObject orbe = Instantiate(orbePrefab, puntoDisparo.position, Quaternion.identity);
            Debug.Log("🩸 ORBE LANZADO desde " + puntoDisparo.position);
            orbe.GetComponent<OrbeDeSangre>().DefinirObjetivo(jugador);

            // 💀 Efecto visual: leve parpadeo rojo al disparar
            StartCoroutine(BrilloDisparo());
        }
        else
        {
            Debug.LogWarning("⚠️ Faltan referencias (prefab o puntoDisparo)");
        }
    }

    // 💫 Efecto leve de brillo rojo al lanzar un orbe
    IEnumerator BrilloDisparo()
    {
        Color colorBase = spriteRenderer.color;
        Color colorBrillo = new Color(1f, 0.3f, 0.3f, 1f);

        for (float t = 0; t < 0.2f; t += Time.deltaTime)
        {
            spriteRenderer.color = Color.Lerp(colorBase, colorBrillo, t / 0.2f);
            yield return null;
        }

        for (float t = 0; t < 0.3f; t += Time.deltaTime)
        {
            spriteRenderer.color = Color.Lerp(colorBrillo, colorBase, t / 0.3f);
            yield return null;
        }

        spriteRenderer.color = colorBase;
    }

    // ⚔️ Daño recibido desde Avian
    public void RecibirDaño(int cantidad)
    {
        vida -= cantidad;

        // 🎵 Sonido al recibir daño
        if (sonidoGolpe != null && audioSource != null)
            audioSource.PlayOneShot(sonidoGolpe);

        // ✨ Efecto visual de impacto
        StartCoroutine(EfectoGolpe());

        if (vida <= 0)
        {
            StartCoroutine(MorirConFade());
        }
    }

    // 💥 Golpe visual + vibración + parpadeo rojo
    private IEnumerator EfectoGolpe()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Vector3 posOriginal = transform.position;

        // Cambia color a rojo oscuro
        sr.color = new Color(0.8f, 0.1f, 0.1f);

        // Pequeña vibración hacia atrás
        for (int i = 0; i < 6; i++)
        {
            float offset = (i % 2 == 0 ? 1 : -1) * 0.05f;
            transform.position = posOriginal + new Vector3(offset, 0, 0);
            yield return new WaitForSeconds(0.03f);
        }

        // Regresa al color y posición normal
        sr.color = Color.white;
        transform.position = posOriginal;
    }

    // 💀 Efecto de desintegración oscura al morir
    IEnumerator MorirConFade()
    {
        // 🎵 Sonido de muerte
        if (sonidoMuerte != null && audioSource != null)
            audioSource.PlayOneShot(sonidoMuerte);

        if (fragmentoPrefab)
            Instantiate(fragmentoPrefab, transform.position, Quaternion.identity);

        Color color = spriteRenderer.color;
        for (float t = 0; t < 1; t += Time.deltaTime)
        {
            color.a = Mathf.Lerp(1f, 0f, t);
            spriteRenderer.color = color;
            yield return null;
        }

        Destroy(gameObject);
    }

    // 🧭 Dibuja el rango de detección en el editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoVision);
    }
}
