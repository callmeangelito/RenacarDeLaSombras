using UnityEngine;
using System.Collections;
using TMPro;

public class BossMiedo : MonoBehaviour
{
    [Header("Ataque a Avian")]
    public float rangoVision = 10f;             // Distancia de detección
    public float tiempoEntreDisparos = 2.5f;    // Intervalo de ataque
    public GameObject proyectilPrefab;          // Prefab del orbe o proyectil
    public Transform puntoDisparo;              // Desde dónde dispara

    [Header("Vida del Boss Miedo")]
    public int vidas = 3;
    public TMP_Text textoVidasBoss;
    public GameObject efectoMuerte;
    public GameObject fragmentoPrefab;          // Fragmento al morir

    [Header("Sonidos")]
    public AudioClip sonidoDisparo;
    public AudioClip sonidoDaño;
    public AudioClip sonidoMuerte;
    private AudioSource audioSource;

    private SpriteRenderer sr;
    private Transform avian;
    private bool puedeDisparar = true;
    private bool muriendo = false;
    [Header("Teletransporte Final")]
public Transform puntoA;   // posición inicial
public Transform puntoB;   // posición alternativa
private bool seTeletransporto = false;
[Header("Efectos visuales")]
public GameObject efectoTeletransporte;  // 💨 Efecto al desaparecer y reaparecer

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        avian = GameObject.FindGameObjectWithTag("Player")?.transform;

        ActualizarTextoVidas();
    }

    void Update()
    {
        if (muriendo || avian == null) return;

        float distancia = Vector2.Distance(transform.position, avian.position);

        // Solo dispara si Avian está cerca
        if (distancia <= rangoVision && puedeDisparar)
            StartCoroutine(Disparar());

        // Mira hacia Avian
        sr.flipX = avian.position.x > transform.position.x;
    }

    void LateUpdate()
    {
        if (textoVidasBoss != null)
        {
            Vector3 offset = new Vector3(0, 1.8f, 0);
            Vector3 posicionPantalla = Camera.main.WorldToScreenPoint(transform.position + offset);
            textoVidasBoss.transform.position = posicionPantalla;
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

    // 🔴 --- REACCIÓN AL SER GOLPEADO ---
    public void RecibirDaño(int daño)
{
    if (muriendo) return;

    vidas -= daño;
    ActualizarTextoVidas();

    if (sonidoDaño && audioSource)
        audioSource.PlayOneShot(sonidoDaño);

    StartCoroutine(EfectoGolpe());

    // 🌀 Teletransporte cuando queda con 1 vida
    if (vidas == 1 && !seTeletransporto)
    {
        seTeletransporto = true;
        StartCoroutine(Teletransportarse());
    }

    if (vidas <= 0)
        StartCoroutine(MorirSuavemente());
}


    IEnumerator EfectoGolpe()
    {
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
            textoVidasBoss.text = "Miedo: " + vidas + "/3";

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

        // 💎 Deja fragmento
        if (fragmentoPrefab != null)
            Instantiate(fragmentoPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
 IEnumerator Teletransportarse()
{
    Debug.Log("💨 Boss Miedo se teletransporta a su nueva posición...");

    SpriteRenderer sr = GetComponent<SpriteRenderer>();
    Color c = sr.color;

    // 🌫️ Efecto antes de desaparecer
    if (efectoTeletransporte != null)
        Instantiate(efectoTeletransporte, transform.position, Quaternion.identity);

    // 🔻 Desvanecerse
    for (float t = 0; t < 1; t += Time.deltaTime * 3f)
    {
        c.a = Mathf.Lerp(1f, 0f, t);
        sr.color = c;
        yield return null;
    }

    // 🌀 Teletransporte
    if (puntoB != null)
        transform.position = puntoB.position;

    yield return new WaitForSeconds(0.3f);

    // 🌫️ Efecto al reaparecer
    if (efectoTeletransporte != null)
        Instantiate(efectoTeletransporte, transform.position, Quaternion.identity);

    // 🔺 Reaparecer lentamente
    for (float t = 0; t < 1; t += Time.deltaTime * 3f)
    {
        c.a = Mathf.Lerp(0f, 1f, t);
        sr.color = c;
        yield return null;
    }

    Debug.Log("😈 Boss Miedo reaparece en su nueva posición.");
}


}
