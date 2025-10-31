using UnityEngine;

public class PlataformaMovil : MonoBehaviour
{
    [Header("Movimiento entre dos puntos")]
    public Transform puntoA;   // Punto inicial
    public Transform puntoB;   // Punto final
    public float velocidad = 2f;  // Velocidad del movimiento

    private bool moviendoHaciaB = true;  // Dirección actual

    void Update()
    {
        // Mover plataforma entre los dos puntos
        if (moviendoHaciaB)
            transform.position = Vector3.MoveTowards(transform.position, puntoB.position, velocidad * Time.deltaTime);
        else
            transform.position = Vector3.MoveTowards(transform.position, puntoA.position, velocidad * Time.deltaTime);

        // Invertir dirección al llegar a cada extremo
        if (Vector3.Distance(transform.position, puntoB.position) < 0.1f)
            moviendoHaciaB = false;
        else if (Vector3.Distance(transform.position, puntoA.position) < 0.1f)
            moviendoHaciaB = true;
    }

    // Cuando algo se sube a la plataforma
    void OnCollisionEnter2D(Collision2D col)
    {
        // Si es Avian o un enemigo, se vuelve hijo del piso
        if (col.gameObject.CompareTag("Player") || col.gameObject.CompareTag("Enemigo"))
        {
            col.transform.SetParent(transform);
        }
    }

    // Cuando se baja o se separa
    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player") || col.gameObject.CompareTag("Enemigo"))
        {
            col.transform.SetParent(null);
        }
    }

    // Solo para visualizar en el editor los límites del movimiento
    void OnDrawGizmosSelected()
    {
        if (puntoA != null && puntoB != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(puntoA.position, puntoB.position);
        }
    }
}
