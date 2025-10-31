using UnityEngine;
using System.Collections;

public class CamaraCinematica : MonoBehaviour
{
    private Camera camara;
    private float zoomOriginal;
    public float zoomCinematico = 3.5f; // Qué tanto se acerca
    public float duracionZoom = 2f;     // Duración total del efecto
    private bool enCinematica = false;

    [Header("🎞️ Texto Cinemático (opcional)")]
    public GameObject textoCinematico; // Arrastra aquí tu texto 'memoria'

    void Start()
    {
        camara = Camera.main;
        zoomOriginal = camara.orthographicSize;

        // Asegura que el texto esté oculto al iniciar
        if (textoCinematico != null)
            textoCinematico.SetActive(false);
    }

    // Llamado desde otro script (como Fragmento)
    public void ActivarCinematica()
    {
        if (!enCinematica)
            StartCoroutine(EfectoCinematico());
    }

    private IEnumerator EfectoCinematico()
    {
        enCinematica = true;

        // 🧍‍♂️ Detiene el movimiento del jugador
        MovimientoAvian jugador = FindObjectOfType<MovimientoAvian>();
        if (jugador != null) jugador.enabled = false;

        // ✨ Muestra el texto cinematográfico
        if (textoCinematico != null)
            textoCinematico.SetActive(true);

        // 🎥 Cámara hace zoom suave
        float tiempo = 0f;
        while (tiempo < duracionZoom)
        {
            camara.orthographicSize = Mathf.Lerp(zoomOriginal, zoomCinematico, tiempo / duracionZoom);
            tiempo += Time.deltaTime;
            yield return null;
        }

        // ⏸️ Espera un momento mientras muestra el texto
        yield return new WaitForSeconds(2f);

        // 🎥 Regresa al zoom normal
        tiempo = 0;
        while (tiempo < duracionZoom)
        {
            camara.orthographicSize = Mathf.Lerp(zoomCinematico, zoomOriginal, tiempo / duracionZoom);
            tiempo += Time.deltaTime;
            yield return null;
        }

        // 💬 Oculta el texto
        if (textoCinematico != null)
            textoCinematico.SetActive(false);

        // 🕹️ Reactiva el movimiento del jugador
        if (jugador != null)
            jugador.enabled = true;

        enCinematica = false;
    }
}
