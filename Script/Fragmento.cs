using UnityEngine;

public class Fragmento : MonoBehaviour
{
    public AudioClip sonidoRecolectar; // 🎵 asigna en el Inspector

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Reproduce sonido si hay audio clip
            AudioSource audio = other.GetComponent<AudioSource>();
            if (audio != null && sonidoRecolectar != null)
                audio.PlayOneShot(sonidoRecolectar);

            // Suma fragmento
            if (ControlFragmentos.instancia != null)
                ControlFragmentos.instancia.SumarFragmento();

            // Cinemática opcional
            CamaraCinematica cam = FindObjectOfType<CamaraCinematica>();
            if (cam != null)
                cam.ActivarCinematica();

            // Destruye el fragmento
            Destroy(gameObject);
        }
    }
}
