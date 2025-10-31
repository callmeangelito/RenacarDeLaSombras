using UnityEngine;
using System.Collections;

public class EnemigoBasico : MonoBehaviour
{
    private Rigidbody2D rb;
    public float velocidad = 2f;
    public Transform limiteIzquierda, limiteDerecha;
    private bool moviendoDerecha = true;

    // 💥 Golpe
    public float fuerzaHorizontal = 15f;
    public float fuerzaVertical = 8f;
    public float duracionTemblor = 0.25f;
    public float intensidadTemblor = 0.25f;

    // 🎧 Sonido
    public AudioClip sonidoGolpe;
    private bool puedeGolpear = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Patrullar();
    }

    private void Patrullar()
    {
        if (moviendoDerecha)
        {
            rb.linearVelocity = new Vector2(velocidad, rb.linearVelocity.y);
            if (transform.position.x >= limiteDerecha.position.x)
                moviendoDerecha = false;
        }
        else
        {
            rb.linearVelocity = new Vector2(-velocidad, rb.linearVelocity.y);
            if (transform.position.x <= limiteIzquierda.position.x)
                moviendoDerecha = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player") && puedeGolpear)
        {
            puedeGolpear = false; // evita golpear múltiples veces seguidas

            // 🔻 Resta una vida
            if (ControlVidas.instancia != null)
                ControlVidas.instancia.RestarVida();

            // 🧨 Empuje cinematográfico
            Rigidbody2D rbPlayer = col.gameObject.GetComponent<Rigidbody2D>();
            if (rbPlayer != null)
            {
                float direccion = Mathf.Sign(rbPlayer.position.x - transform.position.x);
                rbPlayer.linearVelocity = Vector2.zero;

                Vector2 empuje = new Vector2(direccion * fuerzaHorizontal, fuerzaVertical);
                rbPlayer.AddForce(empuje, ForceMode2D.Impulse);

                // 🎥 Temblor de cámara
                StartCoroutine(TemblorCamara());

                // ⚡ Reproduce sonido de golpe
                AudioSource audio = rbPlayer.GetComponent<AudioSource>();
                if (audio != null && sonidoGolpe != null)
                    audio.PlayOneShot(sonidoGolpe);

                // 🕒 Desactiva movimiento temporal (aturdimiento)
                MovimientoAvian movimiento = rbPlayer.GetComponent<MovimientoAvian>();
                if (movimiento != null)
                {
                    movimiento.enabled = false;
                    movimiento.StartCoroutine(ReactivarMovimiento(movimiento, 1.0f));
                }
            }

            // ✅ Rehabilita el golpe después de un tiempo
            StartCoroutine(ReactivarGolpe(1.5f));
        }
    }

    // 🎥 Temblor de cámara
    private IEnumerator TemblorCamara()
    {
        if (Camera.main != null)
        {
            Vector3 posicionOriginal = Camera.main.transform.position;

            float tiempo = 0f;
            while (tiempo < duracionTemblor)
            {
                float x = Random.Range(-1f, 1f) * intensidadTemblor;
                float y = Random.Range(-1f, 1f) * intensidadTemblor;

                Camera.main.transform.position = posicionOriginal + new Vector3(x, y, 0);
                tiempo += Time.deltaTime;
                yield return null;
            }

            Camera.main.transform.position = posicionOriginal;
        }
    }

    // 🕒 Reactiva movimiento del jugador
    private IEnumerator ReactivarMovimiento(MovimientoAvian movimiento, float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        movimiento.enabled = true;
    }

    // 🕒 Reactiva posibilidad de golpear
    private IEnumerator ReactivarGolpe(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        puedeGolpear = true;
    }
}
