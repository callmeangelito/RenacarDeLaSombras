using UnityEngine;
using System.Collections;

public class SueloElevador : MonoBehaviour
{
    [Header("Movimiento vertical")]
    public float altura = 3f;
    public float velocidad = 2f;
    public float tiempoEspera = 1f;

    private Vector3 posicionInicial;
    private bool subiendo = false;
    private bool ocupado = false;
    private Transform jugadorActual;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        // 🚫 Evita mover mientras el GameObject está siendo desactivado
        if (!gameObject.activeInHierarchy) return;

        if (ocupado && subiendo)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                posicionInicial + Vector3.up * altura,
                velocidad * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, posicionInicial + Vector3.up * altura) < 0.05f)
                StartCoroutine(EsperarYBajar());
        }
        else if (!subiendo)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                posicionInicial,
                velocidad * Time.deltaTime
            );
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            ocupado = true;
            subiendo = true;

            // 🧩 Seguridad: solo hacer SetParent si el objeto está activo
            if (gameObject.activeInHierarchy)
            {
                jugadorActual = collision.transform;
                jugadorActual.SetParent(transform);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            ocupado = false;
            LiberarJugador();
        }
    }

    private IEnumerator EsperarYBajar()
    {
        subiendo = false;
        yield return new WaitForSeconds(tiempoEspera);

        while (transform.position.y > posicionInicial.y)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                posicionInicial,
                velocidad * Time.deltaTime
            );
            yield return null;
        }
    }

    private void OnDisable()
    {
        // 💡 Si se apaga el suelo mientras Avian está encima, lo liberamos primero
        LiberarJugador();
    }

    private void LiberarJugador()
    {
        if (jugadorActual != null)
        {
            jugadorActual.SetParent(null);
            jugadorActual = null;
        }
    }
}
